using System;
using System.Collections.Generic;
using CatsDice.Core.Rules;

namespace CatsDice.Core.Engine
{
    /// <summary>Maps a quest number to the rank it earns: the highest rank whose threshold is met.</summary>
    public sealed class RankTable
    {
        private readonly IReadOnlyList<RankDefinition> _ranks;

        /// <summary>Creates a table from validated ranks, lowest first with the first at quest 1.</summary>
        /// <param name="ranks">The ranks.</param>
        public RankTable(IReadOnlyList<RankDefinition> ranks)
        {
            _ranks = ranks ?? throw new ArgumentNullException(nameof(ranks));
            if (_ranks.Count == 0)
            {
                throw new ArgumentException("At least one rank is needed.", nameof(ranks));
            }
        }

        /// <summary>The rank for a quest number.</summary>
        /// <param name="quest">The quest reached, at least 1.</param>
        /// <returns>The rank.</returns>
        public RankId RankFor(int quest)
        {
            RankId rank = _ranks[0].Id;
            foreach (RankDefinition candidate in _ranks)
            {
                if (candidate.MinQuests <= quest)
                {
                    rank = candidate.Id;
                }
            }

            return rank;
        }
    }
}
