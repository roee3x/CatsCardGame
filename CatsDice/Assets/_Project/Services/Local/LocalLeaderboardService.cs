using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using CatsDice.Core.Random;
using CatsDice.Meta.Daily;
using CatsDice.Services.Abstractions;
using CatsDice.Services.Async;
using UnityEngine;

namespace CatsDice.Services.Local
{
    /// <summary>
    /// A daily board without a server: a field of bot cats drawn deterministically from the day's seed, plus the scores
    /// submitted on this device, kept in memory. Enough for the Quest of the Day screen to show a rank and a percentile offline.
    /// </summary>
    public sealed class LocalLeaderboardService : ILeaderboardService
    {
        #region Constants

        /// <summary>Mixed into the day's seed for the bot field, so bots and dice never share a stream.</summary>
        public const string BotSalt = "cats-dice-bots-1";

        private const int DefaultBotCount = 199;
        private const int DiceSides = 6;
        private const int DicePerBot = 3;
        private const int QuestOffset = 1;
        private const int LivesLeftOneIn = 4;
        private const int MaxLivesLeft = 2;
        private const int MaxTreats = 30;
        private const string BotIdPrefix = "bot-";

        private static readonly string[] s_botNames =
        {
            "Whiskers", "Mittens", "Biscuit", "Pumpkin", "Noodle", "Pickles", "Mochi", "Waffles",
            "Pepper", "Clover", "Marmalade", "Olive", "Toast", "Bramble", "Jellybean", "Smudge",
            "Tuna", "Ziggy", "Pebble", "Crumpet", "Nutmeg", "Socks", "Pretzel", "Dumpling",
        };

        #endregion

        #region Fields

        private readonly int _botCount;
        private readonly Dictionary<DateTime, Dictionary<string, DailyScore>> _submitted = new Dictionary<DateTime, Dictionary<string, DailyScore>>();

        #endregion

        #region Constructors

        /// <summary>Creates the board with the default field of bots.</summary>
        public LocalLeaderboardService()
            : this(DefaultBotCount)
        {
        }

        /// <summary>Creates the board with a chosen number of bots per day.</summary>
        /// <param name="botCount">Bots per day, zero or more.</param>
        public LocalLeaderboardService(int botCount)
        {
            if (botCount < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(botCount), botCount, "The bot field cannot be negative.");
            }

            _botCount = botCount;
        }

        #endregion

        #region Public Methods

        /// <inheritdoc />
        public Awaitable SubmitAsync(DailyScore score, CancellationToken cancellationToken)
        {
            if (score is null)
            {
                throw new ArgumentNullException(nameof(score));
            }

            cancellationToken.ThrowIfCancellationRequested();
            Dictionary<string, DailyScore> day = ScoresOf(score.Day);
            if (!day.TryGetValue(score.PlayerId, out DailyScore existing) || DailyScore.CompareBestFirst(score, existing) < 0)
            {
                day[score.PlayerId] = score;
            }

            return Awaitables.Completed();
        }

        /// <inheritdoc />
        public Awaitable<LeaderboardBoard> ReadAsync(DateTime day, PlayerIdentity player, CancellationToken cancellationToken)
        {
            if (player is null)
            {
                throw new ArgumentNullException(nameof(player));
            }

            cancellationToken.ThrowIfCancellationRequested();
            DateTime utcDay = DailyCalendar.DayOf(day);
            IEnumerable<(string Name, DailyScore Score)> rows = Bots(utcDay)
                .Concat(SubmittedOn(utcDay).Select(score => (Name: score.PlayerId == player.Id ? string.Empty : score.PlayerId, Score: score)))
                .OrderBy(row => row.Score, Comparer<DailyScore>.Create(DailyScore.CompareBestFirst));
            List<LeaderboardEntry> entries = rows
                .Select((row, index) => new LeaderboardEntry(index + 1, row.Name, row.Score, row.Score.PlayerId == player.Id))
                .ToList();
            return Awaitables.FromResult(new LeaderboardBoard(utcDay, entries));
        }

        #endregion

        #region Private Methods

        /// <summary>The scores submitted on a day, without creating the day.</summary>
        private IEnumerable<DailyScore> SubmittedOn(DateTime day)
        {
            if (_submitted.TryGetValue(day, out Dictionary<string, DailyScore> scores))
            {
                return scores.Values;
            }

            return Enumerable.Empty<DailyScore>();
        }

        /// <summary>The scores submitted on a day, created on first use; for submissions only.</summary>
        private Dictionary<string, DailyScore> ScoresOf(DateTime day)
        {
            if (!_submitted.TryGetValue(day, out Dictionary<string, DailyScore> scores))
            {
                scores = new Dictionary<string, DailyScore>();
                _submitted[day] = scores;
            }

            return scores;
        }

        /// <summary>
        /// The day's bots. Quest reached is 3d6 − 1 (2 to 17, mean 9.5), close to the all-on-Charge! baseline of the balance
        /// simulator (mean 9.9, median 9); lives are rarely left; Treats carried are 0 to <see cref="MaxTreats"/>.
        /// </summary>
        private IEnumerable<(string Name, DailyScore Score)> Bots(DateTime day)
        {
            var rng = new Pcg32(SeedFactory.Daily(day, BotSalt));
            for (int i = 0; i < _botCount; i++)
            {
                int pips = 0;
                for (int die = 0; die < DicePerBot; die++)
                {
                    pips += rng.NextInt(1, DiceSides + 1);
                }

                int quest = pips - QuestOffset;
                int livesLeft = rng.NextInt(0, LivesLeftOneIn) == 0 ? rng.NextInt(1, MaxLivesLeft + 1) : 0;
                int treats = rng.NextInt(0, MaxTreats + 1);
                string id = BotIdPrefix + i.ToString(CultureInfo.InvariantCulture);
                yield return (BotName(i), new DailyScore(id, day, quest, livesLeft, treats));
            }
        }

        private static string BotName(int index)
        {
            string name = s_botNames[index % s_botNames.Length];
            int round = index / s_botNames.Length;
            return round == 0 ? name : name + " " + (round + 1).ToString(CultureInfo.InvariantCulture);
        }

        #endregion
    }
}
