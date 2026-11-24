namespace _3DstarChart
{
    /// <summary>
    /// Works out how far away other stars are and which way to go to reach them.
    /// Has no window code, so it can be tested on its own.
    /// </summary>
    /// <remarks>
    /// Star positions are in parsecs with the Sun at the origin, using the x, y and z of the
    /// HYG data. The bearing and path of one star seen from another are the two angles of the
    /// direction between them:
    /// <list type="bullet">
    /// <item><description>Bearing: the angle in the x-y plane, from the +X axis towards +Y,
    /// 0 to 360 degrees.</description></item>
    /// <item><description>Path: the angle above (+) or below (-) the x-y plane,
    /// -90 to +90 degrees.</description></item>
    /// </list>
    /// </remarks>
    public static class StarNavigator
    {
        /// <summary>
        /// Light years in one parsec.
        /// </summary>
        public const double LightYearsPerParsec = 3.26156;

        /// <summary>
        /// Gets the distance between two stars in parsecs.
        /// </summary>
        public static double DistanceInParsecs(Star from, Star to)
        {
            double dx = to.X - from.X;
            double dy = to.Y - from.Y;
            double dz = to.Z - from.Z;
            return Math.Sqrt(dx * dx + dy * dy + dz * dz);
        }

        /// <summary>
        /// Gets the distance between two stars in light years.
        /// </summary>
        public static double DistanceInLightYears(Star from, Star to)
        {
            return DistanceInParsecs(from, to) * LightYearsPerParsec;
        }

        /// <summary>
        /// Gets the bearing from one star to another in degrees, from 0 (included) to 360
        /// (excluded). 0 points along +X, 90 along +Y, 180 along -X and 270 along -Y.
        /// Returns 0 if the stars are in the same place or directly above each other.
        /// </summary>
        public static double BearingDegrees(Star from, Star to)
        {
            double dx = to.X - from.X;
            double dy = to.Y - from.Y;

            if (dx == 0 && dy == 0)
            {
                return 0;
            }

            double degrees = Math.Atan2(dy, dx) * 180.0 / Math.PI;
            return degrees < 0 ? degrees + 360.0 : degrees;
        }

        /// <summary>
        /// Gets the path from one star to another in degrees: +90 is straight up the +Z axis,
        /// -90 straight down it and 0 level with the x-y plane. Returns 0 if the stars are in
        /// the same place.
        /// </summary>
        public static double PathDegrees(Star from, Star to)
        {
            double distance = DistanceInParsecs(from, to);
            if (distance == 0)
            {
                return 0;
            }

            double ratio = Math.Clamp((to.Z - from.Z) / distance, -1.0, 1.0);
            return Math.Asin(ratio) * 180.0 / Math.PI;
        }

        /// <summary>
        /// Gets the stars nearest to a star, closest first, with their distance, bearing and path.
        /// The star itself is not included.
        /// </summary>
        /// <param name="stars">The stars to choose from.</param>
        /// <param name="from">The star to measure from.</param>
        /// <param name="count">How many stars to return.</param>
        public static IReadOnlyList<LocalStar> GetNearestStars(IEnumerable<Star> stars, Star from, int count)
        {
            return stars
                .Where(star => star.Id != from.Id)
                .Select(star => new LocalStar(
                    star,
                    DistanceInLightYears(from, star),
                    BearingDegrees(from, star),
                    PathDegrees(from, star)))
                .OrderBy(local => local.DistanceLightYears)
                .Take(count)
                .ToList();
        }
    }
}
