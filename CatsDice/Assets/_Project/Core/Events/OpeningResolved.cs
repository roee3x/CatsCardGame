namespace CatsDice.Core.Events
{
    /// <summary>The accepted opening roll was read.</summary>
    public sealed record OpeningResolved : IRunEvent
    {
        /// <summary>Creates the event.</summary>
        /// <param name="result">How the roll was read.</param>
        /// <param name="mark">The Mark set, or null when the quest ended at once.</param>
        public OpeningResolved(OpeningResult result, int? mark)
        {
            Result = result;
            Mark = mark;
        }

        /// <summary>How the roll was read.</summary>
        public OpeningResult Result { get; }

        /// <summary>The Mark set, or null when the quest ended at once.</summary>
        public int? Mark { get; }

        /// <inheritdoc />
        public TResult Accept<TResult>(IRunEventVisitor<TResult> visitor) => visitor.Visit(this);
    }
}
