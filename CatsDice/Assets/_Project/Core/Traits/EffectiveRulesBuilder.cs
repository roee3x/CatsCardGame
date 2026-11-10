using System;
using System.Collections.Generic;
using System.Linq;
using CatsDice.Core.Rules;

namespace CatsDice.Core.Traits
{
    /// <summary>
    /// Accumulates trait effects on a copy of the rules, then builds validated <see cref="EffectiveRules"/>.
    /// Checks each override as it lands, because <c>with</c> on a record skips the constructor checks.
    /// </summary>
    internal sealed class EffectiveRulesBuilder
    {
        #region Fields

        private readonly RulesDefinition _source;
        private readonly List<DeedDefinition> _deeds;
        private readonly List<ArtDefinition> _arts;
        private int _bonusLives;
        private int _extraTributePerQuest;

        #endregion

        #region Constructors

        /// <summary>Starts from a validated rule set.</summary>
        /// <param name="source">The base rules.</param>
        public EffectiveRulesBuilder(RulesDefinition source)
        {
            _source = source ?? throw new ArgumentNullException(nameof(source));
            _deeds = source.Deeds.ToList();
            _arts = source.Arts.ToList();
        }

        #endregion

        #region Public Methods

        /// <summary>Replaces the bounty multiplier of one Deed.</summary>
        /// <param name="deed">The Deed.</param>
        /// <param name="multiplier">The new multiplier, at least 1.</param>
        /// <exception cref="RulesValidationException">The Deed is unknown or the multiplier is below 1.</exception>
        public void OverrideDeedBounty(DeedId deed, int multiplier)
        {
            if (multiplier < 1)
            {
                throw new RulesValidationException($"A trait sets the bounty of '{deed}' below x1.");
            }

            int index = _deeds.FindIndex(candidate => candidate.Id == deed);
            if (index < 0)
            {
                throw new RulesValidationException($"A trait targets the unknown Deed '{deed}'.");
            }

            _deeds[index] = _deeds[index] with { BountyMultiplier = multiplier };
        }

        /// <summary>Replaces the cost of one Art.</summary>
        /// <param name="art">The Art.</param>
        /// <param name="cost">The new cost, at least 1.</param>
        /// <exception cref="RulesValidationException">The Art is unknown or the cost is below 1.</exception>
        public void OverrideArtCost(ArtId art, int cost)
        {
            if (cost < 1)
            {
                throw new RulesValidationException($"A trait sets the cost of '{art}' below 1 Treat.");
            }

            int index = _arts.FindIndex(candidate => candidate.Id == art);
            if (index < 0)
            {
                throw new RulesValidationException($"A trait targets the unknown Art '{art}'.");
            }

            _arts[index] = _arts[index] with { Cost = cost };
        }

        /// <summary>Grants lives beyond the pads.</summary>
        /// <param name="lives">How many, at least 0.</param>
        /// <exception cref="RulesValidationException">The count is negative.</exception>
        public void AddBonusLives(int lives)
        {
            if (lives < 0)
            {
                throw new RulesValidationException("A trait cannot grant negative lives.");
            }

            _bonusLives += lives;
        }

        /// <summary>Adds Treats to every tribute.</summary>
        /// <param name="treats">How many, at least 0.</param>
        /// <exception cref="RulesValidationException">The count is negative.</exception>
        public void AddExtraTribute(int treats)
        {
            if (treats < 0)
            {
                throw new RulesValidationException("A trait cannot lower the tribute below the rules.");
            }

            _extraTributePerQuest += treats;
        }

        /// <summary>Builds and validates the result.</summary>
        /// <returns>The effective rules.</returns>
        public EffectiveRules Build()
        {
            RulesDefinition rules = (_source with { Deeds = _deeds.ToArray(), Arts = _arts.ToArray() }).Validate();
            return new EffectiveRules(rules, _bonusLives, _extraTributePerQuest);
        }

        #endregion
    }
}
