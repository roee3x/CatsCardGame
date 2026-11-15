using CatsDice.Core.Rules;

namespace CatsDice.Core.Traits
{
    /// <summary>Applies <see cref="TraitKind.WhiskerStartingNotches"/>: every quest opens with notches already filled.</summary>
    internal sealed class WhiskerStartingNotchesModifier : ITraitModifier
    {
        /// <inheritdoc />
        public TraitKind Kind => TraitKind.WhiskerStartingNotches;

        /// <inheritdoc />
        public void Apply(TraitDefinition trait, EffectiveRulesBuilder builder) => builder.AddWhiskerStartingNotches(trait.Value);
    }
}
