using System;
using CatsDice.Core.Actions;
using CatsDice.Core.Events;
using CatsDice.Core.State;

namespace CatsDice.Core.Engine.Handlers
{
    /// <summary>Forfeits the chosen pad for the pending life loss.</summary>
    internal sealed class ForfeitPadHandler : ActionHandler<ForfeitPad>
    {
        private readonly LifeLossSettler _settler;

        public ForfeitPadHandler(LifeLossSettler settler)
        {
            _settler = settler ?? throw new ArgumentNullException(nameof(settler));
        }

        /// <inheritdoc />
        protected override ActionResult Validate(ForfeitPad action, RunContext context)
        {
            ActionResult phase = RequirePhase(context, QuestPhase.LifeLoss);
            if (!phase.IsValid)
            {
                return phase;
            }

            return context.State.IsIntact(action.Pad) ? ActionResult.Ok : ActionResult.Rejected(RejectionReason.PadNotIntact);
        }

        /// <inheritdoc />
        protected override void Apply(ForfeitPad action, RunContext context) => _settler.Forfeit(context, action.Pad);
    }
}
