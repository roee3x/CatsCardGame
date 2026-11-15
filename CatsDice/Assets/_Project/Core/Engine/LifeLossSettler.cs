using System;
using System.Linq;
using CatsDice.Core.Events;
using CatsDice.Core.Rules;
using CatsDice.Core.State;

namespace CatsDice.Core.Engine
{
    /// <summary>
    /// Works through the queued life losses after a quest. Bonus lives go first and silently; a pad needs the player's
    /// choice; the last pad offers a borrowed life when the options allow it. When the queue is empty the quest closes.
    /// </summary>
    internal sealed class LifeLossSettler
    {
        #region Fields

        private readonly QuestLifecycle _lifecycle;

        #endregion

        #region Constructors

        public LifeLossSettler(QuestLifecycle lifecycle)
        {
            _lifecycle = lifecycle ?? throw new ArgumentNullException(nameof(lifecycle));
        }

        #endregion

        #region Public Methods

        /// <summary>Settles what can be settled without the player, then either waits for a choice or closes the quest.</summary>
        public void Settle(RunContext context)
        {
            RunState state = context.State;
            while (state.PeekLifeLoss() is LifeLossReason reason)
            {
                if (state.BonusLives > 0)
                {
                    state.DequeueLifeLoss();
                    LoseBonusLife(context, reason);
                    continue;
                }

                if (state.IntactPads > 1)
                {
                    state.Phase = QuestPhase.LifeLoss;
                    context.Emit(new LifeLossPending(reason, state.LivesRemaining));
                    return;
                }

                if (CanBorrow(context))
                {
                    state.Phase = QuestPhase.LastLifeAtStake;
                    context.Emit(new LastLifeAtStake(reason));
                    return;
                }

                GiveUp(context);
                return;
            }

            _lifecycle.EndQuest(context);
        }

        /// <summary>Forfeits the chosen pad for the oldest queued loss, then continues settling.</summary>
        public void Forfeit(RunContext context, Pad pad)
        {
            LifeLossReason reason = context.State.DequeueLifeLoss();
            LosePad(context, pad, reason);
            Settle(context);
        }

        /// <summary>Cancels the oldest queued loss with the borrowed life, then continues settling.</summary>
        public void Borrow(RunContext context)
        {
            RunState state = context.State;
            state.DequeueLifeLoss();
            state.BorrowedLife = true;
            context.Emit(new LifeBorrowed(state.LivesRemaining));
            Settle(context);
        }

        /// <summary>Lets the last pad go and ends the run.</summary>
        public void GiveUp(RunContext context)
        {
            RunState state = context.State;
            LifeLossReason reason = state.DequeueLifeLoss();
            Pad lastPad = state.Pads.Values.First(pad => pad.IsIntact).Pad;
            LosePad(context, lastPad, reason);
            while (state.PeekLifeLoss() != null)
            {
                state.DequeueLifeLoss();
            }

            _lifecycle.EndRun(context, RunEndReason.OutOfLives);
        }

        /// <summary>Whether a borrowed life is available right now.</summary>
        public static bool CanBorrow(RunContext context) => context.Setup.Options.AllowBorrowLife && !context.State.BorrowedLife;

        #endregion

        #region Private Methods

        /// <summary>The hazard that takes the next life: the room's boss on its boss quest, else the next in the life-loss order.</summary>
        private static HazardId HazardFor(RunContext context)
        {
            RunState state = context.State;
            return state.IsBossQuest ? context.Rules.GetRoom(state.Room).Boss : context.Rules.HazardFor(state.LivesLost);
        }

        private static void LoseBonusLife(RunContext context, LifeLossReason reason)
        {
            RunState state = context.State;
            HazardId hazard = HazardFor(context);
            state.BonusLives -= 1;
            state.LivesLost += 1;
            context.Emit(new LifeLost(null, null, hazard, state.LivesRemaining, reason));
        }

        private static void LosePad(RunContext context, Pad pad, LifeLossReason reason)
        {
            RunState state = context.State;
            HazardId hazard = HazardFor(context);
            state.LosePad(pad, hazard);
            state.LivesLost += 1;

            ArtId? lostArt = null;
            ArtDefinition? bound = context.Rules.FindArtOnPad(pad);
            if (bound != null && state.Owns(bound.Id))
            {
                lostArt = bound.Id;
                state.RemoveArt(bound.Id);
                context.Emit(new ArtConsumed(bound.Id, ArtConsumedReason.PadLost));
            }

            context.Emit(new LifeLost(pad, lostArt, hazard, state.LivesRemaining, reason));
        }

        #endregion
    }
}
