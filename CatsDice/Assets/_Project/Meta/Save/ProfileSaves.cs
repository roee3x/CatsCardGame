using System;
using System.Collections.Generic;
using System.Linq;
using CatsDice.Core.Rules;
using CatsDice.Meta.Codex;
using CatsDice.Meta.Court;
using CatsDice.Meta.Daily;
using CatsDice.Meta.Profile;
using CatsDice.Meta.Store;
using CatsDice.Meta.Yarn;

namespace CatsDice.Meta.Save
{
    /// <summary>Turns a profile into its save and back. The serializer (in Services) only ever sees the <see cref="ProfileSave"/>.</summary>
    public static class ProfileSaves
    {
        #region Public Methods

        /// <summary>Captures a profile.</summary>
        /// <param name="profile">The profile.</param>
        /// <param name="utcNow">When.</param>
        /// <returns>The save, at the current version.</returns>
        public static ProfileSave Capture(ProfileModel profile, DateTime utcNow)
        {
            if (profile is null)
            {
                throw new ArgumentNullException(nameof(profile));
            }

            return new ProfileSave
            {
                Version = ProfileModel.CurrentVersion,
                SavedUtc = SaveTime.Write(utcNow),
                Yarn = profile.Yarn.Entries.Select(CaptureEntry).ToArray(),
                Court = new CourtSave { Unlocked = Ids(profile.Court.Unlocked), Selected = profile.Court.Selected.Value },
                Codex = profile.Codex.Met.Select(hazard => hazard.Value).ToArray(),
                Daily = CaptureDaily(profile.Daily),
                Store = new StoreSave { Entitlements = Ids(profile.Store.Entitlements), Receipts = profile.Store.Receipts.ToArray() },
                Settings = new SettingsSave { Sound = profile.Settings.Sound, Haptics = profile.Settings.Haptics, PseudoLocale = profile.Settings.PseudoLocale },
                Stats = new StatsSave { Runs = profile.Stats.Runs, BestQuest = profile.Stats.BestQuest, QuestsPlayed = profile.Stats.QuestsPlayed, LivesLost = profile.Stats.LivesLost },
                TutorialSeen = profile.Tutorial.Seen.ToArray(),
            };
        }

        /// <summary>Restores a profile, upgrading the save first.</summary>
        /// <param name="save">The save as read.</param>
        /// <param name="content">The content the profile lives on.</param>
        /// <returns>The profile.</returns>
        /// <exception cref="SaveFormatException">The save is from a newer build or its data does not hold together.</exception>
        public static ProfileModel Restore(ProfileSave save, MetaContent content)
        {
            if (content is null)
            {
                throw new ArgumentNullException(nameof(content));
            }

            ProfileMigrations.Upgrade(save);
            try
            {
                return new ProfileModel(content, RestoreParts(save, content));
            }
            catch (FormatException ex)
            {
                throw new SaveFormatException("The profile save holds a value that cannot be read: " + ex.Message, ex);
            }
            catch (ArgumentException ex)
            {
                throw new SaveFormatException("The profile save does not hold together: " + ex.Message, ex);
            }
        }

        #endregion

        #region Private Methods

        private static ProfileParts RestoreParts(ProfileSave save, MetaContent content) =>
            new ProfileParts(
                new YarnLedger(save.Yarn.Select(RestoreEntry)),
                RestoreCourt(save.Court, content),
                new CodexProgress(save.Codex.Select(value => new HazardId(value))),
                new DailyProgress(SaveTime.ReadOptional(save.Daily.LastAttemptDay), save.Daily.Streak, save.Daily.BestQuest, save.Daily.Attempts))
            {
                Store = new StoreModel(save.Store.Entitlements.Select(value => new EntitlementId(value)), save.Store.Receipts),
                Settings = new ProfileSettings { Sound = save.Settings.Sound, Haptics = save.Settings.Haptics, PseudoLocale = save.Settings.PseudoLocale },
                Stats = new LifetimeStats(save.Stats.Runs, save.Stats.BestQuest, save.Stats.QuestsPlayed, save.Stats.LivesLost),
                Tutorial = new TutorialProgress(save.TutorialSeen),
            };

        /// <summary>Restores the Court. A selected cat the roster no longer has falls back to the starter, so a content change never locks a profile out.</summary>
        private static CourtModel RestoreCourt(CourtSave save, MetaContent content)
        {
            IEnumerable<CatId> unlocked = save.Unlocked.Select(value => new CatId(value));
            CatId selected = string.IsNullOrEmpty(save.Selected) ? content.Court.Starter : new CatId(save.Selected);
            if (content.Run.FindCat(selected) is null)
            {
                selected = content.Court.Starter;
            }

            return new CourtModel(content.Court, unlocked, selected);
        }

        private static DailySave CaptureDaily(DailyProgress daily) => new DailySave
        {
            LastAttemptDay = daily.LastAttemptDay is DateTime day ? SaveTime.Write(day) : string.Empty,
            Streak = daily.Streak,
            BestQuest = daily.BestQuest,
            Attempts = daily.Attempts,
        };

        private static YarnEntrySave CaptureEntry(YarnEntry entry) => new YarnEntrySave
        {
            Sequence = entry.Sequence,
            Utc = SaveTime.Write(entry.UtcTime),
            Delta = entry.Delta,
            Reason = entry.Reason.Value,
            BalanceAfter = entry.BalanceAfter,
        };

        private static YarnEntry RestoreEntry(YarnEntrySave save) =>
            new YarnEntry(save.Sequence, SaveTime.Read(save.Utc), save.Delta, new YarnReason(save.Reason), save.BalanceAfter);

        private static string[] Ids(IEnumerable<CatId> ids) => ids.Select(id => id.Value).ToArray();

        private static string[] Ids(IEnumerable<EntitlementId> ids) => ids.Select(id => id.Value).ToArray();

        #endregion
    }
}
