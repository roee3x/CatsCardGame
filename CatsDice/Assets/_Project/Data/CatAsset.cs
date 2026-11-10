using System;
using System.Linq;
using CatsDice.Core.Rules;
using UnityEngine;
using UnityEngine.Localization;

namespace CatsDice.Data
{
    /// <summary>
    /// A playable cat as data: its self-awarded title, its one-line delusion (the description), the line that explains
    /// its trait, and the traits themselves. Maps to <see cref="CatDefinition"/>.
    /// </summary>
    [CreateAssetMenu(menuName = "CatsDice/Cat", fileName = "NewCat.cat")]
    public sealed class CatAsset : ContentAsset
    {
        [SerializeField] private LocalizedString _title = new LocalizedString();
        [SerializeField] private LocalizedString _traitSummary = new LocalizedString();
        [SerializeField] private TraitEntry[] _traits = Array.Empty<TraitEntry>();

        /// <summary>The title the cat gave itself, shown under the name.</summary>
        public LocalizedString Title => _title;

        /// <summary>One line that explains what the traits do, in plain words.</summary>
        public LocalizedString TraitSummary => _traitSummary;

        /// <summary>The cat's traits, in order.</summary>
        public TraitEntry[] Traits => _traits;

        /// <summary>The rules-side definition built from this asset.</summary>
        /// <returns>The definition.</returns>
        public CatDefinition ToDefinition() => new CatDefinition(new CatId(Id), _traits.Select(trait => trait.ToDefinition()).ToArray());

        /// <summary>Sets the title, the trait line and the traits. Used by the content bootstrap.</summary>
        /// <param name="title">The table entry of the title.</param>
        /// <param name="traitSummary">The table entry of the trait line.</param>
        /// <param name="traits">The traits, in order.</param>
        internal void Define(LocalizedString title, LocalizedString traitSummary, TraitEntry[] traits)
        {
            _title = title ?? throw new ArgumentNullException(nameof(title));
            _traitSummary = traitSummary ?? throw new ArgumentNullException(nameof(traitSummary));
            _traits = traits ?? throw new ArgumentNullException(nameof(traits));
        }
    }
}
