using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using CatsDice.Core.Actions;
using CatsDice.Core.Rules;

namespace CatsDice.Core.Replay
{
    /// <summary>
    /// Writes actions as short text lines such as <c>pledge:mouse_hunt</c>, <c>reroll:whisker_twitch:1</c> or <c>nudge:0:up</c> and reads
    /// them back. The save file and the share link carry this form; the vocabulary is frozen once a version ships.
    /// Decoding is strict: a wrong number of segments, a numeric pad or an unknown verb is a <see cref="FormatException"/>,
    /// so a corrupted log fails fast instead of replaying a different run.
    /// </summary>
    public static class RunActionCodec
    {
        #region Constants

        private const char Separator = ':';

        #endregion

        #region Fields

        private static readonly IReadOnlyDictionary<Type, Func<IRunAction, string>> s_encoders = new Dictionary<Type, Func<IRunAction, string>>
        {
            [typeof(PledgeTreat)] = action => Join("pledge", ((PledgeTreat)action).Deed.Value),
            [typeof(UnpledgeTreat)] = action => Join("unpledge", ((UnpledgeTreat)action).Deed.Value),
            [typeof(BuyArt)] = action => Join("buy", ((BuyArt)action).Art.Value),
            [typeof(RefundArt)] = action => Join("refund", ((RefundArt)action).Art.Value),
            [typeof(ApplyQuickPlan)] = action => Join("plan", ((ApplyQuickPlan)action).Plan.Value),
            [typeof(RollDice)] = action => "roll",
            [typeof(AcceptRoll)] = action => "accept",
            [typeof(UseReroll)] = action => EncodeReroll((UseReroll)action),
            [typeof(NudgeDie)] = action => EncodeNudge((NudgeDie)action),
            [typeof(ForfeitPad)] = action => Join("forfeit", PadName(((ForfeitPad)action).Pad)),
            [typeof(ContinueToNextQuest)] = action => "continue",
            [typeof(BorrowLife)] = action => "borrow",
            [typeof(EndRun)] = action => "end",
            [typeof(AbandonRun)] = action => "abandon",
        };

        private static readonly IReadOnlyDictionary<string, Decoder> s_decoders = new Dictionary<string, Decoder>
        {
            ["pledge"] = new Decoder(1, 1, parts => new PledgeTreat(new DeedId(parts[1]))),
            ["unpledge"] = new Decoder(1, 1, parts => new UnpledgeTreat(new DeedId(parts[1]))),
            ["buy"] = new Decoder(1, 1, parts => new BuyArt(new ArtId(parts[1]))),
            ["refund"] = new Decoder(1, 1, parts => new RefundArt(new ArtId(parts[1]))),
            ["plan"] = new Decoder(1, 1, parts => new ApplyQuickPlan(new PlanId(parts[1]))),
            ["roll"] = new Decoder(0, 0, parts => RollDice.Instance),
            ["accept"] = new Decoder(0, 0, parts => AcceptRoll.Instance),
            ["reroll"] = new Decoder(1, 2, DecodeReroll),
            ["nudge"] = new Decoder(2, 2, DecodeNudge),
            ["forfeit"] = new Decoder(1, 1, parts => new ForfeitPad(ParsePad(parts[1]))),
            ["continue"] = new Decoder(0, 0, parts => ContinueToNextQuest.Instance),
            ["borrow"] = new Decoder(0, 0, parts => BorrowLife.Instance),
            ["end"] = new Decoder(0, 0, parts => EndRun.Instance),
            ["abandon"] = new Decoder(0, 0, parts => AbandonRun.Instance),
        };

        private static readonly IReadOnlyDictionary<string, Pad> s_pads = Enum.GetValues(typeof(Pad))
            .Cast<Pad>()
            .ToDictionary(PadName, pad => pad);

        private static readonly IReadOnlyDictionary<string, int> s_directions = new Dictionary<string, int>
        {
            ["up"] = 1,
            ["down"] = -1,
        };

        private static readonly IReadOnlyDictionary<int, string> s_directionWords = s_directions.ToDictionary(pair => pair.Value, pair => pair.Key);

        #endregion

