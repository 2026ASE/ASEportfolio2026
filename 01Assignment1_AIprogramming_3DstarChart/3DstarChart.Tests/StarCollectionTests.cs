using System.IO;

namespace _3DstarChart.Tests
{
    /// <summary>
    /// Tests that <see cref="StarCollection"/> reads the star files in Data.
    /// The CSVs are copied next to the test assembly by the main project's
    /// "Copy to Output Directory" setting.
    /// </summary>
    public class StarCollectionTests
    {
        private const int NamedStarCount = 499;     // starchart.csv
        private const int NearbyStarCount = 2000;   // bigstarchart.csv
        private const int StarsInBothFiles = 88;    // same stars appear in both files
        private const int BothFilesStarCount = NamedStarCount + NearbyStarCount - StarsInBothFiles;

        private static readonly string NamedStarsPath =
            Path.Combine(AppContext.BaseDirectory, "Data", "starchart.csv");

        private static readonly string NearbyStarsPath =
            Path.Combine(AppContext.BaseDirectory, "Data", "bigstarchart.csv");

        // ---- starchart.csv on its own ----

        [Fact]
        public void NamedStarsFile_LoadsAll499Stars()
        {
            StarCollection collection = new StarCollection(NamedStarsPath);

            Assert.Equal(NamedStarCount, collection.GetStars().Count);
            Assert.Equal(0, collection.SkippedRowCount);
            Assert.Equal(0, collection.DuplicateRowCount);
        }

        [Fact]
        public void NamedStarsFile_FirstStarIsSol()
        {
            StarCollection collection = new StarCollection(NamedStarsPath);

            Star first = collection.GetStars()[0];

            Assert.Equal("Sol", first.Name);
            Assert.Equal(0, first.Id);
            Assert.Equal("G2V", first.Spect);
        }

        [Fact]
        public void CatalogueFields_AreReadFromTheCsv()
        {
            StarCollection collection = new StarCollection(NamedStarsPath);

            Star proxima = collection.GetStars().First(star => star.ProperName == "Proxima Centauri");

            Assert.True(proxima.HasProperName);
            Assert.Equal("Gl 551", proxima.Gliese);
            Assert.Equal("Cen", proxima.Constellation);
            Assert.Equal("70890", proxima.Hipparcos);
        }

        [Fact]
        public void NamedStarsFile_EveryStarHasAName()
        {
            StarCollection collection = new StarCollection(NamedStarsPath);

            Assert.All(collection.GetStars(), star => Assert.NotEqual("", star.Name));
        }

        [Fact]
        public void QuotesAroundNameAndSpect_AreRemoved()
        {
            // Older versions of the CSV wrote some names in quotes, e.g. "Shimu".
            string file = WriteTempCsv(
                CsvRow(id: "42", name: "\"Shimu\"", spect: "\"K1II\"", dist: "58.0046",
                       mag: "4.08", x: "51.7", y: "10.8", z: "23.8"));
            try
            {
                StarCollection collection = new StarCollection(file);

                Star star = Assert.Single(collection.GetStars());
                Assert.Equal("Shimu", star.Name);
                Assert.Equal("K1II", star.Spect);
            }
            finally
            {
                File.Delete(file);
            }
        }

        // ---- bigstarchart.csv on its own ----

        [Fact]
        public void NearbyStarsFile_Loads2000Stars_MostWithoutProperNames()
        {
            StarCollection collection = new StarCollection(NearbyStarsPath);

            Assert.Equal(NearbyStarCount, collection.GetStars().Count);
            Assert.Equal(0, collection.SkippedRowCount);
            Assert.Contains(collection.GetStars(), star => !star.HasProperName);
        }

        // ---- names for every star ----

        [Fact]
        public void EveryStar_GetsANonEmptyName()
        {
            StarCollection collection = new StarCollection(NamedStarsPath, NearbyStarsPath);

            Assert.All(collection.GetStars(), star => Assert.NotEqual("", star.Name));
        }

        [Fact]
        public void StarsWithAProperName_KeepIt()
        {
            StarCollection collection = new StarCollection(NamedStarsPath, NearbyStarsPath);

            // A name is kept as it is, except that two stars sharing one name get " A" and " B".
            Assert.All(collection.GetStars().Where(star => star.HasProperName),
                star => Assert.StartsWith(star.ProperName, star.Name));
        }

        [Fact]
        public void StarsWithoutAProperName_GetACatalogueName()
        {
            StarCollection collection = new StarCollection(NamedStarsPath, NearbyStarsPath);

            List<Star> unnamed = collection.GetStars().Where(star => !star.HasProperName).ToList();

            Assert.NotEmpty(unnamed);
            // The catalogue name, plus " A" or " B" when two stars share it.
            Assert.All(unnamed, star => Assert.StartsWith(CatalogueNamer.CreateCatalogueName(star), star.Name));
            Assert.DoesNotContain(unnamed, star => star.Name.StartsWith("HYG "));
        }

        [Fact]
        public void EveryName_IsUnique()
        {
            StarCollection collection = new StarCollection(NamedStarsPath, NearbyStarsPath);

            int distinctNames = collection.GetStars().Select(star => star.Name).Distinct().Count();

            Assert.Equal(collection.GetStars().Count, distinctNames);
        }

