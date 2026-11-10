using System;
using CatsDice.Core.Actions;
using CatsDice.Core.Events;
using CatsDice.Core.State;

namespace CatsDice.Core.Engine.Handlers
{
    /// <summary>Keeps the last pad by borrowing a life.</summary>
    internal sealed class BorrowLifeHandler : ActionHandler<BorrowLife>
    {
        private readonly LifeLossSettler _settler;

        public BorrowLifeHandler(LifeLossSettler settler)
        {
            _settler = settler ?? throw new ArgumentNullException(nameof(settler));
        }

        /// <inheritdoc />
        protected override ActionResult Validate(BorrowLife action, RunContext context)
        {
            ActionResult phase = RequirePhase(context, QuestPhase.LastLifeAtStake);
            if (!phase.IsValid)
            {
                return phase;
            }

            return LifeLossSettler.CanBorrow(context) ? ActionResult.Ok : ActionResult.Rejected(RejectionReason.CannotBorrow);
        }

        /// <inheritdoc />
        protected override void Apply(BorrowLife action, RunContext context) => _settler.Borrow(context);
    }
}
