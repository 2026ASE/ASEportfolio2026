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
        public void NearbyStarsFile_Loads2000Stars_MostWithoutNames()
        {
            StarCollection collection = new StarCollection(NearbyStarsPath);

            Assert.Equal(NearbyStarCount, collection.GetStars().Count);
            Assert.Equal(0, collection.SkippedRowCount);
            Assert.Contains(collection.GetStars(), star => star.Name == "");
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
            Assert.Contains(collection.GetStars(), star => star.Name != "" && star.Distance > 25);

            // Close and unnamed: only in bigstarchart.csv.
            Assert.Contains(collection.GetStars(), star => star.Name == "" && star.Distance < 20.5);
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
                                     string mag, string x, string y, string z)
        {
            string[] values = new string[37];
            Array.Fill(values, "");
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
