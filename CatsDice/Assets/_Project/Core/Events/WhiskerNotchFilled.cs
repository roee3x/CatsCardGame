namespace CatsDice.Core.Events
{
    /// <summary>Dice landed and filled one notch of Whisker Sense. When the meter is full the pending dice may be nudged.</summary>
    public sealed record WhiskerNotchFilled : IRunEvent
    {
        /// <summary>Creates the event.</summary>
        /// <param name="notches">Notches filled now.</param>
        /// <param name="needed">Notches that fill the meter.</param>
        public WhiskerNotchFilled(int notches, int needed)
        {
            Notches = notches;
            Needed = needed;
        }

        /// <summary>Notches filled now.</summary>
        public int Notches { get; }

        /// <summary>Notches that fill the meter.</summary>
        public int Needed { get; }

        /// <summary>Whether this notch filled the meter.</summary>
        public bool IsFull => Notches >= Needed;

        /// <inheritdoc />
        public TResult Accept<TResult>(IRunEventVisitor<TResult> visitor) => visitor.Visit(this);
    }
}
