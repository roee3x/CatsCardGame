using CatsDice.Core.State;

namespace CatsDice.Core.Events
{
    /// <summary>
    /// The last life is about to go and a life can be borrowed. The engine waits for <c>BorrowLife</c> or <c>EndRun</c>.
    /// When borrowing is impossible the engine ends the run on its own and this event is not raised.
    /// </summary>
    public sealed record LastLifeAtStake : IRunEvent
    {
        /// <summary>Creates the event.</summary>
        /// <param name="reason">Why the life is lost.</param>
        public LastLifeAtStake(LifeLossReason reason)
        {
            Reason = reason;
        }

        /// <summary>Why the life is lost.</summary>
        public LifeLossReason Reason { get; }

        /// <inheritdoc />
        public TResult Accept<TResult>(IRunEventVisitor<TResult> visitor) => visitor.Visit(this);
    }
}
