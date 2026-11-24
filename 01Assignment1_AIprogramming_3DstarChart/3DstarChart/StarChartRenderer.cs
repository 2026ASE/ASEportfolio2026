using System.Windows.Media.Media3D;

namespace _3DstarChart
{
    /// <summary>
    /// Puts the stars and their name labels into the 3D scene, following the display
    /// options (show names, catalogue names, hide stars without a proper name).
    /// MainWindow only sets the options and calls <see cref="Refresh"/>.
    /// </summary>
    public class StarChartRenderer
    {
        private readonly IReadOnlyList<Star> _allStars;
        private readonly ModelVisual3D _starVisual;
        private readonly ModelVisual3D _labelVisual;
        private readonly StarModelFactory _modelFactory = new StarModelFactory();

        /// <summary>
        /// Creates the renderer.
        /// </summary>
        /// <param name="stars">All the stars that can be shown.</param>
        /// <param name="starVisual">The scene container that receives the star spheres.</param>
        /// <param name="labelVisual">The scene container that receives the name labels.</param>
        public StarChartRenderer(IEnumerable<Star> stars, ModelVisual3D starVisual, ModelVisual3D labelVisual)
        {
            _allStars = stars.ToList();
            _starVisual = starVisual;
            _labelVisual = labelVisual;
            VisibleStars = _allStars;
        }

        /// <summary>
        /// Gets or sets whether name labels are shown. They are on by default.
        /// </summary>
        public bool ShowNames { get; set; } = true;

        /// <summary>
        /// Gets or sets whether stars without a proper name are labelled too
        /// (with names such as "Gl 551"). Off by default.
        /// </summary>
        public bool ShowCatalogueNames { get; set; }

        /// <summary>
        /// Gets or sets whether stars without a proper name are left out of the chart.
        /// </summary>
        public bool HideStarsWithoutProperName { get; set; }

        /// <summary>
        /// Gets the stars that are currently drawn.
        /// </summary>
        public IReadOnlyList<Star> VisibleStars { get; private set; }

        /// <summary>
        /// Rebuilds the stars and labels in the scene from the current options.
        /// </summary>
        public void Refresh()
        {
            VisibleStars = StarFilter.GetVisibleStars(_allStars, HideStarsWithoutProperName);
            _starVisual.Content = _modelFactory.CreateStarModelGroup(VisibleStars);

            IReadOnlyList<Star> labelled = StarFilter.GetLabelledStars(VisibleStars, ShowNames, ShowCatalogueNames);

            _labelVisual.Children.Clear();
            if (labelled.Count > 0)
            {
                _labelVisual.Children.Add(StarLabelFactory.Create(labelled));
            }
        }
    }
}
