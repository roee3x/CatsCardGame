using CatsDice.Core.Rules;

namespace CatsDice.Core.Traits
{
    /// <summary>Applies <see cref="TraitKind.WhiskerNotchesAfterNudge"/>: a nudge leaves notches filled.</summary>
    internal sealed class WhiskerNotchesAfterNudgeModifier : ITraitModifier
    {
        /// <inheritdoc />
        public TraitKind Kind => TraitKind.WhiskerNotchesAfterNudge;

        /// <inheritdoc />
        public void Apply(TraitDefinition trait, EffectiveRulesBuilder builder) => builder.AddWhiskerNotchesAfterNudge(trait.Value);
    }
}
