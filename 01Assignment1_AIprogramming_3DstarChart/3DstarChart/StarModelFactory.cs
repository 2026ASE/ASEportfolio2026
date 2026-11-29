using System.Windows.Media;
using System.Windows.Media.Media3D;

namespace _3DstarChart
{
    /// <summary>
    /// Builds the 3D model of the star chart: one small sphere per star,
    /// placed at the star's position and coloured by its spectral class.
    /// </summary>
    public class StarModelFactory
    {
        // Sphere size and smoothness. Units are parsecs, like the star data.
        private const double StarRadius = 0.5;
        private const int SphereSlices = 8;
        private const int SphereStacks = 6;

        /// <summary>
        /// Creates a model group containing one sphere for each star.
        /// </summary>
        /// <param name="stars">The stars to draw.</param>
        /// <returns>A frozen model group that can be shown in a Viewport3D.</returns>
        public Model3DGroup CreateStarModelGroup(IEnumerable<Star> stars)
        {
            // WPF has no built-in sphere, so build one mesh and share it
            // between all the stars.
            MeshGeometry3D sphere = CreateSphereMesh(StarRadius, SphereSlices, SphereStacks);
            sphere.Freeze();

            // One material per colour, shared by every star of that colour.
            Dictionary<Color, Material> materials = new Dictionary<Color, Material>();

            Model3DGroup group = new Model3DGroup();

            foreach (Star star in stars)
            {
                Color color = GetColor(star.Spect);

                if (!materials.TryGetValue(color, out Material? material))
                {
                    material = CreateMaterial(color);
                    materials[color] = material;
                }

                TranslateTransform3D position = new TranslateTransform3D(star.X, star.Y, star.Z);
                position.Freeze();

                GeometryModel3D model = new GeometryModel3D(sphere, material);
                model.Transform = position;
                group.Children.Add(model);
            }

            group.Freeze();
            return group;
        }

        /// <summary>
        /// Chooses a colour from the first letter of the spectral class
        /// (values look like "G2V" or "M5Ve"). Blank or unknown classes are white.
        /// </summary>
        /// <param name="spect">The spectral class text.</param>
        public static Color GetColor(string? spect)
        {
            if (string.IsNullOrWhiteSpace(spect))
            {
                return Colors.White;
            }

            return char.ToUpperInvariant(spect.Trim()[0]) switch
            {
                'O' => Color.FromRgb(0, 0, 255),       // blue
                'B' => Color.FromRgb(170, 180, 255),   // blue-white
                'A' => Color.FromRgb(255, 255, 255),   // white
                'F' => Color.FromRgb(255, 255, 150),   // yellow-white
                'G' => Color.FromRgb(255, 255, 0),     // yellow
                'K' => Color.FromRgb(255, 165, 0),     // orange
                'M' => Color.FromRgb(255, 0, 0),       // red
                _ => Colors.White
            };
        }

        /// <summary>
        /// Makes a material that shows the colour whichever way the light falls,
        /// so stars always look bright.
        /// </summary>
        private static Material CreateMaterial(Color color)
        {
            SolidColorBrush brush = new SolidColorBrush(color);
            brush.Freeze();

            MaterialGroup material = new MaterialGroup();
            material.Children.Add(new DiffuseMaterial(brush));
            material.Children.Add(new EmissiveMaterial(brush));
            material.Freeze();
            return material;
        }

        /// <summary>
        /// Builds a sphere centred on the origin from rings of triangles.
        /// </summary>
        private static MeshGeometry3D CreateSphereMesh(double radius, int slices, int stacks)
        {
            MeshGeometry3D mesh = new MeshGeometry3D();

            for (int stack = 0; stack <= stacks; stack++)
            {
                double angleDown = Math.PI * stack / stacks;
                double y = radius * Math.Cos(angleDown);
                double ringRadius = radius * Math.Sin(angleDown);

                for (int slice = 0; slice <= slices; slice++)
                {
                    double angleAround = 2 * Math.PI * slice / slices;
                    double x = ringRadius * Math.Cos(angleAround);
                    double z = ringRadius * Math.Sin(angleAround);

                    mesh.Positions.Add(new Point3D(x, y, z));
                    mesh.Normals.Add(new Vector3D(x / radius, y / radius, z / radius));
                }
            }

            int verticesPerRing = slices + 1;

            for (int stack = 0; stack < stacks; stack++)
            {
                for (int slice = 0; slice < slices; slice++)
                {
                    int topLeft = stack * verticesPerRing + slice;
                    int topRight = topLeft + 1;
                    int bottomLeft = topLeft + verticesPerRing;
                    int bottomRight = bottomLeft + 1;

                    // Two triangles per square, wound counter-clockwise seen from outside.
                    mesh.TriangleIndices.Add(topLeft);
                    mesh.TriangleIndices.Add(topRight);
                    mesh.TriangleIndices.Add(bottomLeft);

                    mesh.TriangleIndices.Add(topRight);
                    mesh.TriangleIndices.Add(bottomRight);
                    mesh.TriangleIndices.Add(bottomLeft);
                }
            }

            return mesh;
        }
    }
}
