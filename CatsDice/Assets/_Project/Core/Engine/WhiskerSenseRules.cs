using CatsDice.Core.Rules;
using CatsDice.Core.State;

namespace CatsDice.Core.Engine
{
    /// <summary>
    /// The one reading of Whisker Sense: when the meter is full, when a seven stands, when the engine accepts a nudge and
    /// when a nudge is worth holding the roll for. The engine, the screen and the scripted players all ask here.
    /// </summary>
    public static class WhiskerSenseRules
    {
        /// <summary>True when the rules give the sense any notches at all.</summary>
        /// <param name="rules">The effective rules.</param>
        /// <returns>Whether Whisker Sense is in play.</returns>
        public static bool IsOn(RulesDefinition rules) => rules.WhiskerSenseNotches > 0;

        /// <summary>True when the sense is on and every notch is filled.</summary>
        /// <param name="rules">The effective rules.</param>
        /// <param name="state">The run.</param>
        /// <returns>Whether the meter is full.</returns>
        public static bool IsFull(RulesDefinition rules, RunState state) => IsOn(rules) && state.WhiskerNotches >= rules.WhiskerSenseNotches;

        /// <summary>True when the roll on the table is a seven during the Mark hunt: it stands, and no nudge moves it.</summary>
        /// <param name="rules">The effective rules.</param>
        /// <param name="state">The run.</param>
        /// <returns>Whether the seven stands.</returns>
        public static bool StandsOnSeven(RulesDefinition rules, RunState state) =>
            state.Mark.HasValue && state.LastRoll != null && state.LastRoll.Total == rules.SevenOutTotal;

        /// <summary>True when the engine accepts a nudge: the meter is full and the roll is not a hunt seven.</summary>
        /// <param name="rules">The effective rules.</param>
        /// <param name="state">The run.</param>
        /// <returns>Whether a nudge may be spent.</returns>
        public static bool CanNudge(RulesDefinition rules, RunState state) => IsFull(rules, state) && !StandsOnSeven(rules, state);

        /// <summary>
        /// True when a nudge is worth offering: the engine accepts one and the roll does not already win. This is what
        /// holds a roll on the table and what lights the dice on the screen; a roll that already wins is read at once.
        /// </summary>
        /// <param name="rules">The effective rules.</param>
        /// <param name="state">The run.</param>
        /// <returns>Whether the roll waits for a possible nudge.</returns>
        public static bool WorthANudge(RulesDefinition rules, RunState state) =>
            CanNudge(rules, state) && state.LastRoll != null && !RollJudge.Wins(rules, state.Mark, state.LastRoll);
    }
}
