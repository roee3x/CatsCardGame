using CatsDice.Core.Actions;
using CatsDice.Core.Events;
using CatsDice.Core.Rules;
using CatsDice.Core.State;

namespace CatsDice.Core.Engine.Handlers
{
    /// <summary>Buys an Art with Treats taken from the default Deed. One of each at a time; a lost pad closes its Art.</summary>
    internal sealed class BuyArtHandler : ActionHandler<BuyArt>
    {
        /// <inheritdoc />
        protected override ActionResult Validate(BuyArt action, RunContext context)
        {
            ActionResult phase = RequirePhase(context, QuestPhase.Pledging);
            if (!phase.IsValid)
            {
                return phase;
            }

            ArtDefinition? art = context.Rules.FindArt(action.Art);
            if (art is null)
            {
                return ActionResult.Rejected(RejectionReason.UnknownArt);
            }

            if (!context.State.IsIntact(art.Pad))
            {
                return ActionResult.Rejected(RejectionReason.PadLost);
            }

            if (context.State.Owns(art.Id))
            {
                return ActionResult.Rejected(RejectionReason.ArtAlreadyOwned);
            }

            return context.State.PledgeOn(context.Rules.DefaultDeed) >= art.Cost
                ? ActionResult.Ok
                : ActionResult.Rejected(RejectionReason.NotEnoughTreats);
        }

        /// <inheritdoc />
        protected override void Apply(BuyArt action, RunContext context)
        {
            ArtDefinition art = context.Rules.GetArt(action.Art);
            DeedId defaultDeed = context.Rules.DefaultDeed;
            context.State.SetPledge(defaultDeed, context.State.PledgeOn(defaultDeed) - art.Cost);
            context.State.AddArt(art.Id, art.Cost);
            context.Emit(new ArtBought(art.Id, art.Cost));
            context.EmitPledges();
        }
    }
}
