using System;

namespace CatsDice.Core.Rules
{
    /// <summary>A rank awarded for reaching a number of quests. The highest rank whose threshold is met applies.</summary>
    public sealed record RankDefinition
    {
        /// <summary>Creates a rank definition.</summary>
        /// <param name="id">The stable key.</param>
        /// <param name="minQuests">The lowest quest number that earns this rank, at least 1.</param>
        /// <exception cref="ArgumentOutOfRangeException">The threshold is below 1.</exception>
        public RankDefinition(RankId id, int minQuests)
        {
            if (minQuests < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(minQuests), minQuests, "A rank threshold starts at quest 1.");
            }

            Id = id ?? throw new ArgumentNullException(nameof(id));
            MinQuests = minQuests;
        }

        /// <summary>The stable key.</summary>
        public RankId Id { get; }

        /// <summary>The lowest quest number that earns this rank.</summary>
        public int MinQuests { get; }
    }
}
