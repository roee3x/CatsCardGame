using System;
using System.Collections.Generic;
using CatsDice.Core.Events;
using CatsDice.Core.Rules;
using CatsDice.Core.State;
using CatsDice.Services.Async;

namespace CatsDice.Presentation.Run
{
    /// <summary>
    /// Turns each run event into one presentation step for the view, attaches the barks, and keeps the summary of the
    /// quest in progress up to date so the quest summary can be shown from it. Sir Pounce speaks at the rolls and the
    /// setbacks; the Baron speaks when he lends, when he collects, at a boss quest, when he offers a life and when the
    /// run ends.
    /// </summary>
    public sealed class RunEventPresenter : IRunEventVisitor<PresentationStep>
    {
        #region Constants

        /// <summary>A bounty at least this large earns a big-win bark.</summary>
        public const int BigWinBounty = 15;

        private static readonly PresentationStep s_none = _ => Awaitables.Completed();

        private static readonly IReadOnlyDictionary<OpeningResult, BarkMood> s_openingMoods = new Dictionary<OpeningResult, BarkMood>
        {
            [OpeningResult.Won] = BarkMood.RollGood,
            [OpeningResult.Lost] = BarkMood.RollBad,
            [OpeningResult.MarkSet] = BarkMood.MarkSet,
            [OpeningResult.LandedOnFeet] = BarkMood.RollGood,
        };

        private static readonly IReadOnlyDictionary<MarkRollResult, BarkMood> s_markMoods = new Dictionary<MarkRollResult, BarkMood>
        {
            [MarkRollResult.Hit] = BarkMood.RollGood,
            [MarkRollResult.SevenOut] = BarkMood.RollBad,
            [MarkRollResult.Miss] = BarkMood.MarkMiss,
            [MarkRollResult.DoublesHit] = BarkMood.RollGood,
        };

        #endregion

        #region Fields

        private readonly IRunView _view;
        private readonly BarkSelector _barks;
        private readonly List<HazardId> _hazardsSeen = new List<HazardId>();
        private QuestSummaryViewModel _summary = new QuestSummaryViewModel();

        #endregion

        #region Properties

        /// <summary>Every hazard that took a life while this presenter watched, in order.</summary>
        public IReadOnlyList<HazardId> HazardsSeen => _hazardsSeen;

        /// <summary>The summary of the quest in progress or just settled, as far as the events seen so far tell it.</summary>
        public QuestSummaryViewModel Summary => _summary;

        #endregion

        #region Constructors

        /// <summary>Creates the presenter.</summary>
        /// <param name="view">The screen.</param>
        /// <param name="barks">The seeded bark picker.</param>
        public RunEventPresenter(IRunView view, BarkSelector barks)
        {
            _view = view ?? throw new ArgumentNullException(nameof(view));
            _barks = barks ?? throw new ArgumentNullException(nameof(barks));
        }

        #endregion

        #region Public Methods

        /// <summary>
        /// Picks up a run whose earlier events this session did not play: the summary starts from what the state
        /// remembers, so a pending roll read next shows its real total and a quest end shows its outcome.
        /// </summary>
        /// <param name="state">The run as resumed.</param>
        public void Resume(RunState state)
        {
            if (state is null)
            {
                throw new ArgumentNullException(nameof(state));
            }

            _summary = QuestSummaryViewModel.FromState(state);
        }

        /// <inheritdoc />
        public PresentationStep Visit(QuestStarted runEvent)
        {
            _summary = new QuestSummaryViewModel { Quest = runEvent.Quest, Carried = runEvent.CarriedTreats };
            return WithBothBarks(BarkMood.QuestStart, token => _view.PlayQuestStartAsync(runEvent.Quest, runEvent.Loan, runEvent.CarriedTreats, token));
        }

        /// <inheritdoc />
        public PresentationStep Visit(DiceRolled runEvent)
        {
            _summary = _summary with { Total = runEvent.Roll.Total };
            return token => _view.PlayDiceAsync(runEvent.Roll, runEvent.Stage, runEvent.IsReroll, token);
        }

        /// <inheritdoc />
        public PresentationStep Visit(WhiskerNotchFilled runEvent)
        {
            PresentationStep play = token => _view.PlayWhiskerNotchAsync(runEvent.Notches, runEvent.Needed, token);
            return runEvent.IsFull ? WithBark(BarkMood.WhiskerSenseReady, play) : play;
        }

        /// <inheritdoc />
        public PresentationStep Visit(DieNudged runEvent)
        {
            _summary = _summary with { Total = runEvent.After.Total };
            return WithBothBarks(BarkMood.Nudge, token => _view.PlayNudgeAsync(runEvent.DieIndex, runEvent.Direction, runEvent.After, runEvent.NotchesLeft, token));
        }

        /// <inheritdoc />
        public PresentationStep Visit(OpeningResolved runEvent)
        {
            _summary = _summary with { Opening = runEvent.Result, Mark = runEvent.Mark };
            int total = _summary.Total;
            return WithBark(s_openingMoods[runEvent.Result], token => _view.PlayOpeningAsync(runEvent.Result, total, runEvent.Mark, token));
        }

        /// <inheritdoc />
        public PresentationStep Visit(MarkRollResolved runEvent)
        {
            _summary = _summary with { MarkRoll = runEvent.Result, Mark = runEvent.Mark };
            int total = _summary.Total;
            return WithBark(s_markMoods[runEvent.Result], token => _view.PlayMarkRollAsync(runEvent.Result, total, runEvent.Mark, token));
        }

