using CatsDice.Core.Rules;

namespace CatsDice.Core.Traits
{
    /// <summary>Applies <see cref="TraitKind.WhiskerRerollNotches"/>: a rerolled landing fills extra notches.</summary>
    internal sealed class WhiskerRerollNotchesModifier : ITraitModifier
    {
        /// <inheritdoc />
        public TraitKind Kind => TraitKind.WhiskerRerollNotches;

        /// <inheritdoc />
        public void Apply(TraitDefinition trait, EffectiveRulesBuilder builder) => builder.AddWhiskerRerollNotches(trait.Value);
    }
}
