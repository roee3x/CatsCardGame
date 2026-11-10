using System;
using CatsDice.Meta.Daily;

namespace CatsDice.Services.Abstractions
{
    /// <summary>One ranked daily result: quests reached, with lives left and Treats carried as tie-breakers.</summary>
    public sealed record DailyScore
    {
        /// <summary>Creates a score.</summary>
        /// <param name="playerId">Whose.</param>
        /// <param name="day">Any moment of the quest's UTC day.</param>
        /// <param name="questReached">Quests reached.</param>
        /// <param name="livesLeft">Lives left at the end.</param>
        /// <param name="treats">Treats carried at the end.</param>
        public DailyScore(string playerId, DateTime day, int questReached, int livesLeft, int treats)
        {
            if (string.IsNullOrWhiteSpace(playerId))
            {
                throw new ArgumentException("A score needs a player id.", nameof(playerId));
            }

            PlayerId = playerId;
            Day = DailyCalendar.DayOf(day);
            QuestReached = questReached;
            LivesLeft = livesLeft;
            Treats = treats;
        }

        /// <summary>Whose.</summary>
        public string PlayerId { get; }

        /// <summary>The quest's UTC day.</summary>
        public DateTime Day { get; }

        /// <summary>Quests reached.</summary>
        public int QuestReached { get; }

        /// <summary>Lives left at the end.</summary>
        public int LivesLeft { get; }

        /// <summary>Treats carried at the end.</summary>
        public int Treats { get; }

        /// <summary>Orders two scores, best first: more quests, then more lives left, then more Treats.</summary>
        /// <param name="left">A score.</param>
        /// <param name="right">Another score.</param>
        /// <returns>Negative when <paramref name="left"/> is the better score.</returns>
        public static int CompareBestFirst(DailyScore left, DailyScore right)
        {
            if (left is null)
            {
                throw new ArgumentNullException(nameof(left));
            }

            if (right is null)
            {
                throw new ArgumentNullException(nameof(right));
            }

            int byQuest = right.QuestReached.CompareTo(left.QuestReached);
            if (byQuest != 0)
            {
                return byQuest;
            }

            int byLives = right.LivesLeft.CompareTo(left.LivesLeft);
            return byLives != 0 ? byLives : right.Treats.CompareTo(left.Treats);
        }
    }
}
