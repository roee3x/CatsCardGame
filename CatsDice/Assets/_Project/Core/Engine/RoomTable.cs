using System;
using System.Collections.Generic;
using CatsDice.Core.Rules;

namespace CatsDice.Core.Engine
{
    /// <summary>
    /// Maps a quest number to its place in the House. Rooms are contiguous from quest 1; past the last room's first
    /// quest, that room repeats in rounds of its length, with a boss quest at the end of every round.
    /// </summary>
    public sealed class RoomTable
    {
        private readonly IReadOnlyList<RoomDefinition> _rooms;

        /// <summary>Creates a table from validated rooms, first quest first.</summary>
        /// <param name="rooms">The rooms.</param>
        /// <exception cref="ArgumentException">There are no rooms.</exception>
        public RoomTable(IReadOnlyList<RoomDefinition> rooms)
        {
            _rooms = rooms ?? throw new ArgumentNullException(nameof(rooms));
            if (_rooms.Count == 0)
            {
                throw new ArgumentException("At least one room is needed.", nameof(rooms));
            }
        }

        /// <summary>The stage of a quest.</summary>
        /// <param name="quest">The quest number, at least 1.</param>
        /// <returns>The room, the quest's place in it and whether it is the boss quest.</returns>
        /// <exception cref="ArgumentOutOfRangeException">The quest is below 1.</exception>
        public RoomStage StageFor(int quest)
        {
            if (quest < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(quest), quest, "Quests start at 1.");
            }

            RoomDefinition last = _rooms[_rooms.Count - 1];
            if (quest >= last.FirstQuest)
            {
                int questInRound = (quest - last.FirstQuest) % last.Length + 1;
                return new RoomStage(last, questInRound, questInRound == last.Length);
            }

            foreach (RoomDefinition room in _rooms)
            {
                if (quest >= room.FirstQuest && quest <= room.LastQuest)
                {
                    return new RoomStage(room, quest - room.FirstQuest + 1, quest == room.LastQuest);
                }
            }

            throw new InvalidOperationException($"No room covers quest {quest}; the rules were not validated.");
        }
    }
}
