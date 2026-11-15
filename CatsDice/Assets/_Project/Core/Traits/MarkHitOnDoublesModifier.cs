using CatsDice.Core.Rules;

namespace CatsDice.Core.Traits
{
    /// <summary>Applies <see cref="TraitKind.MarkHitOnDoubles"/>: any doubles hit the Mark during the hunt.</summary>
    internal sealed class MarkHitOnDoublesModifier : ITraitModifier
    {
        /// <inheritdoc />
        public TraitKind Kind => TraitKind.MarkHitOnDoubles;

        /// <inheritdoc />
        public void Apply(TraitDefinition trait, EffectiveRulesBuilder builder) => builder.SetMarkHitOnDoubles();
    }
}
