using System.Threading;
using UnityEngine;

namespace CatsDice.Presentation.Run
{
    /// <summary>Time for presenters: the player loop in the game, an instant answer in tests.</summary>
    public interface IDelay
    {
        /// <summary>Waits a number of seconds, or throws <see cref="System.OperationCanceledException"/> when skipped.</summary>
        /// <param name="seconds">How long.</param>
        /// <param name="cancellationToken">Cancelled when the player skips.</param>
        /// <returns>Completes after the wait.</returns>
        Awaitable WaitAsync(float seconds, CancellationToken cancellationToken);
    }
}
