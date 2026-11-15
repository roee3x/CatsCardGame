using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using CatsDice.Core.Actions;
using CatsDice.Core.Engine;
using CatsDice.Core.Events;
using CatsDice.Core.Rules;
using CatsDice.Core.State;
using CatsDice.Meta.Profile;
using CatsDice.Meta.Runs;
using CatsDice.Presentation.App;
using CatsDice.Services.Abstractions;
using UnityEngine;

namespace CatsDice.Presentation.Run
{
    /// <summary>
    /// Plays one run: turns taps into engine actions, plays the events the engine returns, saves after every accepted
    /// action, prompts for what the phase needs (a pad, the Baron's offer, the next quest) and books the run when it ends.
    /// A tap while events play skips the animation instead of acting.
    /// </summary>
    public sealed class RunPresenter : IDisposable
    {
        #region Constants

        private static readonly IReadOnlyDictionary<QuestPhase, IRunAction> s_diceActions = new Dictionary<QuestPhase, IRunAction>
        {
            [QuestPhase.Pledging] = RollDice.Instance,
            [QuestPhase.MarkHunt] = RollDice.Instance,
            [QuestPhase.RollPending] = AcceptRoll.Instance,
        };

        #endregion

        #region Fields

        private readonly ActiveRun _run;
        private readonly IRunView _view;
        private readonly RunEventPresenter _events;
        private readonly PresentationQueue _queue;
        private readonly RunBookkeeper _bookkeeper;
        private readonly BorrowLifePolicy _borrow;
        private readonly IAdsService _ads;
        private readonly ProfileSession _profile;
        private readonly IReadOnlyDictionary<QuestPhase, Action> _prompts;
        private readonly CancellationTokenSource _lifetime = new CancellationTokenSource();
        private bool _closed;
        private bool _awaitingAd;
        private bool _disposed;

        #endregion

        #region Properties

        /// <summary>The run being played.</summary>
        public ActiveRun Run => _run;

        /// <summary>True while events play or an ad shows; taps then skip instead of acting.</summary>
        public bool IsBusy => _queue.IsPlaying || _awaitingAd;

        /// <summary>The end of the run once it has been booked, else null.</summary>
        public RunEndViewModel? End { get; private set; }

        private QuestPhase Phase => _run.Engine.State.Phase;

        #endregion

        #region Constructors

        /// <summary>Creates the presenter for a run.</summary>
        /// <param name="run">The run.</param>
        /// <param name="view">What draws it.</param>
        /// <param name="events">Turns events into steps.</param>
        /// <param name="queue">Plays the steps.</param>
        /// <param name="bookkeeper">Saves and books the run.</param>
        /// <param name="borrow">Decides the Baron's offer.</param>
        /// <param name="ads">Shows the rewarded ad behind a borrowed life.</param>
        /// <param name="profile">The session's profile.</param>
        public RunPresenter(
            ActiveRun run,
            IRunView view,
            RunEventPresenter events,
            PresentationQueue queue,
            RunBookkeeper bookkeeper,
            BorrowLifePolicy borrow,
            IAdsService ads,
            ProfileSession profile)
        {
            _run = run ?? throw new ArgumentNullException(nameof(run));
            _view = view ?? throw new ArgumentNullException(nameof(view));
            _events = events ?? throw new ArgumentNullException(nameof(events));
            _queue = queue ?? throw new ArgumentNullException(nameof(queue));
            _bookkeeper = bookkeeper ?? throw new ArgumentNullException(nameof(bookkeeper));
            _borrow = borrow ?? throw new ArgumentNullException(nameof(borrow));
            _ads = ads ?? throw new ArgumentNullException(nameof(ads));
            _profile = profile ?? throw new ArgumentNullException(nameof(profile));
            _prompts = new Dictionary<QuestPhase, Action>
            {
                [QuestPhase.LifeLoss] = PromptPad,
                [QuestPhase.LastLifeAtStake] = PromptBorrow,
                [QuestPhase.QuestEnd] = PromptSummary,
                [QuestPhase.RunEnded] = CloseRun,
            };
        }

