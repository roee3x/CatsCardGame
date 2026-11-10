using System.Threading;
using UnityEngine;

namespace CatsDice.Services.Abstractions
{
    /// <summary>Hands a share card to the device's share sheet.</summary>
    public interface IShareService
    {
        /// <summary>Opens the share sheet with a card.</summary>
        /// <param name="card">What to share.</param>
        /// <param name="cancellationToken">Cancels the wait.</param>
        /// <returns>True when the sheet opened; false when sharing is unavailable on this device.</returns>
        Awaitable<bool> ShareAsync(ShareCard card, CancellationToken cancellationToken);
    }
}
