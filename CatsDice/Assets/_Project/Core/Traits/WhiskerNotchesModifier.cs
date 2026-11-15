using CatsDice.Core.Rules;

namespace CatsDice.Core.Traits
{
    /// <summary>Applies <see cref="TraitKind.WhiskerNotches"/>: the meter needs so many landings more, or fewer.</summary>
    internal sealed class WhiskerNotchesModifier : ITraitModifier
    {
        /// <inheritdoc />
        public TraitKind Kind => TraitKind.WhiskerNotches;

        /// <inheritdoc />
        public void Apply(TraitDefinition trait, EffectiveRulesBuilder builder) => builder.AddWhiskerNotches(trait.Value);
    }
}
