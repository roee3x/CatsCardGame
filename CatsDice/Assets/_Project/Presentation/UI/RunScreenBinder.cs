using System;
using System.Threading;
using CatsDice.Core.Rules;
using CatsDice.Core.State;
using CatsDice.Presentation.App;
using CatsDice.Presentation.Run;
using VContainer.Unity;

namespace CatsDice.Presentation.UI
{
    /// <summary>Wires the run screen's intents to the presenter, and the run-end buttons to the app flow. Starts the presenter when the scene is up.</summary>
    public sealed class RunScreenBinder : IStartable, IDisposable
    {
        #region Fields

        private readonly RunScreen _screen;
        private readonly RunPresenter _presenter;
        private readonly AppFlow _flow;

        #endregion

        #region Constructors

        /// <summary>Creates the binder.</summary>
        /// <param name="screen">The run on screen.</param>
        /// <param name="presenter">Plays the run.</param>
        /// <param name="flow">Swaps screens when the run ends.</param>
        public RunScreenBinder(RunScreen screen, RunPresenter presenter, AppFlow flow)
        {
            _screen = screen ?? throw new ArgumentNullException(nameof(screen));
            _presenter = presenter ?? throw new ArgumentNullException(nameof(presenter));
            _flow = flow ?? throw new ArgumentNullException(nameof(flow));
        }

        #endregion

        #region Public Methods

        /// <inheritdoc />
        public void Start()
        {
            _screen.DiceTapped += OnDice;
            _screen.DeedTapped += OnDeed;
            _screen.DeedHeld += OnDeedHeld;
            _screen.ArtTapped += OnArt;
            _screen.PlanTapped += OnPlan;
            _screen.RerollTapped += OnReroll;
            _screen.DieTapped += OnDieTapped;
            _screen.DieHeld += OnDieHeld;
            _screen.PadChosen += OnPad;
            _screen.BorrowAccepted += OnBorrowAccepted;
            _screen.BorrowDeclined += OnBorrowDeclined;
            _screen.NextQuestTapped += OnNextQuest;
            _screen.AbandonConfirmed += OnAbandon;
            _screen.PlayAgainTapped += OnPlayAgain;
            _screen.HomeTapped += OnHome;
            AwaitableRunner.Forget(_presenter.StartAsync());
        }

        /// <inheritdoc />
        public void Dispose()
        {
            _screen.DiceTapped -= OnDice;
            _screen.DeedTapped -= OnDeed;
            _screen.DeedHeld -= OnDeedHeld;
            _screen.ArtTapped -= OnArt;
            _screen.PlanTapped -= OnPlan;
            _screen.RerollTapped -= OnReroll;
            _screen.DieTapped -= OnDieTapped;
            _screen.DieHeld -= OnDieHeld;
            _screen.PadChosen -= OnPad;
            _screen.BorrowAccepted -= OnBorrowAccepted;
            _screen.BorrowDeclined -= OnBorrowDeclined;
            _screen.NextQuestTapped -= OnNextQuest;
            _screen.AbandonConfirmed -= OnAbandon;
            _screen.PlayAgainTapped -= OnPlayAgain;
            _screen.HomeTapped -= OnHome;
        }

        #endregion

        #region Private Methods

        private void OnDice() => AwaitableRunner.Forget(_presenter.TapDice());

        private void OnDeed(DeedId deed) => AwaitableRunner.Forget(_presenter.TapDeed(deed));

        private void OnDeedHeld(DeedId deed) => AwaitableRunner.Forget(_presenter.HoldDeed(deed));

        private void OnArt(ArtId art) => AwaitableRunner.Forget(_presenter.TapArt(art));

        private void OnPlan(PlanId plan) => AwaitableRunner.Forget(_presenter.TapPlan(plan));

        private void OnReroll(ArtId art, int? dieIndex) => AwaitableRunner.Forget(_presenter.TapReroll(art, dieIndex));

        private void OnDieTapped(int dieIndex) => AwaitableRunner.Forget(_presenter.TapDie(dieIndex));

        private void OnDieHeld(int dieIndex) => AwaitableRunner.Forget(_presenter.HoldDie(dieIndex));

        private void OnPad(Pad pad) => AwaitableRunner.Forget(_presenter.ChoosePad(pad));

        private void OnBorrowAccepted() => AwaitableRunner.Forget(_presenter.AcceptBorrowAsync());

        private void OnBorrowDeclined() => AwaitableRunner.Forget(_presenter.DeclineBorrow());

        private void OnNextQuest() => AwaitableRunner.Forget(_presenter.TapNextQuest());

        private void OnAbandon() => AwaitableRunner.Forget(_presenter.ConfirmAbandon());

        private void OnPlayAgain() => AwaitableRunner.Forget(_flow.PlayAgainAsync(CancellationToken.None));

        private void OnHome() => AwaitableRunner.Forget(_flow.ReturnToTitleAsync(CancellationToken.None));

        #endregion
    }
}
