using System;
using System.Collections.Generic;
using System.Globalization;

namespace CatsDice.Services.Abstractions
{
    /// <summary>
    /// A snapshot of remote values, each a string as the config service delivers them, read through typed getters
    /// with a fallback. A value that does not parse as the asked type counts as absent.
    /// </summary>
    public sealed class RemoteValues
    {
        private readonly IReadOnlyDictionary<string, string> _values;

        /// <summary>Creates a snapshot.</summary>
        /// <param name="values">The values by key.</param>
        public RemoteValues(IReadOnlyDictionary<string, string> values)
        {
            _values = values ?? throw new ArgumentNullException(nameof(values));
        }

        /// <summary>No values: every read gives its fallback.</summary>
        public static RemoteValues Empty { get; } = new RemoteValues(new Dictionary<string, string>());

        /// <summary>Whether a key is present.</summary>
        /// <param name="key">The key.</param>
        /// <returns>True when present.</returns>
        public bool HasKey(string key) => _values.ContainsKey(key);

        /// <summary>Reads a whole number.</summary>
        /// <param name="key">The key.</param>
        /// <param name="fallback">The value when the key is absent or not a whole number.</param>
        /// <returns>The value or the fallback.</returns>
        public int GetInt(string key, int fallback) =>
            _values.TryGetValue(key, out string text) && int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out int value) ? value : fallback;

        /// <summary>Reads a switch.</summary>
        /// <param name="key">The key.</param>
        /// <param name="fallback">The value when the key is absent or not "true" or "false".</param>
        /// <returns>The value or the fallback.</returns>
        public bool GetBool(string key, bool fallback) =>
            _values.TryGetValue(key, out string text) && bool.TryParse(text, out bool value) ? value : fallback;

        /// <summary>Reads text.</summary>
        /// <param name="key">The key.</param>
        /// <param name="fallback">The value when the key is absent.</param>
        /// <returns>The value or the fallback.</returns>
        public string GetString(string key, string fallback) => _values.TryGetValue(key, out string text) ? text : fallback;
    }
}
