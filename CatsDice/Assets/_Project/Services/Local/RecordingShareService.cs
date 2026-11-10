using System;
using System.Threading;
using CatsDice.Services.Abstractions;
using CatsDice.Services.Async;
using UnityEngine;

namespace CatsDice.Services.Local
{
    /// <summary>Sharing without a share sheet: remembers the last card and reports success.</summary>
    public sealed class RecordingShareService : IShareService
    {
        /// <summary>The last card shared, or null.</summary>
        public ShareCard? LastCard { get; private set; }

        /// <summary>How many cards were shared.</summary>
        public int Count { get; private set; }

        /// <inheritdoc />
        public Awaitable<bool> ShareAsync(ShareCard card, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            LastCard = card ?? throw new ArgumentNullException(nameof(card));
            Count++;
            return Awaitables.FromResult(true);
        }
    }
}
