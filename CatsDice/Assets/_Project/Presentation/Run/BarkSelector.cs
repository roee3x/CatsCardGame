using System;
using System.Collections.Generic;
using System.Globalization;
using CatsDice.Core.Random;

namespace CatsDice.Presentation.Run
{
    /// <summary>
    /// Picks a bark key for a speaker and a mood from fixed pools, seeded so a replayed run says the same lines, and
    /// never repeats a pool's last line twice in a row. Pool sizes are the single source of truth for how many lines
    /// each mood has; the text itself lives in the <c>barks</c> table.
    /// </summary>
    public sealed class BarkSelector
    {
        #region Constants

        /// <summary>The key prefix of Sir Pounce's lines.</summary>
        public const string KeyPrefix = "barks.pounce.";

        /// <summary>The key prefix of the Baron's lines.</summary>
        public const string BaronKeyPrefix = "barks.baron.";

        private const ulong Stream = 0xBA2C;

        private static readonly IReadOnlyDictionary<BarkSpeaker, string> s_prefixes = new Dictionary<BarkSpeaker, string>
        {
            [BarkSpeaker.Pounce] = KeyPrefix,
            [BarkSpeaker.Baron] = BaronKeyPrefix,
        };

        private static readonly IReadOnlyDictionary<BarkSpeaker, IReadOnlyDictionary<BarkMood, (string Name, int Count)>> s_pools =
            new Dictionary<BarkSpeaker, IReadOnlyDictionary<BarkMood, (string, int)>>
            {
                [BarkSpeaker.Pounce] = new Dictionary<BarkMood, (string, int)>
                {
                    [BarkMood.QuestStart] = ("quest_start", 3),
                    [BarkMood.MarkSet] = ("mark_set", 2),
                    [BarkMood.RollGood] = ("roll_good", 3),
                    [BarkMood.MarkMiss] = ("mark_miss", 2),
                    [BarkMood.RollBad] = ("roll_bad", 3),
                    [BarkMood.Reroll] = ("reroll", 2),
                    [BarkMood.TributePaid] = ("tribute_paid", 2),
                    [BarkMood.TributeShort] = ("tribute_short", 2),
                    [BarkMood.LifeLost] = ("life_lost", 3),
                    [BarkMood.RankUp] = ("rank_up", 2),
                    [BarkMood.BigWin] = ("big_win", 2),
                    [BarkMood.RunEnd] = ("run_end", 2),
                    [BarkMood.BorrowOffer] = ("borrow_offer", 1),
                    [BarkMood.BossQuest] = ("boss_quest", 2),
                    [BarkMood.RoomConquered] = ("room_conquered", 2),
                    [BarkMood.WhiskerSenseReady] = ("whisker_ready", 2),
                    [BarkMood.Nudge] = ("nudge", 2),
                },
                [BarkSpeaker.Baron] = new Dictionary<BarkMood, (string, int)>
                {
                    [BarkMood.QuestStart] = ("quest_start", 2),
                    [BarkMood.TributePaid] = ("tribute_paid", 2),
                    [BarkMood.TributeShort] = ("tribute_short", 2),
                    [BarkMood.RunEnd] = ("run_end", 1),
                    [BarkMood.BorrowOffer] = ("borrow_offer", 1),
                    [BarkMood.BossQuest] = ("boss_quest", 2),
                    [BarkMood.RoomConquered] = ("room_conquered", 1),
                    [BarkMood.Nudge] = ("nudge", 1),
                },
            };

        #endregion

        #region Fields

        private readonly Pcg32 _random;
        private readonly Dictionary<(BarkSpeaker Speaker, BarkMood Mood), int> _last = new Dictionary<(BarkSpeaker, BarkMood), int>();

        #endregion

        #region Constructors

        /// <summary>Creates a selector.</summary>
        /// <param name="seed">The run's seed, so a replay says the same lines.</param>
        public BarkSelector(ulong seed)
        {
            _random = new Pcg32(seed, Stream);
        }

        #endregion

        #region Public Methods

        /// <summary>Picks one of Sir Pounce's lines for a mood.</summary>
        /// <param name="mood">The moment.</param>
        /// <returns>A key in the <c>barks</c> table.</returns>
        public string Next(BarkMood mood) => Next(BarkSpeaker.Pounce, mood);

        /// <summary>Picks a line for a speaker and a mood, never the same line as last time for that pair.</summary>
        /// <param name="speaker">Who speaks.</param>
        /// <param name="mood">The moment.</param>
        /// <returns>A key in the <c>barks</c> table.</returns>
        /// <exception cref="ArgumentOutOfRangeException">The speaker has no lines for that mood; see <see cref="Has"/>.</exception>
        public string Next(BarkSpeaker speaker, BarkMood mood)
        {
            if (!s_pools[speaker].TryGetValue(mood, out (string Name, int Count) pool))
            {
                throw new ArgumentOutOfRangeException(nameof(mood), mood, $"{speaker} has no lines for this mood.");
            }

            int index = _random.NextInt(0, pool.Count);
            if (pool.Count > 1 && _last.TryGetValue((speaker, mood), out int last) && index == last)
            {
                index = (index + 1 + _random.NextInt(0, pool.Count - 1)) % pool.Count;
            }

            _last[(speaker, mood)] = index;
            return Key(speaker, pool.Name, index + 1);
        }

        /// <summary>Whether a speaker has lines for a mood.</summary>
        /// <param name="speaker">Who speaks.</param>
        /// <param name="mood">The moment.</param>
        /// <returns>True when <see cref="Next(BarkSpeaker, BarkMood)"/> would succeed.</returns>
        public static bool Has(BarkSpeaker speaker, BarkMood mood) => s_pools[speaker].ContainsKey(mood);

        /// <summary>Every key the selector can return, for both speakers.</summary>
        /// <returns>The keys.</returns>
        public static IEnumerable<string> AllKeys()
        {
            foreach (KeyValuePair<BarkSpeaker, IReadOnlyDictionary<BarkMood, (string Name, int Count)>> speaker in s_pools)
            {
                foreach (KeyValuePair<BarkMood, (string Name, int Count)> pool in speaker.Value)
                {
                    for (int i = 1; i <= pool.Value.Count; i++)
                    {
                        yield return Key(speaker.Key, pool.Value.Name, i);
                    }
                }
            }
        }

        #endregion

        #region Private Methods

        private static string Key(BarkSpeaker speaker, string pool, int number) =>
            s_prefixes[speaker] + pool + "_" + number.ToString("00", CultureInfo.InvariantCulture);

        #endregion
    }
}
