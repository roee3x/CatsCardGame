using System;
using System.Collections.Generic;
using System.Globalization;
using CatsDice.Core.Random;

namespace CatsDice.Presentation.Run
{
    /// <summary>
    /// Picks Sir Pounce's line for a moment from the pools of the <c>barks</c> string table, seeded from the run so a
    /// replay barks the same, and never repeats the previous line of a pool when it has more than one.
    /// </summary>
    public sealed class BarkSelector
    {
        #region Constants

        /// <summary>Every key starts with this: the table, then the cat whose voice the pools carry.</summary>
        public const string KeyPrefix = "barks.pounce.";
        private const ulong Stream = 0xBA2C;

        private static readonly IReadOnlyDictionary<BarkMood, (string Name, int Count)> s_pools = new Dictionary<BarkMood, (string, int)>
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
        };

        #endregion

        #region Fields

        private readonly Pcg32 _random;
        private readonly Dictionary<BarkMood, int> _last = new Dictionary<BarkMood, int>();

        #endregion

        #region Constructors

        /// <summary>Creates a selector for a run.</summary>
        /// <param name="seed">The run's seed; the selector uses its own stream so the dice are untouched.</param>
        public BarkSelector(ulong seed)
        {
            _random = new Pcg32(seed, Stream);
        }

        #endregion

        #region Public Methods

        /// <summary>The localization key of the next line for a mood.</summary>
        /// <param name="mood">The moment.</param>
        /// <returns>A key such as <c>barks.pounce.roll_good_02</c>.</returns>
        public string Next(BarkMood mood)
        {
            if (!s_pools.TryGetValue(mood, out (string Name, int Count) pool))
            {
                throw new ArgumentOutOfRangeException(nameof(mood), mood, "No bark pool for this mood.");
            }

            int index = _random.NextInt(0, pool.Count);
            if (pool.Count > 1 && _last.TryGetValue(mood, out int last) && index == last)
            {
                index = (index + 1 + _random.NextInt(0, pool.Count - 1)) % pool.Count;
            }

            _last[mood] = index;
            return KeyPrefix + pool.Name + "_" + (index + 1).ToString("00", CultureInfo.InvariantCulture);
        }

        /// <summary>Every key the selector can return, for validation against the table.</summary>
        /// <returns>The keys, pool by pool.</returns>
        public static IEnumerable<string> AllKeys()
        {
            foreach (KeyValuePair<BarkMood, (string Name, int Count)> pool in s_pools)
            {
                for (int i = 1; i <= pool.Value.Count; i++)
                {
                    yield return KeyPrefix + pool.Value.Name + "_" + i.ToString("00", CultureInfo.InvariantCulture);
                }
            }
        }

        #endregion
    }
}
