using System;
using System.Collections.Generic;
using System.Threading;
using CatsDice.Core.Events;
using CatsDice.Core.Rules;
using CatsDice.Core.State;
using CatsDice.Services.Async;
using UnityEngine;

namespace CatsDice.Presentation.Run
{
    /// <summary>
    /// Turns each run event into one presentation step for the view, attaches the barks, and remembers what the
    /// current quest did so the quest summary can be shown from it. Sir Pounce speaks at the rolls and the setbacks;
    /// the Baron speaks when the tribute is collected and when the run ends.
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
        };

        private static readonly IReadOnlyDictionary<OpeningResult, QuestCause> s_openingCauses = new Dictionary<OpeningResult, QuestCause>
        {
            [OpeningResult.Won] = QuestCause.OpeningWon,
            [OpeningResult.Lost] = QuestCause.OpeningLost,
            [OpeningResult.MarkSet] = QuestCause.MarkSet,
            [OpeningResult.LandedOnFeet] = QuestCause.LandedOnFeet,
        };

        private static readonly IReadOnlyDictionary<MarkRollResult, QuestCause> s_markCauses = new Dictionary<MarkRollResult, QuestCause>
        {
            [MarkRollResult.Hit] = QuestCause.MarkHit,
            [MarkRollResult.SevenOut] = QuestCause.SevenOut,
            [MarkRollResult.Miss] = QuestCause.MarkMiss,
        };

        #endregion

        #region Fields

        private readonly IRunView _view;
        private readonly BarkSelector _barks;
        private readonly List<HazardId> _hazardsSeen = new List<HazardId>();
        private int _quest;
        private QuestOutcome? _outcome;
        private QuestCause? _cause;
        private int _total;
        private int? _mark;
        private bool _wonByMark;
        private int _winnings;
        private int _owed;
        private int _paid;
        private int _carried;
        private bool _lifeLost;
        private ArtId? _lostArt;
        private HazardId? _hazard;

        #endregion

        #region Properties

        /// <summary>Every hazard that took a life while this presenter watched, in order.</summary>
        public IReadOnlyList<HazardId> HazardsSeen => _hazardsSeen;

        /// <summary>Whether a quest has been seen, so <see cref="Summary"/> describes one.</summary>
        public bool HasSummary => _quest != 0;

        /// <summary>The summary of the quest in progress or just settled.</summary>
        public QuestSummaryViewModel Summary => new QuestSummaryViewModel
        {
            Quest = _quest,
            Outcome = _outcome,
            Cause = _cause,
            Total = _total,
            Mark = _mark,
            WonByMark = _wonByMark,
            Winnings = _winnings,
            TributeOwed = _owed,
            TributePaid = _paid,
            Carried = _carried,
            LifeLost = _lifeLost,
            LostArt = _lostArt,
            Hazard = _hazard,
        };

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

        /// <inheritdoc />
        public PresentationStep Visit(QuestStarted runEvent)
        {
            _quest = runEvent.Quest;
            _outcome = null;
            _cause = null;
            _total = 0;
            _mark = null;
            _wonByMark = false;
            _winnings = 0;
            _owed = 0;
            _paid = 0;
            _carried = runEvent.CarriedTreats;
            _lifeLost = false;
            _lostArt = null;
            _hazard = null;
            return WithBark(BarkMood.QuestStart, token => _view.PlayQuestStartAsync(runEvent.Quest, runEvent.Loan, runEvent.CarriedTreats, token));
        }

        /// <inheritdoc />
        public PresentationStep Visit(DiceRolled runEvent)
        {
            _total = runEvent.Roll.Total;
            return token => _view.PlayDiceAsync(runEvent.Roll, runEvent.Stage, runEvent.IsReroll, token);
        }

        /// <inheritdoc />
        public PresentationStep Visit(OpeningResolved runEvent)
        {
            _cause = s_openingCauses[runEvent.Result];
            _mark = runEvent.Mark;
            int total = _total;
            return WithBark(s_openingMoods[runEvent.Result], token => _view.PlayOpeningAsync(runEvent.Result, total, runEvent.Mark, token));
        }

        /// <inheritdoc />
        public PresentationStep Visit(MarkRollResolved runEvent)
        {
            _cause = s_markCauses[runEvent.Result];
            _mark = runEvent.Mark;
            int total = _total;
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
            _outcome = runEvent.Outcome;
            _wonByMark = runEvent.WonByMark;
            _winnings = runEvent.Winnings;
            return token => _view.PlayQuestResolvedAsync(runEvent.Outcome, runEvent.WonByMark, runEvent.Winnings, token);
        }

        /// <inheritdoc />
        public PresentationStep Visit(TributePaid runEvent)
        {
            _owed = runEvent.Owed;
            _paid = runEvent.Paid;
            _carried = runEvent.Carried;
            BarkMood mood = runEvent.Paid < runEvent.Owed ? BarkMood.TributeShort : BarkMood.TributePaid;
            return WithBothBarks(mood, token => _view.PlayTributeAsync(runEvent.Owed, runEvent.Paid, runEvent.Carried, token));
        }

        /// <inheritdoc />
        public PresentationStep Visit(LifeLost runEvent)
        {
            _lifeLost = true;
            _lostArt = runEvent.LostArt;
            _hazard = runEvent.Hazard;
            _hazardsSeen.Add(runEvent.Hazard);
            return WithBark(BarkMood.LifeLost, token => _view.PlayLifeLostAsync(runEvent.Pad, runEvent.LostArt, runEvent.Hazard, runEvent.LivesRemaining, token));
        }

        /// <inheritdoc />
        public PresentationStep Visit(LifeBorrowed runEvent) => token => _view.PlayLifeBorrowedAsync(runEvent.LivesRemaining, token);

        /// <inheritdoc />
        public PresentationStep Visit(RankReached runEvent) => WithBark(BarkMood.RankUp, token => _view.PlayRankAsync(runEvent.Rank, token));

        /// <inheritdoc />
        public PresentationStep Visit(ArtBought runEvent) => token => _view.PlayArtAsync(runEvent.Art, ArtMoment.Bought, token);

        /// <inheritdoc />
        public PresentationStep Visit(ArtRefunded runEvent) => token => _view.PlayArtAsync(runEvent.Art, ArtMoment.Refunded, token);

        /// <inheritdoc />
        public PresentationStep Visit(ArtConsumed runEvent) => token => _view.PlayArtAsync(runEvent.Art, ArtMoment.Consumed, token);

        /// <inheritdoc />
        public PresentationStep Visit(RerollUsed runEvent) => WithBark(BarkMood.Reroll, token => _view.PlayArtAsync(runEvent.Art, ArtMoment.Reroll, token));

        /// <inheritdoc />
        public PresentationStep Visit(LastLifeAtStake runEvent) => WithBark(BarkMood.BorrowOffer, s_none);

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
                _view.ShowBark(BarkSpeaker.Pounce, key);
                return play(token);
            };
        }

        private PresentationStep WithBothBarks(BarkMood mood, PresentationStep play)
        {
            string pounce = _barks.Next(BarkSpeaker.Pounce, mood);
            string baron = _barks.Next(BarkSpeaker.Baron, mood);
            return token =>
            {
                _view.ShowBark(BarkSpeaker.Pounce, pounce);
                _view.ShowBark(BarkSpeaker.Baron, baron);
                return play(token);
            };
        }

        #endregion
    }
}
