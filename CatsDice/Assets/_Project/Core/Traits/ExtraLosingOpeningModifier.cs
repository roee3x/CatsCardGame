using CatsDice.Core.Rules;

namespace CatsDice.Core.Traits
{
    /// <summary>Applies <see cref="TraitKind.ExtraLosingOpening"/>: one more opening total loses the quest.</summary>
    internal sealed class ExtraLosingOpeningModifier : ITraitModifier
    {
        /// <inheritdoc />
        public TraitKind Kind => TraitKind.ExtraLosingOpening;

        /// <inheritdoc />
        public void Apply(TraitDefinition trait, EffectiveRulesBuilder builder) => builder.AddLosingOpening(trait.Value);
    }
}
