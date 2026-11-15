using CatsDice.Core.Rules;
using CatsDice.Core.State;
using CatsDice.Meta.Court;
using CatsDice.Meta.Daily;
using CatsDice.Meta.Profile;
using CatsDice.Meta.Runs;
using CatsDice.Meta.Store;
using CatsDice.Meta.Yarn;
using CatsDice.Tests.EditMode.Support;
using NUnit.Framework;

namespace CatsDice.Tests.EditMode.Meta
{
    /// <summary>The profile books runs, unlocks and purchases across its parts and reports exactly what changed.</summary>
    public sealed class ProfileModelTests
    {
        [Test]
        public void CompleteRun_GrantsYarn_UnlocksCodexTales_CountsStats()
        {
            ProfileModel profile = MetaTestKit.Profile();
            HazardId[] hazards = { StandardHazards.Bath, StandardHazards.Bath, StandardHazards.VetCarrier };

            RunCompletion completion = profile.CompleteRun(MetaTestKit.Summary(12, StandardRanks.Champion, 3), hazards, RunTicket.Practice, MetaTestKit.Day1);

            Assert.That(completion.YarnEarned, Is.EqualTo(22));
            Assert.That(profile.Yarn.Balance, Is.EqualTo(22));
            Assert.That(profile.Yarn.Entries[0].Reason, Is.EqualTo(YarnReason.RunReward));
            Assert.That(completion.NewCodexEntries, Is.EqualTo(new[] { StandardHazards.Bath, StandardHazards.VetCarrier }));
            Assert.That(completion.IsNewBestQuest, Is.True);
            Assert.That(completion.IsNewDailyBest, Is.False);
            Assert.That(profile.Stats.Runs, Is.EqualTo(1));
            Assert.That(profile.Stats.QuestsPlayed, Is.EqualTo(12));
            Assert.That(profile.Stats.LivesLost, Is.EqualTo(3));
        }

        [Test]
        public void CompleteRun_SecondShorterRun_IsNotANewBest_AndKnownHazardsAddNothing()
        {
            ProfileModel profile = MetaTestKit.Profile();
            profile.CompleteRun(MetaTestKit.Summary(12, StandardRanks.Champion), new[] { StandardHazards.Bath }, RunTicket.Practice, MetaTestKit.Day1);

            RunCompletion completion = profile.CompleteRun(MetaTestKit.Summary(3, StandardRanks.Hairball), new[] { StandardHazards.Bath }, RunTicket.Practice, MetaTestKit.Day1);

            Assert.That(completion.IsNewBestQuest, Is.False);
            Assert.That(completion.NewCodexEntries, Is.Empty);
            Assert.That(completion.YarnEarned, Is.EqualTo(3));
            Assert.That(profile.Stats.BestQuest, Is.EqualTo(12));
        }

        [Test]
        public void CompleteRun_RankedDaily_UpdatesTheDailyBest_PracticeDoesNot()
        {
            ProfileModel profile = MetaTestKit.Profile();

            RunCompletion practice = profile.CompleteRun(MetaTestKit.Summary(9, StandardRanks.Knight), new HazardId[0], RunTicket.Practice, MetaTestKit.Day1);
            RunCompletion ranked = profile.CompleteRun(MetaTestKit.Summary(6, StandardRanks.Squire), new HazardId[0], RunTicket.RankedDaily(profile.DailyQuestFor(MetaTestKit.Day1)), MetaTestKit.Day1);

            Assert.That(practice.IsNewDailyBest, Is.False);
            Assert.That(ranked.IsNewDailyBest, Is.True);
            Assert.That(profile.Daily.BestQuest, Is.EqualTo(6));
        }

