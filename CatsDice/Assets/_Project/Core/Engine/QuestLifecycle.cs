using System;
using CatsDice.Core.Events;
using CatsDice.Core.Rules;
using CatsDice.Core.State;

namespace CatsDice.Core.Engine
{
    /// <summary>Starts quests, closes quests and ends runs. The only place the quest number, the room and the rank move.</summary>
    internal sealed class QuestLifecycle
    {
        #region Fields

        private readonly RankTable _ranks;
        private readonly RoomTable _rooms;
        private readonly RoomRulesTable _roomRules;

        #endregion

        #region Constructors

        public QuestLifecycle(RankTable ranks, RoomTable rooms, RoomRulesTable roomRules)
        {
            _ranks = ranks ?? throw new ArgumentNullException(nameof(ranks));
            _rooms = rooms ?? throw new ArgumentNullException(nameof(rooms));
            _roomRules = roomRules ?? throw new ArgumentNullException(nameof(roomRules));
        }

        #endregion

        #region Public Methods

        /// <summary>
        /// Opens the next quest: places it in the House, switches to the room's rules, takes the Baron's loan, puts every
        /// Treat on the default Deed and awards a new rank if due.
        /// </summary>
        public void StartQuest(RunContext context)
        {
            RunState state = context.State;
            state.Quest += 1;
            RoomStage stage = _rooms.StageFor(state.Quest);
            bool entered = state.Quest == 1 || stage.Room.Id != state.Room;
            context.Effective = _roomRules.For(stage.Room.Id);
            state.Room = stage.Room.Id;
            state.IsBossQuest = stage.IsBossQuest;
            state.Terms = QuestTerms.For(state.Quest, context.Effective, stage.IsBossQuest);
            OpenQuest(context);
            AnnounceStage(context, stage, entered);
            AwardRank(context);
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
                RoomsConquered = state.RoomsConquered,
                RoomReached = state.Room,
            };
            state.Summary = summary;
            state.Phase = QuestPhase.RunEnded;
            context.Emit(new RunEnded(summary));
        }

        #endregion

        #region Private Methods

        private static void OpenQuest(RunContext context)
        {
            RunState state = context.State;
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
        }

        private static void AnnounceStage(RunContext context, RoomStage stage, bool entered)
        {
            RunState state = context.State;
            if (entered)
            {
                int lastQuest = state.Quest + stage.Room.Length - stage.QuestInRoom;
                context.Emit(new RoomEntered(stage.Room.Id, state.Quest, lastQuest));
            }

            if (stage.IsBossQuest)
            {
                int tribute = state.Terms.Tribute(context.Rules.TributeMultiplier, context.Effective.ExtraTributePerQuest);
                context.Emit(new BossQuestStarted(stage.Room.Id, stage.Room.Boss, state.Quest, state.Loan, tribute));
            }
        }

        private void AwardRank(RunContext context)
        {
            RunState state = context.State;
            RankId rank = _ranks.RankFor(state.Quest);
            if (state.Quest == 1 || rank != state.Rank)
            {
                state.Rank = rank;
                context.Emit(new RankReached(rank, state.Quest));
            }
        }

        #endregion
    }
}
