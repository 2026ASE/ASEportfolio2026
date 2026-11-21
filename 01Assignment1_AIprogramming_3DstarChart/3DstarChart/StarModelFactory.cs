using System;
using System.Collections.Generic;
using System.Windows.Media;
using System.Windows.Media.Media3D;

namespace 3DstarChart
{
    public class StarModelFactory
    {
        public Model3DGroup CreateStarModelGroup(List<Star> stars)
        {
            Model3DGroup group = new Model3DGroup();

            foreach (var star in stars)
            {
                SphereGeometry3D sphere = new SphereGeometry3D(0.5);
                Color starColor = GetColor(star.Spect);
                DiffuseMaterial material = new DiffuseMaterial(new Brush(starColor));

                GeometryModel3D model = new GeometryModel3D(sphere, material);
                TranslateTransform3D transform = new TranslateTransform3D(star.X, star.Y, star.Z);
                model.Transform = transform;

                group.Children.Add(model);
            }

            return group;
        }

        public static Color GetColor(string spect)
        {
            if (string.IsNullOrEmpty(spect)) return Colors.White;

            char firstLetter = char.ToUpper(spect[0]);

            return firstLetter switch
            {
                'O' => Color.FromRgb(0, 0, 255),           // Blue
                'B' => Color.FromRgb(170, 180, 255),       // Blue-white
                'A' => Color.FromRgb(255, 255, 255),        // White
                'F' => Color.FromRgb(255, 255, 150),        // Yellow-white
                'G' => Color.FromRgb(255, 255, 0),           // Yellow
                'K' => Color.FromRgb(255, 165, 0),          // Orange
                'M' => Color.FromRgb(255, 0, 0),            // Red
                _ => Colors.White
            };
        }
    }
}
