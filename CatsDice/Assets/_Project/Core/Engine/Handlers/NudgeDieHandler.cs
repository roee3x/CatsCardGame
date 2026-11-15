using System;
using CatsDice.Core.Actions;
using CatsDice.Core.Events;
using CatsDice.Core.State;

namespace CatsDice.Core.Engine.Handlers
{
    /// <summary>
    /// Spends a full Whisker Sense meter to turn one pending die one face up or down. A nudge cannot pull the dice off a
    /// seven during the Mark hunt (vault: Coin Toss Register, toss 19). If a reroll Art remains the nudged roll waits
    /// again; otherwise it is read.
    /// </summary>
    internal sealed class NudgeDieHandler : ActionHandler<NudgeDie>
    {
        #region Fields

        private readonly RollResolver _resolver;

        #endregion

        #region Constructors

        public NudgeDieHandler(RollResolver resolver)
        {
            _resolver = resolver ?? throw new ArgumentNullException(nameof(resolver));
        }

        #endregion

        #region Internal Methods

        /// <inheritdoc />
        protected override ActionResult Validate(NudgeDie action, RunContext context)
        {
            ActionResult phase = RequirePhase(context, QuestPhase.RollPending);
            if (!phase.IsValid)
            {
                return phase;
            }

            if (!context.WhiskerSenseFull())
            {
                return ActionResult.Rejected(RejectionReason.WhiskerSenseNotReady);
            }

            if (action.DieIndex < 0 || action.DieIndex > 1)
            {
                return ActionResult.Rejected(RejectionReason.DieIndexOutOfRange);
            }

            if (action.Direction != 1 && action.Direction != -1)
            {
                return ActionResult.Rejected(RejectionReason.NudgeDirectionInvalid);
            }

            return ValidateDice(action, context);
        }

        /// <inheritdoc />
        protected override void Apply(NudgeDie action, RunContext context)
        {
            RunState state = context.State;
            DiceRoll before = state.LastRoll ?? throw new InvalidOperationException("There is no roll to nudge.");
            DiceRoll after = before.WithDie(action.DieIndex, before.Die(action.DieIndex) + action.Direction);
            state.LastRoll = after;
            state.WhiskerNotches = context.Effective.WhiskerNotchesAfterNudge;
            context.Emit(new DieNudged(action.DieIndex, action.Direction, before, after, state.WhiskerNotches));
            if (!context.HasUsableReroll())
            {
                _resolver.Resolve(context);
            }
        }

        #endregion

        #region Private Methods

        private static ActionResult ValidateDice(NudgeDie action, RunContext context)
        {
            if (context.StandsOnSeven())
            {
                return ActionResult.Rejected(RejectionReason.CannotNudgeOffSeven);
            }

            DiceRoll roll = context.State.LastRoll ?? throw new InvalidOperationException("A roll is pending but there is no roll.");
            int face = roll.Die(action.DieIndex) + action.Direction;
            return face < 1 || face > DiceRoll.Faces ? ActionResult.Rejected(RejectionReason.NudgeOffTheDie) : ActionResult.Ok;
        }

        #endregion
    }
}
