using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace _3DstarChart
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly StarCollection _starChart;

        public MainWindow()
        {
            InitializeComponent();

            // The CSV is copied next to the exe (see Copy to Output Directory).
            string csvPath = System.IO.Path.Combine(AppContext.BaseDirectory, "Data", "starchart.csv");
            _starChart = new StarCollection(csvPath);

            // Draw the stars. The drawing code lives in StarModelFactory.
            StarVisual.Content = new StarModelFactory().CreateStarModelGroup(_starChart.GetStars());
        }
    }
}