        [Fact]
        public void TwoStarsWithTheSameCatalogueName_AreToldApartAsAAndB_BrightestFirst()
        {
            string file = WriteTempCsv(
                CsvRow(id: "1", name: "", spect: "K5V", dist: "3.5", mag: "6.0", x: "1", y: "1", z: "1", flamsteed: "61", constellation: "Cyg"),
                CsvRow(id: "2", name: "", spect: "K7V", dist: "3.5", mag: "5.2", x: "1", y: "1", z: "1", flamsteed: "61", constellation: "Cyg"));
            try
            {
                StarCollection collection = new StarCollection(file);

                Assert.Equal("61 Cygni B", collection.GetStars().First(star => star.Id == 1).Name);
                Assert.Equal("61 Cygni A", collection.GetStars().First(star => star.Id == 2).Name);
            }
            finally
            {
                File.Delete(file);
            }
        }

        [Fact]
        public void AKnownNearbyStar_IsNamedFromItsGlieseNumber()
        {
            // Proxima Centauri has a proper name; Gl 551 is its catalogue name.
            // Use a nearby star that has no proper name: it must be named from a catalogue number.
            StarCollection collection = new StarCollection(NearbyStarsPath);

            Star example = collection.GetStars().First(star => !star.HasProperName && star.Gliese.Length > 0
                                                              && star.Bayer.Length == 0 && star.Flamsteed.Length == 0);

            Assert.Equal(example.Gliese, example.Name);
        }

        // ---- both files together ----

        [Fact]
        public void BothFiles_LoadEachStarOnce()
        {
            StarCollection collection = new StarCollection(NamedStarsPath, NearbyStarsPath);

            Assert.Equal(BothFilesStarCount, collection.GetStars().Count);
            Assert.Equal(StarsInBothFiles, collection.DuplicateRowCount);
            Assert.Equal(0, collection.SkippedRowCount);

            int distinctIds = collection.GetStars().Select(star => star.Id).Distinct().Count();
            Assert.Equal(collection.GetStars().Count, distinctIds);
        }

        [Fact]
        public void BothFiles_SolIsStillFirst()
        {
            StarCollection collection = new StarCollection(NamedStarsPath, NearbyStarsPath);

            Assert.Equal("Sol", collection.GetStars()[0].Name);
        }

        [Fact]
        public void BothFiles_KeepFarNamedStarsAndNearbyUnnamedStars()
        {
            StarCollection collection = new StarCollection(NamedStarsPath, NearbyStarsPath);

            // Far away and named: only in starchart.csv.
            Assert.Contains(collection.GetStars(), star => star.HasProperName && star.Distance > 25);

            // Close and without a proper name: only in bigstarchart.csv.
            Assert.Contains(collection.GetStars(), star => !star.HasProperName && star.Distance < 20.5);
        }

        [Fact]
        public void AddFromCsv_AddsToExistingStars_LoadFromCsvReplacesThem()
        {
            StarCollection collection = new StarCollection(NamedStarsPath);

            collection.AddFromCsv(NearbyStarsPath);
            Assert.Equal(BothFilesStarCount, collection.GetStars().Count);

            collection.LoadFromCsv(NearbyStarsPath);
            Assert.Equal(NearbyStarCount, collection.GetStars().Count);
            Assert.Equal(0, collection.DuplicateRowCount);
        }

        // ---- missing file ----

        [Fact]
        public void Constructor_ThrowsFileNotFoundException_WhenAFileIsMissing()
        {
            string missing = Path.Combine(AppContext.BaseDirectory, "Data", "does_not_exist.csv");

            Assert.Throws<FileNotFoundException>(() => new StarCollection(NamedStarsPath, missing));
        }

        [Fact]
        public void LoadFromCsv_ThrowsFileNotFoundException_WhenFileIsMissing()
        {
            StarCollection collection = new StarCollection(NamedStarsPath);
            string missing = Path.Combine(AppContext.BaseDirectory, "Data", "does_not_exist.csv");

            Assert.Throws<FileNotFoundException>(() => collection.LoadFromCsv(missing));
        }

        // ---- helpers ----

        private const string Header =
            "id,hip,hd,hr,gl,bf,proper,ra,dec,dist,pmra,pmdec,rv,mag,absmag,spect,ci,x,y,z," +
            "vx,vy,vz,rarad,decrad,pmrarad,pmdecrad,bayer,flam,con,comp,comp_primary,base,lum," +
            "var,var_min,var_max";

        /// <summary>Builds one 37-column HYG row with only the columns the program reads filled in.</summary>
        private static string CsvRow(string id, string name, string spect, string dist,
                                     string mag, string x, string y, string z,
                                     string flamsteed = "", string constellation = "")
        {
            string[] values = new string[37];
            Array.Fill(values, "");
            values[28] = flamsteed;
            values[29] = constellation;
            values[0] = id;
            values[6] = name;
            values[9] = dist;
            values[13] = mag;
            values[15] = spect;
            values[17] = x;
            values[18] = y;
            values[19] = z;
            return string.Join(",", values);
        }

        private static string WriteTempCsv(params string[] rows)
        {
            string path = Path.GetTempFileName();
            File.WriteAllLines(path, new[] { Header }.Concat(rows));
            return path;
        }
    }
}
