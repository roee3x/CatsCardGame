using System;
using System.Collections.Generic;
using System.Linq;

namespace CatsDice.Core.Simulation
{
    /// <summary>The scores of many simulated runs and the statistics balance decisions are made on.</summary>
    public sealed record SimulationResult
    {
        /// <summary>Creates a result.</summary>
        /// <param name="scores">The quest reached by each run.</param>
        public SimulationResult(IEnumerable<int> scores)
        {
            Scores = (scores ?? throw new ArgumentNullException(nameof(scores))).OrderBy(score => score).ToArray();
            if (Scores.Count == 0)
            {
                throw new ArgumentException("At least one run is needed.", nameof(scores));
            }
        }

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
    }
}
