using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using CatsDice.Core.Engine;
using CatsDice.Core.Events;
using CatsDice.Core.Rules;
using CatsDice.Core.State;
using CatsDice.Data.Localization;
using CatsDice.Presentation.Run;
using UnityEngine;
using UnityEngine.UIElements;
using VContainer;

namespace CatsDice.Presentation.UI
{
    /// <summary>
    /// The run on screen, drawn with UI Toolkit: HUD, the quest's ledger, a prompt for the phase, dice with a verdict
    /// under them, Deed tray, Arts, Quick Plans and the overlays a quest asks for. Sir Pounce and the Baron each have a
    /// speech bubble. The presenter drives it through <see cref="IRunView"/>; what the player does leaves as events.
    /// Grayboxed: text and flat boxes, no sprites or sound yet.
    /// </summary>
    [RequireComponent(typeof(UIDocument))]
    public sealed class RunScreen : MonoBehaviour, IRunView
    {
        #region Constants

        private const float TumbleSeconds = 0.06f;
        private const int TumbleFrames = 6;
        private const float ReadSeconds = 0.6f;
        private const float VerdictSeconds = 1.1f;
        private const float BeatSeconds = 0.35f;
        private const long BarkMilliseconds = 4000;
        private const long ToastMilliseconds = 1600;
        private const int FacesOnADie = 6;
        private const string ListSeparator = " / ";

        private const string HiddenClass = "hidden";
        private const string InvisibleClass = "invisible";
        private const string CardClass = "card";
        private const string CardDefaultClass = "card-default";
        private const string CardNameClass = "card-name";
        private const string CardTagClass = "card-tag";
        private const string CardCountClass = "card-count";
        private const string CardDescClass = "card-desc";
        private const string CardOwnedClass = "card-owned";
        private const string CardRefundableClass = "card-refundable";
        private const string CardLostClass = "card-lost";
        private const string CardHitClass = "card-hit";
        private const string CardMissClass = "card-miss";
        private const string PadClass = "pad";
        private const string PadLostClass = "pad-lost";
        private const string PadOptionClass = "pad-option";
        private const string PlanClass = "plan";
        private const string SecondaryClass = "secondary";
        private const string RecommendedClass = "recommended";
        private const string DiePickClass = "die-pick";
        private const string DieNudgeableClass = "die-nudgeable";
        private const string DieBlankClass = "die-blank";
        private const string DieFacePrefix = "die-";
        private const string PosePrefix = "pose-";
        private const string BaronAwakeClass = "baron-awake";
        private const string HazardPrefix = "hazard-";
        private const string WhiskerNotchClass = "whisker-notch";
        private const string WhiskerNotchFilledClass = "whisker-notch-filled";
        private const string WhiskerMeterFullClass = "whisker-meter-full";
        private const string TagClass = "tag";
        private const string LineClass = "line";
        private const string UnlockClass = "unlock";

        private static readonly IReadOnlyDictionary<QuestPhase, string> s_diceButtonKeys = new Dictionary<QuestPhase, string>
        {
            [QuestPhase.Pledging] = UiKeys.RunRoll,
            [QuestPhase.MarkHunt] = UiKeys.RunRollForMark,
            [QuestPhase.RollPending] = UiKeys.RunAccept,
        };

        private static readonly IReadOnlyDictionary<QuestPhase, string> s_promptKeys = new Dictionary<QuestPhase, string>
        {
            [QuestPhase.Pledging] = UiKeys.PromptPledging,
            [QuestPhase.MarkHunt] = UiKeys.PromptMarkHunt,
            [QuestPhase.RollPending] = UiKeys.PromptRollPending,
        };

        /// <summary>The pose Sir Pounce takes for a mood; a mood not listed leaves him idle.</summary>
        private static readonly IReadOnlyDictionary<BarkMood, string> s_poses = new Dictionary<BarkMood, string>
        {
            [BarkMood.MarkSet] = "happy",
            [BarkMood.RollGood] = "happy",
            [BarkMood.TributePaid] = "happy",
            [BarkMood.BigWin] = "happy",
            [BarkMood.RoomConquered] = "happy",
            [BarkMood.WhiskerSenseReady] = "happy",
            [BarkMood.Nudge] = "happy",
            [BarkMood.MarkMiss] = "grumpy",
            [BarkMood.RollBad] = "grumpy",
            [BarkMood.TributeShort] = "grumpy",
            [BarkMood.LifeLost] = "grumpy",
            [BarkMood.BossQuest] = "grumpy",
            [BarkMood.RankUp] = "proud",
            [BarkMood.RunEnd] = "proud",
        };

        private static readonly IReadOnlyDictionary<BorrowOffer, string> s_borrowBodies = new Dictionary<BorrowOffer, string>
        {
            [BorrowOffer.Free] = UiKeys.BorrowBodyFree,
            [BorrowOffer.WatchAd] = UiKeys.BorrowBody,
            [BorrowOffer.AdNotReady] = UiKeys.BorrowUnavailable,
            [BorrowOffer.NotAllowed] = UiKeys.BorrowUnavailable,
        };

        private static readonly IReadOnlyDictionary<OpeningResult, string> s_openingVerdicts = new Dictionary<OpeningResult, string>
        {
            [OpeningResult.Won] = UiKeys.VerdictOpeningWon,
            [OpeningResult.Lost] = UiKeys.VerdictOpeningLost,
            [OpeningResult.MarkSet] = UiKeys.VerdictMarkSet,
            [OpeningResult.LandedOnFeet] = UiKeys.VerdictLanded,
        };

        private static readonly IReadOnlyDictionary<MarkRollResult, string> s_markVerdicts = new Dictionary<MarkRollResult, string>
        {
            [MarkRollResult.Hit] = UiKeys.VerdictMarkHit,
            [MarkRollResult.SevenOut] = UiKeys.VerdictSevenOut,
            [MarkRollResult.Miss] = UiKeys.VerdictMarkMiss,
            [MarkRollResult.DoublesHit] = UiKeys.VerdictDoublesHit,
        };

        private static readonly IReadOnlyDictionary<OpeningResult, string> s_openingCauseLines = new Dictionary<OpeningResult, string>
        {
            [OpeningResult.Won] = UiKeys.SummaryCauseOpeningWon,
            [OpeningResult.Lost] = UiKeys.SummaryCauseOpeningLost,
        };

        private static readonly IReadOnlyDictionary<MarkRollResult, string> s_markCauseLines = new Dictionary<MarkRollResult, string>
        {
            [MarkRollResult.Hit] = UiKeys.SummaryCauseMarkHit,
            [MarkRollResult.SevenOut] = UiKeys.SummaryCauseSevenOut,
            [MarkRollResult.DoublesHit] = UiKeys.SummaryCauseDoublesHit,
        };

        private static readonly IReadOnlyDictionary<BarkSpeaker, string> s_bubbleNames = new Dictionary<BarkSpeaker, string>
        {
            [BarkSpeaker.Pounce] = "bark",
            [BarkSpeaker.Baron] = "baron-bark",
        };

        #endregion

        #region Serialized Fields

        [SerializeField]
        private UIDocument _document = null!;

        #endregion

        #region Fields

        private readonly List<LocalizedLabel> _labels = new List<LocalizedLabel>();
        private readonly List<LocalizedLabel> _transient = new List<LocalizedLabel>();
        private readonly List<LocalizedLabel> _unlockLabels = new List<LocalizedLabel>();
        private readonly List<Action> _unsubscribers = new List<Action>();
        private readonly Dictionary<BarkSpeaker, Bubble> _bubbles = new Dictionary<BarkSpeaker, Bubble>();
        private readonly List<DeedCard> _deeds = new List<DeedCard>();
        private readonly List<ArtCard> _arts = new List<ArtCard>();
        private readonly List<PlanButton> _plans = new List<PlanButton>();
        private readonly List<PadMark> _pads = new List<PadMark>();
        private IDelay _delay = null!;
        private VisualElement? _root;

