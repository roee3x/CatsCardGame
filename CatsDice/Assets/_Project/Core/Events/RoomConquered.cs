using System;
using CatsDice.Core.Rules;

namespace CatsDice.Core.Events
{
    /// <summary>A boss quest was won: the room is conquered and the run carries that out.</summary>
    public sealed record RoomConquered : IRunEvent
    {
        /// <summary>Creates the event.</summary>
        /// <param name="room">The room conquered.</param>
        /// <param name="boss">The hazard that guarded it.</param>
        /// <param name="quest">The quest that conquered it.</param>
        public RoomConquered(RoomId room, HazardId boss, int quest)
        {
            Room = room ?? throw new ArgumentNullException(nameof(room));
            Boss = boss ?? throw new ArgumentNullException(nameof(boss));
            Quest = quest;
        }

        /// <summary>The room conquered.</summary>
        public RoomId Room { get; }

        /// <summary>The hazard that guarded it.</summary>
        public HazardId Boss { get; }

        /// <summary>The quest that conquered it.</summary>
        public int Quest { get; }

        /// <inheritdoc />
        public TResult Accept<TResult>(IRunEventVisitor<TResult> visitor) => visitor.Visit(this);
    }
}
