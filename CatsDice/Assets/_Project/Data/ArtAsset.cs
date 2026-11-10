using CatsDice.Core.Rules;
using UnityEngine;

namespace CatsDice.Data
{
    /// <summary>A Knightly Art as data: cost, effect and the pad it is bound to. Maps to <see cref="ArtDefinition"/>.</summary>
    [CreateAssetMenu(menuName = "CatsDice/Art", fileName = "NewArt.art")]
    public sealed class ArtAsset : ContentAsset
    {
        [SerializeField] private int _cost = 1;
        [SerializeField] private ArtEffect _effect;
        [SerializeField] private Pad _pad;

        /// <summary>Treats the Art costs.</summary>
        public int Cost => _cost;

        /// <summary>What the Art does.</summary>
        public ArtEffect Effect => _effect;

        /// <summary>The pad the Art is bound to; losing that life loses the Art.</summary>
        public Pad Pad => _pad;

        /// <summary>The rules-side definition built from this asset.</summary>
        /// <returns>The definition. Throws when the numbers are out of range.</returns>
        public ArtDefinition ToDefinition() => new ArtDefinition(new ArtId(Id), _cost, _effect, _pad);

        /// <summary>Sets the rules values. Used by the content bootstrap.</summary>
        /// <param name="cost">Treats the Art costs.</param>
        /// <param name="effect">What the Art does.</param>
        /// <param name="pad">The pad the Art is bound to.</param>
        internal void Define(int cost, ArtEffect effect, Pad pad)
        {
            _cost = cost;
            _effect = effect;
            _pad = pad;
        }
    }
}
