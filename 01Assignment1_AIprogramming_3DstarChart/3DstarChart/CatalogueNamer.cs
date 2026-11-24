namespace _3DstarChart
{
    /// <summary>
    /// Makes a catalogue name for a star that has no proper name, using the
    /// designations astronomers use. The first rule that applies wins:
    /// <list type="number">
    /// <item><description>Bayer: Greek letter and constellation, e.g. "Alpha Centauri".</description></item>
    /// <item><description>Flamsteed: number and constellation, e.g. "61 Cygni".</description></item>
    /// <item><description>Gliese: as written in the data, e.g. "Gl 551" or "GJ 3637".</description></item>
    /// <item><description>Henry Draper: "HD 139664".</description></item>
    /// <item><description>Hipparcos: "HIP 76829".</description></item>
    /// <item><description>Harvard Revised: "HR 5825".</description></item>
    /// <item><description>Last resort: the database id, "HYG 12345".</description></item>
    /// </list>
    /// </summary>
    public static class CatalogueNamer
    {
        // Greek letter abbreviations used in the data (first three letters) and their full names.
        private static readonly Dictionary<string, string> GreekLetters =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["Alp"] = "Alpha", ["Bet"] = "Beta", ["Gam"] = "Gamma", ["Del"] = "Delta",
                ["Eps"] = "Epsilon", ["Zet"] = "Zeta", ["Eta"] = "Eta", ["The"] = "Theta",
                ["Iot"] = "Iota", ["Kap"] = "Kappa", ["Lam"] = "Lambda", ["Mu"] = "Mu",
                ["Nu"] = "Nu", ["Xi"] = "Xi", ["Omi"] = "Omicron", ["Pi"] = "Pi",
                ["Rho"] = "Rho", ["Sig"] = "Sigma", ["Tau"] = "Tau", ["Ups"] = "Upsilon",
                ["Phi"] = "Phi", ["Chi"] = "Chi", ["Psi"] = "Psi", ["Ome"] = "Omega"
            };

        // The 88 IAU constellations: three-letter abbreviation and Latin genitive form.
        private static readonly Dictionary<string, string> ConstellationGenitives =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["And"] = "Andromedae", ["Ant"] = "Antliae", ["Aps"] = "Apodis",
                ["Aql"] = "Aquilae", ["Aqr"] = "Aquarii", ["Ara"] = "Arae",
                ["Ari"] = "Arietis", ["Aur"] = "Aurigae", ["Boo"] = "Bootis",
                ["CMa"] = "Canis Majoris", ["CMi"] = "Canis Minoris", ["CVn"] = "Canum Venaticorum",
                ["Cae"] = "Caeli", ["Cam"] = "Camelopardalis", ["Cap"] = "Capricorni",
                ["Car"] = "Carinae", ["Cas"] = "Cassiopeiae", ["Cen"] = "Centauri",
                ["Cep"] = "Cephei", ["Cet"] = "Ceti", ["Cha"] = "Chamaeleontis",
                ["Cir"] = "Circini", ["Cnc"] = "Cancri", ["Col"] = "Columbae",
                ["Com"] = "Comae Berenices", ["CrA"] = "Coronae Australis", ["CrB"] = "Coronae Borealis",
                ["Crt"] = "Crateris", ["Cru"] = "Crucis", ["Crv"] = "Corvi",
                ["Cyg"] = "Cygni", ["Del"] = "Delphini", ["Dor"] = "Doradus",
                ["Dra"] = "Draconis", ["Equ"] = "Equulei", ["Eri"] = "Eridani",
                ["For"] = "Fornacis", ["Gem"] = "Geminorum", ["Gru"] = "Gruis",
                ["Her"] = "Herculis", ["Hor"] = "Horologii", ["Hya"] = "Hydrae",
                ["Hyi"] = "Hydri", ["Ind"] = "Indi", ["LMi"] = "Leonis Minoris",
                ["Lac"] = "Lacertae", ["Leo"] = "Leonis", ["Lep"] = "Leporis",
                ["Lib"] = "Librae", ["Lup"] = "Lupi", ["Lyn"] = "Lyncis",
                ["Lyr"] = "Lyrae", ["Men"] = "Mensae", ["Mic"] = "Microscopii",
                ["Mon"] = "Monocerotis", ["Mus"] = "Muscae", ["Nor"] = "Normae",
                ["Oct"] = "Octantis", ["Oph"] = "Ophiuchi", ["Ori"] = "Orionis",
                ["Pav"] = "Pavonis", ["Peg"] = "Pegasi", ["Per"] = "Persei",
                ["Phe"] = "Phoenicis", ["Pic"] = "Pictoris", ["PsA"] = "Piscis Austrini",
                ["Psc"] = "Piscium", ["Pup"] = "Puppis", ["Pyx"] = "Pyxidis",
                ["Ret"] = "Reticuli", ["Scl"] = "Sculptoris", ["Sco"] = "Scorpii",
                ["Sct"] = "Scuti", ["Ser"] = "Serpentis", ["Sex"] = "Sextantis",
                ["Sge"] = "Sagittae", ["Sgr"] = "Sagittarii", ["Tau"] = "Tauri",
                ["Tel"] = "Telescopii", ["TrA"] = "Trianguli Australis", ["Tri"] = "Trianguli",
                ["Tuc"] = "Tucanae", ["UMa"] = "Ursae Majoris", ["UMi"] = "Ursae Minoris",
                ["Vel"] = "Velorum", ["Vir"] = "Virginis", ["Vol"] = "Volantis",
                ["Vul"] = "Vulpeculae"
            };

        /// <summary>
        /// Gets the number of constellations in the table (88).
        /// </summary>
        public static int ConstellationCount => ConstellationGenitives.Count;

        /// <summary>
        /// Checks whether a three-letter constellation abbreviation is in the table.
        /// </summary>
        /// <param name="abbreviation">The abbreviation, for example "Cyg".</param>
        public static bool IsKnownConstellation(string abbreviation)
        {
            return ConstellationGenitives.ContainsKey(abbreviation);
        }

        /// <summary>
        /// Gets the name to show for a star: its proper name if it has one,
        /// otherwise a catalogue name made by <see cref="CreateCatalogueName"/>.
        /// </summary>
        /// <param name="star">The star.</param>
        public static string GetName(Star star)
        {
            return star.HasProperName ? star.ProperName : CreateCatalogueName(star);
        }

        /// <summary>
        /// Makes a catalogue name for a star, ignoring any proper name.
        /// See the class summary for the order of the rules.
        /// </summary>
        /// <param name="star">The star.</param>
        public static string CreateCatalogueName(Star star)
        {
            string genitive = GetGenitive(star.Constellation);

            if (star.Bayer.Length > 0 && star.Constellation.Length > 0)
            {
                return GetBayerLetter(star.Bayer) + " " + genitive;
            }

            if (star.Flamsteed.Length > 0 && star.Constellation.Length > 0)
            {
                return star.Flamsteed + " " + genitive;
            }

            if (star.Gliese.Length > 0)
            {
                return star.Gliese;
            }

            if (star.HenryDraper.Length > 0)
            {
                return "HD " + star.HenryDraper;
            }

            if (star.Hipparcos.Length > 0)
            {
                return "HIP " + star.Hipparcos;
            }

            if (star.HarvardRevised.Length > 0)
            {
                return "HR " + star.HarvardRevised;
            }

            return "HYG " + star.Id;
        }

        /// <summary>
        /// Turns "Alp" into "Alpha" and "Alp-1" into "Alpha-1". Unknown letters are kept as written.
        /// </summary>
        private static string GetBayerLetter(string bayer)
        {
            int dash = bayer.IndexOf('-');
            string letters = dash >= 0 ? bayer.Substring(0, dash) : bayer;
            string suffix = dash >= 0 ? bayer.Substring(dash) : string.Empty;

            string full = GreekLetters.TryGetValue(letters, out string? greek) ? greek : letters;
            return full + suffix;
        }

        /// <summary>
        /// Gets the Latin genitive of a constellation abbreviation, or the abbreviation
        /// itself if it is not in the table.
        /// </summary>
        private static string GetGenitive(string abbreviation)
        {
            return ConstellationGenitives.TryGetValue(abbreviation, out string? genitive) ? genitive : abbreviation;
        }
    }
}
