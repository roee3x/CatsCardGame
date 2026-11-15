using CatsDice.Core.Rules;

namespace CatsDice.Core.Traits
{
    /// <summary>Applies <see cref="TraitKind.ExtraLoanPerQuest"/>: the Baron lends more every quest.</summary>
    internal sealed class ExtraLoanPerQuestModifier : ITraitModifier
    {
        /// <inheritdoc />
        public TraitKind Kind => TraitKind.ExtraLoanPerQuest;

        /// <inheritdoc />
        public void Apply(TraitDefinition trait, EffectiveRulesBuilder builder) => builder.AddExtraLoan(trait.Value);
    }
}
