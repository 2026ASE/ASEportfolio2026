namespace _3DstarChart.Tests
{
    /// <summary>
    /// Tests for <see cref="StarFilter"/>.
    /// </summary>
    public class StarFilterTests
    {
        // Sirius and Sol have proper names; Gl 551 and HD 1 only have catalogue names.
        private static List<Star> SampleStars() => new List<Star>
        {
            new Star { Id = 1, ProperName = "Sirius", Name = "Sirius" },
            new Star { Id = 2, ProperName = "", Name = "Gl 551" },
            new Star { Id = 3, ProperName = "Sol", Name = "Sol" },
            new Star { Id = 4, ProperName = "", Name = "HD 1" }
        };

        [Fact]
        public void GetVisibleStars_KeepsEveryStar_WhenNotFiltering()
        {
            IReadOnlyList<Star> visible = StarFilter.GetVisibleStars(SampleStars(), hideStarsWithoutProperName: false);

            Assert.Equal(4, visible.Count);
        }

        [Fact]
        public void GetVisibleStars_RemovesStarsWithoutAProperName_WhenFiltering()
        {
            IReadOnlyList<Star> visible = StarFilter.GetVisibleStars(SampleStars(), hideStarsWithoutProperName: true);

            Assert.Equal(new[] { "Sirius", "Sol" }, visible.Select(star => star.Name));
        }

        [Fact]
        public void GetVisibleStars_KeepsTheOriginalOrder()
        {
            IReadOnlyList<Star> visible = StarFilter.GetVisibleStars(SampleStars(), hideStarsWithoutProperName: false);

            Assert.Equal(new[] { 1, 2, 3, 4 }, visible.Select(star => star.Id));
        }

        [Fact]
        public void GetVisibleStars_ReturnsNothing_ForNoStars()
        {
            Assert.Empty(StarFilter.GetVisibleStars(new List<Star>(), hideStarsWithoutProperName: true));
        }

        [Fact]
        public void GetLabelledStars_ReturnsNothing_WhenNamesAreOff()
        {
            IReadOnlyList<Star> labelled = StarFilter.GetLabelledStars(SampleStars(), showNames: false, showCatalogueNames: true);

            Assert.Empty(labelled);
        }

        [Fact]
        public void GetLabelledStars_LabelsOnlyProperNames_ByDefault()
        {
            IReadOnlyList<Star> labelled = StarFilter.GetLabelledStars(SampleStars(), showNames: true, showCatalogueNames: false);

            Assert.Equal(new[] { "Sirius", "Sol" }, labelled.Select(star => star.Name));
        }

        [Fact]
        public void GetLabelledStars_LabelsEveryStar_WhenCatalogueNamesAreOn()
        {
            IReadOnlyList<Star> labelled = StarFilter.GetLabelledStars(SampleStars(), showNames: true, showCatalogueNames: true);

            Assert.Equal(4, labelled.Count);
        }

        [Fact]
        public void LabelsAreChosenFromTheVisibleStars_NotFromAllStars()
        {
            IReadOnlyList<Star> visible = StarFilter.GetVisibleStars(SampleStars(), hideStarsWithoutProperName: true);

            IReadOnlyList<Star> labelled = StarFilter.GetLabelledStars(visible, showNames: true, showCatalogueNames: true);

            // Catalogue names are on, but the stars without a proper name are hidden, so they get no label.
            Assert.Equal(new[] { "Sirius", "Sol" }, labelled.Select(star => star.Name));
        }
    }
}
