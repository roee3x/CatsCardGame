using System;
using System.Collections.Generic;
using CatsDice.Core.Rules;

namespace CatsDice.Core.Traits
{
    /// <summary>
    /// Folds a cat's traits into the rules, one modifier per trait kind. Stateless; the default instance is shared.
    /// </summary>
    public sealed class TraitPipeline
    {
        #region Fields

        private readonly IReadOnlyDictionary<TraitKind, ITraitModifier> _modifiers;

        #endregion

        #region Constructors

        /// <summary>Creates a pipeline with the built-in modifiers.</summary>
        public TraitPipeline()
            : this(new ITraitModifier[]
            {
                new ArtCostOverrideModifier(),
                new DeedBountyOverrideModifier(),
                new ExtraLivesModifier(),
                new ExtraTributePerQuestModifier(),
            })
        {
        }

        /// <summary>Creates a pipeline from explicit modifiers, one per kind.</summary>
        /// <param name="modifiers">The modifiers.</param>
        /// <exception cref="ArgumentException">Two modifiers claim the same kind.</exception>
        internal TraitPipeline(IEnumerable<ITraitModifier> modifiers)
        {
            var byKind = new Dictionary<TraitKind, ITraitModifier>();
            foreach (ITraitModifier modifier in modifiers)
            {
                if (byKind.ContainsKey(modifier.Kind))
                {
                    throw new ArgumentException($"Two modifiers handle {modifier.Kind}.", nameof(modifiers));
                }

                byKind[modifier.Kind] = modifier;
            }

            _modifiers = byKind;
        }

        #endregion

        #region Properties

        /// <summary>The shared pipeline with the built-in modifiers.</summary>
        public static TraitPipeline Default { get; } = new TraitPipeline();

        #endregion

        #region Public Methods

        /// <summary>Applies a cat's traits to a rule set.</summary>
        /// <param name="rules">The validated base rules.</param>
        /// <param name="cat">The cat.</param>
        /// <returns>The effective rules for a run with that cat.</returns>
        /// <exception cref="RulesValidationException">A trait is inconsistent with the rules, or no modifier handles its kind.</exception>
        public EffectiveRules Build(RulesDefinition rules, CatDefinition cat)
        {
            if (rules is null)
            {
                throw new ArgumentNullException(nameof(rules));
            }

            if (cat is null)
            {
                throw new ArgumentNullException(nameof(cat));
            }

            var builder = new EffectiveRulesBuilder(rules);
            foreach (TraitDefinition trait in cat.Traits)
            {
                if (!_modifiers.TryGetValue(trait.Kind, out var modifier))
                {
                    throw new RulesValidationException($"No modifier handles the trait kind {trait.Kind} on cat '{cat.Id}'.");
                }

                modifier.Apply(trait, builder);
            }

            return builder.Build();
        }

        #endregion
    }
}
