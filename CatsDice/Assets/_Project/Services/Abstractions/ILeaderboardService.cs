using System;
using System.Threading;
using UnityEngine;

namespace CatsDice.Services.Abstractions
{
    /// <summary>The Quest of the Day standings: one board per UTC day.</summary>
    public interface ILeaderboardService
    {
        /// <summary>Submits a ranked daily score. A lower score than one already submitted for the day changes nothing.</summary>
        /// <param name="score">The score.</param>
        /// <param name="cancellationToken">Cancels the wait.</param>
        /// <returns>Completes when submitted.</returns>
        Awaitable SubmitAsync(DailyScore score, CancellationToken cancellationToken);

        /// <summary>Reads a day's board with the player's own standing.</summary>
        /// <param name="day">Any moment of the UTC day.</param>
        /// <param name="player">Whose standing to mark.</param>
        /// <param name="cancellationToken">Cancels the wait.</param>
        /// <returns>The board.</returns>
        Awaitable<LeaderboardBoard> ReadAsync(DateTime day, PlayerIdentity player, CancellationToken cancellationToken);
    }
}
