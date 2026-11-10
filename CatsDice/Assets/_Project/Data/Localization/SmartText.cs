namespace CatsDice.Data.Localization
{
    /// <summary>
    /// The one rule for the Smart String flag: text with a brace carries placeholders and is formatted at runtime; text
    /// without is shown as written. The bootstrap, the validator and the source text all read the flag from here.
    /// </summary>
    public static class SmartText
    {
        /// <summary>The character that opens a placeholder.</summary>
        public const char PlaceholderOpen = '{';

        /// <summary>Whether text holds Smart String placeholders.</summary>
        /// <param name="text">The text; null counts as plain.</param>
        /// <returns>True when the text must be formatted at runtime.</returns>
        public static bool HasPlaceholders(string? text) => text != null && text.IndexOf(PlaceholderOpen) >= 0;
    }
}
