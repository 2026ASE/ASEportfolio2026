using System.Windows.Media.Media3D;

namespace _3DstarChart.Tests
{
    /// <summary>
    /// Tests for <see cref="DustField"/>.
    /// </summary>
    public class DustFieldTests
    {
        private const double Tolerance = 1e-9;

        [Theory]
        [InlineData(0, 0, 10, 0)]      // already in the middle
        [InlineData(4, 0, 10, 4)]      // inside the cube: unchanged
        [InlineData(6, 0, 10, -4)]     // past +5: comes back in from -5
        [InlineData(-6, 0, 10, 4)]     // past -5: comes back in from +5
        [InlineData(25, 0, 10, -5)]    // several cubes away (the lower edge is included)
        [InlineData(103, 100, 10, 103)] // cube is centred on the camera, not the origin
        public void Wrap_PutsAValueWithinHalfACubeOfTheCentre(double value, double center, double size, double expected)
        {
            double wrapped = DustField.Wrap(value, center, size);

            Assert.InRange(wrapped, center - size / 2, center + size / 2);
            Assert.Equal(expected, wrapped, Tolerance);
        }

        [Fact]
        public void NewField_HasTheRequestedNumberOfSpecks_InsideTheCubeAroundTheStart()
        {
            DustField field = new DustField(200, 6, new Point3D(10, 20, 30));

            Assert.Equal(200, field.Count);
            Assert.All(field.Specks, speck =>
            {
                Assert.InRange(speck.X, 7, 13);
                Assert.InRange(speck.Y, 17, 23);
                Assert.InRange(speck.Z, 27, 33);
            });
        }

        [Fact]
        public void SameSeed_GivesTheSameDust_DifferentSeedGivesDifferentDust()
        {
            DustField a = new DustField(20, 6, new Point3D(), 5);
            DustField b = new DustField(20, 6, new Point3D(), 5);
            DustField c = new DustField(20, 6, new Point3D(), 6);

            Assert.Equal(a.Specks, b.Specks);
            Assert.NotEqual(a.Specks, c.Specks);
        }

        [Fact]
        public void Follow_KeepsEverySpeckWithinHalfACubeOfTheCamera_AfterALongJourney()
        {
            DustField field = new DustField(300, 6, new Point3D());
            Point3D camera = new Point3D(500, -250, 1234.5);

            field.Follow(camera);

            Assert.All(field.Specks, speck =>
            {
                Assert.InRange(speck.X, camera.X - 3, camera.X + 3);
                Assert.InRange(speck.Y, camera.Y - 3, camera.Y + 3);
                Assert.InRange(speck.Z, camera.Z - 3, camera.Z + 3);
            });
        }

        [Fact]
        public void Follow_DoesNotMoveSpecksThatAreAlreadyInsideTheCube()
        {
            DustField field = new DustField(50, 6, new Point3D());
            Point3D[] before = field.Specks.ToArray();

            field.Follow(new Point3D());

            Assert.Equal(before, field.Specks);
        }

        [Fact]
        public void Drift_MovesEverySpeckByTheSameAmount()
        {
            DustField field = new DustField(10, 6, new Point3D());
            Point3D[] before = field.Specks.ToArray();

            field.Drift(new Vector3D(0.1, 0, -0.2));

            for (int i = 0; i < before.Length; i++)
            {
                Assert.Equal(before[i].X + 0.1, field.Specks[i].X, Tolerance);
                Assert.Equal(before[i].Z - 0.2, field.Specks[i].Z, Tolerance);
            }
        }

        [Fact]
        public void GetStreaks_GivesTwoPointsPerSpeck_TheStreakPointingBackAlongTheMovement()
        {
            DustField field = new DustField(5, 6, new Point3D());

            Point3DCollection points = field.GetStreaks(new Vector3D(0, 0, -1), 2, 0.01);

            Assert.Equal(10, points.Count);
            for (int i = 0; i < 5; i++)
            {
                // Camera moved towards -Z, so the streak trails off towards +Z, twice the movement.
                Assert.Equal(field.Specks[i], points[2 * i]);
                Assert.Equal(field.Specks[i].X, points[2 * i + 1].X, Tolerance);
                Assert.Equal(field.Specks[i].Z + 2, points[2 * i + 1].Z, Tolerance);
            }
        }

        [Fact]
        public void GetStreaks_FasterMovementGivesLongerStreaks()
        {
            DustField field = new DustField(1, 6, new Point3D());

            double slow = Length(field.GetStreaks(new Vector3D(0, 0, -0.1), 3, 0.001));
            double fast = Length(field.GetStreaks(new Vector3D(0, 0, -1), 3, 0.001));

            Assert.Equal(10, fast / slow, 1e-6);
        }

        [Fact]
        public void GetStreaks_AStillCamera_StillGivesShortStreaks()
        {
            DustField field = new DustField(1, 6, new Point3D());

            double length = Length(field.GetStreaks(new Vector3D(), 3, 0.05));

            Assert.Equal(0.05, length, Tolerance);
        }

        [Fact]
        public void GetStreaks_TinyMovement_IsLengthenedToTheMinimum_KeepingItsDirection()
        {
            DustField field = new DustField(1, 6, new Point3D());

            Point3DCollection points = field.GetStreaks(new Vector3D(0, 0, -0.001), 1, 0.05);

            Assert.Equal(0.05, points[1].Z - points[0].Z, Tolerance);
        }

        [Fact]
        public void BadArguments_Throw()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new DustField(-1, 6, new Point3D()));
            Assert.Throws<ArgumentOutOfRangeException>(() => new DustField(10, 0, new Point3D()));
        }

        private static double Length(Point3DCollection points) => (points[1] - points[0]).Length;
    }
}
