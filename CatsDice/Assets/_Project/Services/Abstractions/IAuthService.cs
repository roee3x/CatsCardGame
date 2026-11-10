using System.Threading;
using UnityEngine;

namespace CatsDice.Services.Abstractions
{
    /// <summary>Who the player is to the services: an anonymous identity that stays the same across launches.</summary>
    public interface IAuthService
    {
        /// <summary>The signed-in identity, or null before <see cref="SignInAsync"/> completes.</summary>
        PlayerIdentity? Current { get; }

        /// <summary>Signs in, creating the identity on first launch.</summary>
        /// <param name="cancellationToken">Cancels the wait.</param>
        /// <returns>The identity.</returns>
        Awaitable<PlayerIdentity> SignInAsync(CancellationToken cancellationToken);
    }
}
