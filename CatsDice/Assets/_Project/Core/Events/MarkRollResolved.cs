namespace CatsDice.Core.Events
{
    /// <summary>An accepted roll of the Mark hunt was read.</summary>
    public sealed record MarkRollResolved : IRunEvent
    {
        /// <summary>Creates the event.</summary>
        /// <param name="result">How the roll was read.</param>
        /// <param name="mark">The Mark being hunted.</param>
        public MarkRollResolved(MarkRollResult result, int mark)
        {
            Result = result;
            Mark = mark;
        }

        /// <summary>How the roll was read.</summary>
        public MarkRollResult Result { get; }

        /// <summary>The Mark being hunted.</summary>
        public int Mark { get; }

        /// <inheritdoc />
        public TResult Accept<TResult>(IRunEventVisitor<TResult> visitor) => visitor.Visit(this);
    }
}
