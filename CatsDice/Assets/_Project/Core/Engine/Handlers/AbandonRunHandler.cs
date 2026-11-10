using System;
using CatsDice.Core.Actions;
using CatsDice.Core.Events;
using CatsDice.Core.State;

namespace CatsDice.Core.Engine.Handlers
{
    /// <summary>Ends the run from any phase but an already ended one.</summary>
    internal sealed class AbandonRunHandler : ActionHandler<AbandonRun>
    {
        private readonly QuestLifecycle _lifecycle;

        public AbandonRunHandler(QuestLifecycle lifecycle)
        {
            _lifecycle = lifecycle ?? throw new ArgumentNullException(nameof(lifecycle));
        }

        /// <inheritdoc />
        protected override ActionResult Validate(AbandonRun action, RunContext context) =>
            context.State.Phase == QuestPhase.RunEnded ? ActionResult.Rejected(RejectionReason.RunEnded) : ActionResult.Ok;

        /// <inheritdoc />
        protected override void Apply(AbandonRun action, RunContext context) => _lifecycle.EndRun(context, RunEndReason.Abandoned);
    }
}
