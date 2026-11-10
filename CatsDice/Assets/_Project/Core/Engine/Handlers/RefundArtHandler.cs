using System.Linq;
using CatsDice.Core.Actions;
using CatsDice.Core.Events;
using CatsDice.Core.Rules;
using CatsDice.Core.State;

namespace CatsDice.Core.Engine.Handlers
{
    /// <summary>Returns an Art bought this quest and puts its cost back on the default Deed.</summary>
    internal sealed class RefundArtHandler : ActionHandler<RefundArt>
    {
        /// <inheritdoc />
        protected override ActionResult Validate(RefundArt action, RunContext context)
        {
            ActionResult phase = RequirePhase(context, QuestPhase.Pledging);
            if (!phase.IsValid)
            {
                return phase;
            }

            if (context.Rules.FindArt(action.Art) is null)
            {
                return ActionResult.Rejected(RejectionReason.UnknownArt);
            }

            if (!context.State.Owns(action.Art))
            {
                return ActionResult.Rejected(RejectionReason.ArtNotOwned);
            }

            return context.State.ArtsBoughtThisQuest.Contains(action.Art)
                ? ActionResult.Ok
                : ActionResult.Rejected(RejectionReason.ArtNotBoughtThisQuest);
        }

        /// <inheritdoc />
        protected override void Apply(RefundArt action, RunContext context)
        {
            ArtDefinition art = context.Rules.GetArt(action.Art);
            DeedId defaultDeed = context.Rules.DefaultDeed;
            context.State.RefundArt(art.Id, art.Cost);
            context.State.SetPledge(defaultDeed, context.State.PledgeOn(defaultDeed) + art.Cost);
            context.Emit(new ArtRefunded(art.Id, art.Cost));
            context.EmitPledges();
        }
    }
}
