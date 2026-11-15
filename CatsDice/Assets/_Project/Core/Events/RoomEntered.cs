using System;
using CatsDice.Core.Rules;

namespace CatsDice.Core.Events
{
    /// <summary>The run moved into a room of the House; its twist applies from this quest on.</summary>
    public sealed record RoomEntered : IRunEvent
    {
        /// <summary>Creates the event.</summary>
        /// <param name="room">The room entered.</param>
        /// <param name="quest">The first quest played in it.</param>
        /// <param name="lastQuest">The room's boss quest.</param>
        public RoomEntered(RoomId room, int quest, int lastQuest)
        {
            Room = room ?? throw new ArgumentNullException(nameof(room));
            Quest = quest;
            LastQuest = lastQuest;
        }

        /// <summary>The room entered.</summary>
        public RoomId Room { get; }

        /// <summary>The first quest played in it.</summary>
        public int Quest { get; }

        /// <summary>The room's boss quest.</summary>
        public int LastQuest { get; }

        /// <inheritdoc />
        public TResult Accept<TResult>(IRunEventVisitor<TResult> visitor) => visitor.Visit(this);
    }
}
