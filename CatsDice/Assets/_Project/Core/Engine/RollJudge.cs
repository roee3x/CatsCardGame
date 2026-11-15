using System.Linq;
using CatsDice.Core.Rules;
using CatsDice.Core.State;

namespace CatsDice.Core.Engine
{
    /// <summary>Reads a roll against the rules without resolving it: does it win or lose the quest as it stands?</summary>
    internal static class RollJudge
    {
        /// <summary>True for a winning opening total, or the Mark (or doubles where they count) during the hunt.</summary>
        /// <param name="rules">The effective rules.</param>
        /// <param name="mark">The Mark being hunted, or null on the opening roll.</param>
        /// <param name="roll">The roll.</param>
        /// <returns>Whether the roll wins the quest.</returns>
        public static bool Wins(RulesDefinition rules, int? mark, DiceRoll roll) =>
            mark.HasValue
                ? roll.Total == mark.Value || (rules.MarkHitOnDoubles && roll.IsDoubles)
                : rules.WinningOpenings.Contains(roll.Total);

        /// <summary>True for a losing opening total, before any Art saves it, or the seven during the hunt.</summary>
        /// <param name="rules">The effective rules.</param>
        /// <param name="mark">The Mark being hunted, or null on the opening roll.</param>
        /// <param name="roll">The roll.</param>
        /// <returns>Whether the roll loses the quest.</returns>
        public static bool Loses(RulesDefinition rules, int? mark, DiceRoll roll) =>
            mark.HasValue ? roll.Total == rules.SevenOutTotal : rules.LosingOpenings.Contains(roll.Total);
    }
}
