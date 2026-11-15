using System.Collections.Generic;

namespace CatsDice.Core.Rules
{
    /// <summary>
    /// The five rooms of the House, on the rank thresholds. Each has one twist, is guarded by the hazard of the same
    /// place in the life-loss order and unlocks one Whisker Sense upgrade when conquered. The Garden repeats every three
    /// quests. Prototype values; see vault Debates "Playtest 2 - Progression and Agency over the Dice" and the Coin Toss
    /// Register, toss 23, for which upgrade each room holds.
    /// </summary>
    public static class StandardRooms
    {
        /// <summary>Quests 1 to 5: any doubles hit the Mark. Boss: the Bath.</summary>
        public static readonly RoomId LivingRoom = new RoomId("living_room");

        /// <summary>Quests 6 to 8: the Baron lends one more and asks one more. Boss: the Carrier.</summary>
        public static readonly RoomId Kitchen = new RoomId("kitchen");

        /// <summary>Quests 9 to 11: an opening 4 loses too. Boss: the Dragon.</summary>
        public static readonly RoomId Hallway = new RoomId("hallway");

        /// <summary>Quests 12 to 14: Mouse Hunt pays x3. Boss: the Cucumber.</summary>
        public static readonly RoomId Bedroom = new RoomId("bedroom");

        /// <summary>Quest 15 and beyond, in rounds of three: loans and tribute doubled. Boss: the Cone.</summary>
        public static readonly RoomId Garden = new RoomId("garden");

        /// <summary>The bounty Mouse Hunt pays in the Bedroom.</summary>
        public const int BedroomMouseHuntBounty = 3;

        /// <summary>The opening total the Dragon adds to the losing ones in the Hallway.</summary>
        public const int HallwayLosingOpening = 4;

        /// <summary>What the Garden scales loans and tribute by.</summary>
        public const int GardenFactor = 2;

        /// <summary>Quick Study, the Living Room's upgrade: a rerolled landing fills this many notches more.</summary>
        public const int LivingRoomRerollNotches = 1;

        /// <summary>Keen Whiskers, the Kitchen's upgrade: the meter needs this many notches fewer.</summary>
        public const int KitchenNotchesChange = -1;

        /// <summary>Afterglow, the Hallway's upgrade: a nudge leaves this many notches filled.</summary>
        public const int HallwayNotchesAfterNudge = 1;

        /// <summary>Head Start, the Bedroom's upgrade: every quest opens with this many notches filled.</summary>
        public const int BedroomStartingNotches = 1;

        /// <summary>Twitch Discount, the Garden's upgrade: what Whisker Twitch costs.</summary>
        public const int GardenTwitchCost = 2;

        /// <summary>All standard rooms, first quest first.</summary>
        public static IReadOnlyList<RoomDefinition> All { get; } = new[]
        {
            new RoomDefinition(LivingRoom, 1, 5, StandardHazards.Bath)
            {
                Twist = new[] { new TraitDefinition(TraitKind.MarkHitOnDoubles, null, 1) },
                Upgrade = new[] { new TraitDefinition(TraitKind.WhiskerRerollNotches, null, LivingRoomRerollNotches) },
            },
            new RoomDefinition(Kitchen, 6, 3, StandardHazards.VetCarrier)
            {
                Twist = new[]
                {
                    new TraitDefinition(TraitKind.ExtraLoanPerQuest, null, 1),
                    new TraitDefinition(TraitKind.ExtraTributePerQuest, null, 1),
                },
                Upgrade = new[] { new TraitDefinition(TraitKind.WhiskerNotches, null, KitchenNotchesChange) },
            },
            new RoomDefinition(Hallway, 9, 3, StandardHazards.TheDragon)
            {
                Twist = new[] { new TraitDefinition(TraitKind.ExtraLosingOpening, null, HallwayLosingOpening) },
                Upgrade = new[] { new TraitDefinition(TraitKind.WhiskerNotchesAfterNudge, null, HallwayNotchesAfterNudge) },
            },
            new RoomDefinition(Bedroom, 12, 3, StandardHazards.Cucumber)
            {
                Twist = new[] { new TraitDefinition(TraitKind.DeedBountyOverride, StandardDeeds.MouseHunt.Value, BedroomMouseHuntBounty) },
                Upgrade = new[] { new TraitDefinition(TraitKind.WhiskerStartingNotches, null, BedroomStartingNotches) },
            },
            new RoomDefinition(Garden, 15, 3, StandardHazards.ConeOfShame)
            {
                Twist = new[] { new TraitDefinition(TraitKind.LoanAndTributeFactor, null, GardenFactor) },
                Upgrade = new[] { new TraitDefinition(TraitKind.ArtCostOverride, StandardArts.WhiskerTwitch.Value, GardenTwitchCost) },
            },
        };
    }
}