        #endregion

        #region Public Methods

        /// <summary>Shows the run: a fresh run plays its opening events, a resumed run shows where it stands.</summary>
        /// <returns>Completes when the run is on screen.</returns>
        public async Awaitable StartAsync()
        {
            if (_run.Engine.Log.Count == 0)
            {
                await PlayAsync(_run.Engine.StartEvents);
                return;
            }

            _events.Resume(_run.Engine.State);
            Refresh();
        }

        /// <summary>The dice button: roll, or accept the roll on the table.</summary>
        /// <returns>Completes when the events have played.</returns>
        public Awaitable TapDice() => ApplyAsync(s_diceActions.TryGetValue(Phase, out IRunAction action) ? action : RollDice.Instance);

        /// <summary>Moves one Treat from Charge! onto a Deed.</summary>
        /// <param name="deed">The Deed.</param>
        /// <returns>Completes when the events have played.</returns>
        public Awaitable TapDeed(DeedId deed) => ApplyAsync(new PledgeTreat(deed));

        /// <summary>Clears a Deed: every Treat on it goes back to Charge!.</summary>
        /// <param name="deed">The Deed.</param>
        /// <returns>Completes when the events have played.</returns>
        public Awaitable HoldDeed(DeedId deed) => ClearDeedAsync(deed);

        /// <summary>Buys an Art, or refunds one bought this quest.</summary>
        /// <param name="art">The Art.</param>
        /// <returns>Completes when the events have played.</returns>
        public Awaitable TapArt(ArtId art) => ApplyAsync(_run.Engine.State.ArtsBoughtThisQuest.Contains(art) ? new RefundArt(art) : new BuyArt(art));

        /// <summary>Applies a Quick Plan.</summary>
        /// <param name="plan">The plan.</param>
        /// <returns>Completes when the events have played.</returns>
        public Awaitable TapPlan(PlanId plan) => ApplyAsync(new ApplyQuickPlan(plan));

        /// <summary>Spends a full Whisker Sense meter to turn one of the dice on the table one face up.</summary>
        /// <param name="dieIndex">The die tapped, 0 or 1.</param>
        /// <returns>Completes when the events have played.</returns>
        public Awaitable TapDie(int dieIndex) => ApplyAsync(new NudgeDie(dieIndex, 1));

        /// <summary>Spends a full Whisker Sense meter to turn one of the dice on the table one face down.</summary>
        /// <param name="dieIndex">The die held, 0 or 1.</param>
        /// <returns>Completes when the events have played.</returns>
        public Awaitable HoldDie(int dieIndex) => ApplyAsync(new NudgeDie(dieIndex, -1));

        /// <summary>Uses a reroll Art on the roll on the table.</summary>
        /// <param name="art">The Art.</param>
        /// <param name="dieIndex">The die to reroll, for a one-die Art.</param>
        /// <returns>Completes when the events have played.</returns>
        public Awaitable TapReroll(ArtId art, int? dieIndex) => ApplyAsync(new UseReroll(art, dieIndex));

        /// <summary>Gives up a pad.</summary>
        /// <param name="pad">The pad.</param>
        /// <returns>Completes when the events have played.</returns>
        public Awaitable ChoosePad(Pad pad) => ApplyAsync(new ForfeitPad(pad));

        /// <summary>Takes the Baron's offer: for free, or after the rewarded ad pays out.</summary>
        /// <returns>Completes when the life is borrowed or the offer was refused.</returns>
        public async Awaitable AcceptBorrowAsync()
        {
            if (IsBusy)
            {
                _queue.Skip();
                return;
            }

            BorrowOffer offer = CurrentOffer();
            if (offer == BorrowOffer.Free)
            {
                await ApplyAsync(BorrowLife.Instance);
                return;
            }

            if (offer != BorrowOffer.WatchAd)
            {
                _view.ShowBorrowOffer(offer);
                return;
            }

            RewardedAdOutcome outcome;
            _awaitingAd = true;
            try
            {
                outcome = await _ads.ShowRewardedAsync(AdPlacement.BorrowLife, _lifetime.Token);
            }
            finally
            {
                _awaitingAd = false;
            }

            if (outcome == RewardedAdOutcome.Rewarded)
            {
                await ApplyAsync(BorrowLife.Instance);
                return;
            }

            _view.ShowBorrowOffer(BorrowOffer.AdNotReady);
        }

