using System;
using CatsDice.Data.Localization;
using UnityEngine.Localization;
using UnityEngine.UIElements;

namespace CatsDice.Presentation.UI
{
    /// <summary>
    /// Keeps one text element showing one table entry, with its placeholders filled. The text follows the selected
    /// locale and arrives when the table has loaded; until then the element is blank, never a raw key.
    /// </summary>
    public sealed class LocalizedLabel : IDisposable
    {
        #region Fields

        private readonly TextElement _target;
        private readonly LocalizedString _text = new LocalizedString();
        private bool _disposed;

        #endregion

        #region Properties

        /// <summary>The key shown, or null before the first <see cref="Set"/>.</summary>
        public string? Key { get; private set; }

        #endregion

        #region Constructors

        /// <summary>Binds the element.</summary>
        /// <param name="target">The label or button whose text follows the entry.</param>
        public LocalizedLabel(TextElement target)
        {
            _target = target ?? throw new ArgumentNullException(nameof(target));
            _target.text = string.Empty;
        }

        #endregion

        #region Public Methods

        /// <summary>Shows an entry.</summary>
        /// <param name="key">The full key, table prefix included; <see cref="TextTables.Of"/> picks the table.</param>
        /// <param name="args">The placeholder values the entry's text expects.</param>
        public void Set(string key, params TextArg[] args)
        {
            if (_disposed)
            {
                throw new ObjectDisposedException(nameof(LocalizedLabel));
            }

            _text.StringChanged -= OnChanged;
            _text.Clear();
            foreach (TextArg arg in args)
            {
                _text.Add(arg.Name, arg.Variable);
            }

            Key = key;
            _text.SetReference(TextTables.Of(key), key);
            _text.StringChanged += OnChanged;
        }

        /// <summary>Stops following the table and blanks the element.</summary>
        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;
            _text.StringChanged -= OnChanged;
            _text.Clear();
            _target.text = string.Empty;
        }

        #endregion

        #region Private Methods

        private void OnChanged(string value) => _target.text = value;

        #endregion
    }
}