        private LocalizedLabel _quest = null!;
        private LocalizedLabel _rank = null!;
        private LocalizedLabel _room = null!;
        private LocalizedLabel _treats = null!;
        private LocalizedLabel _loan = null!;
        private LocalizedLabel _tribute = null!;
        private LocalizedLabel _carried = null!;
        private LocalizedLabel _mark = null!;
        private LocalizedLabel _ledgerTribute = null!;
        private LocalizedLabel _ledgerWin = null!;
        private LocalizedLabel _ledgerTwist = null!;
        private LocalizedLabel _bannerText = null!;
        private LocalizedLabel _promptText = null!;
        private LocalizedLabel _verdictText = null!;
        private LocalizedLabel _diceButtonText = null!;
        private LocalizedLabel _toastText = null!;
        private LocalizedLabel _borrowBody = null!;
        private LocalizedLabel _summaryHeadline = null!;
        private LocalizedLabel _endQuest = null!;
        private LocalizedLabel _endRank = null!;
        private LocalizedLabel _endBest = null!;
        private VisualElement _endUnlocks = null!;
        private Line _summaryCause = null!;
        private Line _summaryWinnings = null!;
        private Line _summaryTribute = null!;
        private Line _summaryShortfall = null!;
        private Line _summaryLife = null!;
        private Line _summaryArt = null!;
        private Line _summaryCarried = null!;
        private Line _summaryRoom = null!;

        private VisualElement _banner = null!;
        private VisualElement _bannerIcon = null!;
        private VisualElement _pounce = null!;
        private VisualElement _baron = null!;
        private string? _bannerIconClass;
        private string? _poseClass;
        private IVisualElementScheduledItem? _poseTimer;
        private IVisualElementScheduledItem? _baronTimer;
        private Label _prompt = null!;
        private Label _verdict = null!;
        private Label _toast = null!;
        private Label _pickDieHint = null!;
        private Label _nudgeHint = null!;
        private LocalizedLabel _nudgeHintText = null!;
        private VisualElement _whisker = null!;
        private VisualElement _whiskerMeter = null!;
        private Label _pledgeHint = null!;
        private Label _buyHint = null!;
        private VisualElement[] _dice = Array.Empty<VisualElement>();
        private Button _diceButton = null!;
        private Button _rerollBoth = null!;
        private Button _rerollOne = null!;
        private Button _borrowAccept = null!;
        private Button _share = null!;
        private VisualElement _padsRow = null!;
        private VisualElement _deedsTray = null!;
        private VisualElement _artsBar = null!;
        private VisualElement _plansRow = null!;
        private VisualElement _padChooser = null!;
        private VisualElement _padOptions = null!;
        private VisualElement _borrow = null!;
        private VisualElement _summary = null!;
        private VisualElement _runEnd = null!;
        private VisualElement _abandonDialog = null!;

        private RunViewModel? _model;
        private ArtId? _rerollBothArt;
        private ArtId? _rerollOneArt;
        private ArtId? _pickingDieFor;
        private IVisualElementScheduledItem? _toastTimer;

        #endregion

        #region Properties

        /// <summary>The document's root once bound, for tests that look at the screen.</summary>
        public VisualElement? Root => _root;

        /// <summary>The last state shown.</summary>
        public RunViewModel? Model => _model;

        #endregion

        #region Events

        /// <summary>The dice button.</summary>
        public event Action? DiceTapped;

        /// <summary>A short press on a Deed.</summary>
        public event Action<DeedId>? DeedTapped;

        /// <summary>A long press on a Deed.</summary>
        public event Action<DeedId>? DeedHeld;

        /// <summary>A press on an Art.</summary>
        public event Action<ArtId>? ArtTapped;

        /// <summary>A press on a Quick Plan.</summary>
        public event Action<PlanId>? PlanTapped;

        /// <summary>A reroll Art used; the die index is set for a one-die Art.</summary>
        public event Action<ArtId, int?>? RerollTapped;

        /// <summary>One of the dice tapped while Whisker Sense is full: turn it one face up.</summary>
        public event Action<int>? DieTapped;

        /// <summary>One of the dice held while Whisker Sense is full: turn it one face down.</summary>
        public event Action<int>? DieHeld;

        /// <summary>A pad picked in the chooser.</summary>
        public event Action<Pad>? PadChosen;

        /// <summary>The Baron's offer taken.</summary>
        public event Action? BorrowAccepted;

        /// <summary>The Baron's offer refused.</summary>
        public event Action? BorrowDeclined;

        /// <summary>On to the next quest.</summary>
        public event Action? NextQuestTapped;

        /// <summary>The abandon dialog confirmed.</summary>
        public event Action? AbandonConfirmed;

        /// <summary>Play again, from the run end.</summary>
        public event Action? PlayAgainTapped;

        /// <summary>Home, from the run end.</summary>
        public event Action? HomeTapped;

        #endregion

        #region Public Methods

        /// <summary>Receives what the screen needs from the scope.</summary>
        /// <param name="delay">Paces the animations.</param>
        [Inject]
        public void Construct(IDelay delay) => _delay = delay ?? throw new ArgumentNullException(nameof(delay));

        /// <inheritdoc />
        public void Show(RunViewModel model)
        {
            if (model is null)
            {
                throw new ArgumentNullException(nameof(model));
            }

            EnsureBound();
            _model = model;
            LeavePickDie();
            ShowHud(model);
            ShowLedger(model);
            ShowPrompt(model);
            ShowDice(model);
            SyncPads(model);
            SyncPlans(model);
            SyncDeeds(model);
            SyncArts(model);
            Toggle(_pledgeHint, model.CanPledge);
            Toggle(_buyHint, model.CanPledge);
            HideOverlays();
        }

        /// <inheritdoc />
        public void ShowBark(BarkSpeaker speaker, BarkMood mood, string key)
        {
            EnsureBound();
            _bubbles[speaker].Say(key);
            if (speaker == BarkSpeaker.Baron)
            {
                WakeBaron();
            }
            else
            {
                Pose(mood);
            }
        }

        /// <inheritdoc />
        public void ShowRejection(RejectionReason reason)
        {
            EnsureBound();
            _toastText.Set(UiKeys.Rejection(reason));
            Fade(_toast, true);
            _toastTimer?.Pause();
            _toastTimer = _toast.schedule.Execute(() => Fade(_toast, false)).StartingIn(ToastMilliseconds);
        }

        /// <inheritdoc />
        public void ShowPadChooser(IReadOnlyList<Pad> intact, Pad recommended)
        {
            EnsureBound();
            ClearTransient();
            _padOptions.Clear();
            foreach (Pad pad in intact)
            {
                Pad chosen = pad;
                var row = new VisualElement();
                row.AddToClassList(PadOptionClass);
                var button = new Button(() => PadChosen?.Invoke(chosen));
                button.AddToClassList(SecondaryClass);
                button.EnableInClassList(RecommendedClass, pad == recommended);
                _transient.Add(NewLabel(button, UiKeys.Pad(pad)));
                row.Add(button);

                ArtId? art = _model?.Pads.FirstOrDefault(p => p.Pad == pad)?.Art;
                if (art != null)
                {
                    var artName = new Label();
                    artName.AddToClassList(CardTagClass);
                    _transient.Add(NewLabel(artName, ContentKeys.Name(ContentKeys.Art, art.Value)));
                    row.Add(artName);
                }

                if (pad == recommended)
                {
                    var tag = new Label();
                    tag.AddToClassList(TagClass);
                    _transient.Add(NewLabel(tag, UiKeys.RunPadRecommended));
                    row.Add(tag);
                }

                _padOptions.Add(row);
            }

            Toggle(_padChooser, true);
        }

