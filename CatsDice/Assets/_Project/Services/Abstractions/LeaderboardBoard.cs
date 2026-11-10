using System;
using System.Collections.Generic;
using System.Linq;
using CatsDice.Meta.Daily;

namespace CatsDice.Services.Abstractions
{
    /// <summary>A day's standings with the player's own place on them.</summary>
    public sealed record LeaderboardBoard
    {
        /// <summary>Creates a board.</summary>
        /// <param name="day">Any moment of the UTC day.</param>
        /// <param name="entries">The rows, best first, ranks from 1.</param>
        public LeaderboardBoard(DateTime day, IReadOnlyList<LeaderboardEntry> entries)
        {
            Day = DailyCalendar.DayOf(day);
            Entries = entries ?? throw new ArgumentNullException(nameof(entries));
            PlayerEntry = entries.FirstOrDefault(entry => entry.IsPlayer);
        }

        /// <summary>The UTC day.</summary>
        public DateTime Day { get; }

        /// <summary>The rows, best first.</summary>
        public IReadOnlyList<LeaderboardEntry> Entries { get; }

        /// <summary>The player's own row, or null when the player has no score on this day.</summary>
        public LeaderboardEntry? PlayerEntry { get; }

        /// <summary>How many rows the board has.</summary>
        public int Total => Entries.Count;

        /// <summary>The player's percentile from the top ("top 12% of cats today"), rounded up; null without a player row.</summary>
        public int? PlayerPercentile => PlayerEntry is null ? (int?)null : Math.Max(1, (int)Math.Ceiling(PlayerEntry.Rank * 100.0 / Total));
    }
}
