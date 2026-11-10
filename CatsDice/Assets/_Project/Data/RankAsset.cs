using CatsDice.Core.Rules;
using UnityEngine;

namespace CatsDice.Data
{
    /// <summary>A rank as data: the quest count that earns it. Maps to <see cref="RankDefinition"/>.</summary>
    [CreateAssetMenu(menuName = "CatsDice/Rank", fileName = "NewRank.rank")]
    public sealed class RankAsset : ContentAsset
    {
        [SerializeField] private int _minQuests = 1;

        /// <summary>The first quest number that earns the rank.</summary>
        public int MinQuests => _minQuests;

        /// <summary>The rules-side definition built from this asset.</summary>
        /// <returns>The definition. Throws when the threshold is out of range.</returns>
        public RankDefinition ToDefinition() => new RankDefinition(new RankId(Id), _minQuests);

        /// <summary>Sets the rules values. Used by the content bootstrap.</summary>
        /// <param name="minQuests">The first quest number that earns the rank.</param>
        internal void Define(int minQuests) => _minQuests = minQuests;
    }
}
