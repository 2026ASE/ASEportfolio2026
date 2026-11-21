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
        /// Gets or sets the proper name of the star (empty if the star has no name).
        /// </summary>
        public string Name { get; set; } = string.Empty;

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
    }
}
