using System;

namespace CatsDice.Core.Simulation
{
    /// <summary>What one simulated run did, beyond the quest it reached.</summary>
    public sealed record RunRecord
    {
        /// <summary>Creates a record that knows only the score; every other count starts at zero.</summary>
        /// <param name="score">The quest reached, at least 1.</param>
        /// <exception cref="ArgumentOutOfRangeException">The score is below 1.</exception>
        public RunRecord(int score)
        {
            if (score < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(score), score, "A run reaches at least quest 1.");
            }

            Score = score;
            QuestsPlayed = score;
        }

        /// <summary>The quest reached.</summary>
        public int Score { get; }

        /// <summary>Quests started, including the one the run ended in.</summary>
        public int QuestsPlayed { get; init; }

        /// <summary>Quests that ended lost.</summary>
        public int QuestsLost { get; init; }

        /// <summary>Lives lost over the run.</summary>
        public int LivesLost { get; init; }

        /// <summary>Lives lost to a shortfall on a quest that was won: the pledges did not cover the tribute.</summary>
        public int LivesLostOnWonQuests { get; init; }

        /// <summary>Arts bought over the run, refunds taken off. An Art later used up or lost with its pad still counts.</summary>
        public int ArtsBought { get; init; }

        /// <summary>The most Treats carried out of a quest.</summary>
        public int PeakCarried { get; init; }

        /// <summary>Boss quests won: rooms of the House conquered, the last room counted every time.</summary>
        public int RoomsConquered { get; init; }

        /// <summary>Dice nudged with Whisker Sense.</summary>
        public int Nudges { get; init; }
    }
}
