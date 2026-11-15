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

        /// <summary>The modified, validated rule set.</summary>
        public RulesDefinition Rules { get; }

        /// <summary>Lives beyond the pads, lost before any pad.</summary>
        public int BonusLives { get; }

        /// <summary>Treats added to every tribute, after any scaling.</summary>
        public int ExtraTributePerQuest { get; }

        /// <summary>Treats added to every loan, after any scaling.</summary>
        public int ExtraLoanPerQuest { get; init; }

        /// <summary>What every loan and tribute is scaled by before the extras, at least 1.</summary>
        public int LoanAndTributeFactor { get; init; } = 1;
    }
}
