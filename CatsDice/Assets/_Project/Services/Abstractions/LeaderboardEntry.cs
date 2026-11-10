using System;

namespace CatsDice.Services.Abstractions
{
    /// <summary>One row of a board.</summary>
    public sealed record LeaderboardEntry
    {
        /// <summary>Creates a row.</summary>
        /// <param name="rank">Position from 1.</param>
        /// <param name="displayName">The name shown.</param>
        /// <param name="score">The score.</param>
        /// <param name="isPlayer">True for the player's own row.</param>
        public LeaderboardEntry(int rank, string displayName, DailyScore score, bool isPlayer)
        {
            if (rank < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(rank), rank, "Ranks start at 1.");
            }

            Rank = rank;
            DisplayName = displayName ?? throw new ArgumentNullException(nameof(displayName));
            Score = score ?? throw new ArgumentNullException(nameof(score));
            IsPlayer = isPlayer;
        }

        /// <summary>Position from 1.</summary>
        public int Rank { get; }

        /// <summary>The name shown.</summary>
        public string DisplayName { get; }

        /// <summary>The score.</summary>
        public DailyScore Score { get; }

        /// <summary>True for the player's own row.</summary>
        public bool IsPlayer { get; }
    }
}
