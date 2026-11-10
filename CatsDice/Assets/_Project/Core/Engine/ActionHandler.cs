using System;
using CatsDice.Core.Actions;
using CatsDice.Core.Events;
using CatsDice.Core.State;

namespace CatsDice.Core.Engine
{
    /// <summary>Typed base for handlers: casts once and offers the phase check every handler starts with.</summary>
    /// <typeparam name="TAction">The action type handled.</typeparam>
    internal abstract class ActionHandler<TAction> : IActionHandler
        where TAction : IRunAction
    {
        /// <inheritdoc />
        public Type ActionType => typeof(TAction);

        /// <inheritdoc />
        ActionResult IActionHandler.Validate(IRunAction action, RunContext context) => Validate((TAction)action, context);

        /// <inheritdoc />
        void IActionHandler.Apply(IRunAction action, RunContext context) => Apply((TAction)action, context);

        /// <summary>Checks the action against the current state without changing anything.</summary>
        protected abstract ActionResult Validate(TAction action, RunContext context);

        /// <summary>Applies a validated action.</summary>
        protected abstract void Apply(TAction action, RunContext context);

        /// <summary>Refuses the action once the run has ended.</summary>
        protected static ActionResult RequireNotEnded(RunContext context) =>
            context.State.Phase == QuestPhase.RunEnded ? ActionResult.Rejected(RejectionReason.RunEnded) : ActionResult.Ok;

        /// <summary>Refuses the action unless the run is in the given phase.</summary>
        protected static ActionResult RequirePhase(RunContext context, QuestPhase phase)
        {
            ActionResult alive = RequireNotEnded(context);
            if (!alive.IsValid)
            {
                return alive;
            }

            return context.State.Phase == phase ? ActionResult.Ok : ActionResult.Rejected(RejectionReason.WrongPhase);
        }

        /// <summary>Refuses the action unless the run is in one of the two given phases.</summary>
        protected static ActionResult RequirePhase(RunContext context, QuestPhase first, QuestPhase second)
        {
            ActionResult alive = RequireNotEnded(context);
            if (!alive.IsValid)
            {
                return alive;
            }

            QuestPhase phase = context.State.Phase;
            return phase == first || phase == second ? ActionResult.Ok : ActionResult.Rejected(RejectionReason.WrongPhase);
        }
    }
}
