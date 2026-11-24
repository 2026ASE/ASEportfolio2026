using System.Globalization;
using System.IO;

namespace _3DstarChart
{
    /// <summary>
    /// Loads star records from one or more HYG-format CSV files and stores them
    /// as <see cref="Star"/> objects. A star that appears in more than one file
    /// (same HYG id) is stored only once.
    /// </summary>
    public class StarCollection
    {
        // Zero-based column positions in the HYG v42 CSV (37 columns per row).
        private const int ExpectedColumnCount = 37;
        private const int IdColumn = 0;
        private const int HipparcosColumn = 1;  // hip
        private const int HenryDraperColumn = 2; // hd
        private const int HarvardRevisedColumn = 3; // hr
        private const int GlieseColumn = 4;     // gl
        private const int NameColumn = 6;       // proper
        private const int DistanceColumn = 9;   // dist (parsecs)
        private const int MagnitudeColumn = 13; // mag
        private const int SpectColumn = 15;     // spect
        private const int XColumn = 17;
        private const int YColumn = 18;
        private const int ZColumn = 19;
        private const int BayerColumn = 27;     // bayer
        private const int FlamsteedColumn = 28; // flam
        private const int ConstellationColumn = 29; // con

        private readonly List<Star> _stars = new List<Star>();
        private readonly HashSet<int> _ids = new HashSet<int>();

        /// <summary>
        /// Creates the collection and immediately loads the star catalogues.
        /// The files are read in the order given, so the first file's stars come first.
        /// </summary>
        /// <param name="filePaths">Paths to one or more HYG-format CSV files.</param>
        /// <exception cref="FileNotFoundException">A file does not exist.</exception>
        public StarCollection(params string[] filePaths)
        {
            foreach (string filePath in filePaths)
            {
                AddFromCsv(filePath);
            }
        }

        /// <summary>
        /// Gets the number of data rows that could not be read (wrong number of
        /// columns or unreadable numbers) since the collection was created or
        /// last reloaded with <see cref="LoadFromCsv"/>.
        /// </summary>
        public int SkippedRowCount { get; private set; }

        /// <summary>
        /// Gets the number of rows that were ignored because a star with the same
        /// id had already been loaded (for example when two files overlap).
        /// </summary>
        public int DuplicateRowCount { get; private set; }

        /// <summary>
        /// Gets the stars loaded so far.
        /// </summary>
        /// <returns>A read-only view of the loaded stars.</returns>
        public IReadOnlyList<Star> GetStars()
        {
            return _stars;
        }

        /// <summary>
        /// Reads one CSV file and replaces any stars already stored.
        /// </summary>
        /// <param name="filePath">Path to the HYG-format CSV file.</param>
        /// <exception cref="FileNotFoundException">The file does not exist.</exception>
        public void LoadFromCsv(string filePath)
        {
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException("Star catalogue not found.", filePath);
            }

            _stars.Clear();
            _ids.Clear();
            SkippedRowCount = 0;
            DuplicateRowCount = 0;

            AddFromCsv(filePath);
        }

        /// <summary>
        /// Reads one CSV file and adds its stars to those already stored.
        /// The first line is treated as a header and skipped. Rows that do not
        /// have 37 columns or contain unreadable numbers are counted in
        /// <see cref="SkippedRowCount"/>; stars whose id is already stored are
        /// counted in <see cref="DuplicateRowCount"/> and not added again.
        /// </summary>
        /// <param name="filePath">Path to the HYG-format CSV file.</param>
        /// <exception cref="FileNotFoundException">The file does not exist.</exception>
        public void AddFromCsv(string filePath)
        {
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException("Star catalogue not found.", filePath);
            }

            // Skip(1) drops the header row.
            foreach (string line in File.ReadLines(filePath).Skip(1))
            {
                if (string.IsNullOrWhiteSpace(line))
                {
                    continue;
                }

                Star? star = ParseLine(line);
                if (star == null)
                {
                    SkippedRowCount++;
                }
                else if (!_ids.Add(star.Id))
                {
                    DuplicateRowCount++;
                }
                else
                {
                    _stars.Add(star);
                }
            }

            MakeNamesUnique();
        }

        /// <summary>
        /// Two stars of a pair can share a name (for example "61 Cygni", or "p Eridani"
        /// in the data). Tells them apart by adding " A", " B", ... with the brightest
        /// star first, the way astronomers label the parts of a multiple system.
        /// </summary>
        private void MakeNamesUnique()
        {
            IEnumerable<IGrouping<string, Star>> groups = _stars
                .GroupBy(star => CatalogueNamer.GetName(star));

            foreach (IGrouping<string, Star> group in groups)
            {
                List<Star> members = group.OrderBy(star => star.Magnitude).ToList();

                for (int i = 0; i < members.Count; i++)
                {
                    if (members.Count == 1)
                    {
                        members[i].Name = group.Key;
                    }
                    else if (i < 26)
                    {
                        members[i].Name = group.Key + " " + (char)('A' + i);
                    }
                    else
                    {
                        members[i].Name = group.Key + " " + (i + 1);
                    }
                }
            }
        }

        /// <summary>
        /// Converts one CSV line into a <see cref="Star"/>.
        /// </summary>
        /// <returns>The star, or null if the line cannot be read.</returns>
        private static Star? ParseLine(string line)
        {
            string[] values = line.Split(',');

            if (values.Length != ExpectedColumnCount)
            {
                return null;
            }

            if (!int.TryParse(values[IdColumn], NumberStyles.Integer, CultureInfo.InvariantCulture, out int id) ||
                !TryParseDouble(values[DistanceColumn], out double distance) ||
                !TryParseDouble(values[MagnitudeColumn], out double magnitude) ||
                !TryParseDouble(values[XColumn], out double x) ||
                !TryParseDouble(values[YColumn], out double y) ||
                !TryParseDouble(values[ZColumn], out double z))
            {
                return null;
            }

            string properName = Clean(values[NameColumn]);

            Star star = new Star
            {
                Id = id,
                ProperName = properName,
                Distance = distance,
                X = x,
                Y = y,
                Z = z,
                Magnitude = magnitude,
                Spect = Clean(values[SpectColumn]),
                Bayer = Clean(values[BayerColumn]),
                Flamsteed = Clean(values[FlamsteedColumn]),
                Constellation = Clean(values[ConstellationColumn]),
                Gliese = Clean(values[GlieseColumn]),
                HenryDraper = Clean(values[HenryDraperColumn]),
                Hipparcos = Clean(values[HipparcosColumn]),
                HarvardRevised = Clean(values[HarvardRevisedColumn])
            };

            // Every star gets a name: its proper name, or a catalogue name made from its designations.
            star.Name = CatalogueNamer.GetName(star);
            return star;
        }

        /// <summary>
        /// Parses a number using the invariant culture so a decimal point always
        /// works, whatever the computer's regional settings are.
        /// </summary>
        private static bool TryParseDouble(string text, out double value)
        {
            return double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out value);
        }

        /// <summary>
        /// Removes surrounding whitespace and any double quotes around a text value.
        /// </summary>
        private static string Clean(string text)
        {
            return text.Trim().Trim('"');
        }
    }
}
