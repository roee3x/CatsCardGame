using CatsDice.Core.Actions;
using CatsDice.Core.Events;
using CatsDice.Core.State;

namespace CatsDice.Core.Engine.Handlers
{
    /// <summary>Moves one Treat from the default Deed onto the chosen Deed.</summary>
    internal sealed class PledgeTreatHandler : ActionHandler<PledgeTreat>
    {
        /// <inheritdoc />
        protected override ActionResult Validate(PledgeTreat action, RunContext context)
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

            return context.State.PledgeOn(context.Rules.DefaultDeed) > 0
                ? ActionResult.Ok
                : ActionResult.Rejected(RejectionReason.NothingToMove);
        }

        /// <inheritdoc />
        protected override void Apply(PledgeTreat action, RunContext context)
        {
            context.State.MovePledge(context.Rules.DefaultDeed, action.Deed, 1);
            context.EmitPledges();
        }
    }
}
