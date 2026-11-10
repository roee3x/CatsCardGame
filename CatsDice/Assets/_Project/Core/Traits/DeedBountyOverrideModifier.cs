using CatsDice.Core.Rules;

namespace CatsDice.Core.Traits
{
    /// <summary>Applies <see cref="TraitKind.DeedBountyOverride"/>: one Deed pays a different multiplier.</summary>
    internal sealed class DeedBountyOverrideModifier : ITraitModifier
    {
        /// <inheritdoc />
        public TraitKind Kind => TraitKind.DeedBountyOverride;

        /// <inheritdoc />
        public void Apply(TraitDefinition trait, EffectiveRulesBuilder builder) => builder.OverrideDeedBounty(trait.TargetDeed, trait.Value);
    }
}
