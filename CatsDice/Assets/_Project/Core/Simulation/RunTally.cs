using System;
using System.Collections.Generic;
using CatsDice.Core.Events;
using CatsDice.Core.State;

namespace CatsDice.Core.Simulation
{
    /// <summary>Counts what a run's events say about it, for a <see cref="RunRecord"/>. Each visit returns whether the event was counted.</summary>
    internal sealed class RunTally : IRunEventVisitor<bool>
    {
        #region Fields

        private int _questsPlayed;
        private int _questsLost;
        private int _livesLost;
        private int _livesLostOnWonQuests;
        private int _artsBought;
        private int _peakCarried;
        private int _roomsConquered;
        private int _nudges;
        private QuestOutcome? _outcome;

        #endregion

        #region Public Methods

        /// <summary>Counts a batch of events in order.</summary>
        /// <param name="events">The events one action produced.</param>
        public void Count(IReadOnlyList<IRunEvent> events)
        {
            if (events is null)
            {
                throw new ArgumentNullException(nameof(events));
            }

            foreach (IRunEvent runEvent in events)
            {
                runEvent.Accept(this);
            }
        }

        /// <summary>The record so far.</summary>
        /// <param name="score">The quest the run reached.</param>
        /// <returns>The record.</returns>
        public RunRecord ToRecord(int score) => new RunRecord(score)
        {
            QuestsPlayed = _questsPlayed,
            QuestsLost = _questsLost,
            LivesLost = _livesLost,
            LivesLostOnWonQuests = _livesLostOnWonQuests,
            ArtsBought = _artsBought,
            PeakCarried = _peakCarried,
            RoomsConquered = _roomsConquered,
            Nudges = _nudges,
        };

        /// <inheritdoc />
        public bool Visit(QuestStarted runEvent)
        {
            _questsPlayed += 1;
            _outcome = null;
            return true;
        }

        /// <inheritdoc />
        public bool Visit(QuestResolved runEvent)
        {
            _outcome = runEvent.Outcome;
            if (runEvent.Outcome == QuestOutcome.Lost)
            {
                _questsLost += 1;
            }

            return true;
        }

        /// <inheritdoc />
        public bool Visit(TributePaid runEvent)
        {
            _peakCarried = Math.Max(_peakCarried, runEvent.Carried);
            return true;
        }

        /// <inheritdoc />
        public bool Visit(LifeLost runEvent)
        {
            _livesLost += 1;
            if (runEvent.Reason == LifeLossReason.Shortfall && _outcome == QuestOutcome.Won)
            {
                _livesLostOnWonQuests += 1;
            }

            return true;
        }

        /// <inheritdoc />
        public bool Visit(ArtBought runEvent)
        {
            _artsBought += 1;
            return true;
        }

        /// <inheritdoc />
        public bool Visit(ArtRefunded runEvent)
        {
            _artsBought -= 1;
            return true;
        }

        /// <inheritdoc />
        public bool Visit(RoomConquered runEvent)
        {
            _roomsConquered += 1;
            return true;
        }

        /// <inheritdoc />
        public bool Visit(DieNudged runEvent)
        {
            _nudges += 1;
            return true;
        }

        /// <inheritdoc />
        public bool Visit(ActionRejected runEvent) => false;

        /// <inheritdoc />
        public bool Visit(ArtConsumed runEvent) => false;

        /// <inheritdoc />
        public bool Visit(BossQuestStarted runEvent) => false;

        /// <inheritdoc />
        public bool Visit(DeedResolved runEvent) => false;

        /// <inheritdoc />
        public bool Visit(DiceRolled runEvent) => false;

        /// <inheritdoc />
        public bool Visit(LastLifeAtStake runEvent) => false;

        /// <inheritdoc />
        public bool Visit(LifeBorrowed runEvent) => false;

        /// <inheritdoc />
        public bool Visit(LifeLossPending runEvent) => false;

        /// <inheritdoc />
        public bool Visit(MarkRollResolved runEvent) => false;

        /// <inheritdoc />
        public bool Visit(OpeningResolved runEvent) => false;

        /// <inheritdoc />
        public bool Visit(PledgesChanged runEvent) => false;

        /// <inheritdoc />
        public bool Visit(QuestEnded runEvent) => false;

        /// <inheritdoc />
        public bool Visit(QuickPlanApplied runEvent) => false;

        /// <inheritdoc />
        public bool Visit(RankReached runEvent) => false;

        /// <inheritdoc />
        public bool Visit(RerollUsed runEvent) => false;

        /// <inheritdoc />
        public bool Visit(RoomEntered runEvent) => false;

        /// <inheritdoc />
        public bool Visit(RunEnded runEvent) => false;

        /// <inheritdoc />
        public bool Visit(WhiskerNotchFilled runEvent) => false;

        #endregion
    }
}
