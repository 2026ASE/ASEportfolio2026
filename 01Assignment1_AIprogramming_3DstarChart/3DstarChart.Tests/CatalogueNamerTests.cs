using System.IO;

namespace _3DstarChart.Tests
{
    /// <summary>
    /// Tests for <see cref="CatalogueNamer"/>, which names stars that have no proper name.
    /// </summary>
    public class CatalogueNamerTests
    {
        [Fact]
        public void BayerDesignation_GivesGreekLetterAndConstellation()
        {
            Star star = new Star { Bayer = "Alp", Constellation = "Cen" };

            Assert.Equal("Alpha Centauri", CatalogueNamer.CreateCatalogueName(star));
        }

        [Fact]
        public void BayerWithComponentNumber_KeepsTheNumber()
        {
            Star star = new Star { Bayer = "Alp-1", Constellation = "Cen" };

            Assert.Equal("Alpha-1 Centauri", CatalogueNamer.CreateCatalogueName(star));
        }

        [Fact]
        public void TwoWordConstellation_UsesTheFullGenitive()
        {
            Star star = new Star { Bayer = "Bet", Constellation = "UMa" };

            Assert.Equal("Beta Ursae Majoris", CatalogueNamer.CreateCatalogueName(star));
        }

        [Fact]
        public void FlamsteedNumber_GivesNumberAndConstellation()
        {
            Star star = new Star { Flamsteed = "61", Constellation = "Cyg" };

            Assert.Equal("61 Cygni", CatalogueNamer.CreateCatalogueName(star));
        }

        [Fact]
        public void GlieseName_IsUsedAsWritten()
        {
            Star star = new Star { Gliese = "GJ 3637", Constellation = "Leo" };

            Assert.Equal("GJ 3637", CatalogueNamer.CreateCatalogueName(star));
        }

        [Fact]
        public void HenryDraperHipparcosAndHarvard_AreUsedInThatOrder()
        {
            Star all = new Star { HenryDraper = "139664", Hipparcos = "76829", HarvardRevised = "5825" };
            Star noHd = new Star { Hipparcos = "76829", HarvardRevised = "5825" };
            Star onlyHr = new Star { HarvardRevised = "5825" };

            Assert.Equal("HD 139664", CatalogueNamer.CreateCatalogueName(all));
            Assert.Equal("HIP 76829", CatalogueNamer.CreateCatalogueName(noHd));
            Assert.Equal("HR 5825", CatalogueNamer.CreateCatalogueName(onlyHr));
        }

        [Fact]
        public void NoCatalogueNumbers_FallsBackToTheDatabaseId()
        {
            Star star = new Star { Id = 12345 };

            Assert.Equal("HYG 12345", CatalogueNamer.CreateCatalogueName(star));
        }

        [Fact]
        public void BayerBeatsFlamsteedBeatsGliese()
        {
            Star star = new Star
            {
                Bayer = "Eps", Flamsteed = "61", Constellation = "Eri", Gliese = "Gl 144", HenryDraper = "22049"
            };
            Assert.Equal("Epsilon Eridani", CatalogueNamer.CreateCatalogueName(star));

            star.Bayer = string.Empty;
            Assert.Equal("61 Eridani", CatalogueNamer.CreateCatalogueName(star));

            star.Flamsteed = string.Empty;
            Assert.Equal("Gl 144", CatalogueNamer.CreateCatalogueName(star));
        }

        [Fact]
        public void BayerWithoutAConstellation_FallsThroughToTheNextRule()
        {
            Star star = new Star { Bayer = "Alp", Gliese = "Gl 551" };

            Assert.Equal("Gl 551", CatalogueNamer.CreateCatalogueName(star));
        }

        [Fact]
        public void UnknownConstellationAbbreviation_IsKeptAsWritten()
        {
            Star star = new Star { Flamsteed = "7", Constellation = "Xyz" };

            Assert.Equal("7 Xyz", CatalogueNamer.CreateCatalogueName(star));
        }

        [Fact]
        public void GetName_PrefersTheProperName()
        {
            Star star = new Star { ProperName = "Sirius", Bayer = "Alp", Constellation = "CMa" };

            Assert.Equal("Sirius", CatalogueNamer.GetName(star));
        }

        [Fact]
        public void ConstellationTable_Has88Entries()
        {
            Assert.Equal(88, CatalogueNamer.ConstellationCount);
        }

        [Fact]
        public void EveryConstellationInTheDataFiles_IsInTheTable()
        {
            string dataFolder = Path.Combine(AppContext.BaseDirectory, "Data");
            StarCollection stars = new StarCollection(
                Path.Combine(dataFolder, "starchart.csv"),
                Path.Combine(dataFolder, "bigstarchart.csv"));

            Assert.All(stars.GetStars(), star =>
                Assert.True(star.Constellation == "" || CatalogueNamer.IsKnownConstellation(star.Constellation),
                    $"Unknown constellation '{star.Constellation}' for star {star.Id}"));
        }
    }
}
