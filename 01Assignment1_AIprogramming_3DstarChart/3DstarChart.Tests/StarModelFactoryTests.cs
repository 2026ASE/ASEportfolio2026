using System.Windows.Media;
using _3DstarChart;

namespace _3DstarChart.Tests
{
    /// <summary>
    /// Tests for the spectral-class colour rules in <see cref="StarModelFactory"/>.
    /// </summary>
    public class StarModelFactoryTests
    {
        [Theory]
        [InlineData("G2V", 255, 255, 0)]      // yellow
        [InlineData("M5Ve", 255, 0, 0)]       // red
        [InlineData("", 255, 255, 255)]       // blank -> white
        [InlineData(null, 255, 255, 255)]     // null -> white
        [InlineData("k0", 255, 165, 0)]       // lower-case k -> orange
        [InlineData("O5", 0, 0, 255)]         // blue
        [InlineData("B2IV", 170, 180, 255)]   // blue-white
        [InlineData("A0m...", 255, 255, 255)] // white (a real value in the data)
        [InlineData("F5", 255, 255, 150)]     // yellow-white
        [InlineData("D", 255, 255, 255)]      // unknown class -> white
        [InlineData("   ", 255, 255, 255)]    // only spaces -> white
        [InlineData(" G2V", 255, 255, 0)]     // leading space is ignored
        public void GetColor_ReturnsExpectedColor(string? spect, byte red, byte green, byte blue)
        {
            Color expected = Color.FromRgb(red, green, blue);

            Color actual = StarModelFactory.GetColor(spect);

            Assert.Equal(expected, actual);
        }

        // ---- star size ----

        [Fact]
        public void GetRadius_TheSun_IsSunRadius()
        {
            Star sun = new Star { Distance = 0, Magnitude = -26.7 };

            Assert.Equal(StarModelFactory.SunRadius, StarModelFactory.GetRadius(sun));
        }

        [Fact]
        public void GetRadius_ASunLikeStarSeenFrom10Parsecs_IsSunRadius()
        {
            // Absolute magnitude 4.83 is the Sun's, so apparent magnitude 4.83 at 10 pc.
            Star twin = new Star { Distance = 10, Magnitude = 4.83 };

            Assert.Equal(StarModelFactory.SunRadius, StarModelFactory.GetRadius(twin), 1e-9);
        }

        [Fact]
        public void GetRadius_BrighterStarsAreBigger()
        {
            Star dim = new Star { Distance = 10, Magnitude = 7 };
            Star bright = new Star { Distance = 10, Magnitude = 2 };

            Assert.True(StarModelFactory.GetRadius(bright) > StarModelFactory.GetRadius(dim));
        }

        [Fact]
        public void GetRadius_Sirius_IsBiggerThanTheSun_ButWithinTheLimit()
        {
            Star sirius = new Star { Distance = 2.637, Magnitude = -1.44 };

            double radius = StarModelFactory.GetRadius(sirius);

            Assert.InRange(radius, StarModelFactory.SunRadius * 1.5, StarModelFactory.MaximumRadius);
        }

        [Fact]
        public void GetRadius_AVeryDimStar_IsNotSmallerThanTheMinimum()
        {
            Star proxima = new Star { Distance = 1.295, Magnitude = 11.13 };

            Assert.Equal(StarModelFactory.MinimumRadius, StarModelFactory.GetRadius(proxima));
        }

        [Fact]
        public void GetRadius_AVeryBrightStar_IsNotBiggerThanTheMaximum()
        {
            Star giant = new Star { Distance = 500, Magnitude = -5 };

            Assert.Equal(StarModelFactory.MaximumRadius, StarModelFactory.GetRadius(giant));
        }

        [Fact]
        public void GetRadius_EveryStarInTheData_IsWithinTheLimits()
        {
            StarCollection chart = new StarCollection(
                Path.Combine(AppContext.BaseDirectory, "Data", "starchart.csv"),
                Path.Combine(AppContext.BaseDirectory, "Data", "bigstarchart.csv"));

            Assert.All(chart.GetStars(), star =>
                Assert.InRange(StarModelFactory.GetRadius(star), StarModelFactory.MinimumRadius, StarModelFactory.MaximumRadius));
        }

        [Fact]
        public void GetRadius_Proxima_IsSmallEnoughNotToTouchItsNeighbours()
        {
            // The Alpha Centauri stars are the tightest group: Proxima is ~0.06 pc from the other two.
            Star proxima = new Star { Distance = 1.295, Magnitude = 11.13 };

            Assert.True(StarModelFactory.GetRadius(proxima) < 0.03);
        }
    }
}
