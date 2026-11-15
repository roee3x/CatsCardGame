using System;
using CatsDice.Core.Rules;

namespace CatsDice.Core.Engine
{
    /// <summary>Where a quest stands in the House: its room, its place in the room and whether it is the room's boss quest.</summary>
    public sealed record RoomStage
    {
        /// <summary>Creates a stage.</summary>
        /// <param name="room">The room.</param>
        /// <param name="questInRoom">The quest's place in the room, 1 for the first.</param>
        /// <param name="isBossQuest">Whether the quest is the room's last, the boss quest.</param>
        public RoomStage(RoomDefinition room, int questInRoom, bool isBossQuest)
        {
            Room = room ?? throw new ArgumentNullException(nameof(room));
            QuestInRoom = questInRoom;
            IsBossQuest = isBossQuest;
        }

        /// <summary>The room.</summary>
        public RoomDefinition Room { get; }

        /// <summary>The quest's place in the room, 1 for the first.</summary>
        public int QuestInRoom { get; }

        /// <summary>Whether the quest is the room's last, the boss quest.</summary>
        public bool IsBossQuest { get; }
    }
}
