using System;
using System.Collections.Generic;
using CatsDice.Core.Random;
using CatsDice.Core.Rules;

namespace CatsDice.Meta.Daily
{
    /// <summary>
    /// Turns a moment into the Quest of the Day. Pure: the same UTC day and roster always give the same seed and cat,
    /// so every player shares one quest without a server.
    /// </summary>
    public static class DailyCalendar
    {
        #region Constants

        /// <summary>Mixed into every daily seed so another title using the same dates gets other dice. Changing it changes every future daily quest.</summary>
        public const string Salt = "cats-dice-daily-1";

        #endregion

        #region Public Methods

        /// <summary>The UTC day a moment falls on. The input is taken as UTC whatever its <see cref="DateTime.Kind"/>.</summary>
        /// <param name="utc">The moment.</param>
        /// <returns>Midnight of that day, kind UTC.</returns>
        public static DateTime DayOf(DateTime utc) => DateTime.SpecifyKind(utc.Date, DateTimeKind.Utc);

        /// <summary>Whether two days follow each other.</summary>
        /// <param name="earlier">The earlier day.</param>
        /// <param name="later">The later day.</param>
        /// <returns>True when <paramref name="later"/> is the day after <paramref name="earlier"/>.</returns>
        public static bool AreConsecutive(DateTime earlier, DateTime later) => (DayOf(later) - DayOf(earlier)).Days == 1;

        /// <summary>The Quest of the Day for a moment.</summary>
        /// <param name="utcNow">The moment, in UTC.</param>
        /// <param name="roster">The cats the day's cat is drawn from; at least one.</param>
        /// <returns>The quest.</returns>
        public static DailyQuest For(DateTime utcNow, IReadOnlyList<CatDefinition> roster)
        {
            if (roster is null)
            {
                throw new ArgumentNullException(nameof(roster));
            }

            if (roster.Count == 0)
            {
                throw new ArgumentException("The roster needs at least one cat.", nameof(roster));
            }

            DateTime day = DayOf(utcNow);
            ulong seed = SeedFactory.Daily(day, Salt);
            CatDefinition cat = roster[(int)(seed % (ulong)roster.Count)];
            return new DailyQuest(day, seed, cat.Id);
        }

        #endregion
    }
}
