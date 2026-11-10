using System;
using UnityEngine;
using UnityEngine.Localization;

namespace CatsDice.Data
{
    /// <summary>
    /// Base of every content asset that the game names on screen: a stable id (the one the rules use) plus the
    /// localized display name and description. The strings live in the string tables; the asset only holds the keys.
    /// </summary>
    public abstract class ContentAsset : ScriptableObject
    {
        #region Serialized Fields

        [SerializeField] private string _id = string.Empty;
        [SerializeField] private LocalizedString _displayName = new LocalizedString();
        [SerializeField] private LocalizedString _description = new LocalizedString();

        #endregion

        #region Properties

        /// <summary>The id the rules know this content by, for example <c>mouse_hunt</c>.</summary>
        public string Id => _id;

        /// <summary>The name shown to the player.</summary>
        public LocalizedString DisplayName => _displayName;

        /// <summary>The one-line description shown to the player.</summary>
        public LocalizedString Description => _description;

        #endregion

        #region Internal Methods

        /// <summary>Sets the identity. Used by the content bootstrap; the asset is saved by the caller.</summary>
        /// <param name="id">The rules id.</param>
        /// <param name="displayName">The table entry of the name.</param>
        /// <param name="description">The table entry of the description.</param>
        internal void SetIdentity(string id, LocalizedString displayName, LocalizedString description)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                throw new ArgumentException("A content asset needs an id.", nameof(id));
            }

            _id = id;
            _displayName = displayName ?? throw new ArgumentNullException(nameof(displayName));
            _description = description ?? throw new ArgumentNullException(nameof(description));
        }

        #endregion
    }
}
