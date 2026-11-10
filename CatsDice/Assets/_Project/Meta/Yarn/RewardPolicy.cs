using System;
using System.Collections.Generic;
using CatsDice.Core.Rules;
using CatsDice.Core.State;

namespace CatsDice.Meta.Yarn
{
    /// <summary>How much Yarn a finished run earns: so much per quest reached plus a bonus for the rank. Placeholder numbers; Remote Config later.</summary>
    public sealed class RewardPolicy
    {
        /// <summary>Creates a policy.</summary>
        /// <param name="yarnPerQuest">Yarn per quest reached.</param>
        /// <param name="rankBonus">Extra Yarn per rank; ranks not listed add nothing.</param>
        public RewardPolicy(int yarnPerQuest, IReadOnlyDictionary<RankId, int> rankBonus)
        {
            if (yarnPerQuest < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(yarnPerQuest), yarnPerQuest, "Yarn per quest cannot be negative.");
            }

            YarnPerQuest = yarnPerQuest;
            RankBonus = rankBonus ?? throw new ArgumentNullException(nameof(rankBonus));
        }

        /// <summary>The placeholder policy: one Yarn per quest, bonus 0 / 2 / 5 / 10 / 20 by rank.</summary>
        public static RewardPolicy Standard { get; } = new RewardPolicy(1, new Dictionary<RankId, int>
        {
            [StandardRanks.Hairball] = 0,
            [StandardRanks.Squire] = 2,
            [StandardRanks.Knight] = 5,
            [StandardRanks.Champion] = 10,
            [StandardRanks.NineLives] = 20,
        });

        /// <summary>Yarn per quest reached.</summary>
        public int YarnPerQuest { get; }

        /// <summary>Extra Yarn per rank.</summary>
        public IReadOnlyDictionary<RankId, int> RankBonus { get; }

        /// <summary>The Yarn a run earns.</summary>
        /// <param name="summary">The finished run.</param>
        /// <returns>The Yarn, zero or more.</returns>
        public int YarnFor(RunSummary summary)
        {
            if (summary is null)
            {
                throw new ArgumentNullException(nameof(summary));
            }

            int bonus = RankBonus.TryGetValue(summary.Rank, out int value) ? value : 0;
            return summary.QuestReached * YarnPerQuest + bonus;
        }
    }
}
