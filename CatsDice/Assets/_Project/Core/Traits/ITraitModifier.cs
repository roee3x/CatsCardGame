using CatsDice.Core.Rules;

namespace CatsDice.Core.Traits
{
    /// <summary>Applies one kind of trait to the rules being built. One implementation per <see cref="TraitKind"/>; adding a kind adds a class, not a branch.</summary>
    internal interface ITraitModifier
    {
        /// <summary>The kind this modifier handles.</summary>
        TraitKind Kind { get; }

        /// <summary>Folds the trait into the builder.</summary>
        /// <param name="trait">The trait, whose kind equals <see cref="Kind"/>.</param>
        /// <param name="builder">The rules under construction.</param>
        void Apply(TraitDefinition trait, EffectiveRulesBuilder builder);
    }
}
