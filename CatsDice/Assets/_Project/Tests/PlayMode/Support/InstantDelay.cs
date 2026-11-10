using System.Threading;
using CatsDice.Presentation.Run;
using CatsDice.Services.Async;
using UnityEngine;

namespace CatsDice.Tests.PlayMode.Support
{
    /// <summary>A delay that is over before it starts; a cancelled token still cancels.</summary>
    internal sealed class InstantDelay : IDelay
    {
        public Awaitable WaitAsync(float seconds, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            return Awaitables.Completed();
        }
    }
}
