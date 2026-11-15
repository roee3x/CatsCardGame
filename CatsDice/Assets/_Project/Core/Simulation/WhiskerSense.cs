using CatsDice.Core.Actions;
using CatsDice.Core.Engine;
using CatsDice.Core.Rules;
using CatsDice.Core.State;

namespace CatsDice.Core.Simulation
{
    /// <summary>How a scripted player spends Whisker Sense: on a nudge that wins the roll, or failing that one that escapes a loss.</summary>
    internal static class WhiskerSense
    {
        #region Constants

        private static readonly int[] s_directions = { 1, -1 };

        #endregion

        #region Public Methods

        /// <summary>True when the meter is full and the sense is in the rules.</summary>
        /// <param name="engine">The run.</param>
        /// <returns>Whether a nudge is possible.</returns>
        public static bool IsFull(RunEngine engine)
        {
            int needed = engine.Rules.Rules.WhiskerSenseNotches;
            return needed > 0 && engine.State.WhiskerNotches >= needed;
        }

        /// <summary>
        /// The nudge worth making on a pending roll: the first that wins it, else the first that escapes a loss, else null.
        /// </summary>
        /// <param name="engine">The run.</param>
        /// <param name="roll">The pending roll.</param>
        /// <returns>The nudge, or null.</returns>
        public static NudgeDie? BestNudge(RunEngine engine, DiceRoll roll)
        {
            RulesDefinition rules = engine.Rules.Rules;
            int? mark = engine.State.Mark;
            if (mark.HasValue && roll.Total == rules.SevenOutTotal)
            {
                return null;
            }

            NudgeDie? escape = null;
            foreach (int direction in s_directions)
            {
                for (int index = 0; index < 2; index++)
                {
                    int face = roll.Die(index) + direction;
                    if (face < 1 || face > DiceRoll.Faces)
                    {
                        continue;
                    }

                    DiceRoll after = roll.WithDie(index, face);
                    if (RollJudge.Wins(rules, mark, after))
                    {
                        return new NudgeDie(index, direction);
                    }

                    if (escape is null && RollJudge.Loses(rules, mark, roll) && !RollJudge.Loses(rules, mark, after))
                    {
                        escape = new NudgeDie(index, direction);
                    }
                }
            }

            return escape;
        }

        #endregion
    }
}
