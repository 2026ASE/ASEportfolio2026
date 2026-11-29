using _3DstarMap;
using HelixToolkit.Wpf;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;

namespace _3DstarChart
{
    public partial class MainWindow : Window
    {
        private const double SunGlowRadius = 0.8;      // parsecs, half-width of the Sun's glow
        private const double StarPointSize = 3;        // screen pixels
        private const double LabelHeightOffset = 0.25; // parsecs above the star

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
                    // Sol sits at the origin: draw it as a soft glowing orb in its spectral colour.
                    MainViewport.Children.Add(CreateGlow(position, StarModelFactory.GetColourFromSpectrum(star.SpectralType), SunGlowRadius));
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

                // Label sits just above its star (y is "up" on screen at the start-up camera).
                labels.Add(new BillboardTextItem { Text = star.Name, Position = new Point3D(star.X, star.Y + LabelHeightOffset, star.Z) });
            }

            foreach (var group in pointsByColour)
            {
                MainViewport.Children.Add(new PointsVisual3D
                {
                    Points = group.Value,
                    Color = group.Key,
                    Size = StarPointSize
                });
            }

            MainViewport.Children.Add(new BillboardTextGroupVisual3D
            {
                Items = labels,
                Foreground = Brushes.Cyan,
                FontFamily = new FontFamily("Consolas"),
                FontWeight = FontWeights.Bold,
                FontSize = 12
            });
        }

        /// <summary>
        /// Builds a soft glowing orb: a radial-gradient texture (white core, star colour, fading edge)
        /// on three crossed square planes so it is visible from any viewing angle.
        /// </summary>
        private static ModelVisual3D CreateGlow(Point3D centre, Color colour, double radius)
        {
            var gradient = new RadialGradientBrush();
            gradient.GradientStops.Add(new GradientStop(Colors.White, 0.0));
            gradient.GradientStops.Add(new GradientStop(colour, 0.45));
            gradient.GradientStops.Add(new GradientStop(Color.FromArgb(160, colour.R, colour.G, colour.B), 0.70));
            gradient.GradientStops.Add(new GradientStop(Colors.Transparent, 0.95));

            var drawing = new DrawingVisual();
            using (DrawingContext context = drawing.RenderOpen())
            {
                context.DrawRectangle(gradient, null, new Rect(0, 0, 512, 512));
            }
            var bitmap = new RenderTargetBitmap(512, 512, 96, 96, PixelFormats.Pbgra32);
            bitmap.Render(drawing);
            var material = new DiffuseMaterial(new ImageBrush(bitmap));

            var group = new Model3DGroup();
            Vector3D[,] planes =
            {
                { new Vector3D(radius, 0, 0), new Vector3D(0, radius, 0) },   // faces the default camera (x-y plane)
                { new Vector3D(radius, 0, 0), new Vector3D(0, 0, radius) },   // x-z plane
                { new Vector3D(0, radius, 0), new Vector3D(0, 0, radius) }    // y-z plane
            };
            for (int i = 0; i < 3; i++)
            {
                Vector3D u = planes[i, 0];
                Vector3D v = planes[i, 1];
                var mesh = new MeshGeometry3D();
                mesh.Positions.Add(centre - u - v);
                mesh.Positions.Add(centre + u - v);
                mesh.Positions.Add(centre + u + v);
                mesh.Positions.Add(centre - u + v);
                mesh.TextureCoordinates.Add(new Point(0, 1));
                mesh.TextureCoordinates.Add(new Point(1, 1));
                mesh.TextureCoordinates.Add(new Point(1, 0));
                mesh.TextureCoordinates.Add(new Point(0, 0));
                foreach (int index in new[] { 0, 1, 2, 0, 2, 3 }) mesh.TriangleIndices.Add(index);
                group.Children.Add(new GeometryModel3D(mesh, material) { BackMaterial = material });
            }
            return new ModelVisual3D { Content = group };
        }
    }
}
