using System.Threading;
using UnityEngine;

namespace CatsDice.Services.Abstractions
{
    /// <summary>
    /// Shows rewarded ads. Whether an ad is offered at all (Remove Ads owned, a ranked run, once per run) is game
    /// policy in the caller; this only shows one and reports what the player did.
    /// </summary>
    public interface IAdsService
    {
        /// <summary>Whether a rewarded ad is loaded for a placement.</summary>
        /// <param name="placement">Where it would show.</param>
        /// <returns>True when a show would not come back <see cref="RewardedAdOutcome.NotReady"/>.</returns>
        bool IsReady(AdPlacement placement);

        /// <summary>Shows a rewarded ad and waits for the player to finish or leave it.</summary>
        /// <param name="placement">Where it shows.</param>
        /// <param name="cancellationToken">Cancels the wait.</param>
        /// <returns>What the player did.</returns>
        Awaitable<RewardedAdOutcome> ShowRewardedAsync(AdPlacement placement, CancellationToken cancellationToken);
    }
}
