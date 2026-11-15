using System;
using System.Collections.Generic;
using System.Linq;

namespace CatsDice.Core.Simulation
{
    /// <summary>The records of many simulated runs and the statistics balance decisions are made on.</summary>
    public sealed record SimulationResult
    {
        #region Constructors

        /// <summary>Creates a result from scores alone; the other counts of each record stay at zero.</summary>
        /// <param name="scores">The quest reached by each run.</param>
        public SimulationResult(IEnumerable<int> scores)
            : this((scores ?? throw new ArgumentNullException(nameof(scores))).Select(score => new RunRecord(score)).ToList())
        {
        }

        /// <summary>Creates a result from full records.</summary>
        /// <param name="records">One record per run.</param>
        /// <exception cref="ArgumentException">No runs.</exception>
        public SimulationResult(IReadOnlyList<RunRecord> records)
        {
            Records = records ?? throw new ArgumentNullException(nameof(records));
            if (Records.Count == 0)
            {
                throw new ArgumentException("At least one run is needed.", nameof(records));
            }

            Scores = Records.Select(record => record.Score).OrderBy(score => score).ToArray();
        }

        #endregion

        #region Properties

        /// <summary>One record per run, in simulation order.</summary>
        public IReadOnlyList<RunRecord> Records { get; }

        /// <summary>The scores, lowest first.</summary>
        public IReadOnlyList<int> Scores { get; }

        /// <summary>How many runs were simulated.</summary>
        public int Runs => Scores.Count;

        /// <summary>The average quest reached.</summary>
        public double Mean => Scores.Average();

        /// <summary>The median quest reached.</summary>
        public int Median => Percentile(50);

        /// <summary>The best quest reached.</summary>
        public int Max => Scores[Scores.Count - 1];

        /// <summary>Quests lost as a share of quests played, over every run.</summary>
        public double QuestLossShare => Records.Sum(record => record.QuestsLost) / (double)Records.Sum(record => record.QuestsPlayed);

        /// <summary>Lives lost on won quests, per run: the pledges did not cover the tribute.</summary>
        public double MeanLivesLostOnWonQuests => Records.Average(record => record.LivesLostOnWonQuests);

        /// <summary>Arts bought and kept, per run.</summary>
        public double MeanArtsBought => Records.Average(record => record.ArtsBought);

        /// <summary>The most Treats carried out of a quest, averaged over runs.</summary>
        public double MeanPeakCarried => Records.Average(record => record.PeakCarried);

        /// <summary>Rooms conquered, per run.</summary>
        public double MeanRoomsConquered => Records.Average(record => record.RoomsConquered);

        /// <summary>Dice nudged with Whisker Sense per run.</summary>
        public double MeanNudges => Records.Average(record => record.Nudges);

        #endregion

        #region Public Methods

        /// <summary>The quest reached by the given share of runs or fewer (nearest-rank method).</summary>
        /// <param name="percent">0 to 100.</param>
        /// <returns>The score at that percentile.</returns>
        public int Percentile(int percent)
        {
            if (percent < 0 || percent > 100)
            {
                throw new ArgumentOutOfRangeException(nameof(percent), percent, "A percentile runs from 0 to 100.");
            }

            int rank = (int)Math.Ceiling(percent / 100.0 * Scores.Count);
            return Scores[Math.Max(rank, 1) - 1];
        }

        /// <summary>The share of runs that reached at least a quest.</summary>
        /// <param name="quest">The quest.</param>
        /// <returns>0 to 1.</returns>
        public double ShareReaching(int quest) => Scores.Count(score => score >= quest) / (double)Scores.Count;

        #endregion
    }
}
