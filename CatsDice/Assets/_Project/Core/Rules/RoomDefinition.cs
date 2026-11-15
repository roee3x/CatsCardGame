using System;
using System.Collections.Generic;

namespace CatsDice.Core.Rules
{
    /// <summary>
    /// A room of the House: a stage of so many quests with one rule twist, guarded by a hazard that is the opponent of
    /// the room's last quest, the boss quest, and holding one upgrade that conquering it unlocks for later runs. The last
    /// room of the rules repeats its length for as long as the run goes.
    /// </summary>
    public sealed record RoomDefinition
    {
        /// <summary>Creates a room definition.</summary>
        /// <param name="id">The stable key.</param>
        /// <param name="firstQuest">The first quest played in the room, at least 1.</param>
        /// <param name="length">How many quests the room lasts, at least 1; the last one is the boss quest.</param>
        /// <param name="boss">The hazard that guards the room.</param>
        /// <exception cref="ArgumentOutOfRangeException">The first quest or the length is below 1.</exception>
        public RoomDefinition(RoomId id, int firstQuest, int length, HazardId boss)
        {
            if (firstQuest < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(firstQuest), firstQuest, "A room starts at quest 1 or later.");
            }

            if (length < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(length), length, "A room lasts at least one quest.");
            }

            Id = id ?? throw new ArgumentNullException(nameof(id));
            FirstQuest = firstQuest;
            Length = length;
            Boss = boss ?? throw new ArgumentNullException(nameof(boss));
        }

        /// <summary>The stable key.</summary>
        public RoomId Id { get; }

        /// <summary>The first quest played in the room.</summary>
        public int FirstQuest { get; }

        /// <summary>How many quests the room lasts; the last one is the boss quest.</summary>
        public int Length { get; }

        /// <summary>The last quest of the room, the boss quest. For the last room of the rules, the first of its boss quests.</summary>
        public int LastQuest => FirstQuest + Length - 1;

        /// <summary>The hazard that guards the room: the opponent of the boss quest.</summary>
        public HazardId Boss { get; }

        /// <summary>The room's rule twist, as traits folded into the rules for every quest played in the room.</summary>
        public IReadOnlyList<TraitDefinition> Twist { get; init; } = Array.Empty<TraitDefinition>();

        /// <summary>
        /// The House upgrade conquering the room unlocks: traits folded into the rules of every room, for every later run
        /// that carries the room among its conquered rooms. See <see cref="State.RunOptions.ConqueredRooms"/>.
        /// </summary>
        public IReadOnlyList<TraitDefinition> Upgrade { get; init; } = Array.Empty<TraitDefinition>();
    }
}