        /// <inheritdoc />
        public void ShowBorrowOffer(BorrowOffer offer)
        {
            EnsureBound();
            _borrowBody.Set(s_borrowBodies.TryGetValue(offer, out string body) ? body : UiKeys.BorrowUnavailable);
            Toggle(_borrowAccept, offer != BorrowOffer.NotAllowed);
            _borrowAccept.SetEnabled(offer == BorrowOffer.Free || offer == BorrowOffer.WatchAd);
            Toggle(_borrow, true);
        }

        /// <inheritdoc />
        public void ShowQuestSummary(QuestSummaryViewModel summary)
        {
            if (summary is null)
            {
                throw new ArgumentNullException(nameof(summary));
            }

            EnsureBound();
            _summaryHeadline.Set(summary.Outcome == QuestOutcome.Won ? UiKeys.SummaryQuestWon : UiKeys.SummaryQuestLost);
            string? cause = CauseLine(summary);
            if (cause != null)
            {
                _summaryCause.Show(true, cause, TextArg.Int(UiKeys.ArgTotal, summary.Total), TextArg.Int(UiKeys.ArgMark, summary.Mark ?? 0));
            }
            else
            {
                _summaryCause.Hide();
            }

            _summaryWinnings.Show(summary.Winnings > 0, UiKeys.SummaryWinnings, TextArg.Int(UiKeys.ArgAmount, summary.Winnings));
            _summaryTribute.Show(summary.TributePaid > 0, UiKeys.SummaryTributePaid, TextArg.Int(UiKeys.ArgAmount, summary.TributePaid));
            _summaryShortfall.Show(summary.Shortfall > 0, UiKeys.SummaryShortfall, TextArg.Int(UiKeys.ArgAmount, summary.Shortfall));
            _summaryCarried.Show(summary.Carried > 0, UiKeys.SummaryCarriedForward, TextArg.Int(UiKeys.ArgAmount, summary.Carried));
            if (summary.RoomConquered != null)
            {
                _summaryRoom.Show(true, UiKeys.SummaryRoomConquered, TextArg.Key(UiKeys.ArgRoom, ContentKeys.Name(ContentKeys.Room, summary.RoomConquered.Value)));
            }
            else
            {
                _summaryRoom.Hide();
            }

            if (summary.LifeLost && summary.Hazard != null)
            {
                _summaryLife.Show(true, UiKeys.SummaryLifeLost, TextArg.Key(UiKeys.ArgHazard, ContentKeys.Name(ContentKeys.Hazard, summary.Hazard.Value)));
            }
            else
            {
                _summaryLife.Hide();
            }

            if (summary.LostArt != null)
            {
                _summaryArt.Show(true, UiKeys.SummaryArtLost, TextArg.Key(UiKeys.ArgArt, ContentKeys.Name(ContentKeys.Art, summary.LostArt.Value)));
            }
            else
            {
                _summaryArt.Hide();
            }

            Toggle(_summary, true);
        }

        /// <inheritdoc />
        public void ShowRunEnd(RunEndViewModel end)
        {
            if (end is null)
            {
                throw new ArgumentNullException(nameof(end));
            }

            EnsureBound();
            HideOverlays();
            _endQuest.Set(UiKeys.RunEndQuestReached, TextArg.Int(UiKeys.ArgQuest, end.Summary.QuestReached));
            _endRank.Set(UiKeys.RunEndRank, TextArg.Key(UiKeys.ArgRank, ContentKeys.Name(ContentKeys.Rank, end.Summary.Rank.Value)));
            _endBest.Set(UiKeys.RunEndBest, TextArg.Int(UiKeys.ArgQuest, end.BestQuest));
            ShowUnlocks(end.Completion.NewRoomsConquered);
            Toggle(_share, false);
            Toggle(_runEnd, true);
        }

        /// <inheritdoc />
        public async Awaitable PlayQuestStartAsync(int quest, int loan, int carried, CancellationToken cancellationToken)
        {
            EnsureBound();
            _quest.Set(UiKeys.HudQuest, TextArg.Int(UiKeys.ArgQuest, quest));
            _loan.Set(UiKeys.HudLoan, TextArg.Int(UiKeys.ArgLoan, loan));
            _carried.Set(UiKeys.HudCarried, TextArg.Int(UiKeys.ArgAmount, carried));
            _mark.Set(UiKeys.HudNoMark);
            Fade(_verdict, false);
            Fade(_banner, false);
            foreach (DeedCard card in _deeds)
            {
                card.SetOutcome(null);
            }

            await _delay.WaitAsync(ReadSeconds, cancellationToken);
        }

        /// <inheritdoc />
        public async Awaitable PlayDiceAsync(DiceRoll roll, RollStage stage, bool isReroll, CancellationToken cancellationToken)
        {
            EnsureBound();
            try
            {
                for (int i = 0; i < TumbleFrames; i++)
                {
                    SetFaces(Face(i), Face(i + FacesOnADie / 2));
                    await _delay.WaitAsync(TumbleSeconds, cancellationToken);
                }
            }
            finally
            {
                SetFaces(roll.Die1, roll.Die2);
            }

            await _delay.WaitAsync(ReadSeconds, cancellationToken);
        }

        /// <inheritdoc />
        public async Awaitable PlayWhiskerNotchAsync(int notches, int needed, CancellationToken cancellationToken)
        {
            EnsureBound();
            SetNotches(notches, needed);
            if (notches >= needed)
            {
                await _delay.WaitAsync(BeatSeconds, cancellationToken);
            }
        }

        /// <inheritdoc />
        public async Awaitable PlayNudgeAsync(int dieIndex, int direction, DiceRoll after, int notchesLeft, CancellationToken cancellationToken)
        {
            EnsureBound();
            try
            {
                SetNotches(notchesLeft, _model?.WhiskerNotchesNeeded ?? 0);
                foreach (VisualElement die in _dice)
                {
                    die.RemoveFromClassList(DieNudgeableClass);
                }

                await _delay.WaitAsync(BeatSeconds, cancellationToken);
            }
            finally
            {
                SetFaces(after.Die1, after.Die2);
            }

            await _delay.WaitAsync(ReadSeconds, cancellationToken);
        }

        /// <inheritdoc />
        public async Awaitable PlayOpeningAsync(OpeningResult result, int total, int? mark, CancellationToken cancellationToken)
        {
            EnsureBound();
            if (mark.HasValue)
            {
                _mark.Set(UiKeys.HudMark, TextArg.Int(UiKeys.ArgMark, mark.Value));
            }

            SetVerdict(s_openingVerdicts[result], total, mark ?? 0);
            await _delay.WaitAsync(VerdictSeconds, cancellationToken);
        }

        /// <inheritdoc />
        public async Awaitable PlayMarkRollAsync(MarkRollResult result, int total, int mark, CancellationToken cancellationToken)
        {
            EnsureBound();
            SetVerdict(s_markVerdicts[result], total, mark);
            await _delay.WaitAsync(VerdictSeconds, cancellationToken);
        }

        /// <inheritdoc />
        public async Awaitable PlayDeedAsync(DeedId deed, int stake, bool won, int bounty, bool doubled, CancellationToken cancellationToken)
        {
            EnsureBound();
            _deeds.FirstOrDefault(card => card.Id == deed)?.SetOutcome(won);
            await _delay.WaitAsync(BeatSeconds, cancellationToken);
        }

        /// <inheritdoc />
        public async Awaitable PlayQuestResolvedAsync(QuestOutcome outcome, bool wonByMark, int winnings, CancellationToken cancellationToken)
        {
            EnsureBound();
            await _delay.WaitAsync(BeatSeconds, cancellationToken);
        }

