using System;
using CatsDice.Core.Rules;

namespace CatsDice.Core.Traits
{
    /// <summary>The rules as they apply to one run: the base rules with the cat's traits folded in, plus the run-wide bonuses traits grant.</summary>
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

        /// <summary>Treats added to every tribute.</summary>
        public int ExtraTributePerQuest { get; }
    }
}