        [Test]
        public void CompleteRun_AddsRoomsConqueredToTheHouse_OnceEach_ForAnyTicket()
        {
            ProfileModel profile = MetaTestKit.Profile();
            RunSummary first = MetaTestKit.Summary(8, StandardRanks.Squire) with { RoomsConquered = new[] { StandardRooms.LivingRoom } };
            RunSummary second = MetaTestKit.Summary(12, StandardRanks.Champion) with { RoomsConquered = new[] { StandardRooms.LivingRoom, StandardRooms.Kitchen, StandardRooms.Hallway } };
            DailyAttempt attempt = profile.BeginDailyAttempt(MetaTestKit.Day(1));

            RunCompletion practice = profile.CompleteRun(first, new HazardId[0], RunTicket.Practice, MetaTestKit.Day1);
            RunCompletion ranked = profile.CompleteRun(second, new HazardId[0], RunTicket.RankedDaily(attempt.Quest), MetaTestKit.Day(1));

            Assert.That(practice.NewRoomsConquered, Is.EqualTo(new[] { StandardRooms.LivingRoom }));
            Assert.That(ranked.NewRoomsConquered, Is.EqualTo(new[] { StandardRooms.Kitchen, StandardRooms.Hallway }));
            Assert.That(profile.House.Conquered, Is.EqualTo(new[] { StandardRooms.LivingRoom, StandardRooms.Kitchen, StandardRooms.Hallway }));
            Assert.That(profile.House.Has(StandardRooms.Bedroom), Is.False);
        }

        [Test]
        public void CompleteRun_RunWorthNothing_WritesNoLedgerEntry()
        {
            ProfileModel profile = MetaTestKit.Profile();

            RunCompletion completion = profile.CompleteRun(MetaTestKit.Summary(0, StandardRanks.Hairball), new HazardId[0], RunTicket.Practice, MetaTestKit.Day1);

            Assert.That(completion.YarnEarned, Is.EqualTo(0));
            Assert.That(profile.Yarn.Entries, Is.Empty);
        }

        [Test]
        public void UnlockCat_SpendsFromTheProfileLedger()
        {
            ProfileModel profile = MetaTestKit.Profile();
            profile.CompleteRun(MetaTestKit.Summary(50, StandardRanks.Hairball), new HazardId[0], RunTicket.Practice, MetaTestKit.Day1);

            UnlockOutcome outcome = profile.UnlockCat(StandardCats.SirChonk, MetaTestKit.Day1);

            Assert.That(outcome, Is.EqualTo(UnlockOutcome.Unlocked));
            Assert.That(profile.Yarn.Balance, Is.EqualTo(5));
            Assert.That(profile.Court.IsUnlocked(StandardCats.SirChonk), Is.True);
        }

        [Test]
        public void ApplyPurchase_StarterPack_GrantsTheCatAndTheYarn()
        {
            ProfileModel profile = MetaTestKit.Profile();

            PurchaseResult result = profile.ApplyPurchase(ProductId.StarterPack, "GPA.0001", MetaTestKit.Day1);

            Assert.That(result.Status, Is.EqualTo(PurchaseStatus.Applied));
            Assert.That(result.YarnGranted, Is.EqualTo(50));
            Assert.That(result.CatsUnlocked, Is.EqualTo(new[] { StandardCats.DameBiscuit }));
            Assert.That(profile.Yarn.Balance, Is.EqualTo(50));
            Assert.That(profile.Yarn.Entries[0].Reason, Is.EqualTo(YarnReason.Purchase));
            Assert.That(profile.Court.IsUnlocked(StandardCats.DameBiscuit), Is.True);
            Assert.That(profile.Store.Receipts, Is.EqualTo(new[] { "GPA.0001" }));
        }

        [Test]
        public void ApplyPurchase_SameReceiptTwice_SecondGrantsNothing()
        {
            ProfileModel profile = MetaTestKit.Profile();
            profile.ApplyPurchase(ProductId.YarnPack, "GPA.0002", MetaTestKit.Day1);

            PurchaseResult again = profile.ApplyPurchase(ProductId.YarnPack, "GPA.0002", MetaTestKit.Day1);

            Assert.That(again.Status, Is.EqualTo(PurchaseStatus.DuplicateReceipt));
            Assert.That(again.Applied, Is.False);
            Assert.That(profile.Yarn.Balance, Is.EqualTo(100));
        }

