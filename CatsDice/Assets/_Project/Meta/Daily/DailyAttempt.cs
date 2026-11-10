using System;

namespace CatsDice.Meta.Daily
{
    /// <summary>The answer to "start today's ranked run": which quest it is and whether the attempt was granted.</summary>
    public sealed record DailyAttempt
    {
        /// <summary>Creates the answer.</summary>
        /// <param name="quest">The Quest of the Day for the moment the attempt was asked for.</param>
        /// <param name="accepted">True when the attempt was granted.</param>
        /// <param name="streak">The streak after the call.</param>
        public DailyAttempt(DailyQuest quest, bool accepted, int streak)
        {
            Quest = quest ?? throw new ArgumentNullException(nameof(quest));
            Accepted = accepted;
            Streak = streak;
        }

        /// <summary>The quest to play. It may differ from the one the screen showed when midnight passed in between.</summary>
        public DailyQuest Quest { get; }

        /// <summary>True when the attempt was granted; false when the day's attempt was already used and nothing changed.</summary>
        public bool Accepted { get; }

        /// <summary>The streak after the call: consecutive UTC days with a ranked attempt.</summary>
        public int Streak { get; }
    }
}
