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
    /// Turns each engine event into the step the view plays for it, picks the bark that goes with it, gathers the quest
    /// summary and remembers the hazards met. One instance per run; it is the only place that knows which event means what.
    /// </summary>
    public sealed class RunEventPresenter : IRunEventVisitor<PresentationStep>
    {
        #region Constants

        /// <summary>A bounty this large earns a "big win" bark.</summary>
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

        #endregion

        #region Fields

        private readonly IRunView _view;
        private readonly BarkSelector _barks;
        private readonly List<HazardId> _hazardsSeen = new List<HazardId>();
        private int _quest;
        private QuestOutcome? _outcome;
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

        /// <summary>Every hazard met since this presenter was created.</summary>
        public IReadOnlyList<HazardId> HazardsSeen => _hazardsSeen;

        /// <summary>True once this presenter has seen a quest start or end; false right after a resume.</summary>
        public bool HasSummary => _quest != 0;

        /// <summary>The quest in progress or just ended, from its events.</summary>
        public QuestSummaryViewModel Summary => new QuestSummaryViewModel
        {
            Quest = _quest,
            Outcome = _outcome,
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

        /// <summary>Creates the presenter for a run.</summary>
        /// <param name="view">What draws the run.</param>
        /// <param name="barks">The run's bark selector.</param>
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
        public PresentationStep Visit(DiceRolled runEvent) => token => _view.PlayDiceAsync(runEvent.Roll, runEvent.Stage, runEvent.IsReroll, token);

        /// <inheritdoc />
        public PresentationStep Visit(OpeningResolved runEvent) =>
            WithBark(s_openingMoods[runEvent.Result], token => _view.PlayOpeningAsync(runEvent.Result, runEvent.Mark, token));

        /// <inheritdoc />
        public PresentationStep Visit(MarkRollResolved runEvent) =>
            WithBark(s_markMoods[runEvent.Result], token => _view.PlayMarkRollAsync(runEvent.Result, runEvent.Mark, token));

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
            return WithBark(mood, token => _view.PlayTributeAsync(runEvent.Owed, runEvent.Paid, runEvent.Carried, token));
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
        public PresentationStep Visit(RunEnded runEvent) => WithBark(BarkMood.RunEnd, s_none);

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

        /// <summary>Picks the bark now, so the order is deterministic, and shows it when the step plays.</summary>
        private PresentationStep WithBark(BarkMood mood, PresentationStep play)
        {
            string key = _barks.Next(mood);
            return token =>
            {
                _view.ShowBark(key);
                return play(token);
            };
        }

        #endregion
    }
}
