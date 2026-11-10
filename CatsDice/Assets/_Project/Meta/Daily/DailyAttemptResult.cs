namespace CatsDice.Meta.Daily
{
    /// <summary>What happened when the player asked to start the ranked daily run.</summary>
    public sealed record DailyAttemptResult
    {
        /// <summary>Creates a result.</summary>
        /// <param name="accepted">True when the attempt was granted; false when today's was already used.</param>
        /// <param name="streak">The streak after the call: consecutive UTC days with a ranked attempt.</param>
        public DailyAttemptResult(bool accepted, int streak)
        {
            Accepted = accepted;
            Streak = streak;
        }

        /// <summary>True when the attempt was granted; false when today's was already used and nothing changed.</summary>
        public bool Accepted { get; }

        /// <summary>The streak after the call.</summary>
        public int Streak { get; }
    }
}
