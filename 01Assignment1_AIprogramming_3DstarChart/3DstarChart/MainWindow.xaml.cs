using _3DstarMap;
using HelixToolkit.Wpf;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Media3D;

namespace _3DstarChart
{
    public partial class MainWindow : Window
    {
        private StarCollection starChart;

        public MainWindow()
        {
            InitializeComponent();

            starChart = new StarCollection(System.IO.Path.Combine(AppContext.BaseDirectory, "starchart.csv"));
            AddStarsToViewport(starChart.GetStars());
        }

        // Local LLM output (prompt 2), fixed and reworked after comparing with the expected look:
        // stars are small colour-coded points (not big spheres) and every star gets a cyan name label.
        public void AddStarsToViewport(List<Star> stars)
        {
            var pointsByColour = new Dictionary<Color, Point3DCollection>();
            var labels = new List<BillboardTextItem>();

            foreach (var star in stars)
            {
                Point3D position = new Point3D(star.X, star.Y, star.Z);

                if (star.Id == 0)
                {
                    // Sol sits at the origin: draw it as a larger glowing yellow ball.
                    MainViewport.Children.Add(new SphereVisual3D
                    {
                        Center = position,
                        Radius = 0.15,
                        Material = new EmissiveMaterial(Brushes.Gold)
                    });
                }
                else
                {
                    Color colour = StarModelFactory.GetColourFromSpectrum(star.SpectralType);
                    if (!pointsByColour.TryGetValue(colour, out Point3DCollection points))
                    {
                        points = new Point3DCollection();
                        pointsByColour[colour] = points;
                    }
                    points.Add(position);
                }

                labels.Add(new BillboardTextItem { Text = star.Name, Position = position });
            }

            foreach (var group in pointsByColour)
            {
                MainViewport.Children.Add(new PointsVisual3D
                {
                    Points = group.Value,
                    Color = group.Key,
                    Size = 4
                });
            }

            MainViewport.Children.Add(new BillboardTextGroupVisual3D
            {
                Items = labels,
                Foreground = Brushes.Cyan,
                FontFamily = new FontFamily("Consolas"),
                FontSize = 12
            });
        }
    }
}
