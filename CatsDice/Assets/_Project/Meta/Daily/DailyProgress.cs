using System;

namespace CatsDice.Meta.Daily
{
    /// <summary>
    /// The player's standing in the Quest of the Day: one ranked attempt per UTC day (practice is unlimited and not
    /// tracked here), the streak of consecutive days played, and the best quest reached.
    /// </summary>
    public sealed class DailyProgress
    {
        #region Constructors

        /// <summary>Creates a fresh record: no attempts yet.</summary>
        public DailyProgress()
        {
        }

        /// <summary>Restores from saved state.</summary>
        /// <param name="lastAttemptDay">The UTC day of the last ranked attempt, or null.</param>
        /// <param name="streak">The streak as of that day.</param>
        /// <param name="bestQuest">The best quest reached in a ranked run.</param>
        /// <param name="attempts">Ranked attempts ever started.</param>
        internal DailyProgress(DateTime? lastAttemptDay, int streak, int bestQuest, int attempts)
        {
            if (streak < 0 || bestQuest < 0 || attempts < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(streak), "Daily counters cannot be negative.");
            }

            LastAttemptDay = lastAttemptDay is DateTime day ? DailyCalendar.DayOf(day) : (DateTime?)null;
            Streak = streak;
            BestQuest = bestQuest;
            Attempts = attempts;
        }

        #endregion

        #region Properties

        /// <summary>The UTC day of the last ranked attempt, or null before the first.</summary>
        public DateTime? LastAttemptDay { get; private set; }

        /// <summary>Consecutive UTC days with a ranked attempt, as of <see cref="LastAttemptDay"/>.</summary>
        public int Streak { get; private set; }

        /// <summary>The best quest reached in a ranked run.</summary>
        public int BestQuest { get; private set; }

        /// <summary>Ranked attempts ever started.</summary>
        public int Attempts { get; private set; }

        #endregion

        #region Public Methods

        /// <summary>Whether today's ranked attempt is still available.</summary>
        /// <param name="utcNow">The moment, in UTC.</param>
        /// <returns>True when no ranked run was started on that UTC day.</returns>
        public bool CanAttempt(DateTime utcNow) => LastAttemptDay != DailyCalendar.DayOf(utcNow);

        /// <summary>The streak as the player sees it now: the recorded streak while it is still alive, else zero.</summary>
        /// <param name="utcNow">The moment, in UTC.</param>
        /// <returns>The streak when the last attempt was today or yesterday; otherwise zero.</returns>
        public int StreakAsOf(DateTime utcNow)
        {
            if (!(LastAttemptDay is DateTime last))
            {
                return 0;
            }

            DateTime today = DailyCalendar.DayOf(utcNow);
            return last == today || DailyCalendar.AreConsecutive(last, today) ? Streak : 0;
        }

        /// <summary>Uses today's ranked attempt.</summary>
        /// <param name="utcNow">The moment, in UTC.</param>
        /// <returns>Accepted with the new streak, or refused when the day's attempt was already used.</returns>
        public DailyAttemptResult BeginAttempt(DateTime utcNow)
        {
            DateTime today = DailyCalendar.DayOf(utcNow);
            if (!CanAttempt(today))
            {
                return new DailyAttemptResult(false, Streak);
            }

            Streak = LastAttemptDay is DateTime last && DailyCalendar.AreConsecutive(last, today) ? Streak + 1 : 1;
            LastAttemptDay = today;
            Attempts++;
            return new DailyAttemptResult(true, Streak);
        }

        /// <summary>Records the quest a ranked run reached.</summary>
        /// <param name="questReached">The quest reached.</param>
        /// <returns>True when it beats the best so far.</returns>
        public bool RecordScore(int questReached)
        {
            if (questReached <= BestQuest)
            {
                return false;
            }

            BestQuest = questReached;
            return true;
        }

        #endregion
    }
}
