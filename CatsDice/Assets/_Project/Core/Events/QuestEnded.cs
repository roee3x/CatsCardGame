namespace CatsDice.Core.Events
{
    /// <summary>The quest is fully settled. The engine waits for <c>ContinueToNextQuest</c>.</summary>
    public sealed record QuestEnded : IRunEvent
    {
        /// <summary>Creates the event.</summary>
        /// <param name="quest">The quest that ended.</param>
        /// <param name="carriedTreats">Treats carried into the next quest.</param>
        /// <param name="livesRemaining">Lives left.</param>
        public QuestEnded(int quest, int carriedTreats, int livesRemaining)
        {
            Quest = quest;
            CarriedTreats = carriedTreats;
            LivesRemaining = livesRemaining;
        }

        /// <summary>The quest that ended.</summary>
        public int Quest { get; }

        /// <summary>Treats carried into the next quest.</summary>
        public int CarriedTreats { get; }

        /// <summary>Lives left.</summary>
        public int LivesRemaining { get; }

        /// <inheritdoc />
        public TResult Accept<TResult>(IRunEventVisitor<TResult> visitor) => visitor.Visit(this);
    }
}
