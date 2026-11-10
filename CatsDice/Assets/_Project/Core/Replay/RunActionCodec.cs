using System;
using System.Collections.Generic;
using System.Globalization;
using CatsDice.Core.Actions;
using CatsDice.Core.Rules;

namespace CatsDice.Core.Replay
{
    /// <summary>
    /// Writes actions as short text lines such as <c>pledge:mouse_hunt</c> or <c>reroll:whisker_twitch:1</c> and reads
    /// them back. The save file and the share link carry this form; the vocabulary is frozen once a version ships.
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
            [typeof(ForfeitPad)] = action => Join("forfeit", ((ForfeitPad)action).Pad.ToString().ToLowerInvariant()),
            [typeof(ContinueToNextQuest)] = action => "continue",
            [typeof(BorrowLife)] = action => "borrow",
            [typeof(EndRun)] = action => "end",
            [typeof(AbandonRun)] = action => "abandon",
        };

        private static readonly IReadOnlyDictionary<string, Func<string[], IRunAction>> s_decoders = new Dictionary<string, Func<string[], IRunAction>>
        {
            ["pledge"] = parts => new PledgeTreat(new DeedId(Argument(parts, 1))),
            ["unpledge"] = parts => new UnpledgeTreat(new DeedId(Argument(parts, 1))),
            ["buy"] = parts => new BuyArt(new ArtId(Argument(parts, 1))),
            ["refund"] = parts => new RefundArt(new ArtId(Argument(parts, 1))),
            ["plan"] = parts => new ApplyQuickPlan(new PlanId(Argument(parts, 1))),
            ["roll"] = parts => RollDice.Instance,
            ["accept"] = parts => AcceptRoll.Instance,
            ["reroll"] = DecodeReroll,
            ["forfeit"] = parts => new ForfeitPad(ParsePad(Argument(parts, 1))),
            ["continue"] = parts => ContinueToNextQuest.Instance,
            ["borrow"] = parts => BorrowLife.Instance,
            ["end"] = parts => EndRun.Instance,
            ["abandon"] = parts => AbandonRun.Instance,
        };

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
        /// <exception cref="FormatException">The text is not a known action.</exception>
        public static IRunAction Decode(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                throw new FormatException("An empty line is not an action.");
            }

            string[] parts = text.Trim().Split(Separator);
            if (!s_decoders.TryGetValue(parts[0], out var decode))
            {
                throw new FormatException($"Unknown action '{parts[0]}'.");
            }

            return decode(parts);
        }

        #endregion

        #region Private Methods

        private static string Join(string verb, string argument) => verb + Separator + argument;

        private static string EncodeReroll(UseReroll reroll)
        {
            string text = Join("reroll", reroll.Art.Value);
            return reroll.DieIndex is int index ? text + Separator + index.ToString(CultureInfo.InvariantCulture) : text;
        }

        private static IRunAction DecodeReroll(string[] parts)
        {
            var art = new ArtId(Argument(parts, 1));
            if (parts.Length < 3)
            {
                return new UseReroll(art, null);
            }

            if (!int.TryParse(parts[2], NumberStyles.Integer, CultureInfo.InvariantCulture, out int index))
            {
                throw new FormatException($"'{parts[2]}' is not a die index.");
            }

            return new UseReroll(art, index);
        }

        private static Pad ParsePad(string text)
        {
            if (!Enum.TryParse(text, true, out Pad pad) || !Enum.IsDefined(typeof(Pad), pad))
            {
                throw new FormatException($"'{text}' is not a pad.");
            }

            return pad;
        }

        private static string Argument(string[] parts, int index)
        {
            if (parts.Length <= index || string.IsNullOrWhiteSpace(parts[index]))
            {
                throw new FormatException($"'{parts[0]}' needs an argument.");
            }

            return parts[index];
        }

        #endregion
    }
}
