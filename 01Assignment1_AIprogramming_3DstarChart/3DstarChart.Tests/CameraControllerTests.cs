using System.Windows.Input;
using System.Windows.Media.Media3D;

namespace _3DstarChart.Tests
{
    /// <summary>
    /// Tests for <see cref="CameraController"/>. The camera starts 10 parsecs from the origin,
    /// looking at it, with +Y as up.
    /// </summary>
    public class CameraControllerTests
    {
        private const double Tolerance = 1e-6;

        private static PerspectiveCamera NewCamera() =>
            new PerspectiveCamera(new Point3D(0, 0, 10), new Vector3D(0, 0, -10), new Vector3D(0, 1, 0), 45);

        private static void AssertPoint(double x, double y, double z, Point3D actual)
        {
            Assert.Equal(x, actual.X, Tolerance);
            Assert.Equal(y, actual.Y, Tolerance);
            Assert.Equal(z, actual.Z, Tolerance);
        }

        private static void AssertVector(double x, double y, double z, Vector3D actual)
        {
            Assert.Equal(x, actual.X, Tolerance);
            Assert.Equal(y, actual.Y, Tolerance);
            Assert.Equal(z, actual.Z, Tolerance);
        }

        // ---- zoom ----

        [Fact]
        public void Zoom_MovesTowardsTheTarget_AndTheTargetStaysPut()
        {
            PerspectiveCamera camera = NewCamera();

            new CameraController(camera).Zoom(0.5);

            AssertPoint(0, 0, 5, camera.Position);
            AssertVector(0, 0, -5, camera.LookDirection);
            AssertPoint(0, 0, 0, camera.Position + camera.LookDirection); // still looking at the origin
        }

        [Fact]
        public void Zoom_WithANegativeFraction_MovesAway()
        {
            PerspectiveCamera camera = NewCamera();

            new CameraController(camera).Zoom(-0.5);

            AssertPoint(0, 0, 15, camera.Position);
            AssertVector(0, 0, -15, camera.LookDirection);
        }

        [Fact]
        public void Zoom_NeverGetsCloserThanTheMinimumDistance()
        {
            PerspectiveCamera camera = NewCamera();

            new CameraController(camera).Zoom(0.999);

            Assert.Equal(0.3, camera.LookDirection.Length, Tolerance);
        }

        // ---- pan ----

        [Fact]
        public void Pan_Right_SlidesTheCameraWithoutTurningIt()
        {
            PerspectiveCamera camera = NewCamera();

            new CameraController(camera).Pan(0.5, 0);

            AssertPoint(5, 0, 10, camera.Position);
            AssertVector(0, 0, -10, camera.LookDirection); // direction unchanged
        }

        [Fact]
        public void Pan_Up_MovesTheCameraUp()
        {
            PerspectiveCamera camera = NewCamera();

            new CameraController(camera).Pan(0, 0.2);

            AssertPoint(0, 2, 10, camera.Position);
        }

        // ---- scan ----

        [Fact]
        public void Scan_Right90Degrees_LooksAlongPositiveX_FromTheSamePlace()
        {
            PerspectiveCamera camera = NewCamera();

            new CameraController(camera).Scan(90, 0);

            AssertPoint(0, 0, 10, camera.Position);
            AssertVector(10, 0, 0, camera.LookDirection);
        }

        [Fact]
        public void Scan_Left90Degrees_LooksAlongNegativeX()
        {
            PerspectiveCamera camera = NewCamera();

            new CameraController(camera).Scan(-90, 0);

            AssertVector(-10, 0, 0, camera.LookDirection);
        }

        [Fact]
        public void Scan_Up90Degrees_LooksStraightUp_AndTheUpDirectionTurnsWithIt()
        {
            PerspectiveCamera camera = NewCamera();

            new CameraController(camera).Scan(0, 90);

            AssertVector(0, 10, 0, camera.LookDirection);
            AssertVector(0, 0, 1, camera.UpDirection);
        }

        [Fact]
        public void Scan_KeepsTheLookDistance_AndKeepsUpAtRightAnglesToLook()
        {
            PerspectiveCamera camera = NewCamera();
            CameraController controller = new CameraController(camera);

            controller.Scan(37, 21);
            controller.Scan(-12, -50);

            Assert.Equal(10, camera.LookDirection.Length, Tolerance);
            Assert.Equal(0, Vector3D.DotProduct(camera.LookDirection, camera.UpDirection), Tolerance);
        }

        // ---- keys ----

        [Theory]
        [InlineData(Key.W)]
        [InlineData(Key.S)]
        [InlineData(Key.A)]
        [InlineData(Key.D)]
        [InlineData(Key.Q)]
        [InlineData(Key.E)]
        [InlineData(Key.Left)]
        [InlineData(Key.Right)]
        [InlineData(Key.Up)]
        [InlineData(Key.Down)]
        [InlineData(Key.OemPlus)]
        [InlineData(Key.OemMinus)]
        public void CameraKeys_AreHandled(Key key)
        {
            Assert.True(new CameraController(NewCamera()).HandleKey(key, ModifierKeys.None));
        }

        [Theory]
        [InlineData(Key.Space)]
        [InlineData(Key.Z)]
        [InlineData(Key.F5)]
        public void OtherKeys_AreNotHandled_AndDoNotMoveTheCamera(Key key)
        {
            PerspectiveCamera camera = NewCamera();

            bool handled = new CameraController(camera).HandleKey(key, ModifierKeys.None);

            Assert.False(handled);
            AssertPoint(0, 0, 10, camera.Position);
        }

        [Fact]
        public void W_ZoomsIn_AndS_ZoomsOut()
        {
            PerspectiveCamera camera = NewCamera();
            CameraController controller = new CameraController(camera);

            controller.HandleKey(Key.W, ModifierKeys.None);
            Assert.True(camera.Position.Z < 10);

            controller.HandleKey(Key.S, ModifierKeys.None);
            controller.HandleKey(Key.S, ModifierKeys.None);
            Assert.True(camera.Position.Z > 9.4);
        }

        [Fact]
        public void A_PansLeft_AndD_PansRight()
        {
            PerspectiveCamera camera = NewCamera();
            CameraController controller = new CameraController(camera);

            controller.HandleKey(Key.A, ModifierKeys.None);
            Assert.True(camera.Position.X < 0);

            controller.HandleKey(Key.D, ModifierKeys.None);
            controller.HandleKey(Key.D, ModifierKeys.None);
            Assert.True(camera.Position.X > 0);
        }

        [Fact]
        public void HoldingShift_MakesTheStepBigger()
        {
            PerspectiveCamera normal = NewCamera();
            PerspectiveCamera shifted = NewCamera();

            new CameraController(normal).HandleKey(Key.D, ModifierKeys.None);
            new CameraController(shifted).HandleKey(Key.D, ModifierKeys.Shift);

            Assert.Equal(5 * normal.Position.X, shifted.Position.X, Tolerance);
        }
    }
}