        /// <inheritdoc />
        public async Awaitable PlayTributeAsync(int owed, int paid, int carried, CancellationToken cancellationToken)
        {
            EnsureBound();
            _carried.Set(UiKeys.HudCarried, TextArg.Int(UiKeys.ArgAmount, carried));
            _verdictText.Set(
                paid < owed ? UiKeys.VerdictTributeShort : UiKeys.VerdictTributePaid,
                TextArg.Int(UiKeys.ArgAmount, owed),
                TextArg.Int(UiKeys.ArgPaid, paid),
                TextArg.Int(UiKeys.ArgShort, owed - paid),
                TextArg.Int(UiKeys.ArgCarried, carried));
            Fade(_verdict, true);
            await _delay.WaitAsync(VerdictSeconds, cancellationToken);
        }

        /// <inheritdoc />
        public async Awaitable PlayLifeLostAsync(Pad? pad, ArtId? lostArt, HazardId hazard, int livesRemaining, CancellationToken cancellationToken)
        {
            EnsureBound();
            if (pad.HasValue)
            {
                _pads.FirstOrDefault(mark => mark.Pad == pad.Value)?.SetLost(true);
            }

            await _delay.WaitAsync(ReadSeconds, cancellationToken);
        }

        /// <inheritdoc />
        public async Awaitable PlayLifeBorrowedAsync(int livesRemaining, CancellationToken cancellationToken)
        {
            EnsureBound();
            await _delay.WaitAsync(BeatSeconds, cancellationToken);
        }

        /// <inheritdoc />
        public async Awaitable PlayRankAsync(RankId rank, CancellationToken cancellationToken)
        {
            EnsureBound();
            _rank.Set(UiKeys.HudRank, TextArg.Key(UiKeys.ArgRank, ContentKeys.Name(ContentKeys.Rank, rank.Value)));
            await _delay.WaitAsync(ReadSeconds, cancellationToken);
        }

        /// <inheritdoc />
        public async Awaitable PlayArtAsync(ArtId art, ArtMoment moment, CancellationToken cancellationToken)
        {
            EnsureBound();
            await _delay.WaitAsync(BeatSeconds, cancellationToken);
        }

        /// <inheritdoc />
        public async Awaitable PlayRoomEnteredAsync(RoomId room, CancellationToken cancellationToken)
        {
            EnsureBound();
            ShowRoom(room);
            ShowBanner(
                UiKeys.BannerRoomEntered,
                TextArg.Key(UiKeys.ArgRoom, ContentKeys.Name(ContentKeys.Room, room.Value)),
                TextArg.Key(UiKeys.ArgTwist, ContentKeys.Description(ContentKeys.Room, room.Value)));
            await _delay.WaitAsync(VerdictSeconds, cancellationToken);
        }

        /// <inheritdoc />
        public async Awaitable PlayBossQuestAsync(RoomId room, HazardId boss, int loan, int tribute, CancellationToken cancellationToken)
        {
            EnsureBound();
            ShowBanner(
                UiKeys.BannerBoss,
                TextArg.Key(UiKeys.ArgBoss, ContentKeys.Name(ContentKeys.Hazard, boss.Value)),
                TextArg.Key(UiKeys.ArgRoom, ContentKeys.Name(ContentKeys.Room, room.Value)),
                TextArg.Int(UiKeys.ArgLoan, loan),
                TextArg.Int(UiKeys.ArgTribute, tribute));
            SetBannerIcon(HazardPrefix + boss.Value);
            await _delay.WaitAsync(VerdictSeconds, cancellationToken);
        }

        /// <inheritdoc />
        public async Awaitable PlayRoomConqueredAsync(RoomId room, HazardId boss, CancellationToken cancellationToken)
        {
            EnsureBound();
            ShowBanner(
                UiKeys.BannerRoomConquered,
                TextArg.Key(UiKeys.ArgRoom, ContentKeys.Name(ContentKeys.Room, room.Value)),
                TextArg.Key(UiKeys.ArgBoss, ContentKeys.Name(ContentKeys.Hazard, boss.Value)));
            await _delay.WaitAsync(VerdictSeconds, cancellationToken);
        }

        #endregion

        #region Private Methods

        private static void Toggle(VisualElement element, bool shown) => element.EnableInClassList(HiddenClass, !shown);

        private static void Fade(VisualElement element, bool shown) => element.EnableInClassList(InvisibleClass, !shown);

        private static int Face(int step) => step % FacesOnADie + 1;

        private static string Digits(int value) => value.ToString(CultureInfo.InvariantCulture);

        private static string Join(IEnumerable<int> totals) => string.Join(ListSeparator, totals.Select(Digits));

        private static LocalizedLabel NewLabel(TextElement element, string key, params TextArg[] args)
        {
            var label = new LocalizedLabel(element);
            label.Set(key, args);
            return label;
        }

        private static bool HasUsableReroll(RunViewModel model) =>
            UsableReroll(model, ArtEffect.RerollBothDice) != null || UsableReroll(model, ArtEffect.RerollOneDie) != null;

        private static ArtId? UsableReroll(RunViewModel model, ArtEffect effect) =>
            model.Arts.FirstOrDefault(art => art.Owned && art.PadIntact && art.Effect == effect)?.Id;

        /// <summary>The line naming the roll that settled the quest, or null while no settling roll has been read.</summary>
        private static string? CauseLine(QuestSummaryViewModel summary)
        {
            if (summary.MarkRoll.HasValue && s_markCauseLines.TryGetValue(summary.MarkRoll.Value, out string markLine))
            {
                return markLine;
            }

            if (summary.Opening.HasValue && s_openingCauseLines.TryGetValue(summary.Opening.Value, out string openingLine))
            {
                return openingLine;
            }

            return null;
        }

        private static string WinLineKey(QuestLedger ledger)
        {
            if (!ledger.WinCoversTribute)
            {
                return UiKeys.LedgerWinShort;
            }

            return ledger.KeptIfWon > 0 ? UiKeys.LedgerWinKeeps : UiKeys.LedgerWinEven;
        }

        private void Awake()
        {
            if (_document == null)
            {
                _document = GetComponent<UIDocument>();
            }
        }

        private void OnEnable()
        {
            if (_document.rootVisualElement != null)
            {
                EnsureBound();
            }
        }

        private void OnDisable() => Unbind();

        private void EnsureBound()
        {
            if (_root != null)
            {
                return;
            }

            VisualElement? root = _document.rootVisualElement;
            _root = root ?? throw new InvalidOperationException("The run document has no root yet; enable its UIDocument first.");
            Bind(_root);
        }

