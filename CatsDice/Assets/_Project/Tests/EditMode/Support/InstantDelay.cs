using System.Threading;
using CatsDice.Presentation.Run;
using CatsDice.Services.Async;
using UnityEngine;

namespace CatsDice.Tests.EditMode.Support
{
    /// <summary>A delay that is over before it starts, so animations play synchronously; a cancelled token still cancels.</summary>
    internal sealed class InstantDelay : IDelay
    {
        public int Waits { get; private set; }

        public Awaitable WaitAsync(float seconds, CancellationToken cancellationToken)
        {
            Waits++;
            cancellationToken.ThrowIfCancellationRequested();
            return Awaitables.Completed();
        }
    }
}
