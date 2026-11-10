using System;
using System.Globalization;

namespace CatsDice.Meta.Save
{
    /// <summary>Timestamps in saves: the round-trip ("o") format, invariant culture, UTC kind kept.</summary>
    internal static class SaveTime
    {
        private const string Format = "o";

        /// <summary>Writes a UTC moment.</summary>
        /// <param name="utc">The moment.</param>
        /// <returns>The text.</returns>
        public static string Write(DateTime utc) => utc.ToString(Format, CultureInfo.InvariantCulture);

        /// <summary>Reads a moment written by <see cref="Write"/>.</summary>
        /// <param name="text">The text.</param>
        /// <returns>The moment, kind UTC.</returns>
        /// <exception cref="FormatException">The text is not a round-trip timestamp.</exception>
        public static DateTime Read(string text) => DateTime.ParseExact(text, Format, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind);

        /// <summary>Reads a moment that may be absent.</summary>
        /// <param name="text">The text, or empty for none.</param>
        /// <returns>The moment, or null when the text is empty.</returns>
        public static DateTime? ReadOptional(string text) => string.IsNullOrEmpty(text) ? (DateTime?)null : Read(text);
    }
}
