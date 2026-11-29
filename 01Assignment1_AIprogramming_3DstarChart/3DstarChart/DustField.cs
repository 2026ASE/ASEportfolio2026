using System.Windows.Media.Media3D;

namespace _3DstarChart
{
    /// <summary>
    /// A cloud of dust specks that always surrounds the camera. When the camera moves the
    /// specks stay still in space and are drawn as short streaks pointing back along the
    /// way the camera came, which gives the feeling of speed (and of slow drifting when the
    /// camera is almost still). Has no window code, so it can be tested on its own.
    /// </summary>
    /// <remarks>
    /// The specks live in a cube. A speck that falls outside the cube around the camera is
    /// wrapped round to the opposite side, so the cloud never runs out however far the
    /// camera travels.
    /// </remarks>
    public class DustField
    {
        private readonly Point3D[] _specks;

        /// <summary>
        /// Creates a dust cloud around a starting camera position.
        /// </summary>
        /// <param name="count">Number of specks.</param>
        /// <param name="cubeSize">Side of the cube the specks live in, in parsecs.</param>
        /// <param name="center">The camera position the cloud starts around.</param>
        /// <param name="seed">Seed for the random starting positions (same seed, same dust).</param>
        public DustField(int count, double cubeSize, Point3D center, int seed = 1)
        {
            if (count < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(count));
            }

            if (cubeSize <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(cubeSize));
            }

            CubeSize = cubeSize;
            Random random = new Random(seed);
            _specks = new Point3D[count];
            for (int i = 0; i < count; i++)
            {
                _specks[i] = new Point3D(
                    center.X + (random.NextDouble() - 0.5) * cubeSize,
                    center.Y + (random.NextDouble() - 0.5) * cubeSize,
                    center.Z + (random.NextDouble() - 0.5) * cubeSize);
            }
        }

        /// <summary>
        /// Gets the side of the cube the specks live in.
        /// </summary>
        public double CubeSize { get; }

        /// <summary>
        /// Gets the number of specks.
        /// </summary>
        public int Count => _specks.Length;

        /// <summary>
        /// Gets the current positions of the specks.
        /// </summary>
        public IReadOnlyList<Point3D> Specks => _specks;

        /// <summary>
        /// Moves any speck that is outside the cube around the camera to the opposite side,
        /// so every speck is within half a cube size of the camera on each axis.
        /// </summary>
        public void Follow(Point3D camera)
        {
            for (int i = 0; i < _specks.Length; i++)
            {
                _specks[i] = new Point3D(
                    Wrap(_specks[i].X, camera.X, CubeSize),
                    Wrap(_specks[i].Y, camera.Y, CubeSize),
                    Wrap(_specks[i].Z, camera.Z, CubeSize));
            }
        }

        /// <summary>
        /// Moves every speck slowly in one direction, so the dust still drifts when the
        /// camera is not moving.
        /// </summary>
        /// <param name="drift">How far the specks move, in parsecs.</param>
        public void Drift(Vector3D drift)
        {
            for (int i = 0; i < _specks.Length; i++)
            {
                _specks[i] += drift;
            }
        }

        /// <summary>
        /// Gets the line segments to draw, as pairs of points (a speck and the end of its
        /// streak). Each streak runs from the speck back along the camera's movement, so
        /// the faster the camera moves the longer the streaks are. A camera that is not
        /// moving gives a short streak of <paramref name="minimumLength"/>.
        /// </summary>
        /// <param name="cameraMovement">How far the camera moved since the last frame.</param>
        /// <param name="streakScale">How many times the camera movement the streak is drawn.</param>
        /// <param name="minimumLength">Shortest streak, so a still camera still shows dots.</param>
        public Point3DCollection GetStreaks(Vector3D cameraMovement, double streakScale, double minimumLength)
        {
            Vector3D streak = cameraMovement * -streakScale;
            if (streak.Length < minimumLength)
            {
                // Keep the direction of travel where there is one; otherwise point upwards.
                streak = streak.Length > 0
                    ? streak * (minimumLength / streak.Length)
                    : new Vector3D(0, minimumLength, 0);
            }

            Point3DCollection points = new Point3DCollection(_specks.Length * 2);
            foreach (Point3D speck in _specks)
            {
                points.Add(speck);
                points.Add(speck + streak);
            }

            return points;
        }

        /// <summary>
        /// Wraps a value into the range centre - size/2 (included) to centre + size/2 (excluded).
        /// </summary>
        public static double Wrap(double value, double center, double size)
        {
            double low = center - size / 2;
            if (value >= low && value < low + size)
            {
                return value; // already inside: leave it exactly as it is
            }

            double offset = (value - low) % size;
            if (offset < 0)
            {
                offset += size;
            }

            return low + offset;
        }
    }
}
