namespace _3DstarChart
{
    /// <summary>
    /// A nearby star as shown in the "local stars" list: how far away it is and which way
    /// to go to reach it, measured from the star the camera is at.
    /// </summary>
    public class LocalStar
    {
        /// <summary>
        /// Creates a list entry.
        /// </summary>
        /// <param name="star">The star.</param>
        /// <param name="distanceLightYears">Distance from the current star in light years.</param>
        /// <param name="bearingDegrees">Bearing from the current star, 0 to 360 degrees.</param>
        /// <param name="pathDegrees">Path (elevation) from the current star, -90 to +90 degrees.</param>
        public LocalStar(Star star, double distanceLightYears, double bearingDegrees, double pathDegrees)
        {
            Star = star;
            DistanceLightYears = distanceLightYears;
            BearingDegrees = bearingDegrees;
            PathDegrees = pathDegrees;
        }

        /// <summary>
        /// Gets the star.
        /// </summary>
        public Star Star { get; }

        /// <summary>
        /// Gets the star's name.
        /// </summary>
        public string Name => Star.Name;

        /// <summary>
        /// Gets the distance from the current star, in light years.
        /// </summary>
        public double DistanceLightYears { get; }

        /// <summary>
        /// Gets the bearing from the current star in degrees (0 to 360): the direction in the
        /// x-y plane of the star data, measured from the +X axis towards +Y.
        /// </summary>
        public double BearingDegrees { get; }

        /// <summary>
        /// Gets the path from the current star in degrees (-90 to +90): how far above (+) or
        /// below (-) the x-y plane the star lies.
        /// </summary>
        public double PathDegrees { get; }

        /// <summary>
        /// Gets the distance as text, for example "4.24 ly".
        /// </summary>
        public string DistanceText => DistanceLightYears.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture) + " ly";

        /// <summary>
        /// Gets the bearing as text, for example "217.3°".
        /// </summary>
        public string BearingText => BearingDegrees.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture) + "°";

        /// <summary>
        /// Gets the path as text with its sign, for example "-12.8°" or "+40.1°".
        /// </summary>
        public string PathText => PathDegrees.ToString("+0.0;-0.0;0.0", System.Globalization.CultureInfo.InvariantCulture) + "°";
    }
}
