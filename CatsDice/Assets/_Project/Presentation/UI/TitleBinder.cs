using System;
using System.Threading;
using CatsDice.Presentation.App;
using UnityEngine;
using VContainer.Unity;

namespace CatsDice.Presentation.UI
{
    /// <summary>Keeps the title screen in step with the app flow: hidden behind a run, closed until boot is done, and New Run starts a practice run.</summary>
    public sealed class TitleBinder : IStartable, IDisposable
    {
        #region Fields

        private readonly TitleScreen _screen;
        private readonly AppFlow _flow;

        #endregion

        #region Constructors

        /// <summary>Creates the binder.</summary>
        /// <param name="screen">The title on screen.</param>
        /// <param name="flow">Starts runs and says when one is on screen.</param>
        public TitleBinder(TitleScreen screen, AppFlow flow)
        {
            _screen = screen ?? throw new ArgumentNullException(nameof(screen));
            _flow = flow ?? throw new ArgumentNullException(nameof(flow));
        }

        #endregion

        #region Public Methods

        /// <inheritdoc />
        public void Start()
        {
            _screen.PlayTapped += OnPlay;
            _flow.Booted += OnBooted;
            _flow.RunActiveChanged += OnRunActiveChanged;
            _screen.SetReady(_flow.IsBooted && _flow.CurrentRun == null);
            _screen.SetVisible(_flow.CurrentRun == null);
        }

        /// <inheritdoc />
        public void Dispose()
        {
            _screen.PlayTapped -= OnPlay;
            _flow.Booted -= OnBooted;
            _flow.RunActiveChanged -= OnRunActiveChanged;
        }

        #endregion

        #region Private Methods

        private void OnBooted() => _screen.SetReady(_flow.CurrentRun == null);

        private void OnRunActiveChanged(bool active)
        {
            _screen.SetVisible(!active);
            if (!active)
            {
                _screen.SetReady(true);
            }
        }

        private void OnPlay()
        {
            if (!_screen.IsReady)
            {
                return;
            }

            AwaitableRunner.Forget(PlayAsync());
        }

        private async Awaitable PlayAsync()
        {
            _screen.SetReady(false);
            try
            {
                await _flow.StartPracticeAsync(CancellationToken.None);
            }
            catch (Exception)
            {
                _screen.SetReady(true);
                throw;
            }
        }

        #endregion
    }
}
