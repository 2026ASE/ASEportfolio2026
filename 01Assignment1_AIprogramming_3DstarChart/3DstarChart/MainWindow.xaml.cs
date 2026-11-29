using _3DstarMap;
using System;
using System.Collections.Generic;
using System.Windows;

namespace _3DstarChart
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        // RAW local LLM output (gemma-4-12b-qat), prompt 2. Not yet reviewed or fixed.
        public void AddStarsToViewport(List<Star> stars)
        {
            foreach (var star in stars)
            {
                Brush color = star.SpectralType?.FirstOrDefault() switch
                {
                    'O' => Brushes.Blue,
                    'B' => Brushes.LightBlue,
                    'A' => Brushes.White,
                    'F' => Brushes.LightYellow,
                    'G' => Brushes.Yellow,
                    'K' => Brushes.Orange,
                    'M' => Brushes.Red,
                    _ => Brushes.White
                };

                var sphere = new SphereVisual3D
                {
                    Position = new Point3D(star.X, star.Y, star.Z),
                    Material = new DiffuseMaterial(new SolidColorBrush(color))
                };

                MainViewport.Children.Add(sphere);
            }
        }
    }
}
