namespace _3DstarChart.Tests
{
    /// <summary>
    /// Tests for <see cref="StarNavigator"/>. Positions are in parsecs.
    /// </summary>
    public class StarNavigatorTests
    {
        private const double Tolerance = 1e-6;

        private static Star At(int id, double x, double y, double z) =>
            new Star { Id = id, Name = "Star " + id, X = x, Y = y, Z = z };

        // ---- distance ----

        [Fact]
        public void Distance_UsesAllThreeAxes()
        {
            Assert.Equal(5, StarNavigator.DistanceInParsecs(At(1, 0, 0, 0), At(2, 3, 4, 0)), Tolerance);
            Assert.Equal(3, StarNavigator.DistanceInParsecs(At(1, 1, 1, 1), At(2, 3, 2, 3)), Tolerance);
        }

        [Fact]
        public void Distance_InLightYears_IsParsecsTimes3_26156()
        {
            double ly = StarNavigator.DistanceInLightYears(At(1, 0, 0, 0), At(2, 1, 0, 0));

            Assert.Equal(3.26156, ly, Tolerance);
        }

        [Fact]
        public void Distance_IsTheSameBothWays()
        {
            Star a = At(1, 1, 2, 3);
            Star b = At(2, -4, 0, 7);

            Assert.Equal(StarNavigator.DistanceInParsecs(a, b), StarNavigator.DistanceInParsecs(b, a), Tolerance);
        }

        // ---- bearing ----

        [Theory]
        [InlineData(1, 0, 0)]
        [InlineData(1, 1, 45)]
        [InlineData(0, 1, 90)]
        [InlineData(-1, 0, 180)]
        [InlineData(-1, -1, 225)]
        [InlineData(0, -1, 270)]
        [InlineData(1, -1, 315)]
        public void Bearing_IsMeasuredFromPlusXTowardsPlusY(double x, double y, double expected)
        {
            Assert.Equal(expected, StarNavigator.BearingDegrees(At(1, 0, 0, 0), At(2, x, y, 0)), Tolerance);
        }

        [Fact]
        public void Bearing_IsMeasuredFromTheCurrentStar_NotTheOrigin()
        {
            // Target is 1 to the +Y of the current star.
            Assert.Equal(90, StarNavigator.BearingDegrees(At(1, 5, 5, 0), At(2, 5, 6, 0)), Tolerance);
        }

        [Fact]
        public void Bearing_IgnoresHeight()
        {
            Assert.Equal(90, StarNavigator.BearingDegrees(At(1, 0, 0, 0), At(2, 0, 1, 50)), Tolerance);
        }

        [Fact]
        public void Bearing_IsZero_WhenDirectlyAbove_OrInTheSamePlace()
        {
            Assert.Equal(0, StarNavigator.BearingDegrees(At(1, 0, 0, 0), At(2, 0, 0, 5)));
            Assert.Equal(0, StarNavigator.BearingDegrees(At(1, 2, 2, 2), At(2, 2, 2, 2)));
        }

        [Fact]
        public void Bearing_IsAlwaysBelow360()
        {
            double bearing = StarNavigator.BearingDegrees(At(1, 0, 0, 0), At(2, 1, -1e-12, 0));

            Assert.InRange(bearing, 0, 360);
        }

        // ---- path ----

        [Theory]
        [InlineData(1, 0, 0, 0)]
        [InlineData(0, 0, 1, 90)]
        [InlineData(0, 0, -1, -90)]
        [InlineData(1, 0, 1, 45)]
        [InlineData(0, 1, -1, -45)]
        public void Path_IsTheAngleAboveOrBelowTheXyPlane(double x, double y, double z, double expected)
        {
            Assert.Equal(expected, StarNavigator.PathDegrees(At(1, 0, 0, 0), At(2, x, y, z)), Tolerance);
        }

        [Fact]
        public void Path_IsZero_WhenInTheSamePlace()
        {
            Assert.Equal(0, StarNavigator.PathDegrees(At(1, 2, 2, 2), At(2, 2, 2, 2)));
        }

        // ---- nearest stars ----

        [Fact]
        public void GetNearestStars_ReturnsTheClosestFirst_AndLeavesOutTheStarItself()
        {
            Star here = At(1, 0, 0, 0);
            Star[] stars = { here, At(2, 10, 0, 0), At(3, 1, 0, 0), At(4, 0, 5, 0), At(5, 0, 0, 2) };

            var nearest = StarNavigator.GetNearestStars(stars, here, 3);

            Assert.Equal(new[] { 3, 5, 4 }, nearest.Select(local => local.Star.Id));
        }

        [Fact]
        public void GetNearestStars_ReturnsFewer_WhenThereAreNotEnoughStars()
        {
            Star here = At(1, 0, 0, 0);

            var nearest = StarNavigator.GetNearestStars(new[] { here, At(2, 1, 0, 0) }, here, 10);

            Assert.Single(nearest);
        }

        [Fact]
        public void GetNearestStars_FillsInDistanceBearingAndPath()
        {
            Star here = At(1, 0, 0, 0);

            var local = StarNavigator.GetNearestStars(new[] { here, At(2, 0, 1, 1) }, here, 5)[0];

            Assert.Equal(Math.Sqrt(2) * StarNavigator.LightYearsPerParsec, local.DistanceLightYears, Tolerance);
            Assert.Equal(90, local.BearingDegrees, Tolerance);
            Assert.Equal(45, local.PathDegrees, Tolerance);
            Assert.Equal("Star 2", local.Name);
        }

        [Fact]
        public void GetNearestStars_FromTheSun_FindsRealNeighbours()
        {
            StarCollection chart = new StarCollection(
                Path.Combine(AppContext.BaseDirectory, "Data", "starchart.csv"),
                Path.Combine(AppContext.BaseDirectory, "Data", "bigstarchart.csv"));
            Star sun = chart.GetStars().First(star => star.Id == 0);

            var nearest = StarNavigator.GetNearestStars(chart.GetStars(), sun, 5);

            Assert.Equal(5, nearest.Count);
            Assert.DoesNotContain(nearest, local => local.Star.Id == 0);
            Assert.True(nearest[0].DistanceLightYears < 5);   // Proxima Centauri is about 4.2 ly away
            Assert.Equal(nearest.OrderBy(local => local.DistanceLightYears).Select(local => local.Star.Id),
                         nearest.Select(local => local.Star.Id));
        }

        // ---- text ----

        [Fact]
        public void LocalStar_FormatsItsNumbersForTheList()
        {
            LocalStar local = new LocalStar(At(2, 0, 0, 0), 4.2437, 217.349, -12.84);

            Assert.Equal("4.24 ly", local.DistanceText);
            Assert.Equal("217.3°", local.BearingText);
            Assert.Equal("-12.8°", local.PathText);
            Assert.Equal("+5.0°", new LocalStar(At(3, 0, 0, 0), 1, 0, 5).PathText);
        }
    }
}
