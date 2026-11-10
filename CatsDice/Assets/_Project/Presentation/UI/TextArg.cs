using System;
using CatsDice.Data.Localization;
using UnityEngine.Localization;
using UnityEngine.Localization.SmartFormat.PersistentVariables;

namespace CatsDice.Presentation.UI
{
    /// <summary>One named Smart String placeholder value: a number, a text, or another table entry nested by key.</summary>
    public sealed class TextArg
    {
        #region Properties

        /// <summary>The placeholder name as written in the table text, without braces.</summary>
        public string Name { get; }

        /// <summary>The value the formatter reads.</summary>
        public IVariable Variable { get; }

        #endregion

        #region Constructors

        private TextArg(string name, IVariable variable)
        {
            Name = string.IsNullOrWhiteSpace(name) ? throw new ArgumentException("A placeholder needs a name.", nameof(name)) : name;
            Variable = variable ?? throw new ArgumentNullException(nameof(variable));
        }

        #endregion

        #region Public Methods

        /// <summary>A whole number; plural forms read it too.</summary>
        /// <param name="name">The placeholder.</param>
        /// <param name="value">The number.</param>
        /// <returns>The argument.</returns>
        public static TextArg Int(string name, int value) => new TextArg(name, new IntVariable { Value = value });

        /// <summary>A text as it is.</summary>
        /// <param name="name">The placeholder.</param>
        /// <param name="value">The text.</param>
        /// <returns>The argument.</returns>
        public static TextArg Text(string name, string value) => new TextArg(name, new StringVariable { Value = value });

        /// <summary>Another table entry, localized in place: a Deed, Art, rank or hazard name.</summary>
        /// <param name="name">The placeholder.</param>
        /// <param name="key">The full key, table prefix included.</param>
        /// <returns>The argument.</returns>
        public static TextArg Key(string name, string key) => new TextArg(name, new LocalizedString(TextTables.Of(key), key));

        #endregion
    }
}
