using CatsDice.Core.State;

namespace CatsDice.Core.Events
{
    /// <summary>The quest ended and the winnings were collected. Follows the <see cref="DeedResolved"/> events.</summary>
    public sealed record QuestResolved : IRunEvent
    {
        /// <summary>Creates the event.</summary>
        /// <param name="outcome">Won or lost.</param>
        /// <param name="wonByMark">Whether the win came from hitting the Mark.</param>
        /// <param name="winnings">Treats collected from every paying Deed, stakes included.</param>
        public QuestResolved(QuestOutcome outcome, bool wonByMark, int winnings)
        {
            Outcome = outcome;
            WonByMark = wonByMark;
            Winnings = winnings;
        }

        /// <summary>Won or lost.</summary>
        public QuestOutcome Outcome { get; }

        /// <summary>Whether the win came from hitting the Mark.</summary>
        public bool WonByMark { get; }

        /// <summary>Treats collected, stakes included.</summary>
        public int Winnings { get; }

        /// <inheritdoc />
        public TResult Accept<TResult>(IRunEventVisitor<TResult> visitor) => visitor.Visit(this);
    }
}
