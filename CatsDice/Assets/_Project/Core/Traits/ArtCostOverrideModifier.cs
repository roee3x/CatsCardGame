using CatsDice.Core.Rules;

namespace CatsDice.Core.Traits
{
    /// <summary>Applies <see cref="TraitKind.ArtCostOverride"/>: one Art costs a different number of Treats.</summary>
    internal sealed class ArtCostOverrideModifier : ITraitModifier
    {
        /// <inheritdoc />
        public TraitKind Kind => TraitKind.ArtCostOverride;

        /// <inheritdoc />
        public void Apply(TraitDefinition trait, EffectiveRulesBuilder builder) => builder.OverrideArtCost(trait.TargetArt, trait.Value);
    }
}