        private void Bind(VisualElement root)
        {
            _quest = Track(new LocalizedLabel(root.Q<TextElement>("hud-quest")));
            _rank = Track(new LocalizedLabel(root.Q<TextElement>("hud-rank")));
            _room = Track(new LocalizedLabel(root.Q<TextElement>("hud-room")));
            _treats = Track(new LocalizedLabel(root.Q<TextElement>("hud-treats")));
            _loan = Track(new LocalizedLabel(root.Q<TextElement>("hud-loan")));
            _tribute = Track(new LocalizedLabel(root.Q<TextElement>("hud-tribute")));
            _carried = Track(new LocalizedLabel(root.Q<TextElement>("hud-carried")));
            _mark = Track(new LocalizedLabel(root.Q<TextElement>("hud-mark")));
            Track(NewLabel(root.Q<TextElement>("hud-lives-label"), UiKeys.HudLives));
            _padsRow = root.Q<VisualElement>("pads");

            _ledgerTribute = Track(new LocalizedLabel(root.Q<TextElement>("ledger-tribute")));
            _ledgerWin = Track(new LocalizedLabel(root.Q<TextElement>("ledger-win")));
            Track(NewLabel(root.Q<TextElement>("ledger-lose"), UiKeys.LedgerLose));
            _ledgerTwist = Track(new LocalizedLabel(root.Q<TextElement>("ledger-twist")));

            foreach (KeyValuePair<BarkSpeaker, string> bubble in s_bubbleNames)
            {
                _bubbles[bubble.Key] = new Bubble(root.Q<Label>(bubble.Value));
            }

            _toast = root.Q<Label>("toast");
            _toastText = Track(new LocalizedLabel(_toast));

            _banner = root.Q<VisualElement>("banner-row");
            _bannerText = Track(new LocalizedLabel(root.Q<TextElement>("banner")));
            _bannerIcon = root.Q<VisualElement>("banner-icon");
            _pounce = root.Q<VisualElement>("pounce");
            _baron = root.Q<VisualElement>("baron");
            _prompt = root.Q<Label>("prompt");
            _promptText = Track(new LocalizedLabel(_prompt));
            _verdict = root.Q<Label>("verdict");
            _verdictText = Track(new LocalizedLabel(_verdict));

            _dice = new[] { root.Q<VisualElement>("die-0"), root.Q<VisualElement>("die-1") };
            for (int i = 0; i < _dice.Length; i++)
            {
                int index = i;
                var taps = new TapOrHold();
                taps.Tapped += () => OnDieTapped(index);
                taps.Held += () => OnDieHeld(index);
                VisualElement die = _dice[i];
                die.AddManipulator(taps);
                _unsubscribers.Add(() => die.RemoveManipulator(taps));
            }

            _diceButton = root.Q<Button>("dice-button");
            _diceButtonText = Track(new LocalizedLabel(_diceButton));
            On(_diceButton, () => DiceTapped?.Invoke());
            _rerollBoth = root.Q<Button>("reroll-both");
            Track(NewLabel(_rerollBoth, UiKeys.RunRerollBoth));
            On(_rerollBoth, OnRerollBothClicked);
            _rerollOne = root.Q<Button>("reroll-one");
            Track(NewLabel(_rerollOne, UiKeys.RunRerollOne));
            On(_rerollOne, OnRerollOneClicked);
            _pickDieHint = root.Q<Label>("pick-die");
            Track(NewLabel(_pickDieHint, UiKeys.RunPickDie));
            _whisker = root.Q<VisualElement>("whisker");
            Track(NewLabel(root.Q<TextElement>("whisker-title"), UiKeys.RunWhiskerSense));
            _whiskerMeter = root.Q<VisualElement>("whisker-meter");
            _nudgeHint = root.Q<Label>("nudge-hint");
            _nudgeHintText = Track(new LocalizedLabel(_nudgeHint));

            Track(NewLabel(root.Q<TextElement>("plans-label"), UiKeys.RunQuickPlans));
            _plansRow = root.Q<VisualElement>("plans");
            _deedsTray = root.Q<VisualElement>("deeds");
            _pledgeHint = root.Q<Label>("pledge-hint");
            Track(NewLabel(_pledgeHint, UiKeys.RunPledgeHint));
            _artsBar = root.Q<VisualElement>("arts");
            _buyHint = root.Q<Label>("buy-hint");
            Track(NewLabel(_buyHint, UiKeys.RunBuyHint));

            _padChooser = root.Q<VisualElement>("pad-chooser");
            Track(NewLabel(root.Q<TextElement>("pad-chooser-title"), UiKeys.RunChoosePad));
            _padOptions = root.Q<VisualElement>("pad-options");

            _borrow = root.Q<VisualElement>("borrow");
            Track(NewLabel(root.Q<TextElement>("borrow-title"), UiKeys.BorrowTitle));
            _borrowBody = Track(new LocalizedLabel(root.Q<TextElement>("borrow-body")));
            _borrowAccept = root.Q<Button>("borrow-accept");
            Track(NewLabel(_borrowAccept, UiKeys.BorrowAccept));
            On(_borrowAccept, () => BorrowAccepted?.Invoke());
            Button borrowDecline = root.Q<Button>("borrow-decline");
            Track(NewLabel(borrowDecline, UiKeys.BorrowDecline));
            On(borrowDecline, () => BorrowDeclined?.Invoke());

            _summary = root.Q<VisualElement>("summary");
            _summaryHeadline = Track(new LocalizedLabel(root.Q<TextElement>("summary-headline")));
            _summaryCause = new Line(root.Q<TextElement>("summary-cause"));
            _summaryWinnings = new Line(root.Q<TextElement>("summary-winnings"));
            _summaryTribute = new Line(root.Q<TextElement>("summary-tribute"));
            _summaryShortfall = new Line(root.Q<TextElement>("summary-shortfall"));
            _summaryLife = new Line(root.Q<TextElement>("summary-life"));
            _summaryArt = new Line(root.Q<TextElement>("summary-art"));
            _summaryCarried = new Line(root.Q<TextElement>("summary-carried"));
            _summaryRoom = new Line(root.Q<TextElement>("summary-room"));
            Button nextQuest = root.Q<Button>("next-quest");
            Track(NewLabel(nextQuest, UiKeys.RunNextQuest));
            On(nextQuest, () => NextQuestTapped?.Invoke());

            _runEnd = root.Q<VisualElement>("run-end");
            Track(NewLabel(root.Q<TextElement>("run-end-title"), UiKeys.RunEndTitle));
            _endQuest = Track(new LocalizedLabel(root.Q<TextElement>("run-end-quest")));
            _endRank = Track(new LocalizedLabel(root.Q<TextElement>("run-end-rank")));
            _endBest = Track(new LocalizedLabel(root.Q<TextElement>("run-end-best")));
            _endUnlocks = root.Q<VisualElement>("run-end-unlocks");
            Button again = root.Q<Button>("again");
            Track(NewLabel(again, UiKeys.RunEndPlayAgain));
            On(again, () => PlayAgainTapped?.Invoke());
            _share = root.Q<Button>("share");
            Track(NewLabel(_share, UiKeys.RunEndShare));
            Button home = root.Q<Button>("home");
            Track(NewLabel(home, UiKeys.RunEndHome));
            On(home, () => HomeTapped?.Invoke());

            _abandonDialog = root.Q<VisualElement>("abandon-dialog");
            Button abandon = root.Q<Button>("abandon");
            Track(NewLabel(abandon, UiKeys.RunAbandon));
            On(abandon, () => Toggle(_abandonDialog, true));
            Track(NewLabel(root.Q<TextElement>("abandon-body"), UiKeys.RunAbandonConfirm));
            Button abandonCancel = root.Q<Button>("abandon-cancel");
            Track(NewLabel(abandonCancel, UiKeys.CommonCancel));
            On(abandonCancel, () => Toggle(_abandonDialog, false));
            Button abandonConfirm = root.Q<Button>("abandon-confirm");
            Track(NewLabel(abandonConfirm, UiKeys.RunAbandon));
            On(abandonConfirm, OnAbandonConfirmed);
        }

        /// <summary>Undoes <see cref="Bind"/>: every handler, label and timer goes, so a rebind never doubles a tap.</summary>
        private void Unbind()
        {
            foreach (Action unsubscribe in _unsubscribers)
            {
                unsubscribe();
            }

            _unsubscribers.Clear();
            foreach (LocalizedLabel label in _labels)
            {
                label.Dispose();
            }

            _labels.Clear();
            ClearUnlocks();
            ClearPose();
            ClearBaron();
            foreach (Bubble bubble in _bubbles.Values)
            {
                bubble.Dispose();
            }

            _bubbles.Clear();
            ClearTransient();
            ClearCards();
            _summaryCause?.Dispose();
            _summaryWinnings?.Dispose();
            _summaryTribute?.Dispose();
            _summaryShortfall?.Dispose();
            _summaryLife?.Dispose();
            _summaryArt?.Dispose();
            _summaryCarried?.Dispose();
            _summaryRoom?.Dispose();
            _toastTimer?.Pause();
            _root = null;
        }