        #region Public Methods

        /// <summary>Writes an action as text.</summary>
        /// <param name="action">The action.</param>
        /// <returns>The text form.</returns>
        /// <exception cref="ArgumentException">The action type is unknown to the codec.</exception>
        public static string Encode(IRunAction action)
        {
            if (action is null)
            {
                throw new ArgumentNullException(nameof(action));
            }

            if (!s_encoders.TryGetValue(action.GetType(), out var encode))
            {
                throw new ArgumentException($"No text form for action type {action.GetType().Name}.", nameof(action));
            }

            return encode(action);
        }

        /// <summary>Reads an action from text.</summary>
        /// <param name="text">The text form.</param>
        /// <returns>The action.</returns>
        /// <exception cref="FormatException">The text is not exactly one known action.</exception>
        public static IRunAction Decode(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                throw new FormatException("An empty line is not an action.");
            }

            string[] parts = text.Trim().Split(Separator);
            if (!s_decoders.TryGetValue(parts[0], out var decoder))
            {
                throw new FormatException($"Unknown action '{parts[0]}'.");
            }

            int arguments = parts.Length - 1;
            if (arguments < decoder.MinArguments || arguments > decoder.MaxArguments)
            {
                throw new FormatException($"'{parts[0]}' takes {decoder.MinArguments} to {decoder.MaxArguments} arguments, not {arguments}.");
            }

            if (parts.Skip(1).Any(string.IsNullOrWhiteSpace))
            {
                throw new FormatException($"'{text}' has an empty argument.");
            }

            return decoder.Decode(parts);
        }

        #endregion

        #region Private Methods

        private static string Join(string verb, params string[] arguments) => verb + Separator + string.Join(Separator.ToString(), arguments);

        private static string PadName(Pad pad) => pad.ToString().ToLowerInvariant();

        private static string EncodeReroll(UseReroll reroll)
        {
            return reroll.DieIndex is int index
                ? Join("reroll", reroll.Art.Value, index.ToString(CultureInfo.InvariantCulture))
                : Join("reroll", reroll.Art.Value);
        }

        private static IRunAction DecodeReroll(string[] parts)
        {
            var art = new ArtId(parts[1]);
            if (parts.Length < 3)
            {
                return new UseReroll(art, null);
            }

            if (!int.TryParse(parts[2], NumberStyles.None, CultureInfo.InvariantCulture, out int index))
            {
                throw new FormatException($"'{parts[2]}' is not a die index.");
            }

            return new UseReroll(art, index);
        }

        private static string EncodeNudge(NudgeDie nudge)
        {
            if (!s_directionWords.TryGetValue(nudge.Direction, out string word))
            {
                throw new ArgumentOutOfRangeException(nameof(nudge), nudge.Direction, "A nudge turns a die one face up (+1) or down (-1).");
            }

            return Join("nudge", nudge.DieIndex.ToString(CultureInfo.InvariantCulture), word);
        }

        private static IRunAction DecodeNudge(string[] parts)
        {
            if (!int.TryParse(parts[1], NumberStyles.None, CultureInfo.InvariantCulture, out int index))
            {
                throw new FormatException($"'{parts[1]}' is not a die index.");
            }

            if (!s_directions.TryGetValue(parts[2], out int direction))
            {
                throw new FormatException($"'{parts[2]}' is not a nudge direction; use up or down.");
            }

            return new NudgeDie(index, direction);
        }

        private static Pad ParsePad(string text)
        {
            if (!s_pads.TryGetValue(text, out Pad pad))
            {
                throw new FormatException($"'{text}' is not a pad.");
            }

            return pad;
        }

        #endregion

        #region Nested Types

        /// <summary>How many arguments a verb takes and how to build its action.</summary>
        private sealed class Decoder
        {
            public Decoder(int minArguments, int maxArguments, Func<string[], IRunAction> decode)
            {
                MinArguments = minArguments;
                MaxArguments = maxArguments;
                Decode = decode;
            }

            public int MinArguments { get; }

            public int MaxArguments { get; }

            public Func<string[], IRunAction> Decode { get; }
        }

        #endregion
    }
}
