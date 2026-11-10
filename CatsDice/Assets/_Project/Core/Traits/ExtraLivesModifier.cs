using CatsDice.Core.Rules;

namespace CatsDice.Core.Traits
{
    /// <summary>Applies <see cref="TraitKind.ExtraLives"/>: the run starts with bonus lives.</summary>
    internal sealed class ExtraLivesModifier : ITraitModifier
    {
        /// <inheritdoc />
        public TraitKind Kind => TraitKind.ExtraLives;

        /// <inheritdoc />
        public void Apply(TraitDefinition trait, EffectiveRulesBuilder builder) => builder.AddBonusLives(trait.Value);
    }
}
