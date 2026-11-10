using System;
using CatsDice.Data.Localization;

namespace CatsDice.Tools.Localization
{
    /// <summary>One line of source text: its key, the English value and a note for the translator.</summary>
    public sealed class TextEntry
    {
        /// <summary>Creates an entry.</summary>
        /// <param name="key">The key, <c>area.screen.element</c>.</param>
        /// <param name="value">The English text. Braces mark a Smart String.</param>
        /// <param name="context">Where the line shows and in whose voice, for the translator.</param>
        public TextEntry(string key, string value, string context)
        {
            if (string.IsNullOrWhiteSpace(key))
            {
                throw new ArgumentException("A text entry needs a key.", nameof(key));
            }

            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException($"Text entry '{key}' needs a value.", nameof(value));
            }

            if (string.IsNullOrWhiteSpace(context))
            {
                throw new ArgumentException($"Text entry '{key}' needs a context note.", nameof(context));
            }

            Key = key;
            Value = value;
            Context = context;
        }

        /// <summary>The key, <c>area.screen.element</c>.</summary>
        public string Key { get; }

        /// <summary>The English text.</summary>
        public string Value { get; }

        /// <summary>The note for the translator.</summary>
        public string Context { get; }

        /// <summary>True when the value holds Smart String placeholders.</summary>
        public bool IsSmart => SmartText.HasPlaceholders(Value);

        /// <summary>The table the key belongs to: its first segment.</summary>
        public string Table => TextTables.Of(Key);
    }
}
