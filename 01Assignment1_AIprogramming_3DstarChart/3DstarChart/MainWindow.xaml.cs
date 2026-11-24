using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;
using System.Windows.Navigation;
using System.Windows.Shapes;
using HelixToolkit.Wpf;

namespace _3DstarChart
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        // Flight to the Sun. Units are parsecs, like the star data.
        private const double FlightDurationMilliseconds = 6000;
        private const double FlightEndDistance = 5;

        // The two star files. Both are used; a star in both is loaded once.
        private const string NamedStarsFile = "starchart.csv";     // 499 stars that have names
        private const string NearbyStarsFile = "bigstarchart.csv"; // the 2000 nearest stars

        private readonly StarCollection _starChart;
        private readonly StarChartRenderer _renderer;
        private readonly CameraController _cameraController;

        // True while a camera flight is animating; the keys are ignored until it ends.
        private bool _isFlying;

        public MainWindow()
        {
            InitializeComponent();

            // The CSVs are copied next to the exe (see Copy to Output Directory).
            string dataFolder = System.IO.Path.Combine(AppContext.BaseDirectory, "Data");
            _starChart = new StarCollection(
                System.IO.Path.Combine(dataFolder, NamedStarsFile),
                System.IO.Path.Combine(dataFolder, NearbyStarsFile));

            // Draw the stars and their names. The drawing code lives in StarChartRenderer.
            _renderer = new StarChartRenderer(_starChart.GetStars(), StarVisual, LabelVisual);
            _renderer.Refresh();
            ShowStarCount();

            // Keyboard movement. The camera maths lives in CameraController.
            _cameraController = new CameraController(MainCamera);
            PreviewKeyDown += OnPreviewKeyDown;

            // Start the flight once the window is on screen.
            Loaded += (sender, e) => FlyToSun();
        }

        /// <summary>
        /// Moves the camera for the camera keys, and flies back to the Sun on Home.
        /// Keys are ignored while a flight is animating.
        /// </summary>
        private void OnPreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (_isFlying)
            {
                return;
            }

            if (e.Key == Key.Home)
            {
                FlyToSun();
                e.Handled = true;
            }
            else if (_cameraController.HandleKey(e.Key, Keyboard.Modifiers))
            {
                // Handled here so the checkboxes do not also react to the arrow keys.
                e.Handled = true;
            }
        }

        /// <summary>
        /// Called when a checkbox in the options panel changes: passes the options
        /// to the renderer and redraws.
        /// </summary>
        private void OptionChanged(object sender, RoutedEventArgs e)
        {
            // The checkboxes raise this while the window is still being built.
            if (_renderer == null)
            {
                return;
            }

            _renderer.ShowNames = ShowNamesCheckBox.IsChecked == true;
            _renderer.ShowCatalogueNames = CatalogueNamesCheckBox.IsChecked == true;
            _renderer.HideStarsWithoutProperName = HideUnnamedCheckBox.IsChecked == true;
            _renderer.Refresh();
            ShowStarCount();
        }

        /// <summary>
        /// Shows how many stars are drawn out of the total, e.g. "Showing 499 of 2411 stars".
        /// </summary>
        private void ShowStarCount()
        {
            StarCountText.Text = $"Showing {_renderer.VisibleStars.Count} of {_starChart.GetStars().Count} stars";
        }

        /// <summary>
        /// Moves the camera smoothly towards the Sun without any key presses.
        /// It stops <see cref="FlightEndDistance"/> parsecs away, still looking at the Sun,
        /// so the Sun stays in view and the mouse rotates around it.
        /// </summary>
        private void FlyToSun()
        {
            Point3D sun = new Point3D(0, 0, 0);
            Vector3D lookDirection = new Vector3D(0, 0, -FlightEndDistance);
            Vector3D upDirection = new Vector3D(0, 1, 0);

            // Helix animates the camera position and look direction together.
            CameraHelper.LookAt(MainCamera, sun, lookDirection, upDirection, FlightDurationMilliseconds);

            // Ignore the keys until the animation has finished.
            _isFlying = true;
            System.Windows.Threading.DispatcherTimer timer = new System.Windows.Threading.DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(FlightDurationMilliseconds + 100)
            };
            timer.Tick += (sender, e) =>
            {
                timer.Stop();
                _isFlying = false;
            };
            timer.Start();
        }
    }
}