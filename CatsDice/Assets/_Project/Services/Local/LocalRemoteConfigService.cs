using System;
using System.Threading;
using CatsDice.Services.Abstractions;
using CatsDice.Services.Async;
using UnityEngine;

namespace CatsDice.Services.Local
{
    /// <summary>Remote values without a server: the snapshot the composition root hands in, replaceable for tests and the debug overlay.</summary>
    public sealed class LocalRemoteConfigService : IRemoteConfigService
    {
        /// <inheritdoc />
        public RemoteValues Values { get; private set; }

        /// <summary>Creates the service.</summary>
        /// <param name="values">The values to serve.</param>
        public LocalRemoteConfigService(RemoteValues values)
        {
            Values = values ?? throw new ArgumentNullException(nameof(values));
        }

        /// <inheritdoc />
        public Awaitable FetchAsync(CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            return Awaitables.Completed();
        }

        /// <summary>Swaps the snapshot, as a fetch would.</summary>
        /// <param name="values">The new values.</param>
        public void Replace(RemoteValues values) => Values = values ?? throw new ArgumentNullException(nameof(values));
    }
}
