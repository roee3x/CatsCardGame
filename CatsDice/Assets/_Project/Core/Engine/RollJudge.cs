using System.Linq;
using CatsDice.Core.Rules;
using CatsDice.Core.State;

namespace CatsDice.Core.Engine
{
    /// <summary>
    /// The one reading of a roll against the rules, without resolving it. The resolver, the Whisker Sense hold and the
    /// scripted players all judge dice through these predicates.
    /// </summary>
    internal static class RollJudge
    {
        /// <summary>True for an opening total that wins the quest outright.</summary>
        public static bool WinsOpening(RulesDefinition rules, DiceRoll roll) => rules.WinningOpenings.Contains(roll.Total);

        /// <summary>True for an opening total that loses the quest unless an Art saves it.</summary>
        public static bool LosesOpening(RulesDefinition rules, DiceRoll roll) => rules.LosingOpenings.Contains(roll.Total);

        /// <summary>True when the roll's total is the Mark.</summary>
        public static bool HitsMark(int mark, DiceRoll roll) => roll.Total == mark;

        /// <summary>True when doubles count during the hunt and the roll is doubles.</summary>
        public static bool HitsByDoubles(RulesDefinition rules, DiceRoll roll) => rules.MarkHitOnDoubles && roll.IsDoubles;

        /// <summary>True when the roll shows the total that loses the hunt.</summary>
        public static bool SevensOut(RulesDefinition rules, DiceRoll roll) => roll.Total == rules.SevenOutTotal;

        /// <summary>The owned Art that turns a losing opening into the Mark, or null.</summary>
        public static ArtDefinition? LandingArt(RulesDefinition rules, RunState state)
        {
            ArtDefinition? art = rules.FindArtWithEffect(ArtEffect.LosingOpeningSetsMark);
            return art != null && state.Owns(art.Id) ? art : null;
        }

        /// <summary>True when the roll wins the quest as it stands: a winning opening, or the Mark (or doubles where they count) during the hunt.</summary>
        /// <param name="rules">The effective rules.</param>
        /// <param name="mark">The Mark being hunted, or null on the opening roll.</param>
        /// <param name="roll">The roll.</param>
        /// <returns>Whether the roll wins the quest.</returns>
        public static bool Wins(RulesDefinition rules, int? mark, DiceRoll roll) =>
            mark.HasValue ? HitsMark(mark.Value, roll) || HitsByDoubles(rules, roll) : WinsOpening(rules, roll);

        /// <summary>True when the roll loses the quest as it stands: the seven during the hunt, or a losing opening no owned Art saves.</summary>
        /// <param name="rules">The effective rules.</param>
        /// <param name="state">The run, for the Mark and the owned Arts.</param>
        /// <param name="roll">The roll.</param>
        /// <returns>Whether the roll loses the quest.</returns>
        public static bool Loses(RulesDefinition rules, RunState state, DiceRoll roll) =>
            state.Mark.HasValue ? SevensOut(rules, roll) : LosesOpening(rules, roll) && LandingArt(rules, state) is null;
    }
}
