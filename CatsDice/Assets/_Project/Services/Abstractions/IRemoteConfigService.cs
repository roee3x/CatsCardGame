using System.Threading;
using UnityEngine;

namespace CatsDice.Services.Abstractions
{
    /// <summary>Values tuned without a release: the daily salt, prices, frequencies. Game code reads with a fallback and never waits on a fetch.</summary>
    public interface IRemoteConfigService
    {
        /// <summary>The values as last fetched, or the defaults before any fetch.</summary>
        RemoteValues Values { get; }

        /// <summary>Refreshes <see cref="Values"/>. A failed fetch keeps the previous values.</summary>
        /// <param name="cancellationToken">Cancels the wait.</param>
        /// <returns>Completes when the fetch ended, one way or the other.</returns>
        Awaitable FetchAsync(CancellationToken cancellationToken);
    }
}
