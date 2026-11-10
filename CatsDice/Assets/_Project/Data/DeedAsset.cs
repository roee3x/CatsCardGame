using CatsDice.Core.Rules;
using UnityEngine;

namespace CatsDice.Data
{
    /// <summary>A Deed as data: the bounty multiplier and what makes it pay. Maps to <see cref="DeedDefinition"/>.</summary>
    [CreateAssetMenu(menuName = "CatsDice/Deed", fileName = "NewDeed.deed")]
    public sealed class DeedAsset : ContentAsset
    {
        [SerializeField] private int _bountyMultiplier = 1;
        [SerializeField] private DeedTrigger _trigger;

        /// <summary>How many times the stake the Deed pays.</summary>
        public int BountyMultiplier => _bountyMultiplier;

        /// <summary>What makes the Deed pay.</summary>
        public DeedTrigger Trigger => _trigger;

        /// <summary>The rules-side definition built from this asset.</summary>
        /// <returns>The definition. Throws when the numbers are out of range.</returns>
        public DeedDefinition ToDefinition() => new DeedDefinition(new DeedId(Id), _bountyMultiplier, _trigger);

        /// <summary>Sets the rules values. Used by the content bootstrap.</summary>
        /// <param name="bountyMultiplier">How many times the stake the Deed pays.</param>
        /// <param name="trigger">What makes the Deed pay.</param>
        internal void Define(int bountyMultiplier, DeedTrigger trigger)
        {
            _bountyMultiplier = bountyMultiplier;
            _trigger = trigger;
        }
    }
}
