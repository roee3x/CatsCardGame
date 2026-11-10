using System;
using CatsDice.Core.Rules;
using UnityEngine;
using UnityEngine.Localization;

namespace CatsDice.Data
{
    /// <summary>
    /// A household misadventure that costs a life, as data. The rules only need its id and its place in the life-loss
    /// order; the name, the short description and the Hazard Codex tale come from the string tables. Maps to
    /// <see cref="HazardId"/>.
    /// </summary>
    [CreateAssetMenu(menuName = "CatsDice/Hazard", fileName = "NewHazard.hazard")]
    public sealed class HazardAsset : ContentAsset
    {
        [SerializeField] private LocalizedString _codexTitle = new LocalizedString();
        [SerializeField] private LocalizedString _codexTale = new LocalizedString();

        /// <summary>The title of the codex entry, in Sir Pounce's words.</summary>
        public LocalizedString CodexTitle => _codexTitle;

        /// <summary>The tale unlocked by losing a life to this hazard.</summary>
        public LocalizedString CodexTale => _codexTale;

        /// <summary>The rules-side id built from this asset.</summary>
        /// <returns>The id.</returns>
        public HazardId ToId() => new HazardId(Id);

        /// <summary>Sets the codex entries. Used by the content bootstrap.</summary>
        /// <param name="codexTitle">The table entry of the codex title.</param>
        /// <param name="codexTale">The table entry of the tale.</param>
        internal void Define(LocalizedString codexTitle, LocalizedString codexTale)
        {
            _codexTitle = codexTitle ?? throw new ArgumentNullException(nameof(codexTitle));
            _codexTale = codexTale ?? throw new ArgumentNullException(nameof(codexTale));
        }
    }
}
