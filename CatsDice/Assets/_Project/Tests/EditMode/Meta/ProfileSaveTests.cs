using CatsDice.Core.Rules;
using CatsDice.Core.State;
using CatsDice.Meta;
using CatsDice.Meta.Daily;
using CatsDice.Meta.Profile;
using CatsDice.Meta.Runs;
using CatsDice.Meta.Save;
using CatsDice.Meta.Store;
using CatsDice.Tests.EditMode.Support;
using NUnit.Framework;
using UnityEngine;

namespace CatsDice.Tests.EditMode.Meta
{
    /// <summary>A profile survives capture, JSON and restore unchanged; saves from the future are refused; old ones upgrade.</summary>
    public sealed class ProfileSaveTests
    {
        [Test]
        public void Capture_ThenRestore_GivesAnIdenticalProfile()
        {
            ProfileModel profile = RichProfile();

            ProfileSave save = ProfileSaves.Capture(profile, MetaTestKit.Day(5));
            ProfileModel restored = ProfileSaves.Restore(save, MetaContent.Standard);

            Assert.That(save.Version, Is.EqualTo(ProfileModel.CurrentVersion));
            Assert.That(MetaTestKit.Dump(restored), Is.EqualTo(MetaTestKit.Dump(profile)));
        }

        [Test]
        public void Save_RoundTripsThroughJsonUtility()
        {
            ProfileModel profile = RichProfile();
            ProfileSave save = ProfileSaves.Capture(profile, MetaTestKit.Day(5));

            string json = JsonUtility.ToJson(save);
            ProfileSave read = JsonUtility.FromJson<ProfileSave>(json);
            ProfileModel restored = ProfileSaves.Restore(read, MetaContent.Standard);

            Assert.That(json, Does.Contain("\"Version\":2"));
            Assert.That(json, Does.Contain("\"House\":[\"living_room\",\"kitchen\"]"));
            Assert.That(MetaTestKit.Dump(restored), Is.EqualTo(MetaTestKit.Dump(profile)), json);
        }

        [Test]
        public void Restore_SaveFromANewerBuild_Throws()
        {
            var save = new ProfileSave { Version = ProfileModel.CurrentVersion + 1 };

            Assert.That(() => ProfileSaves.Restore(save, MetaContent.Standard), Throws.TypeOf<SaveFormatException>().With.Message.Contains("newer"));
        }

        [Test]
        public void Upgrade_Version1Save_GainsAnEmptyHouse_AndRestores()
        {
            var save = new ProfileSave { Version = 1, House = null! };

            ProfileMigrations.Upgrade(save);
            ProfileModel restored = ProfileSaves.Restore(save, MetaContent.Standard);

            Assert.That(save.Version, Is.EqualTo(2));
            Assert.That(save.House, Is.Empty);
            Assert.That(restored.House.Count, Is.EqualTo(0));
        }

        [Test]
        public void Upgrade_UnversionedSave_BecomesCurrent()
        {
            var save = new ProfileSave { Version = 0 };

            ProfileMigrations.Upgrade(save);

            Assert.That(save.Version, Is.EqualTo(ProfileModel.CurrentVersion));
        }

        [Test]
        public void Restore_EmptySave_GivesAFreshProfile()
        {
            ProfileModel restored = ProfileSaves.Restore(new ProfileSave { Version = ProfileModel.CurrentVersion }, MetaContent.Standard);

            Assert.That(MetaTestKit.Dump(restored), Is.EqualTo(MetaTestKit.Dump(MetaTestKit.Profile())));
        }

        [Test]
        public void Restore_SelectedCatNoLongerOnTheRoster_FallsBackToTheStarter()
        {
            ProfileSave save = ProfileSaves.Capture(MetaTestKit.Profile(), MetaTestKit.Day1);
            save.Court.Unlocked = new[] { "sir_pounce", "ghost" };
            save.Court.Selected = "ghost";

            ProfileModel restored = ProfileSaves.Restore(save, MetaContent.Standard);

            Assert.That(restored.Court.Selected, Is.EqualTo(StandardCats.SirPounce));
            Assert.That(restored.Court.IsUnlocked(new CatId("ghost")), Is.True);
        }

        [Test]
        public void Restore_SelectedCatNotListedAsOwned_FallsBackToTheStarter()
        {
            ProfileSave save = ProfileSaves.Capture(MetaTestKit.Profile(), MetaTestKit.Day1);
            save.Court.Selected = "sir_chonk";

            ProfileModel restored = ProfileSaves.Restore(save, MetaContent.Standard);

            Assert.That(restored.Court.Selected, Is.EqualTo(StandardCats.SirPounce));
            Assert.That(restored.Court.IsUnlocked(StandardCats.SirChonk), Is.False);
        }

        [Test]
        public void Restore_NegativeCounter_NamesTheField()
        {
            ProfileSave save = ProfileSaves.Capture(MetaTestKit.Profile(), MetaTestKit.Day1);
            save.Stats.LivesLost = -1;

            Assert.That(() => ProfileSaves.Restore(save, MetaContent.Standard), Throws.TypeOf<SaveFormatException>().With.Message.Contains("livesLost"));
        }

        [Test]
        public void Restore_UnreadableTimestamp_ThrowsSaveFormatException()
        {
            ProfileSave save = ProfileSaves.Capture(RichProfile(), MetaTestKit.Day1);
            save.Yarn[0].Utc = "yesterday";

            Assert.That(() => ProfileSaves.Restore(save, MetaContent.Standard), Throws.TypeOf<SaveFormatException>());
        }

        [Test]
        public void Restore_BrokenLedgerChain_ThrowsSaveFormatException()
        {
            ProfileSave save = ProfileSaves.Capture(RichProfile(), MetaTestKit.Day1);
            save.Yarn[0].BalanceAfter += 1;

            Assert.That(() => ProfileSaves.Restore(save, MetaContent.Standard), Throws.TypeOf<SaveFormatException>());
        }

        /// <summary>A profile with something in every part.</summary>
        private static ProfileModel RichProfile()
        {
            ProfileModel profile = MetaTestKit.Profile();
            RunSummary conquering = MetaTestKit.Summary(12, StandardRanks.Champion, 4) with { RoomsConquered = new[] { StandardRooms.LivingRoom, StandardRooms.Kitchen } };
            profile.CompleteRun(conquering, new[] { StandardHazards.Bath, StandardHazards.Cucumber }, RunTicket.Practice, MetaTestKit.Day1);
            profile.ApplyPurchase(ProductId.StarterPack, "GPA.1", MetaTestKit.Day(1));
            profile.ApplyPurchase(ProductId.RemoveAds, "GPA.2", MetaTestKit.Day(1));
            profile.CompleteRun(MetaTestKit.Summary(40, StandardRanks.Hairball, 2), new HazardId[0], RunTicket.Practice, MetaTestKit.Day(2));
            profile.UnlockCat(StandardCats.SirChonk, MetaTestKit.Day(2));
            profile.SelectCat(StandardCats.SirChonk);
            profile.BeginDailyAttempt(MetaTestKit.Day(2));
            DailyAttempt attempt = profile.BeginDailyAttempt(MetaTestKit.Day(3));
            profile.CompleteRun(MetaTestKit.Summary(7, StandardRanks.Squire), new HazardId[0], RunTicket.RankedDaily(attempt.Quest), MetaTestKit.Day(3));
            profile.UpdateSettings(profile.Settings with { Haptics = false, PseudoLocale = true });
            profile.MarkTutorialSeen("first_roll");
            profile.MarkTutorialSeen("first_tribute");
            return profile;
        }
    }
}
