using System;
using System.IO;
using System.Linq;
using Xunit;
using 3DstarChart;

namespace _3DstarChart.Tests
{
    public class StarCollectionTests
    {
        private const string ValidFilePath = "Data/starchart.csv";

        [Fact]
        public void LoadFromCsv_LoadsCorrectNumberOfStars()
        {
            // Arrange
            var collection = new StarCollection();

            // Act
            collection.LoadFromCsv(ValidFilePath);
            var stars = collection.GetStars();

            // Assert
            Assert.Equal(499, stars.Count);
        }

        [Fact]
        public void LoadFromCsv_FirstStarIsSol()
        {
            // Arrange
            var collection = new StarCollection();

            // Act
            collection.LoadFromCsv(ValidFilePath);
            var stars = collection.GetStars();

            // Assert
            Assert.False(stars.IsEmpty);
            Assert.Equal("Sol", stars[0].Name);
        }

        [Fact]
        public void LoadFromCsv_NoNamesContainQuotes()
        {
            // Arrange
            var collection = new StarCollection();

            // Act
            collection.LoadFromCsv(ValidFilePath);
            var stars = collection.GetStars();

            // Assert
            foreach (var star in stars)
            {
                Assert.DoesNotContain("\"", star.Name);
            }
        }

        [Fact]
        public void LoadFromCsv_ThrowsFileNotFoundException_WhenFileDoesNotExist()
        {
            // Arrange
            var collection = new StarCollection();
            string nonExistentPath = "Data/non_existent_file.csv";

            // Act & Assert
            Assert.Throws<FileNotFoundException>(() => collection.LoadFromCsv(nonExistentPath));
        }
    }
}
