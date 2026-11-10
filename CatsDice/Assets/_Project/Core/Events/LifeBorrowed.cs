namespace CatsDice.Core.Events
{
    /// <summary>The player borrowed a life and keeps the last pad.</summary>
    public sealed record LifeBorrowed : IRunEvent
    {
        /// <summary>Creates the event.</summary>
        /// <param name="livesRemaining">Lives after borrowing.</param>
        public LifeBorrowed(int livesRemaining)
        {
            LivesRemaining = livesRemaining;
        }

        /// <summary>Lives after borrowing.</summary>
        public int LivesRemaining { get; }

        /// <inheritdoc />
        public TResult Accept<TResult>(IRunEventVisitor<TResult> visitor) => visitor.Visit(this);
    }
}
