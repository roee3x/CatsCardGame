using System;

namespace CatsDice.Core.Time
{
    /// <summary>
    /// The clock the game reads instead of <c>DateTime.Now</c>. The app injects the system clock; tests inject a fixed
    /// one, so daily quests, streaks and ledger timestamps are reproducible.
    /// </summary>
    public interface IClock
    {
        /// <summary>The current moment in UTC.</summary>
        DateTime UtcNow { get; }
    }
}