        /// <summary>Subscribes a click handler and remembers how to unsubscribe it.</summary>
        private void On(Button button, Action handler)
        {
            button.clicked += handler;
            _unsubscribers.Add(() => button.clicked -= handler);
        }

        private LocalizedLabel Track(LocalizedLabel label)
        {
            _labels.Add(label);
            return label;
        }

        /// <summary>One line per room conquered for the first time: the room and the upgrade now owned.</summary>
        private void ShowUnlocks(IReadOnlyList<RoomId> rooms)
        {
            ClearUnlocks();
            foreach (RoomId room in rooms)
            {
                var line = new Label();
                line.AddToClassList(LineClass);
                line.AddToClassList(UnlockClass);
                _unlockLabels.Add(NewLabel(
                    line,
                    UiKeys.RunEndUnlock,
                    TextArg.Key(UiKeys.ArgRoom, ContentKeys.Name(ContentKeys.Room, room.Value)),
                    TextArg.Key(UiKeys.ArgUpgrade, ContentKeys.Name(ContentKeys.Upgrade, room.Value))));
                _endUnlocks.Add(line);
            }
        }

        private void ClearUnlocks()
        {
            foreach (LocalizedLabel label in _unlockLabels)
            {
                label.Dispose();
            }

            _unlockLabels.Clear();
            if (_endUnlocks != null)
            {
                _endUnlocks.Clear();
            }
        }

        private void ClearTransient()
        {
            foreach (LocalizedLabel label in _transient)
            {
                label.Dispose();
            }

            _transient.Clear();
        }

        private void ClearCards()
        {
            foreach (DeedCard card in _deeds)
            {
                card.Dispose();
            }

            foreach (ArtCard card in _arts)
            {
                card.Dispose();
            }

            foreach (PlanButton plan in _plans)
            {
                plan.Dispose();
            }

            _deeds.Clear();
            _arts.Clear();
            _plans.Clear();
            _pads.Clear();
        }

        private void HideOverlays()
        {
            Toggle(_padChooser, false);
            Toggle(_borrow, false);
            Toggle(_summary, false);
            Toggle(_abandonDialog, false);
        }

        private void ShowHud(RunViewModel model)
        {
            if (model.IsBossQuest)
            {
                _quest.Set(
                    UiKeys.HudQuestBoss,
                    TextArg.Int(UiKeys.ArgQuest, model.Quest),
                    TextArg.Key(UiKeys.ArgBoss, ContentKeys.Name(ContentKeys.Hazard, model.Boss.Value)));
            }
            else
            {
                _quest.Set(UiKeys.HudQuest, TextArg.Int(UiKeys.ArgQuest, model.Quest));
            }

            _rank.Set(UiKeys.HudRank, TextArg.Key(UiKeys.ArgRank, ContentKeys.Name(ContentKeys.Rank, model.Rank.Value)));
            ShowRoom(model.Room);
            _treats.Set(UiKeys.HudTreats, TextArg.Int(UiKeys.ArgCount, model.TreatsAtHand));
            _loan.Set(UiKeys.HudLoan, TextArg.Int(UiKeys.ArgLoan, model.Loan));
            _tribute.Set(UiKeys.HudTributeDue, TextArg.Int(UiKeys.ArgAmount, model.Ledger.TributeIfWon));
            _carried.Set(UiKeys.HudCarried, TextArg.Int(UiKeys.ArgAmount, model.CarriedTreats));
            if (model.Mark.HasValue)
            {
                _mark.Set(UiKeys.HudMark, TextArg.Int(UiKeys.ArgMark, model.Mark.Value));
            }
            else
            {
                _mark.Set(UiKeys.HudNoMark);
            }
        }

        /// <summary>The room's name in the HUD and its twist as the ledger's fourth line.</summary>
        private void ShowRoom(RoomId room)
        {
            _room.Set(UiKeys.HudRoom, TextArg.Key(UiKeys.ArgRoom, ContentKeys.Name(ContentKeys.Room, room.Value)));
            _ledgerTwist.Set(ContentKeys.Description(ContentKeys.Room, room.Value));
        }

        private void ShowBanner(string key, params TextArg[] args)
        {
            SetBannerIcon(null);
            _bannerText.Set(key, args);
            Fade(_banner, true);
        }

        /// <summary>The icon beside the banner text: a hazard's class, or none.</summary>
        private void SetBannerIcon(string? className)
        {
            if (_bannerIconClass != null)
            {
                _bannerIcon.RemoveFromClassList(_bannerIconClass);
            }

            _bannerIconClass = className;
            if (className != null)
            {
                _bannerIcon.AddToClassList(className);
            }

            Toggle(_bannerIcon, className != null);
        }

        /// <summary>Sir Pounce takes the pose of the mood until the bark fades; a mood without a pose leaves him idle.</summary>
        private void Pose(BarkMood mood)
        {
            ClearPose();
            if (!s_poses.TryGetValue(mood, out string pose))
            {
                return;
            }

            _poseClass = PosePrefix + pose;
            _pounce.AddToClassList(_poseClass);
            _poseTimer = _pounce.schedule.Execute(ClearPose).StartingIn(BarkMilliseconds);
        }

        private void ClearPose()
        {
            _poseTimer?.Pause();
            if (_poseClass != null)
            {
                _pounce.RemoveFromClassList(_poseClass);
                _poseClass = null;
            }
        }

        /// <summary>The Baron opens his eyes to speak and dozes off when the bark fades.</summary>
        private void WakeBaron()
        {
            _baronTimer?.Pause();
            _baron.AddToClassList(BaronAwakeClass);
            _baronTimer = _baron.schedule.Execute(ClearBaron).StartingIn(BarkMilliseconds);
        }

        /// <summary>The Baron dozes off: on the timer, or when the screen unbinds mid-bark so a rebind never finds him stuck awake.</summary>
        private void ClearBaron()
        {
            _baronTimer?.Pause();
            _baron.RemoveFromClassList(BaronAwakeClass);
        }

        /// <summary>Three lines: what the Baron wants, what a win collects and keeps or lacks, what a loss costs.</summary>
        private void ShowLedger(RunViewModel model)
        {
            QuestLedger ledger = model.Ledger;
            if (ledger.TributeIfWon == ledger.TributeIfLost)
            {
                _ledgerTribute.Set(UiKeys.LedgerTribute, TextArg.Int(UiKeys.ArgAmount, ledger.TributeIfWon));
            }
            else
            {
                _ledgerTribute.Set(
                    UiKeys.LedgerTributeCuriosity,
                    TextArg.Int(UiKeys.ArgAmount, ledger.TributeIfWon),
                    TextArg.Int(UiKeys.ArgLost, ledger.TributeIfLost));
            }

            _ledgerWin.Set(
                WinLineKey(ledger),
                TextArg.Int(UiKeys.ArgAmount, ledger.CollectIfWon),
                TextArg.Int(UiKeys.ArgKept, ledger.KeptIfWon),
                TextArg.Int(UiKeys.ArgShort, ledger.ShortIfWon));
        }

