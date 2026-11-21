using System.IO;

namespace _3DstarChart.Tests
{
    /// <summary>
    /// Tests that <see cref="StarCollection"/> reads Data/starchart.csv correctly.
    /// The CSV is copied next to the test assembly by the main project's
    /// "Copy to Output Directory" setting.
    /// </summary>
    public class StarCollectionTests
    {
        private static readonly string ValidFilePath =
            Path.Combine(AppContext.BaseDirectory, "Data", "starchart.csv");

        [Fact]
        public void Constructor_LoadsAll499Stars()
        {
            StarCollection collection = new StarCollection(ValidFilePath);

            Assert.Equal(499, collection.GetStars().Count);
            Assert.Equal(0, collection.SkippedRowCount);
        }

        [Fact]
        public void FirstStar_IsSol()
        {
            StarCollection collection = new StarCollection(ValidFilePath);

            Star first = collection.GetStars()[0];

            Assert.Equal("Sol", first.Name);
            Assert.Equal(0, first.Id);
            Assert.Equal("G2V", first.Spect);
        }

        [Fact]
        public void NoNameOrSpectContainsAQuoteCharacter()
        {
            StarCollection collection = new StarCollection(ValidFilePath);

            Assert.All(collection.GetStars(), star =>
            {
                Assert.DoesNotContain("\"", star.Name);
                Assert.DoesNotContain("\"", star.Spect);
            });
        }

        [Fact]
        public void QuotedNameInCsv_IsLoadedWithoutQuotes()
        {
            // "Shimu" is written with quote marks in the CSV.
            StarCollection collection = new StarCollection(ValidFilePath);

            Star shimu = collection.GetStars().First(star => star.Name == "Shimu");

            Assert.Equal("K1II", shimu.Spect);
        }

        [Fact]
        public void Constructor_ThrowsFileNotFoundException_WhenFileIsMissing()
        {
            string missing = Path.Combine(AppContext.BaseDirectory, "Data", "does_not_exist.csv");

            Assert.Throws<FileNotFoundException>(() => new StarCollection(missing));
        }

        [Fact]
        public void LoadFromCsv_ThrowsFileNotFoundException_WhenFileIsMissing()
        {
            StarCollection collection = new StarCollection(ValidFilePath);
            string missing = Path.Combine(AppContext.BaseDirectory, "Data", "does_not_exist.csv");

            Assert.Throws<FileNotFoundException>(() => collection.LoadFromCsv(missing));
        }
    }
}
