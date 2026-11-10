using CatsDice.Core.Actions;
using CatsDice.Core.Events;
using CatsDice.Core.State;

namespace CatsDice.Core.Engine.Handlers
{
    /// <summary>Moves one Treat from the chosen Deed back onto the default Deed.</summary>
    internal sealed class UnpledgeTreatHandler : ActionHandler<UnpledgeTreat>
    {
        /// <inheritdoc />
        protected override ActionResult Validate(UnpledgeTreat action, RunContext context)
        {
            ActionResult phase = RequirePhase(context, QuestPhase.Pledging);
            if (!phase.IsValid)
            {
                return phase;
            }

            if (context.Rules.FindDeed(action.Deed) is null)
            {
                return ActionResult.Rejected(RejectionReason.UnknownDeed);
            }

            if (action.Deed == context.Rules.DefaultDeed)
            {
                return ActionResult.Rejected(RejectionReason.TargetIsDefaultDeed);
            }

            return context.State.PledgeOn(action.Deed) > 0
                ? ActionResult.Ok
                : ActionResult.Rejected(RejectionReason.NothingToMove);
        }

        /// <inheritdoc />
        protected override void Apply(UnpledgeTreat action, RunContext context)
        {
            context.State.MovePledge(action.Deed, context.Rules.DefaultDeed, 1);
            context.EmitPledges();
        }
    }
}
