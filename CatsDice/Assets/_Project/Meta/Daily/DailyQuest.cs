using System;
using CatsDice.Core.Rules;

namespace CatsDice.Meta.Daily
{
    /// <summary>The Quest of the Day: the same seed and the same cat for every player on one UTC day.</summary>
    public sealed record DailyQuest
    {
        /// <summary>Creates a daily quest.</summary>
        /// <param name="day">The UTC day, date part only.</param>
        /// <param name="seed">The seed every player's dice are drawn from.</param>
        /// <param name="cat">The cat everyone plays.</param>
        public DailyQuest(DateTime day, ulong seed, CatId cat)
        {
            Day = DailyCalendar.DayOf(day);
            Seed = seed;
            Cat = cat ?? throw new ArgumentNullException(nameof(cat));
        }

        /// <summary>The UTC day, date part only.</summary>
        public DateTime Day { get; }

        /// <summary>The seed every player's dice are drawn from.</summary>
        public ulong Seed { get; }

        /// <summary>The cat everyone plays.</summary>
        public CatId Cat { get; }
    }
}