        /// <summary>Declines the Baron's offer; the run ends.</summary>
        /// <returns>Completes when the events have played.</returns>
        public Awaitable DeclineBorrow() => ApplyAsync(EndRun.Instance);

        /// <summary>Goes on to the next quest.</summary>
        /// <returns>Completes when the events have played.</returns>
        public Awaitable TapNextQuest() => ApplyAsync(ContinueToNextQuest.Instance);

        /// <summary>Gives up the run.</summary>
        /// <returns>Completes when the events have played.</returns>
        public Awaitable ConfirmAbandon() => ApplyAsync(AbandonRun.Instance);

        /// <summary>Finishes whatever is playing at once.</summary>
        public void Skip() => _queue.Skip();

        /// <inheritdoc />
        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;
            _lifetime.Cancel();
            _lifetime.Dispose();
        }

        #endregion

        #region Private Methods

        private async Awaitable ApplyAsync(IRunAction action)
        {
            if (IsBusy)
            {
                _queue.Skip();
                return;
            }

            ApplyResult result = _run.Engine.Apply(action);
            if (!result.Accepted)
            {
                _view.ShowRejection(result.Rejection!.Value);
                return;
            }

            _bookkeeper.SaveProgress(_run);
            await PlayAsync(result.Events);
        }

        private async Awaitable ClearDeedAsync(DeedId deed)
        {
            if (IsBusy)
            {
                _queue.Skip();
                return;
            }

            var events = new List<IRunEvent>();
            while (_run.Engine.State.PledgeOn(deed) > 0)
            {
                ApplyResult result = _run.Engine.Apply(new UnpledgeTreat(deed));
                if (!result.Accepted)
                {
                    _view.ShowRejection(result.Rejection!.Value);
                    break;
                }

                events.AddRange(result.Events);
            }

            if (events.Count == 0)
            {
                return;
            }

            _bookkeeper.SaveProgress(_run);
            await PlayAsync(events);
        }

        private async Awaitable PlayAsync(IReadOnlyList<IRunEvent> events)
        {
            List<PresentationStep> steps = events.Select(runEvent => runEvent.Accept(_events)).ToList();
            await _queue.PlayAsync(steps, _lifetime.Token);
            Refresh();
        }

        /// <summary>Shows the state as it stands and whatever the phase asks the player for.</summary>
        private void Refresh()
        {
            _view.Show(RunViewModel.From(_run));
            if (_prompts.TryGetValue(Phase, out Action prompt))
            {
                prompt();
            }
        }

        /// <summary>Lists the intact pads and recommends the one whose loss costs least.</summary>
        private void PromptPad()
        {
            RunState state = _run.Engine.State;
            _view.ShowPadChooser(state.RemainingPads.ToList(), PadChoice.Cheapest(state, _run.Engine.Rules.Rules));
        }

        private void PromptBorrow() => _view.ShowBorrowOffer(CurrentOffer());

        private void PromptSummary() => _view.ShowQuestSummary(_events.Summary);

        private BorrowOffer CurrentOffer() => _borrow.Decide(_run, _profile.Profile, _ads.IsReady(AdPlacement.BorrowLife));

        /// <summary>Books the run once, then shows its end.</summary>
        private void CloseRun()
        {
            if (_closed)
            {
                return;
            }

            _closed = true;
            RunCompletion completion = _bookkeeper.Close(_run, _events.HazardsSeen);
            RunSummary summary = _run.Engine.State.Summary ?? throw new InvalidOperationException("The run ended without a summary.");
            End = new RunEndViewModel(summary, completion, _profile.Profile.Stats.BestQuest, _run.Ticket.IsRankedDaily);
            _view.ShowRunEnd(End);
        }

        #endregion
    }
}