        [Test]
        public void ApplyPurchase_RemoveAds_GrantsTheEntitlementOnce()
        {
            ProfileModel profile = MetaTestKit.Profile();

            PurchaseResult first = profile.ApplyPurchase(ProductId.RemoveAds, "GPA.0003", MetaTestKit.Day1);
            PurchaseResult restored = profile.ApplyPurchase(ProductId.RemoveAds, "GPA.0004", MetaTestKit.Day1);

            Assert.That(first.EntitlementsAdded, Is.EqualTo(new[] { EntitlementId.RemoveAds }));
            Assert.That(restored.Applied, Is.True);
            Assert.That(restored.EntitlementsAdded, Is.Empty);
            Assert.That(profile.HasRemoveAds, Is.True);
            Assert.That(profile.Store.Entitlements.Count, Is.EqualTo(1));
        }

        [Test]
        public void ApplyPurchase_UnknownProduct_ChangesNothing()
        {
            ProfileModel profile = MetaTestKit.Profile();

            PurchaseResult result = profile.ApplyPurchase(new ProductId("golden_litter"), "GPA.0005", MetaTestKit.Day1);

            Assert.That(result.Status, Is.EqualTo(PurchaseStatus.UnknownProduct));
            Assert.That(profile.Store.Receipts, Is.Empty);
        }

        [Test]
        public void BeginDailyAttempt_DrawsTheQuestFromTheMoment_AndGrantsOnce()
        {
            ProfileModel profile = MetaTestKit.Profile();

            DailyAttempt first = profile.BeginDailyAttempt(MetaTestKit.Day1);
            DailyAttempt again = profile.BeginDailyAttempt(MetaTestKit.Day1.AddHours(3));

            Assert.That(first.Quest, Is.EqualTo(profile.DailyQuestFor(MetaTestKit.Day1)));
            Assert.That(first.Accepted, Is.True);
            Assert.That(first.Streak, Is.EqualTo(1));
            Assert.That(again.Accepted, Is.False);
            Assert.That(again.Quest, Is.EqualTo(first.Quest));
            Assert.That(profile.Daily.LastAttemptDay, Is.EqualTo(first.Quest.Day));
        }

        [Test]
        public void BeginDailyAttempt_AfterMidnight_ReturnsTheNewDaysQuest()
        {
            ProfileModel profile = MetaTestKit.Profile();
            DailyQuest shown = profile.DailyQuestFor(MetaTestKit.Day1);

            DailyAttempt attempt = profile.BeginDailyAttempt(MetaTestKit.Day(1));

            Assert.That(attempt.Accepted, Is.True);
            Assert.That(attempt.Quest, Is.Not.EqualTo(shown));
            Assert.That(attempt.Quest.Day, Is.EqualTo(DailyCalendar.DayOf(MetaTestKit.Day(1))));
        }

        [Test]
        public void SelectCat_OwnedCatOnly()
        {
            ProfileModel profile = MetaTestKit.Profile();

            bool locked = profile.SelectCat(StandardCats.Midnight);
            profile.ApplyPurchase(ProductId.StarterPack, "GPA.0006", MetaTestKit.Day1);
            bool owned = profile.SelectCat(StandardCats.DameBiscuit);

            Assert.That(locked, Is.False);
            Assert.That(owned, Is.True);
            Assert.That(profile.Court.Selected, Is.EqualTo(StandardCats.DameBiscuit));
        }

        [Test]
        public void UpdateSettings_ReplacesTheSwitches()
        {
            ProfileModel profile = MetaTestKit.Profile();

            profile.UpdateSettings(profile.Settings with { Sound = false, PseudoLocale = true });

            Assert.That(profile.Settings.Sound, Is.False);
            Assert.That(profile.Settings.Haptics, Is.True);
            Assert.That(profile.Settings.PseudoLocale, Is.True);
        }

        [Test]
        public void Tutorial_RemembersStepsOnce()
        {
            ProfileModel profile = MetaTestKit.Profile();

            Assert.That(profile.MarkTutorialSeen("first_roll"), Is.True);
            Assert.That(profile.MarkTutorialSeen("first_roll"), Is.False);
            Assert.That(profile.Tutorial.HasSeen("first_roll"), Is.True);
        }
    }
}
