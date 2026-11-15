using System;
using CatsDice.Core.Rules;

namespace CatsDice.Core.Traits
{
    /// <summary>
    /// The rules as they apply to one run in one room: the base rules with the cat's traits and the room's twist
    /// folded in, plus the run-wide bonuses and the Baron's extras that traits and twists grant.
    /// </summary>
    public sealed record EffectiveRules
    {
        #region Fields

        private readonly int _extraLoanPerQuest;
        private readonly int _loanAndTributeFactor = 1;

        #endregion

        #region Constructors

        /// <summary>Creates the effective rules.</summary>
        /// <param name="rules">The modified, validated rule set.</param>
        /// <param name="bonusLives">Lives beyond the pads.</param>
        /// <param name="extraTributePerQuest">Treats added to every tribute.</param>
        public EffectiveRules(RulesDefinition rules, int bonusLives, int extraTributePerQuest)
        {
            Rules = rules ?? throw new ArgumentNullException(nameof(rules));
            BonusLives = bonusLives;
            ExtraTributePerQuest = extraTributePerQuest;
        }

        #endregion

        #region Properties

        /// <summary>The modified, validated rule set.</summary>
        public RulesDefinition Rules { get; }

        /// <summary>Lives beyond the pads, lost before any pad.</summary>
        public int BonusLives { get; }

        /// <summary>Treats added to every tribute, after any scaling.</summary>
        public int ExtraTributePerQuest { get; }

        /// <summary>Treats added to every loan, after any scaling; never negative.</summary>
        /// <exception cref="ArgumentOutOfRangeException">The value is negative.</exception>
        public int ExtraLoanPerQuest
        {
            get => _extraLoanPerQuest;
            init => _extraLoanPerQuest = value >= 0 ? value : throw new ArgumentOutOfRangeException(nameof(ExtraLoanPerQuest), value, "The extra loan cannot be negative.");
        }

        /// <summary>What every loan and tribute is scaled by before the extras, at least 1.</summary>
        /// <exception cref="ArgumentOutOfRangeException">The value is below 1.</exception>
        public int LoanAndTributeFactor
        {
            get => _loanAndTributeFactor;
            init => _loanAndTributeFactor = value >= 1 ? value : throw new ArgumentOutOfRangeException(nameof(LoanAndTributeFactor), value, "The factor is at least 1.");
        }

        #endregion
    }
}
