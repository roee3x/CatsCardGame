using System;
using CatsDice.Meta.Daily;

namespace CatsDice.Meta.Runs
{
    /// <summary>
    /// What a run counts for outside the engine: practice, or the ranked attempt of a Quest of the Day. The engine does
    /// not know the difference (it only knows its options); the profile needs it to book the run, and the run save keeps
    /// it so a resumed run is still booked right.
    /// </summary>
    public sealed record RunTicket
    {
        private RunTicket(DateTime? dailyDay)
        {
            DailyDay = dailyDay;
        }

        /// <summary>A run that counts for Yarn, the codex and the counters only.</summary>
        public static RunTicket Practice { get; } = new RunTicket((DateTime?)null);

        /// <summary>The UTC day of the Quest of the Day this run is the ranked attempt of; null for practice.</summary>
        public DateTime? DailyDay { get; }

        /// <summary>True for the ranked attempt of a Quest of the Day.</summary>
        public bool IsRankedDaily => DailyDay != null;

        /// <summary>The ranked attempt of a Quest of the Day.</summary>
        /// <param name="quest">The quest.</param>
        /// <returns>The ticket.</returns>
        public static RunTicket RankedDaily(DailyQuest quest) =>
            new RunTicket((quest ?? throw new ArgumentNullException(nameof(quest))).Day);

        /// <summary>The ranked attempt of the quest on a UTC day, as read back from a save.</summary>
        /// <param name="day">Any moment of that UTC day.</param>
        /// <returns>The ticket.</returns>
        public static RunTicket RankedDailyOn(DateTime day) => new RunTicket(DailyCalendar.DayOf(day));
    }
}
