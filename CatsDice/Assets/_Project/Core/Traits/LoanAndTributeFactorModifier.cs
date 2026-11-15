using CatsDice.Core.Rules;

namespace CatsDice.Core.Traits
{
    /// <summary>Applies <see cref="TraitKind.LoanAndTributeFactor"/>: the Baron lends and asks so many times more.</summary>
    internal sealed class LoanAndTributeFactorModifier : ITraitModifier
    {
        /// <inheritdoc />
        public TraitKind Kind => TraitKind.LoanAndTributeFactor;

        /// <inheritdoc />
        public void Apply(TraitDefinition trait, EffectiveRulesBuilder builder) => builder.MultiplyLoanAndTribute(trait.Value);
    }
}
