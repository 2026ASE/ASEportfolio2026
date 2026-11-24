namespace _3DstarChart
{
    /// <summary>
    /// Represents a single star record taken from the HYG star database.
    /// </summary>
    public class Star
    {
        /// <summary>
        /// Gets or sets the unique identifier of the star in the HYG database.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the name shown for the star: its proper name if it has one
        /// (for example "Sirius"), otherwise a catalogue name such as "61 Cygni" or "Gl 551".
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the proper name from the data file (for example "Sirius"),
        /// or an empty string if the star has none.
        /// </summary>
        public string ProperName { get; set; } = string.Empty;

        /// <summary>
        /// Gets a value indicating whether the star has a proper name.
        /// </summary>
        public bool HasProperName => ProperName.Length > 0;

        /// <summary>
        /// Gets or sets the distance from the Sun to the star, in parsecs.
        /// </summary>
        public double Distance { get; set; }

        /// <summary>
        /// Gets or sets the X coordinate of the star in 3D space, in parsecs.
        /// </summary>
        public double X { get; set; }

        /// <summary>
        /// Gets or sets the Y coordinate of the star in 3D space, in parsecs.
        /// </summary>
        public double Y { get; set; }

        /// <summary>
        /// Gets or sets the Z coordinate of the star in 3D space, in parsecs.
        /// </summary>
        public double Z { get; set; }

        /// <summary>
        /// Gets or sets the apparent magnitude of the star (lower values are brighter).
        /// </summary>
        public double Magnitude { get; set; }

        /// <summary>
        /// Gets or sets the spectral type of the star (O, B, A, F, G, K or M, optionally
        /// followed by a subclass such as "G2V"). Stored in the HYG data as "spect".
        /// </summary>
        public string Spect { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the abbreviated Greek letter of the Bayer designation, for
        /// example "Alp" or "Alp-1" (empty if the star has none).
        /// </summary>
        public string Bayer { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the Flamsteed number within its constellation, for example "61"
        /// (empty if the star has none).
        /// </summary>
        public string Flamsteed { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the three-letter IAU abbreviation of the constellation the star
        /// lies in, for example "Cyg".
        /// </summary>
        public string Constellation { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the Gliese (or Gliese-Jahreiss) catalogue name, for example
        /// "Gl 551" or "GJ 3637" (empty if the star has none).
        /// </summary>
        public string Gliese { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the Henry Draper catalogue number (empty if the star has none).
        /// </summary>
        public string HenryDraper { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the Hipparcos catalogue number (empty if the star has none).
        /// </summary>
        public string Hipparcos { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the Harvard Revised (Bright Star) catalogue number (empty if the
        /// star has none).
        /// </summary>
        public string HarvardRevised { get; set; } = string.Empty;
    }
}
