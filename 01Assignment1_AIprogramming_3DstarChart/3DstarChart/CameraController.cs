using System.Windows.Input;
using System.Windows.Media.Media3D;

namespace _3DstarChart
{
    /// <summary>
    /// Moves the camera in response to keys: zoom in and out, pan, and scan (look around).
    /// Has no window code, so it can be tested on its own.
    /// </summary>
    /// <remarks>
    /// Keys: W / + zoom in, S / - zoom out, A / D pan left and right, Q / E pan down and up,
    /// arrow keys scan (look around), hold Shift for bigger steps.
    /// Every step is a fraction of the distance to the point the camera is looking at,
    /// so the movement feels the same whether you are 100 parsecs away or 2.
    /// </remarks>
    public class CameraController
    {
        // The closest the camera may get to the point it is looking at (parsecs).
        private const double MinimumTargetDistance = 0.3;

        // One key press moves this fraction of the distance to the target, or turns this many degrees.
        private const double ZoomStep = 0.06;
        private const double PanStep = 0.05;
        private const double ScanStepDegrees = 2.0;

        // Holding Shift multiplies the step.
        private const double ShiftBoost = 5.0;

        private readonly PerspectiveCamera _camera;

        /// <summary>
        /// Creates a controller for a camera.
        /// </summary>
        /// <param name="camera">The camera to move.</param>
        public CameraController(PerspectiveCamera camera)
        {
            _camera = camera;
        }

        /// <summary>
        /// Moves the camera towards (positive) or away from (negative) the point it is
        /// looking at. The point stays where it is.
        /// </summary>
        /// <param name="fraction">
        /// Fraction of the current distance to the target, for example 0.1 moves 10 percent
        /// closer and -0.1 moves 10 percent further away. The camera never gets closer than
        /// 0.3 parsecs to the target.
        /// </param>
        public void Zoom(double fraction)
        {
            Vector3D look = _camera.LookDirection;
            double length = look.Length;
            if (length < 1e-9)
            {
                return;
            }

            Point3D target = _camera.Position + look;
            double newLength = Math.Max(MinimumTargetDistance, length * (1 - fraction));

            look.Normalize();
            _camera.Position = target - look * newLength;
            _camera.LookDirection = look * newLength;
        }

        /// <summary>
        /// Slides the camera sideways and up or down without turning it, so the
        /// view moves across the stars.
        /// </summary>
        /// <param name="rightFraction">Movement to the right as a fraction of the distance to the target (negative is left).</param>
        /// <param name="upFraction">Movement up as a fraction of the distance to the target (negative is down).</param>
        public void Pan(double rightFraction, double upFraction)
        {
            Vector3D look = _camera.LookDirection;
            double length = look.Length;

            GetAxes(out Vector3D right, out Vector3D up);

            _camera.Position += (right * rightFraction + up * upFraction) * length;
        }

        /// <summary>
        /// Turns the camera on the spot to look around. The camera keeps its position.
        /// </summary>
        /// <param name="yawDegrees">Turn to the right (positive) or left (negative), in degrees.</param>
        /// <param name="pitchDegrees">Turn up (positive) or down (negative), in degrees.</param>
        public void Scan(double yawDegrees, double pitchDegrees)
        {
            GetAxes(out Vector3D right, out Vector3D up);

            Vector3D look = _camera.LookDirection;

            // Turn left or right about the up axis. A positive angle about up turns left, so negate.
            Matrix3D yaw = RotationAbout(up, -yawDegrees);
            look = yaw.Transform(look);
            right = yaw.Transform(right);

            // Tilt up or down about the right axis. The up direction tilts with it.
            Matrix3D pitch = RotationAbout(right, pitchDegrees);
            look = pitch.Transform(look);
            up = pitch.Transform(up);

            _camera.LookDirection = look;
            _camera.UpDirection = up;
        }

        /// <summary>
        /// Carries out the camera movement for a key press, if the key is one of the camera keys.
        /// </summary>
        /// <param name="key">The key that was pressed.</param>
        /// <param name="modifiers">The modifier keys held down (Shift makes the step bigger).</param>
        /// <returns>True if the key moved the camera; false if it is not a camera key.</returns>
        public bool HandleKey(Key key, ModifierKeys modifiers)
        {
            double boost = (modifiers & ModifierKeys.Shift) != 0 ? ShiftBoost : 1.0;

            switch (key)
            {
                case Key.W:
                case Key.OemPlus:
                case Key.Add:
                    Zoom(ZoomStep * boost);
                    return true;

                case Key.S:
                case Key.OemMinus:
                case Key.Subtract:
                    Zoom(-ZoomStep * boost);
                    return true;

                case Key.A:
                    Pan(-PanStep * boost, 0);
                    return true;

                case Key.D:
                    Pan(PanStep * boost, 0);
                    return true;

                case Key.E:
                    Pan(0, PanStep * boost);
                    return true;

                case Key.Q:
                    Pan(0, -PanStep * boost);
                    return true;

                case Key.Left:
                    Scan(-ScanStepDegrees * boost, 0);
                    return true;

                case Key.Right:
                    Scan(ScanStepDegrees * boost, 0);
                    return true;

                case Key.Up:
                    Scan(0, ScanStepDegrees * boost);
                    return true;

                case Key.Down:
                    Scan(0, -ScanStepDegrees * boost);
                    return true;

                default:
                    return false;
            }
        }

        /// <summary>
        /// Works out the camera's right and up directions as unit vectors at right angles to
        /// the direction it is looking.
        /// </summary>
        private void GetAxes(out Vector3D right, out Vector3D up)
        {
            Vector3D look = _camera.LookDirection;
            look.Normalize();

            right = Vector3D.CrossProduct(look, _camera.UpDirection);
            right.Normalize();

            up = Vector3D.CrossProduct(right, look);
            up.Normalize();
        }

        /// <summary>
        /// Builds a rotation of some degrees about an axis.
        /// </summary>
        private static Matrix3D RotationAbout(Vector3D axis, double degrees)
        {
            Matrix3D matrix = Matrix3D.Identity;
            matrix.Rotate(new Quaternion(axis, degrees));
            return matrix;
        }
    }
}
