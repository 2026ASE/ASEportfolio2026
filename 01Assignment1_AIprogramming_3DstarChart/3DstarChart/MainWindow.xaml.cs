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
        // Flights. Units are parsecs, like the star data.
        private const double SunFlightDurationMilliseconds = 6000;
        private const double SunFlightEndDistance = 5;
        private const double StarFlightDurationMilliseconds = 4000;
        private const double StarFlightEndDistance = 1.5;

        // Dust. Units are parsecs.
        private const int DustCount = 250;
        private const double DustCubeSize = 6;
        private const double DustStreakScale = 4;      // streak = 4 x the movement in one frame
        private const double DustMinimumLength = 0.015; // so a still camera still shows dots
        private static readonly Vector3D DustDrift = new Vector3D(0.0004, 0.0002, 0);

        // The two star files. Both are used; a star in both is loaded once.
        private const string NamedStarsFile = "starchart.csv";     // 499 stars that have names
        private const string NearbyStarsFile = "bigstarchart.csv"; // the 2000 nearest stars

        private readonly StarCollection _starChart;
        private readonly StarChartRenderer _renderer;
        private readonly CameraController _cameraController;
        private readonly Star _sun;

        // Dust that streaks past while the camera moves (the sense of speed).
        private readonly DustField _dust;
        private Point3D _lastCameraPosition;
        private TimeSpan _lastRenderTime;

        // The star the camera is at; the local stars list is measured from it.
        private Star _currentStar;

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

            _sun = _starChart.GetStars().First(star => star.Id == 0);
            _currentStar = _sun;

            // Draw the stars and their names. The drawing code lives in StarChartRenderer.
            _renderer = new StarChartRenderer(_starChart.GetStars(), StarVisual, LabelVisual);
            _renderer.Refresh();
            ShowStarCount();

            // Keyboard movement. The camera maths lives in CameraController.
            _cameraController = new CameraController(MainCamera);
            PreviewKeyDown += OnPreviewKeyDown;

            ShowLocalStars();

            // Dust: redrawn on every frame the window renders.
            _dust = new DustField(DustCount, DustCubeSize, MainCamera.Position);
            _lastCameraPosition = MainCamera.Position;
            CompositionTarget.Rendering += OnRendering;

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
        /// Runs before every frame is drawn: keeps the dust around the camera and draws each
        /// speck as a streak along the way the camera just moved.
        /// </summary>
        private void OnRendering(object? sender, EventArgs e)
        {
            // Rendering can be raised more than once for the same frame.
            TimeSpan now = ((RenderingEventArgs)e).RenderingTime;
            if (now == _lastRenderTime)
            {
                return;
            }

            _lastRenderTime = now;

            Point3D camera = MainCamera.Position;
            Vector3D movement = camera - _lastCameraPosition;
            _lastCameraPosition = camera;

            _dust.Drift(DustDrift);
            _dust.Follow(camera);
            DustVisual.Points = _dust.GetStreaks(movement, DustStreakScale, DustMinimumLength);
        }

        /// <summary>
        /// Called when the number of local stars (5 or 10) is changed.
        /// </summary>
        private void LocalCountChanged(object sender, SelectionChangedEventArgs e)
        {
            // Raised while the window is still being built.
            if (_currentStar == null)
            {
                return;
            }

            ShowLocalStars();
        }

        /// <summary>
        /// Called when a star in the local stars list is clicked: flies to it.
        /// </summary>
        private void LocalStarSelected(object sender, SelectionChangedEventArgs e)
        {
            if (LocalStarsList.SelectedItem is not LocalStar target)
            {
                return;
            }

            // Clear the selection so the same star can be clicked again later.
            LocalStarsList.SelectedItem = null;

            if (!_isFlying)
            {
                FlyToStar(target.Star, StarFlightEndDistance, StarFlightDurationMilliseconds);
            }
        }

        /// <summary>
        /// Fills the local stars list with the stars nearest to the current star.
        /// </summary>
        private void ShowLocalStars()
        {
            int count = LocalCountComboBox.SelectedIndex == 1 ? 10 : 5;

            CurrentStarText.Text = $"You are at: {_currentStar.Name}";
            LocalStarsList.ItemsSource = StarNavigator.GetNearestStars(_starChart.GetStars(), _currentStar, count);
        }

        /// <summary>
        /// Moves the camera smoothly to a star without any key presses, stopping
        /// <paramref name="endDistance"/> parsecs away and still looking at the star,
        /// so the star stays in view and the mouse rotates around it. When the flight
        /// ends the star becomes the current star and the local stars list is updated.
        /// </summary>
        private void FlyToStar(Star star, double endDistance, double durationMilliseconds)
        {
            Point3D target = new Point3D(star.X, star.Y, star.Z);
            Vector3D lookDirection = new Vector3D(0, 0, -endDistance);
            Vector3D upDirection = new Vector3D(0, 1, 0);

            // Helix animates the camera position and look direction together.
            CameraHelper.LookAt(MainCamera, target, lookDirection, upDirection, durationMilliseconds);

            // Ignore the keys and the list until the animation has finished.
            _isFlying = true;
            System.Windows.Threading.DispatcherTimer timer = new System.Windows.Threading.DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(durationMilliseconds + 100)
            };
            timer.Tick += (sender, e) =>
            {
                timer.Stop();
                _isFlying = false;
                _currentStar = star;
                ShowLocalStars();
            };
            timer.Start();
        }

        /// <summary>
        /// Flies to the Sun, the star the journey starts from.
        /// </summary>
        private void FlyToSun()
        {
            FlyToStar(_sun, SunFlightEndDistance, SunFlightDurationMilliseconds);
        }
    }
}
