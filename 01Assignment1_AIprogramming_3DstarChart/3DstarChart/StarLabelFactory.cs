using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using HelixToolkit.Wpf;

namespace _3DstarChart
{
    /// <summary>
    /// Makes the name labels that float next to the stars and always face the camera.
    /// </summary>
    public static class StarLabelFactory
    {
        // Text size in screen pixels, and how far above the star the label sits (parsecs).
        private const double LabelFontSize = 11;
        private const double LabelHeightAboveStar = 0.12;

        /// <summary>
        /// Creates one text label for each star, showing the star's name.
        /// </summary>
        /// <param name="stars">The stars to label.</param>
        /// <returns>A visual that can be added to the viewport.</returns>
        public static BillboardTextGroupVisual3D Create(IEnumerable<Star> stars)
        {
            // The group's Items list starts out empty (null), so build the list and give it over.
            List<BillboardTextItem> items = new List<BillboardTextItem>();

            foreach (Star star in stars)
            {
                items.Add(new BillboardTextItem
                {
                    Text = star.Name,
                    Position = new Point3D(star.X, star.Y + LabelHeightAboveStar, star.Z)
                });
            }

            return new BillboardTextGroupVisual3D
            {
                Items = items,
                Foreground = Brushes.White,
                Background = Brushes.Transparent,
                FontSize = LabelFontSize,
                Padding = new Thickness(2)
            };
        }
    }
}
