using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using CatsDice.Meta;
using CatsDice.Presentation.App;
using UnityEngine;
using VContainer.Unity;

namespace CatsDice.Presentation.UI
{
    /// <summary>Keeps the title screen in step with the app flow and the profile: hidden behind a run, closed until boot is done, New Run starts a practice run, and the House strip shows the rooms conquered.</summary>
    public sealed class TitleBinder : IStartable, IDisposable
    {
        #region Fields

        private readonly TitleScreen _screen;
        private readonly AppFlow _flow;
        private readonly ProfileSession _profile;
        private readonly RunContent _content;
        private IReadOnlyList<HouseRoomViewModel>? _shownHouse;

        #endregion

        #region Constructors

        /// <summary>Creates the binder.</summary>
        /// <param name="screen">The title on screen.</param>
        /// <param name="flow">Starts runs and says when one is on screen.</param>
        /// <param name="profile">The session's profile, for the House.</param>
        /// <param name="content">The rules, for the rooms of the House.</param>
        public TitleBinder(TitleScreen screen, AppFlow flow, ProfileSession profile, RunContent content)
        {
            _screen = screen ?? throw new ArgumentNullException(nameof(screen));
            _flow = flow ?? throw new ArgumentNullException(nameof(flow));
            _profile = profile ?? throw new ArgumentNullException(nameof(profile));
            _content = content ?? throw new ArgumentNullException(nameof(content));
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
            ShowHouse();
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

        private void OnBooted()
        {
            _screen.SetReady(_flow.CurrentRun == null);
            ShowHouse();
        }

        /// <summary>The House strip from the profile, rebuilt only when a room changed; the run that just ended may have conquered one.</summary>
        private void ShowHouse()
        {
            if (!_profile.IsLoaded)
            {
                return;
            }

            IReadOnlyList<HouseRoomViewModel> rooms = HouseRoomViewModel.ListFor(_content.Rules, _profile.Profile.House);
            if (_shownHouse != null && _shownHouse.SequenceEqual(rooms))
            {
                return;
            }

            _shownHouse = rooms;
            _screen.ShowHouse(rooms);
        }

        private void OnRunActiveChanged(bool active)
        {
            _screen.SetVisible(!active);
            if (!active)
            {
                _screen.SetReady(true);
                ShowHouse();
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
