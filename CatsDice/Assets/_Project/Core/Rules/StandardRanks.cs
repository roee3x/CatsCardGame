using System.Collections.Generic;

namespace CatsDice.Core.Rules
{
    /// <summary>The five ranks of the standard rules. Thresholds mirror the source game's scoring table.</summary>
    public static class StandardRanks
    {
        /// <summary>Quests 1 to 5.</summary>
        public static readonly RankId Hairball = new RankId("hairball");

        /// <summary>Quests 6 to 8.</summary>
        public static readonly RankId Squire = new RankId("squire");

        /// <summary>Quests 9 to 11.</summary>
        public static readonly RankId Knight = new RankId("knight");

        /// <summary>Quests 12 to 14.</summary>
        public static readonly RankId Champion = new RankId("champion");

        /// <summary>Quest 15 and beyond.</summary>
        public static readonly RankId NineLives = new RankId("nine_lives");

        /// <summary>All standard ranks, lowest first.</summary>
        public static IReadOnlyList<RankDefinition> All { get; } = new[]
        {
            new RankDefinition(Hairball, 1),
            new RankDefinition(Squire, 6),
            new RankDefinition(Knight, 9),
            new RankDefinition(Champion, 12),
            new RankDefinition(NineLives, 15),
        };
    }
}
