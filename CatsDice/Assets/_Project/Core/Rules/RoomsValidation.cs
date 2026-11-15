using System.Collections.Generic;
using System.Linq;

namespace CatsDice.Core.Rules
{
    /// <summary>Checks that the rooms of a rule set tile the quests from 1 without gaps and are guarded by known hazards.</summary>
    internal static class RoomsValidation
    {
        /// <summary>Validates the rooms.</summary>
        /// <param name="rooms">The rooms, first quest first.</param>
        /// <param name="hazards">The hazards a boss may be.</param>
        /// <exception cref="RulesValidationException">The rooms are inconsistent; the message says how.</exception>
        public static void Validate(IReadOnlyList<RoomDefinition> rooms, IReadOnlyList<HazardId> hazards)
        {
            if (rooms.Count == 0)
            {
                throw new RulesValidationException("At least one room is needed.");
            }

            if (rooms[0].FirstQuest != 1)
            {
                throw new RulesValidationException("The first room starts at quest 1 so every quest is played in a room.");
            }

            var seen = new HashSet<string>();
            for (int i = 0; i < rooms.Count; i++)
            {
                RoomDefinition room = rooms[i];
                if (!seen.Add(room.Id.Value))
                {
                    throw new RulesValidationException($"Duplicate room keys: '{room.Id}'.");
                }

                if (i > 0 && room.FirstQuest != rooms[i - 1].LastQuest + 1)
                {
                    throw new RulesValidationException($"Room '{room.Id}' must start right after room '{rooms[i - 1].Id}' ends.");
                }

                if (!hazards.Contains(room.Boss))
                {
                    throw new RulesValidationException($"Room '{room.Id}' is guarded by the unknown hazard '{room.Boss}'.");
                }
            }
        }
    }
}
