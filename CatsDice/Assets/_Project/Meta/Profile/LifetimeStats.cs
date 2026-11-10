using System;
using CatsDice.Core.State;

namespace CatsDice.Meta.Profile
{
    /// <summary>Lifetime counters shown on the profile: runs finished, best quest, quests played, lives lost. Only the profile changes them.</summary>
    public sealed class LifetimeStats
    {
        #region Properties

        /// <summary>Runs finished, abandoned ones included.</summary>
        public int Runs { get; private set; }

        /// <summary>The highest quest reached in any run.</summary>
        public int BestQuest { get; private set; }

        /// <summary>Quests reached, summed over all runs.</summary>
        public int QuestsPlayed { get; private set; }

        /// <summary>Lives lost, summed over all runs.</summary>
        public int LivesLost { get; private set; }

        #endregion

        #region Constructors

        /// <summary>Creates zeroed counters.</summary>
        public LifetimeStats()
        {
        }

        /// <summary>Restores from saved state.</summary>
        /// <param name="runs">Runs finished.</param>
        /// <param name="bestQuest">The highest quest reached.</param>
        /// <param name="questsPlayed">Quests reached over all runs.</param>
        /// <param name="livesLost">Lives lost over all runs.</param>
        /// <exception cref="ArgumentOutOfRangeException">A counter is negative; the exception names it.</exception>
        internal LifetimeStats(int runs, int bestQuest, int questsPlayed, int livesLost)
        {
            Runs = Guard.NonNegative(runs, nameof(runs));
            BestQuest = Guard.NonNegative(bestQuest, nameof(bestQuest));
            QuestsPlayed = Guard.NonNegative(questsPlayed, nameof(questsPlayed));
            LivesLost = Guard.NonNegative(livesLost, nameof(livesLost));
        }

        #endregion

        #region Internal Methods

        /// <summary>Counts a finished run. Only the profile calls this, when it books a run.</summary>
        /// <param name="summary">The run.</param>
        /// <returns>True when the run set a new best quest.</returns>
        internal bool Record(RunSummary summary)
        {
            if (summary is null)
            {
                throw new ArgumentNullException(nameof(summary));
            }

            Runs++;
            QuestsPlayed += summary.QuestReached;
            LivesLost += summary.LivesLost;
            if (summary.QuestReached <= BestQuest)
            {
                return false;
            }

            BestQuest = summary.QuestReached;
            return true;
        }

        #endregion
    }
}
