using System;
using System.Collections.Generic;
using CatsDice.Core.Rules;

namespace CatsDice.Core.Traits
{
    /// <summary>
    /// Folds a cat's traits, and a room's twist, into the rules, one modifier per trait kind. Stateless; the default
    /// instance is shared.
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
                new ExtraLoanPerQuestModifier(),
                new ExtraLosingOpeningModifier(),
                new MarkHitOnDoublesModifier(),
                new LoanAndTributeFactorModifier(),
                new WhiskerNotchesModifier(),
                new WhiskerStartingNotchesModifier(),
                new WhiskerNotchesAfterNudgeModifier(),
                new WhiskerRerollNotchesModifier(),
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
        /// <returns>The effective rules for a run with that cat, outside any room.</returns>
        /// <exception cref="RulesValidationException">A trait is inconsistent with the rules, or no modifier handles its kind.</exception>
        public EffectiveRules Build(RulesDefinition rules, CatDefinition cat) => BuildWith(rules, cat, Array.Empty<TraitDefinition>(), null);

        /// <summary>Applies a cat's traits and then a room's twist to a rule set.</summary>
        /// <param name="rules">The validated base rules.</param>
        /// <param name="cat">The cat.</param>
        /// <param name="room">The room whose twist applies.</param>
        /// <returns>The effective rules for that cat's quests in that room.</returns>
        /// <exception cref="RulesValidationException">A trait or twist is inconsistent with the rules, or no modifier handles its kind.</exception>
        public EffectiveRules Build(RulesDefinition rules, CatDefinition cat, RoomDefinition room) =>
            BuildWith(rules, cat, Array.Empty<TraitDefinition>(), room ?? throw new ArgumentNullException(nameof(room)));

        /// <summary>Applies a cat's traits and then the House upgrades a run carries to a rule set.</summary>
        /// <param name="rules">The validated base rules.</param>
        /// <param name="cat">The cat.</param>
        /// <param name="upgrades">The upgrades of the rooms conquered before the run, as traits.</param>
        /// <returns>The effective rules for a run with that cat and those upgrades, outside any room.</returns>
        /// <exception cref="RulesValidationException">A trait or upgrade is inconsistent with the rules, or no modifier handles its kind.</exception>
        public EffectiveRules Build(RulesDefinition rules, CatDefinition cat, IReadOnlyList<TraitDefinition> upgrades) =>
            BuildWith(rules, cat, upgrades ?? throw new ArgumentNullException(nameof(upgrades)), null);

        /// <summary>Applies a cat's traits, then the House upgrades a run carries, then a room's twist to a rule set.</summary>
        /// <param name="rules">The validated base rules.</param>
        /// <param name="cat">The cat.</param>
        /// <param name="upgrades">The upgrades of the rooms conquered before the run, as traits.</param>
        /// <param name="room">The room whose twist applies.</param>
        /// <returns>The effective rules for that cat's quests in that room with those upgrades.</returns>
        /// <exception cref="RulesValidationException">A trait, upgrade or twist is inconsistent with the rules, or no modifier handles its kind.</exception>
        public EffectiveRules Build(RulesDefinition rules, CatDefinition cat, IReadOnlyList<TraitDefinition> upgrades, RoomDefinition room) =>
            BuildWith(rules, cat, upgrades ?? throw new ArgumentNullException(nameof(upgrades)), room ?? throw new ArgumentNullException(nameof(room)));

        #endregion

        #region Private Methods

        private EffectiveRules BuildWith(RulesDefinition rules, CatDefinition cat, IReadOnlyList<TraitDefinition> upgrades, RoomDefinition? room)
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
            Apply(builder, cat.Traits, $"cat '{cat.Id}'");
            Apply(builder, upgrades, "the House");
            if (room != null)
            {
                Apply(builder, room.Twist, $"room '{room.Id}'");
            }

            return builder.Build();
        }

        private void Apply(EffectiveRulesBuilder builder, IReadOnlyList<TraitDefinition> traits, string owner)
        {
            foreach (TraitDefinition trait in traits)
            {
                if (!_modifiers.TryGetValue(trait.Kind, out var modifier))
                {
                    throw new RulesValidationException($"No modifier handles the trait kind {trait.Kind} on {owner}.");
                }

                modifier.Apply(trait, builder);
            }
        }

        #endregion
    }
}