        /// <summary>One line above the dice saying what this phase asks for and what the roll can do; while Land on Your Feet is held, the losing totals are worded by it.</summary>
        private void ShowPrompt(RunViewModel model)
        {
            bool shown = s_promptKeys.TryGetValue(model.Phase, out string key);
            if (shown)
            {
                var args = new List<TextArg>
                {
                    TextArg.Text(UiKeys.ArgWins, Join(model.WinningOpenings)),
                    TextArg.Text(UiKeys.ArgLoses, Join(model.LosingOpenings)),
                    TextArg.Int(UiKeys.ArgMark, model.Mark ?? 0),
                    TextArg.Int(UiKeys.ArgSeven, model.SevenOutTotal),
                };
                if (model.CanPledge && model.LandingArt != null)
                {
                    key = UiKeys.PromptPledgingLanding;
                    args.Add(TextArg.Key(UiKeys.ArgArt, ContentKeys.Name(ContentKeys.Art, model.LandingArt.Value)));
                }
                else if (model.Phase == QuestPhase.MarkHunt && model.MarkHitOnDoubles)
                {
                    key = UiKeys.PromptMarkHuntDoubles;
                }
                else if (model.CanNudge)
                {
                    key = HasUsableReroll(model) ? UiKeys.PromptRollPendingBoth : UiKeys.PromptRollPendingNudge;
                }

                _promptText.Set(key, args.ToArray());
            }

            Toggle(_prompt, shown);
        }

        private void SetVerdict(string key, int total, int mark)
        {
            _verdictText.Set(
                key,
                TextArg.Int(UiKeys.ArgTotal, total),
                TextArg.Int(UiKeys.ArgMark, mark),
                TextArg.Int(UiKeys.ArgSeven, _model?.SevenOutTotal ?? 0));
            Fade(_verdict, true);
        }

        private void ShowDice(RunViewModel model)
        {
            if (model.LastRoll != null)
            {
                SetFaces(model.LastRoll.Die1, model.LastRoll.Die2);
            }
            else
            {
                ClearFaces();
            }

            _diceButtonText.Set(s_diceButtonKeys.TryGetValue(model.Phase, out string key) ? key : UiKeys.RunRoll);
            _diceButton.SetEnabled(model.CanRoll || model.CanAccept);

            _rerollBothArt = UsableReroll(model, ArtEffect.RerollBothDice);
            _rerollOneArt = UsableReroll(model, ArtEffect.RerollOneDie);
            Toggle(_rerollBoth, model.CanAccept && _rerollBothArt != null);
            Toggle(_rerollOne, model.CanAccept && _rerollOneArt != null);
            foreach (VisualElement die in _dice)
            {
                die.EnableInClassList(DieNudgeableClass, model.CanNudge);
            }

            ShowWhiskerSense(model);
        }

        private void ShowWhiskerSense(RunViewModel model)
        {
            Toggle(_whisker, model.WhiskerNotchesNeeded > 0);
            SetNotches(model.WhiskerNotches, model.WhiskerNotchesNeeded);
            bool hint = model.CanNudge || model.NudgeBlockedBySeven;
            if (hint)
            {
                _nudgeHintText.Set(model.CanNudge ? UiKeys.RunNudgeHint : UiKeys.RunNudgeSeven, TextArg.Int(UiKeys.ArgSeven, model.SevenOutTotal));
            }

            Toggle(_nudgeHint, hint);
        }

        private void SetNotches(int filled, int needed)
        {
            while (_whiskerMeter.childCount > needed)
            {
                _whiskerMeter.RemoveAt(_whiskerMeter.childCount - 1);
            }

            while (_whiskerMeter.childCount < needed)
            {
                var notch = new VisualElement();
                notch.AddToClassList(WhiskerNotchClass);
                _whiskerMeter.Add(notch);
            }

            for (int i = 0; i < _whiskerMeter.childCount; i++)
            {
                _whiskerMeter[i].EnableInClassList(WhiskerNotchFilledClass, i < filled);
            }

            _whiskerMeter.EnableInClassList(WhiskerMeterFullClass, needed > 0 && filled >= needed);
        }

        private void SetFaces(int die1, int die2)
        {
            SetFace(_dice[0], DieFacePrefix + Digits(die1));
            SetFace(_dice[1], DieFacePrefix + Digits(die2));
        }

        private void ClearFaces()
        {
            foreach (VisualElement die in _dice)
            {
                SetFace(die, DieBlankClass);
            }
        }

        /// <summary>One face class at a time: the blank, or <c>die-1</c> to <c>die-6</c>, each a sprite in the theme.</summary>
        private static void SetFace(VisualElement die, string faceClass)
        {
            die.RemoveFromClassList(DieBlankClass);
            for (int face = 1; face <= FacesOnADie; face++)
            {
                die.RemoveFromClassList(DieFacePrefix + Digits(face));
            }

            die.AddToClassList(faceClass);
        }

        private void SyncPads(RunViewModel model)
        {
            if (_pads.Count != model.Pads.Count)
            {
                _pads.Clear();
                _padsRow.Clear();
                foreach (RunViewModel.PadRow row in model.Pads)
                {
                    var mark = new PadMark(row.Pad);
                    _pads.Add(mark);
                    _padsRow.Add(mark.Element);
                }
            }

            for (int i = 0; i < _pads.Count; i++)
            {
                _pads[i].SetLost(!model.Pads[i].IsIntact);
            }
        }

        private void SyncPlans(RunViewModel model)
        {
            if (!_plans.Select(plan => plan.Id.Value).SequenceEqual(model.Plans.Select(plan => plan.Value)))
            {
                foreach (PlanButton plan in _plans)
                {
                    plan.Dispose();
                }

                _plans.Clear();
                _plansRow.Clear();
                foreach (PlanId id in model.Plans)
                {
                    var plan = new PlanButton(id, chosen => PlanTapped?.Invoke(chosen));
                    _plans.Add(plan);
                    _plansRow.Add(plan.Element);
                }
            }

            foreach (PlanButton plan in _plans)
            {
                plan.Element.SetEnabled(model.CanPledge);
            }
        }

        private void SyncDeeds(RunViewModel model)
        {
            if (!_deeds.Select(card => card.Id.Value).SequenceEqual(model.Deeds.Select(row => row.Id.Value)))
            {
                foreach (DeedCard card in _deeds)
                {
                    card.Dispose();
                }

                _deeds.Clear();
                _deedsTray.Clear();
                foreach (RunViewModel.DeedRow row in model.Deeds)
                {
                    var card = new DeedCard(row, deed => DeedTapped?.Invoke(deed), deed => DeedHeld?.Invoke(deed));
                    _deeds.Add(card);
                    _deedsTray.Add(card.Element);
                }
            }

            for (int i = 0; i < _deeds.Count; i++)
            {
                _deeds[i].Update(model.Deeds[i], model.CanPledge);
            }
        }

        private void SyncArts(RunViewModel model)
        {
            if (!_arts.Select(card => card.Id.Value).SequenceEqual(model.Arts.Select(row => row.Id.Value)))
            {
                foreach (ArtCard card in _arts)
                {
                    card.Dispose();
                }

                _arts.Clear();
                _artsBar.Clear();
                foreach (RunViewModel.ArtRow row in model.Arts)
                {
                    var card = new ArtCard(row, model, art => ArtTapped?.Invoke(art));
                    _arts.Add(card);
                    _artsBar.Add(card.Element);
                }
            }

            for (int i = 0; i < _arts.Count; i++)
            {
                _arts[i].Update(model.Arts[i], model.CanPledge);
            }
        }

        private void OnRerollBothClicked()
        {
            if (_rerollBothArt != null)
            {
                RerollTapped?.Invoke(_rerollBothArt, null);
            }
        }

        private void OnRerollOneClicked()
        {
            if (_rerollOneArt == null)
            {
                return;
            }

            _pickingDieFor = _rerollOneArt;
            Toggle(_pickDieHint, true);
            foreach (VisualElement die in _dice)
            {
                die.AddToClassList(DiePickClass);
            }
        }

