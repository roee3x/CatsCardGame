using System;
using System.Collections.Generic;
using System.Linq;
using CatsDice.Core.Events;
using CatsDice.Core.Rules;
using CatsDice.Core.State;

namespace CatsDice.Core.Engine
{
    /// <summary>
    /// Settles a quest once the dice have decided it: pays the Deeds, applies Zoomies, conquers the room on a won boss
    /// quest, pays the Baron, applies Curiosity, queues any life losses and hands over to the <see cref="LifeLossSettler"/>.
    /// </summary>
    internal sealed class QuestResolver
    {
        #region Fields

        private readonly PayoutCalculator _payouts;
        private readonly TributeResolver _tribute;
        private readonly LifeLossSettler _lifeLoss;

        #endregion

        #region Constructors

        public QuestResolver(PayoutCalculator payouts, TributeResolver tribute, LifeLossSettler lifeLoss)
        {
            _payouts = payouts ?? throw new ArgumentNullException(nameof(payouts));
            _tribute = tribute ?? throw new ArgumentNullException(nameof(tribute));
            _lifeLoss = lifeLoss ?? throw new ArgumentNullException(nameof(lifeLoss));
        }

        #endregion

        #region Public Methods

        /// <summary>Settles the quest.</summary>
        /// <param name="context">The run.</param>
        /// <param name="outcome">Won or lost.</param>
        /// <param name="wonByMark">Whether the win came from hitting the Mark.</param>
        public void Resolve(RunContext context, QuestOutcome outcome, bool wonByMark)
        {
            RunState state = context.State;
            DiceRoll openingRoll = state.OpeningRoll ?? throw new InvalidOperationException("A quest cannot be settled before its opening roll.");
            state.LastOutcome = outcome;

            int winnings = CollectWinnings(context, new QuestResult(outcome, wonByMark, openingRoll));
            state.LastWinnings = winnings;
            context.Emit(new QuestResolved(outcome, wonByMark, winnings));
            if (outcome == QuestOutcome.Won && state.IsBossQuest)
            {
                ConquerRoom(context);
            }

            PayTribute(context, winnings, outcome);
            _lifeLoss.Settle(context);
        }

        #endregion

        #region Private Methods

        private static void ConquerRoom(RunContext context)
        {
            RunState state = context.State;
            RoomDefinition room = context.Rules.GetRoom(state.Room);
            state.ConquerRoom(room.Id);
            context.Emit(new RoomConquered(room.Id, room.Boss, state.Quest));
        }

        private int CollectWinnings(RunContext context, QuestResult result)
        {
            RunState state = context.State;
            IReadOnlyList<DeedResolved> payouts = _payouts.Calculate(state.Pledges, context.Rules, result);

            ArtDefinition? zoomies = context.Rules.FindArtWithEffect(ArtEffect.DoubleBestBounty);
            if (zoomies != null && state.Owns(zoomies.Id) && payouts.Any(payout => payout.Won))
            {
                payouts = _payouts.DoubleBestBounty(payouts);
                state.RemoveArt(zoomies.Id);
                context.Emit(new ArtConsumed(zoomies.Id, ArtConsumedReason.DoubledBounty));
            }

            foreach (DeedResolved payout in payouts)
            {
                context.Emit(payout);
            }

            return payouts.Sum(payout => payout.Collected);
        }

        private void PayTribute(RunContext context, int winnings, QuestOutcome outcome)
        {
            RunState state = context.State;
            ArtDefinition? curiosity = context.Rules.FindArtWithEffect(ArtEffect.CuriosityTribute);
            bool curiosityHeld = curiosity != null && state.Owns(curiosity.Id);

            TributePaid tribute = _tribute.Settle(state.Terms, winnings, context.Effective, curiosityHeld, outcome);
            state.CarriedTreats = tribute.Carried;
            context.Emit(tribute);

            if (curiosity != null && curiosityHeld)
            {
                state.RemoveArt(curiosity.Id);
                context.Emit(new ArtConsumed(curiosity.Id, ArtConsumedReason.Curiosity));
            }

            if (tribute.Shortfall > 0)
            {
                state.EnqueueLifeLoss(LifeLossReason.Shortfall);
            }

            if (curiosityHeld && outcome == QuestOutcome.Lost && context.Rules.CuriosityLossCostsExtraLife)
            {
                state.EnqueueLifeLoss(LifeLossReason.Curiosity);
            }
        }

        #endregion
    }
}
