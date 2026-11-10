using System.Threading;
using UnityEngine;

namespace CatsDice.Presentation.Run
{
    /// <summary>The real clock: waits on the player loop.</summary>
    public sealed class PlayerLoopDelay : IDelay
    {
        /// <inheritdoc />
        public Awaitable WaitAsync(float seconds, CancellationToken cancellationToken) => Awaitable.WaitForSecondsAsync(seconds, cancellationToken);
    }
}