        private void OnDieTapped(int index)
        {
            ArtId? art = _pickingDieFor;
            if (art != null)
            {
                LeavePickDie();
                RerollTapped?.Invoke(art, index);
            }
            else if (_model?.CanNudge == true)
            {
                DieTapped?.Invoke(index);
            }
        }

        private void OnDieHeld(int index)
        {
            if (_pickingDieFor == null && _model?.CanNudge == true)
            {
                DieHeld?.Invoke(index);
            }
        }

        private void LeavePickDie()
        {
            _pickingDieFor = null;
            Toggle(_pickDieHint, false);
            foreach (VisualElement die in _dice)
            {
                die.RemoveFromClassList(DiePickClass);
            }
        }

        private void OnAbandonConfirmed()
        {
            Toggle(_abandonDialog, false);
            AbandonConfirmed?.Invoke();
        }

        #endregion

        #region Nested Types

        /// <summary>One speech bubble: shows a line for a while, then fades.</summary>
        private sealed class Bubble : IDisposable
        {
            private readonly Label _element;
            private readonly LocalizedLabel _text;
            private IVisualElementScheduledItem? _timer;

            public Bubble(Label element)
            {
                _element = element;
                _text = new LocalizedLabel(element);
            }

            public void Say(string key)
            {
                _text.Set(key);
                Fade(_element, true);
                _timer?.Pause();
                _timer = _element.schedule.Execute(() => Fade(_element, false)).StartingIn(BarkMilliseconds);
            }

            public void Dispose()
            {
                _timer?.Pause();
                _text.Dispose();
            }
        }

        /// <summary>One summary line: shown with its text, or hidden.</summary>
        private sealed class Line : IDisposable
        {
            private readonly TextElement _element;
            private readonly LocalizedLabel _text;

            public Line(TextElement element)
            {
                _element = element;
                _text = new LocalizedLabel(element);
            }

            public void Show(bool shown, string key, params TextArg[] args)
            {
                if (shown)
                {
                    _text.Set(key, args);
                }

                Toggle(_element, shown);
            }

            public void Hide() => Toggle(_element, false);

            public void Dispose() => _text.Dispose();
        }

        /// <summary>One Deed in the tray: name, bounty tag, a one-line rule and the Treats pledged on it.</summary>
        private sealed class DeedCard : IDisposable
        {
            private readonly LocalizedLabel _name;
            private readonly LocalizedLabel _bounty;
            private readonly LocalizedLabel _rule;
            private readonly Label _count;

            public DeedCard(RunViewModel.DeedRow row, Action<DeedId> tapped, Action<DeedId> held)
            {
                Id = row.Id;
                Element = new VisualElement();
                Element.AddToClassList(CardClass);
                Element.EnableInClassList(CardDefaultClass, row.IsDefault);
                var name = new Label();
                name.AddToClassList(CardNameClass);
                Element.Add(name);
                var bounty = new Label();
                bounty.AddToClassList(CardTagClass);
                Element.Add(bounty);
                var rule = new Label();
                rule.AddToClassList(CardDescClass);
                Element.Add(rule);
                _count = new Label();
                _count.AddToClassList(CardCountClass);
                Element.Add(_count);
                _name = NewLabel(name, ContentKeys.Name(ContentKeys.Deed, row.Id.Value));
                _bounty = new LocalizedLabel(bounty);
                _bounty.Set(UiKeys.RunBounty, TextArg.Int(UiKeys.ArgBounty, row.BountyMultiplier));
                _rule = new LocalizedLabel(rule);
                _rule.Set(ContentKeys.Description(ContentKeys.Deed, row.Id.Value), TextArg.Int(UiKeys.ArgBounty, row.BountyMultiplier));
                if (!row.IsDefault)
                {
                    var taps = new TapOrHold();
                    taps.Tapped += () => tapped(Id);
                    taps.Held += () => held(Id);
                    Element.AddManipulator(taps);
                }
            }

            public DeedId Id { get; }

            public VisualElement Element { get; }

            public void Update(RunViewModel.DeedRow row, bool canPledge)
            {
                _count.text = Digits(row.Pledged);
                Element.SetEnabled(canPledge || row.IsDefault);
            }

            public void SetOutcome(bool? won)
            {
                Element.EnableInClassList(CardHitClass, won == true);
                Element.EnableInClassList(CardMissClass, won == false);
            }

            public void Dispose()
            {
                _name.Dispose();
                _bounty.Dispose();
                _rule.Dispose();
            }
        }

        /// <summary>One Art in the bar: name, cost, a one-line rule, the pad it binds to, and whether it is owned, refundable or lost.</summary>
        private sealed class ArtCard : IDisposable
        {
            private readonly LocalizedLabel _name;
            private readonly LocalizedLabel _cost;
            private readonly LocalizedLabel _rule;
            private readonly LocalizedLabel _pad;

            public ArtCard(RunViewModel.ArtRow row, RunViewModel model, Action<ArtId> tapped)
            {
                Id = row.Id;
                Element = new Button(() => tapped(Id));
                Element.AddToClassList(CardClass);
                var name = new Label();
                name.AddToClassList(CardNameClass);
                Element.Add(name);
                var cost = new Label();
                cost.AddToClassList(CardTagClass);
                Element.Add(cost);
                var rule = new Label();
                rule.AddToClassList(CardDescClass);
                Element.Add(rule);
                var pad = new Label();
                pad.AddToClassList(TagClass);
                Element.Add(pad);
                _name = NewLabel(name, ContentKeys.Name(ContentKeys.Art, row.Id.Value));
                _cost = new LocalizedLabel(cost);
                _cost.Set(UiKeys.RunCost, TextArg.Int(UiKeys.ArgCost, row.Cost));
                _rule = new LocalizedLabel(rule);
                _rule.Set(
                    ContentKeys.Description(ContentKeys.Art, row.Id.Value),
                    TextArg.Int(UiKeys.ArgTribute, model.TributeMultiplier),
                    TextArg.Int(UiKeys.ArgCuriosityTribute, model.CuriosityTributeMultiplier));
                _pad = NewLabel(pad, UiKeys.Pad(row.Pad));
            }

            public ArtId Id { get; }

            public Button Element { get; }

            public void Update(RunViewModel.ArtRow row, bool canTrade)
            {
                Element.EnableInClassList(CardOwnedClass, row.Owned);
                Element.EnableInClassList(CardRefundableClass, row.BoughtThisQuest);
                Element.EnableInClassList(CardLostClass, !row.PadIntact);
                Element.SetEnabled(canTrade && row.PadIntact && (!row.Owned || row.BoughtThisQuest));
            }

            public void Dispose()
            {
                _name.Dispose();
                _cost.Dispose();
                _rule.Dispose();
                _pad.Dispose();
            }
        }

        /// <summary>One Quick Plan button.</summary>
        private sealed class PlanButton : IDisposable
        {
            private readonly LocalizedLabel _name;

            public PlanButton(PlanId id, Action<PlanId> tapped)
            {
                Id = id;
                Element = new Button(() => tapped(Id));
                Element.AddToClassList(SecondaryClass);
                Element.AddToClassList(PlanClass);
                _name = NewLabel(Element, ContentKeys.Name(ContentKeys.Plan, id.Value));
            }

            public PlanId Id { get; }

            public Button Element { get; }

            public void Dispose() => _name.Dispose();
        }

        /// <summary>One pad in the lives row: filled while intact.</summary>
        private sealed class PadMark
        {
            public PadMark(Pad pad)
            {
                Pad = pad;
                Element = new VisualElement();
                Element.AddToClassList(PadClass);
            }

            public Pad Pad { get; }

            public VisualElement Element { get; }

            public void SetLost(bool lost) => Element.EnableInClassList(PadLostClass, lost);
        }

        #endregion
    }
}
