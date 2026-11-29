namespace _3DstarChart
{
    /// <summary>
    /// Decides which stars are drawn and which of those get a name label.
    /// Has no drawing code, so it can be tested on its own.
    /// </summary>
    public static class StarFilter
    {
        /// <summary>
        /// Gets the stars to draw.
        /// </summary>
        /// <param name="stars">All the stars.</param>
        /// <param name="hideStarsWithoutProperName">
        /// When true, stars that only have a catalogue name (such as "Gl 551") are left out.
        /// </param>
        /// <returns>The stars to draw, in their original order.</returns>
        public static IReadOnlyList<Star> GetVisibleStars(IEnumerable<Star> stars, bool hideStarsWithoutProperName)
        {
            return hideStarsWithoutProperName
                ? stars.Where(star => star.HasProperName).ToList()
                : stars.ToList();
        }

        /// <summary>
        /// Gets the stars that should have a name label next to them.
        /// </summary>
        /// <param name="visibleStars">The stars being drawn.</param>
        /// <param name="showNames">When false, no star is labelled.</param>
        /// <param name="showCatalogueNames">
        /// When true, stars without a proper name are labelled with their catalogue name too;
        /// when false, only stars with a proper name are labelled.
        /// </param>
        /// <returns>The stars to label.</returns>
        public static IReadOnlyList<Star> GetLabelledStars(
            IEnumerable<Star> visibleStars, bool showNames, bool showCatalogueNames)
        {
            if (!showNames)
            {
                return new List<Star>();
            }

            return showCatalogueNames
                ? visibleStars.ToList()
                : visibleStars.Where(star => star.HasProperName).ToList();
        }
    }
}
