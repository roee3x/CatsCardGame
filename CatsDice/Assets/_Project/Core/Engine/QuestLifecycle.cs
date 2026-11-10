using System;
using CatsDice.Core.Events;
using CatsDice.Core.Rules;
using CatsDice.Core.State;

namespace CatsDice.Core.Engine
{
    /// <summary>Starts quests, closes quests and ends runs. The only place the quest number and the rank move.</summary>
    internal sealed class QuestLifecycle
    {
        #region Fields

        private readonly RankTable _ranks;

        #endregion

        #region Constructors

        public QuestLifecycle(RankTable ranks)
        {
            _ranks = ranks ?? throw new ArgumentNullException(nameof(ranks));
        }

        #endregion

        #region Public Methods

        /// <summary>Opens the next quest: takes the loan, puts every Treat on the default Deed, awards a new rank if due.</summary>
        public void StartQuest(RunContext context)
        {
            RunState state = context.State;
            state.Quest += 1;
            state.SpentOnArts = 0;
            state.LockPurchases();
            state.ResetPledges(context.Rules.DefaultDeed, state.Treats);
            state.Mark = null;
            state.OpeningRoll = null;
            state.LastRoll = null;
            state.LastOutcome = null;
            state.LastWinnings = 0;
            state.Phase = QuestPhase.Pledging;
            context.Emit(new QuestStarted(state.Quest, state.Loan, state.CarriedTreats));

            RankId rank = _ranks.RankFor(state.Quest);
            if (state.Quest == 1 || rank != state.Rank)
            {
                state.Rank = rank;
                context.Emit(new RankReached(rank, state.Quest));
            }
        }

        /// <summary>Closes a fully settled quest and waits for the player to continue.</summary>
        public void EndQuest(RunContext context)
        {
            RunState state = context.State;
            state.Phase = QuestPhase.QuestEnd;
            context.Emit(new QuestEnded(state.Quest, state.CarriedTreats, state.LivesRemaining));
        }

        /// <summary>Ends the run and writes its summary.</summary>
        public void EndRun(RunContext context, RunEndReason reason)
        {
            RunState state = context.State;
            var summary = new RunSummary(context.Setup.Cat.Id, context.Setup.Seed, state.Quest, state.Rank, reason)
            {
                LivesLost = state.LivesLost,
                TreatsCarried = state.CarriedTreats,
                BorrowedLife = state.BorrowedLife,
            };
            state.Summary = summary;
            state.Phase = QuestPhase.RunEnded;
            context.Emit(new RunEnded(summary));
        }

        #endregion
    }
}
