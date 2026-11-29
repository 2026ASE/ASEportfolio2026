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
    }
}
