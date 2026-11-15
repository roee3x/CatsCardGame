using System;
using System.Collections.Generic;
using System.Linq;
using CatsDice.Core.Rules;

namespace CatsDice.Core.Traits
{
    /// <summary>
    /// Accumulates trait and twist effects on a copy of the rules, then builds validated <see cref="EffectiveRules"/>.
    /// Checks each override as it lands, because <c>with</c> on a record skips the constructor checks.
    /// </summary>
    internal sealed class EffectiveRulesBuilder
    {
        #region Fields

        private readonly RulesDefinition _source;
        private readonly List<DeedDefinition> _deeds;
        private readonly List<ArtDefinition> _arts;
        private readonly List<int> _losingOpenings;
        private int _bonusLives;
        private int _extraTributePerQuest;
        private int _extraLoanPerQuest;
        private int _loanAndTributeFactor = 1;
        private bool _markHitOnDoubles;

        #endregion

        #region Constructors

        /// <summary>Starts from a validated rule set.</summary>
        /// <param name="source">The base rules.</param>
        public EffectiveRulesBuilder(RulesDefinition source)
        {
            _source = source ?? throw new ArgumentNullException(nameof(source));
            _deeds = source.Deeds.ToList();
            _arts = source.Arts.ToList();
            _losingOpenings = source.LosingOpenings.ToList();
            _markHitOnDoubles = source.MarkHitOnDoubles;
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

        /// <summary>Adds Treats to every loan.</summary>
        /// <param name="treats">How many, at least 0.</param>
        /// <exception cref="RulesValidationException">The count is negative.</exception>
        public void AddExtraLoan(int treats)
        {
            if (treats < 0)
            {
                throw new RulesValidationException("A trait cannot lower the loan below the rules.");
            }

            _extraLoanPerQuest += treats;
        }

        /// <summary>Adds an opening total that loses the quest. Adding one that already loses changes nothing.</summary>
        /// <param name="total">The total, one two dice can show and one that does not win.</param>
        /// <exception cref="RulesValidationException">The total cannot be rolled or already wins.</exception>
        public void AddLosingOpening(int total)
        {
            if (total < RulesDefinition.MinTotal || total > RulesDefinition.MaxTotal)
            {
                throw new RulesValidationException($"A trait makes the total {total} lose, but two dice cannot show it.");
            }

            if (_source.WinningOpenings.Contains(total))
            {
                throw new RulesValidationException($"A trait makes the winning opening {total} lose.");
            }

            if (!_losingOpenings.Contains(total))
            {
                _losingOpenings.Add(total);
            }
        }

        /// <summary>Lets any doubles hit the Mark during the hunt.</summary>
        public void SetMarkHitOnDoubles() => _markHitOnDoubles = true;

        /// <summary>Scales every loan and tribute.</summary>
        /// <param name="factor">The factor, at least 1.</param>
        /// <exception cref="RulesValidationException">The factor is below 1.</exception>
        public void MultiplyLoanAndTribute(int factor)
        {
            if (factor < 1)
            {
                throw new RulesValidationException("A trait cannot scale the loan and tribute below x1.");
            }

            _loanAndTributeFactor *= factor;
        }

        /// <summary>Builds and validates the result.</summary>
        /// <returns>The effective rules.</returns>
        public EffectiveRules Build()
        {
            RulesDefinition rules = (_source with
            {
                Deeds = _deeds.ToArray(),
                Arts = _arts.ToArray(),
                LosingOpenings = _losingOpenings.ToArray(),
                MarkHitOnDoubles = _markHitOnDoubles,
            }).Validate();
            return new EffectiveRules(rules, _bonusLives, _extraTributePerQuest)
            {
                ExtraLoanPerQuest = _extraLoanPerQuest,
                LoanAndTributeFactor = _loanAndTributeFactor,
            };
        }

        #endregion
    }
}
