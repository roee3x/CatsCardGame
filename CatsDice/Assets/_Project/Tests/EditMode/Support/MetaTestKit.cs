using System;
using System.Linq;
using System.Text;
using CatsDice.Core.Rules;
using CatsDice.Core.State;
using CatsDice.Meta;
using CatsDice.Meta.Profile;
using CatsDice.Meta.Yarn;

namespace CatsDice.Tests.EditMode.Support
{
    /// <summary>Fixed moments, ready-made run summaries and a canonical profile dump for the meta tests.</summary>
    internal static class MetaTestKit
    {
        /// <summary>Noon on the first test day, UTC.</summary>
        public static readonly DateTime Day1 = new DateTime(2026, 11, 10, 12, 0, 0, DateTimeKind.Utc);

        /// <summary>Noon on a later test day.</summary>
        public static DateTime Day(int offset) => Day1.AddDays(offset);

        /// <summary>A run summary for Sir Pounce that ended out of lives.</summary>
        public static RunSummary Summary(int questReached, RankId rank, int livesLost = 5) =>
            new RunSummary(StandardCats.SirPounce, 7UL, questReached, rank, RunEndReason.OutOfLives) { LivesLost = livesLost };

        /// <summary>A fresh profile on the standard content.</summary>
        public static ProfileModel Profile() => new ProfileModel(MetaContent.Standard);

        /// <summary>Every observable value of a profile, one per line, so two profiles can be compared as text.</summary>
        public static string Dump(ProfileModel profile)
        {
            var text = new StringBuilder();
            foreach (YarnEntry entry in profile.Yarn.Entries)
            {
                text.AppendLine($"yarn|{entry.Sequence}|{entry.UtcTime:o}|{entry.Delta}|{entry.Reason}|{entry.BalanceAfter}");
            }

            text.AppendLine($"court|{string.Join(",", profile.Court.Unlocked)}|{profile.Court.Selected}");
            text.AppendLine($"codex|{string.Join(",", profile.Codex.Met)}");
            text.AppendLine($"house|{string.Join(",", profile.House.Conquered)}");
            text.AppendLine($"daily|{profile.Daily.LastAttemptDay:o}|{profile.Daily.Streak}|{profile.Daily.BestQuest}|{profile.Daily.Attempts}");
            text.AppendLine($"store|{string.Join(",", profile.Store.Entitlements)}|{string.Join(",", profile.Store.Receipts)}");
            text.AppendLine($"settings|{profile.Settings.Sound}|{profile.Settings.Haptics}|{profile.Settings.PseudoLocale}");
            text.AppendLine($"stats|{profile.Stats.Runs}|{profile.Stats.BestQuest}|{profile.Stats.QuestsPlayed}|{profile.Stats.LivesLost}");
            text.AppendLine($"tutorial|{string.Join(",", profile.Tutorial.Seen)}");
            return text.ToString();
        }
    }
}
