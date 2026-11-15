using System;
using CatsDice.Core.Rules;

namespace CatsDice.Core.Events
{
    /// <summary>A room's boss quest opened: its hazard is the opponent, and the Baron lends and asks more.</summary>
    public sealed record BossQuestStarted : IRunEvent
    {
        /// <summary>Creates the event.</summary>
        /// <param name="room">The room whose boss quest this is.</param>
        /// <param name="boss">The hazard guarding the room.</param>
        /// <param name="quest">The quest number.</param>
        /// <param name="loan">Treats the Baron lends for it.</param>
        /// <param name="tribute">Treats the Baron wants back when it is won.</param>
        public BossQuestStarted(RoomId room, HazardId boss, int quest, int loan, int tribute)
        {
            Room = room ?? throw new ArgumentNullException(nameof(room));
            Boss = boss ?? throw new ArgumentNullException(nameof(boss));
            Quest = quest;
            Loan = loan;
            Tribute = tribute;
        }

        /// <summary>The room whose boss quest this is.</summary>
        public RoomId Room { get; }

        /// <summary>The hazard guarding the room.</summary>
        public HazardId Boss { get; }

        /// <summary>The quest number.</summary>
        public int Quest { get; }

        /// <summary>Treats the Baron lends for it.</summary>
        public int Loan { get; }

        /// <summary>Treats the Baron wants back when it is won, as the quest ledger counts them at the start of the quest.</summary>
        public int Tribute { get; }

        /// <inheritdoc />
        public TResult Accept<TResult>(IRunEventVisitor<TResult> visitor) => visitor.Visit(this);
    }
}
