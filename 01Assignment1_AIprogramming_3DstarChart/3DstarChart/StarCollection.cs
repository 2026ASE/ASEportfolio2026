using System.Globalization;
using System.IO;

namespace _3DstarChart
{
    /// <summary>
    /// Loads star records from a HYG-format CSV file and stores them as
    /// <see cref="Star"/> objects.
    /// </summary>
    public class StarCollection
    {
        // Zero-based column positions in the HYG v42 CSV (37 columns per row).
        private const int ExpectedColumnCount = 37;
        private const int IdColumn = 0;
        private const int NameColumn = 6;       // proper
        private const int DistanceColumn = 9;   // dist (parsecs)
        private const int MagnitudeColumn = 13; // mag
        private const int SpectColumn = 15;     // spect
        private const int XColumn = 17;
        private const int YColumn = 18;
        private const int ZColumn = 19;

        private readonly List<Star> _stars = new List<Star>();

        /// <summary>
        /// Creates the collection and immediately loads the star catalogue.
        /// </summary>
        /// <param name="filePath">Path to the HYG-format CSV file.</param>
        /// <exception cref="FileNotFoundException">The file does not exist.</exception>
        public StarCollection(string filePath)
        {
            LoadFromCsv(filePath);
        }

        /// <summary>
        /// Gets the number of data rows that were skipped during the last load
        /// because they were blank or could not be read.
        /// </summary>
        public int SkippedRowCount { get; private set; }

        /// <summary>
        /// Gets the stars loaded from the CSV file.
        /// </summary>
        /// <returns>A read-only view of the loaded stars.</returns>
        public IReadOnlyList<Star> GetStars()
        {
            return _stars;
        }

        /// <summary>
        /// Reads the CSV file and replaces any stars already stored.
        /// The first line is treated as a header and skipped. Rows that do not
        /// have 37 columns or contain unreadable numbers are skipped and counted
        /// in <see cref="SkippedRowCount"/>.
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
            SkippedRowCount = 0;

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
                else
                {
                    _stars.Add(star);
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

            return new Star
            {
                Id = id,
                Name = Clean(values[NameColumn]),
                Distance = distance,
                X = x,
                Y = y,
                Z = z,
                Magnitude = magnitude,
                Spect = Clean(values[SpectColumn])
            };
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
        /// Removes surrounding whitespace and the double quotes the CSV puts
        /// around some text values.
        /// </summary>
        private static string Clean(string text)
        {
            return text.Trim().Trim('"');
        }
    }
}
