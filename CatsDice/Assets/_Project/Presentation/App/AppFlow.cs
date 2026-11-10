using System;
using System.Threading;
using CatsDice.Meta;
using CatsDice.Meta.Runs;
using CatsDice.Presentation.Run;
using CatsDice.Services.Abstractions;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace CatsDice.Presentation.App
{
    /// <summary>
    /// The screens' state machine: boots the profile and the identity, loads the Meta scene, resumes a saved run or
    /// waits on Title, and swaps the Run scene in and out. The run on screen is handed to the Run scene's scope.
    /// </summary>
    public sealed class AppFlow : IStartable, IDisposable
    {
        #region Fields

        private readonly LifetimeScope _root;
        private readonly ProfileSession _profile;
        private readonly IRunRepository _runs;
        private readonly RunContent _content;
        private readonly RunStarter _starter;
        private readonly SceneLoader _scenes;
        private readonly IAuthService _auth;
        private readonly IAnalyticsService _analytics;
        private readonly CancellationTokenSource _lifetime = new CancellationTokenSource();
        private bool _disposed;
        private bool _transitioning;

        #endregion

        #region Properties

        /// <summary>The run on screen, or null on Title.</summary>
        public ActiveRun? CurrentRun { get; private set; }

        /// <summary>What boot found in the run slot; null before boot.</summary>
        public RunResumeResult? Resume { get; private set; }

        /// <summary>True once the Meta scene is up.</summary>
        public bool IsBooted { get; private set; }

        #endregion

        #region Events

        /// <summary>Raised when a run comes on screen (true) or leaves it (false).</summary>
        public event Action<bool>? RunActiveChanged;

        /// <summary>Raised once boot is done and Title can show.</summary>
        public event Action? Booted;

        #endregion

        #region Constructors

        /// <summary>Creates the flow.</summary>
        /// <param name="root">The root scope, parent of every scene scope.</param>
        /// <param name="profile">The session's profile.</param>
        /// <param name="runs">Where the run in progress is kept.</param>
        /// <param name="content">Rules, roster and plans.</param>
        /// <param name="starter">Starts runs.</param>
        /// <param name="scenes">Loads scenes.</param>
        /// <param name="auth">The player's identity.</param>
        /// <param name="analytics">Where boot is reported.</param>
        public AppFlow(
            LifetimeScope root,
            ProfileSession profile,
            IRunRepository runs,
            RunContent content,
            RunStarter starter,
            SceneLoader scenes,
            IAuthService auth,
            IAnalyticsService analytics)
        {
            _root = root ?? throw new ArgumentNullException(nameof(root));
            _profile = profile ?? throw new ArgumentNullException(nameof(profile));
            _runs = runs ?? throw new ArgumentNullException(nameof(runs));
            _content = content ?? throw new ArgumentNullException(nameof(content));
            _starter = starter ?? throw new ArgumentNullException(nameof(starter));
            _scenes = scenes ?? throw new ArgumentNullException(nameof(scenes));
            _auth = auth ?? throw new ArgumentNullException(nameof(auth));
            _analytics = analytics ?? throw new ArgumentNullException(nameof(analytics));
        }

        #endregion

        #region Public Methods

        /// <inheritdoc />
        public void Start() => AwaitableRunner.Forget(BootAsync(_lifetime.Token));

        /// <summary>Loads the profile, signs in, brings up the Meta scene and resumes a saved run if there is one.</summary>
        /// <param name="cancellationToken">Stops the boot.</param>
        /// <returns>Completes when Title or the resumed run is on screen.</returns>
        public async Awaitable BootAsync(CancellationToken cancellationToken)
        {
            ProfileLoadResult loaded = _profile.Load();
            Resume = _runs.TryResume(_content);
            PlayerIdentity identity = await _auth.SignInAsync(cancellationToken);
            _analytics.Track(AnalyticsEvent.Named("boot")
                .With("profile", loaded.Source.ToString())
                .With("resume", Resume.Status.ToString())
                .With("anonymous", identity.IsAnonymous));
            using (LifetimeScope.EnqueueParent(_root))
            {
                await _scenes.LoadAdditiveAsync(SceneNames.Meta, cancellationToken);
            }

            IsBooted = true;
            try
            {
                if (Resume.Status == RunResumeStatus.Resumed)
                {
                    await TransitionAsync(token => EnterRunAsync(Resume.Run!, token), cancellationToken);
                }
            }
            finally
            {
                Booted?.Invoke();
            }
        }

        /// <summary>Starts a practice run with the selected cat.</summary>
        /// <param name="cancellationToken">Stops the scene load.</param>
        /// <returns>Completes when the run is on screen.</returns>
        public Awaitable StartPracticeAsync(CancellationToken cancellationToken) =>
            TransitionAsync(token => EnterRunAsync(_starter.StartPractice(), token), cancellationToken);

        /// <summary>Leaves the run on screen and starts another practice run.</summary>
        /// <param name="cancellationToken">Stops the scene loads.</param>
        /// <returns>Completes when the new run is on screen.</returns>
        public Awaitable PlayAgainAsync(CancellationToken cancellationToken) =>
            TransitionAsync(
                async token =>
                {
                    await LeaveRunAsync(token);
                    await EnterRunAsync(_starter.StartPractice(), token);
                },
                cancellationToken);

        /// <summary>Leaves the run on screen for Title.</summary>
        /// <param name="cancellationToken">Stops the scene unload.</param>
        /// <returns>Completes when Title is alone on screen.</returns>
        public Awaitable ReturnToTitleAsync(CancellationToken cancellationToken) => TransitionAsync(LeaveRunAsync, cancellationToken);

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

        /// <summary>Runs one scene swap at a time; a tap that lands while one is in flight is dropped.</summary>
        private async Awaitable TransitionAsync(Func<CancellationToken, Awaitable> step, CancellationToken cancellationToken)
        {
            if (_transitioning)
            {
                return;
            }

            _transitioning = true;
            try
            {
                await step(cancellationToken);
            }
            finally
            {
                _transitioning = false;
            }
        }

        /// <summary>Loads the Run scene with the run registered for its scope.</summary>
        private async Awaitable EnterRunAsync(ActiveRun run, CancellationToken cancellationToken)
        {
            if (CurrentRun != null)
            {
                throw new InvalidOperationException("A run is already on screen.");
            }

            CurrentRun = run;
            using (LifetimeScope.EnqueueParent(_root))
            using (LifetimeScope.Enqueue(builder => builder.RegisterInstance(run)))
            {
                await _scenes.LoadAdditiveAsync(SceneNames.Run, cancellationToken);
            }

            RunActiveChanged?.Invoke(true);
        }

        private async Awaitable LeaveRunAsync(CancellationToken cancellationToken)
        {
            if (CurrentRun is null)
            {
                return;
            }

            if (_scenes.IsLoaded(SceneNames.Run))
            {
                await _scenes.UnloadAsync(SceneNames.Run, cancellationToken);
            }

            CurrentRun = null;
            RunActiveChanged?.Invoke(false);
        }

        #endregion
    }
}
