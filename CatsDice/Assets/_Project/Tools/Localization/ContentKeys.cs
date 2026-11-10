namespace CatsDice.Tools.Localization
{
    /// <summary>
    /// The keys that name content. The bootstrap writes these keys into the assets and <see cref="StandardText"/>
    /// writes the same keys into the tables, so neither side guesses the other's spelling.
    /// </summary>
    public static class ContentKeys
    {
        /// <summary>Kind segment of Deed keys.</summary>
        public const string Deed = "deed";

        /// <summary>Kind segment of Art keys.</summary>
        public const string Art = "art";

        /// <summary>Kind segment of rank keys.</summary>
        public const string Rank = "rank";

        /// <summary>Kind segment of hazard keys.</summary>
        public const string Hazard = "hazard";

        /// <summary>Kind segment of cat keys.</summary>
        public const string Cat = "cat";

        /// <summary>Kind segment of Quick Plan keys.</summary>
        public const string Plan = "plan";

        /// <summary>The display name of a piece of content.</summary>
        /// <param name="kind">The kind segment.</param>
        /// <param name="id">The rules id.</param>
        /// <returns>The key in the <c>game</c> table.</returns>
        public static string Name(string kind, string id) => $"{StandardText.Game}.{kind}.{id}.name";

        /// <summary>The one-line description of a piece of content.</summary>
        /// <param name="kind">The kind segment.</param>
        /// <param name="id">The rules id.</param>
        /// <returns>The key in the <c>game</c> table.</returns>
        public static string Description(string kind, string id) => $"{StandardText.Game}.{kind}.{id}.description";

        /// <summary>A cat's self-awarded title.</summary>
        /// <param name="id">The cat id.</param>
        /// <returns>The key in the <c>game</c> table.</returns>
        public static string CatTitle(string id) => $"{StandardText.Game}.{Cat}.{id}.title";

        /// <summary>The line that explains a cat's trait.</summary>
        /// <param name="id">The cat id.</param>
        /// <returns>The key in the <c>game</c> table.</returns>
        public static string CatTrait(string id) => $"{StandardText.Game}.{Cat}.{id}.trait";

        /// <summary>The title of a hazard's codex entry.</summary>
        /// <param name="id">The hazard id.</param>
        /// <returns>The key in the <c>codex</c> table.</returns>
        public static string CodexTitle(string id) => $"{StandardText.Codex}.{Hazard}.{id}.title";

        /// <summary>The tale of a hazard's codex entry.</summary>
        /// <param name="id">The hazard id.</param>
        /// <returns>The key in the <c>codex</c> table.</returns>
        public static string CodexTale(string id) => $"{StandardText.Codex}.{Hazard}.{id}.tale";
    }
}
