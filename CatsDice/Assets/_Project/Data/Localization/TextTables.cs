using System;
using System.Collections.Generic;

namespace CatsDice.Data.Localization
{
    /// <summary>
    /// The string tables and the one rule that ties a key to its table: a key's first segment is the table's name.
    /// Runtime and Editor code both address text through this type, so no table name is spelled twice.
    /// </summary>
    public static class TextTables
    {
        #region Constants

        /// <summary>Screens, buttons and HUD labels.</summary>
        public const string Ui = "ui";

        /// <summary>Names and descriptions of Deeds, Arts, ranks, hazards, cats and plans.</summary>
        public const string Game = "game";

        /// <summary>One-liners from Sir Pounce and the Baron, drawn from pools.</summary>
        public const string Barks = "barks";

        /// <summary>Store items and purchase flow.</summary>
        public const string Store = "store";

        /// <summary>The Hazard Codex tales.</summary>
        public const string Codex = "codex";

        /// <summary>The character between key segments.</summary>
        public const char Separator = '.';

        #endregion

        #region Properties

        /// <summary>Every table, in creation order.</summary>
        public static IReadOnlyList<string> All { get; } = new[] { Ui, Game, Barks, Store, Codex };

        #endregion

        #region Public Methods

        /// <summary>The table a key belongs to: its first segment.</summary>
        /// <param name="key">The key, <c>table.screen.element</c>.</param>
        /// <returns>The table name.</returns>
        /// <exception cref="ArgumentException">The key has no segment separator.</exception>
        public static string Of(string key)
        {
            int separator = key?.IndexOf(Separator) ?? -1;
            if (separator <= 0)
            {
                throw new ArgumentException($"Key '{key}' does not start with a table name.", nameof(key));
            }

            return key!.Substring(0, separator);
        }

        #endregion
    }
}