        /// <inheritdoc />
        public PresentationStep Visit(DeedResolved runEvent)
        {
            PresentationStep play = token => _view.PlayDeedAsync(runEvent.Deed, runEvent.Stake, runEvent.Won, runEvent.Bounty, runEvent.Doubled, token);
            return runEvent.Won && runEvent.Bounty >= BigWinBounty ? WithBark(BarkMood.BigWin, play) : play;
        }

        /// <inheritdoc />
        public PresentationStep Visit(QuestResolved runEvent)
        {
            _summary = _summary with { Outcome = runEvent.Outcome, WonByMark = runEvent.WonByMark, Winnings = runEvent.Winnings };
            return token => _view.PlayQuestResolvedAsync(runEvent.Outcome, runEvent.WonByMark, runEvent.Winnings, token);
        }

        /// <inheritdoc />
        public PresentationStep Visit(TributePaid runEvent)
        {
            _summary = _summary with { TributeOwed = runEvent.Owed, TributePaid = runEvent.Paid, Carried = runEvent.Carried };
            BarkMood mood = runEvent.Paid < runEvent.Owed ? BarkMood.TributeShort : BarkMood.TributePaid;
            return WithBothBarks(mood, token => _view.PlayTributeAsync(runEvent.Owed, runEvent.Paid, runEvent.Carried, token));
        }

        /// <inheritdoc />
        public PresentationStep Visit(LifeLost runEvent)
        {
            _summary = _summary with { LifeLost = true, LostArt = runEvent.LostArt, Hazard = runEvent.Hazard };
            _hazardsSeen.Add(runEvent.Hazard);
            return WithBark(BarkMood.LifeLost, token => _view.PlayLifeLostAsync(runEvent.Pad, runEvent.LostArt, runEvent.Hazard, runEvent.LivesRemaining, token));
        }

        /// <inheritdoc />
        public PresentationStep Visit(LifeBorrowed runEvent) => token => _view.PlayLifeBorrowedAsync(runEvent.LivesRemaining, token);

        /// <inheritdoc />
        public PresentationStep Visit(RankReached runEvent) => WithBark(BarkMood.RankUp, token => _view.PlayRankAsync(runEvent.Rank, token));

        /// <inheritdoc />
        public PresentationStep Visit(RoomEntered runEvent) => token => _view.PlayRoomEnteredAsync(runEvent.Room, token);

        /// <inheritdoc />
        public PresentationStep Visit(BossQuestStarted runEvent) =>
            WithBothBarks(BarkMood.BossQuest, token => _view.PlayBossQuestAsync(runEvent.Room, runEvent.Boss, runEvent.Loan, runEvent.Tribute, token));

        /// <inheritdoc />
        public PresentationStep Visit(RoomConquered runEvent)
        {
            _summary = _summary with { RoomConquered = runEvent.Room };
            return WithBothBarks(BarkMood.RoomConquered, token => _view.PlayRoomConqueredAsync(runEvent.Room, runEvent.Boss, token));
        }

        /// <inheritdoc />
        public PresentationStep Visit(ArtBought runEvent) => token => _view.PlayArtAsync(runEvent.Art, ArtMoment.Bought, token);

        /// <inheritdoc />
        public PresentationStep Visit(ArtRefunded runEvent) => token => _view.PlayArtAsync(runEvent.Art, ArtMoment.Refunded, token);

        /// <inheritdoc />
        public PresentationStep Visit(ArtConsumed runEvent) => token => _view.PlayArtAsync(runEvent.Art, ArtMoment.Consumed, token);

        /// <inheritdoc />
        public PresentationStep Visit(RerollUsed runEvent) => WithBark(BarkMood.Reroll, token => _view.PlayArtAsync(runEvent.Art, ArtMoment.Reroll, token));

        /// <inheritdoc />
        public PresentationStep Visit(LastLifeAtStake runEvent) => WithBothBarks(BarkMood.BorrowOffer, s_none);

        /// <inheritdoc />
        public PresentationStep Visit(RunEnded runEvent) => WithBothBarks(BarkMood.RunEnd, s_none);

        /// <inheritdoc />
        public PresentationStep Visit(ActionRejected runEvent) => s_none;

        /// <inheritdoc />
        public PresentationStep Visit(PledgesChanged runEvent) => s_none;

        /// <inheritdoc />
        public PresentationStep Visit(QuickPlanApplied runEvent) => s_none;

        /// <inheritdoc />
        public PresentationStep Visit(LifeLossPending runEvent) => s_none;

        /// <inheritdoc />
        public PresentationStep Visit(QuestEnded runEvent) => s_none;

        #endregion

        #region Private Methods

        private PresentationStep WithBark(BarkMood mood, PresentationStep play)
        {
            string key = _barks.Next(BarkSpeaker.Pounce, mood);
            return token =>
            {
                _view.ShowBark(BarkSpeaker.Pounce, mood, key);
                return play(token);
            };
        }

        private PresentationStep WithBothBarks(BarkMood mood, PresentationStep play)
        {
            string pounce = _barks.Next(BarkSpeaker.Pounce, mood);
            string baron = _barks.Next(BarkSpeaker.Baron, mood);
            return token =>
            {
                _view.ShowBark(BarkSpeaker.Pounce, mood, pounce);
                _view.ShowBark(BarkSpeaker.Baron, mood, baron);
                return play(token);
            };
        }

        #endregion
    }
}
