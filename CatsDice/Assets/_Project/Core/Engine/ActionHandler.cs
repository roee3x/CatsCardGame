using System;
using System.Linq;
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

        /// <summary>Refuses the action unless the run is in one of the given phases.</summary>
        protected static ActionResult RequirePhase(RunContext context, params QuestPhase[] phases)
        {
            if (context.State.Phase == QuestPhase.RunEnded)
            {
                return ActionResult.Rejected(RejectionReason.RunEnded);
            }

            return phases.Contains(context.State.Phase) ? ActionResult.Ok : ActionResult.Rejected(RejectionReason.WrongPhase);
        }
    }
}
