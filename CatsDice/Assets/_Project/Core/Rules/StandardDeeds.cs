using System.Collections.Generic;

namespace CatsDice.Core.Rules
{
    /// <summary>
    /// The five Deeds of the standard rules. Keys and numbers are the single source of truth; the Data layer is
    /// generated from here. Bounties mirror the source game; see vault Context "Game Identity - Spoiled Home Cat".
    /// </summary>
    public static class StandardDeeds
    {
        /// <summary>Pays x1 when the quest is won. Holds every unpledged Treat.</summary>
        public static readonly DeedId Charge = new DeedId("charge");

        /// <summary>Pays x2 when the quest is won by hitting the Mark.</summary>
        public static readonly DeedId MouseHunt = new DeedId("mouse_hunt");

        /// <summary>Pays x4 when the opening roll is seven.</summary>
        public static readonly DeedId LuckySeven = new DeedId("lucky_seven");

        /// <summary>Pays x15 when the opening roll is eleven.</summary>
        public static readonly DeedId EleventhHour = new DeedId("eleventh_hour");

        /// <summary>Pays x30 when the opening roll is double ones, even though the quest is lost.</summary>
        public static readonly DeedId CatsEyes = new DeedId("cats_eyes");

        /// <summary>All standard Deeds, in display order.</summary>
        public static IReadOnlyList<DeedDefinition> All { get; } = new[]
        {
            new DeedDefinition(Charge, 1, DeedTrigger.QuestWon),
            new DeedDefinition(MouseHunt, 2, DeedTrigger.QuestWonByMark),
            new DeedDefinition(LuckySeven, 4, DeedTrigger.OpeningSeven),
            new DeedDefinition(EleventhHour, 15, DeedTrigger.OpeningEleven),
            new DeedDefinition(CatsEyes, 30, DeedTrigger.OpeningDoubleOnes),
        };
    }
}
