using CatsDice.Core.State;

namespace CatsDice.Core.Events
{
    /// <summary>A life must go and the player picks the pad. The engine waits for <c>ForfeitPad</c>.</summary>
    public sealed record LifeLossPending : IRunEvent
    {
        /// <summary>Creates the event.</summary>
        /// <param name="reason">Why the life is lost.</param>
        /// <param name="livesRemaining">Lives before the loss.</param>
        public LifeLossPending(LifeLossReason reason, int livesRemaining)
        {
            Reason = reason;
            LivesRemaining = livesRemaining;
        }

        /// <summary>Why the life is lost.</summary>
        public LifeLossReason Reason { get; }

        /// <summary>Lives before the loss.</summary>
        public int LivesRemaining { get; }

        /// <inheritdoc />
        public TResult Accept<TResult>(IRunEventVisitor<TResult> visitor) => visitor.Visit(this);
    }
}
