using System.Collections.Generic;
using System.Threading;
using CatsDice.Services.Abstractions;
using CatsDice.Services.Async;
using UnityEngine;

namespace CatsDice.Services.Local
{
    /// <summary>
    /// Rewarded ads without an ad network: every show comes back at once with the next scripted outcome, or
    /// <see cref="RewardedAdOutcome.Rewarded"/> when nothing is scripted. Remembers what was shown, for tests and the debug overlay.
    /// </summary>
    public sealed class ScriptedAdsService : IAdsService
    {
        #region Fields

        private readonly Queue<RewardedAdOutcome> _script = new Queue<RewardedAdOutcome>();
        private readonly List<AdPlacement> _shown = new List<AdPlacement>();

        #endregion

        #region Properties

        /// <summary>Whether ads report as loaded; true unless <see cref="SetReady"/> said otherwise.</summary>
        public bool Ready { get; private set; } = true;

        /// <summary>Every placement shown, in order.</summary>
        public IReadOnlyList<AdPlacement> Shown => _shown;

        #endregion

        #region Public Methods

        /// <inheritdoc />
        public bool IsReady(AdPlacement placement) => Ready;

        /// <inheritdoc />
        public Awaitable<RewardedAdOutcome> ShowRewardedAsync(AdPlacement placement, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            _shown.Add(placement);
            return Awaitables.FromResult(NextOutcome());
        }

        /// <summary>Makes ads report as loaded or not.</summary>
        /// <param name="ready">True when loaded.</param>
        public void SetReady(bool ready) => Ready = ready;

        /// <summary>Queues the outcome of the next show; outcomes play in order, then <see cref="RewardedAdOutcome.Rewarded"/> again.</summary>
        /// <param name="outcome">The outcome.</param>
        public void Enqueue(RewardedAdOutcome outcome) => _script.Enqueue(outcome);

        #endregion

        #region Private Methods

        private RewardedAdOutcome NextOutcome()
        {
            if (!Ready)
            {
                return RewardedAdOutcome.NotReady;
            }

            return _script.Count > 0 ? _script.Dequeue() : RewardedAdOutcome.Rewarded;
        }

        #endregion
    }
}
