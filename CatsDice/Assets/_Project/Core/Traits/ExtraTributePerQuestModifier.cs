using CatsDice.Core.Rules;

namespace CatsDice.Core.Traits
{
    /// <summary>Applies <see cref="TraitKind.ExtraTributePerQuest"/>: the Baron asks more every quest.</summary>
    internal sealed class ExtraTributePerQuestModifier : ITraitModifier
    {
        /// <inheritdoc />
        public TraitKind Kind => TraitKind.ExtraTributePerQuest;

        /// <inheritdoc />
        public void Apply(TraitDefinition trait, EffectiveRulesBuilder builder) => builder.AddExtraTribute(trait.Value);
    }
}
