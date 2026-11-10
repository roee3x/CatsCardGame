using System;
using System.Collections.Generic;
using CatsDice.Meta.Profile;
using CatsDice.Meta.Store;
using CatsDice.Services.Abstractions;
using CatsDice.Tests.EditMode.Support;
using NUnit.Framework;

namespace CatsDice.Tests.EditMode.Services
{
    /// <summary>The value types the service interfaces speak: parsing, ordering, percentiles and the guards on their inputs.</summary>
    public sealed class AbstractionsTests
    {
        [Test]
        public void RemoteValues_ParsesInvariantAndFallsBack()
        {
            var values = new RemoteValues(new Dictionary<string, string>
            {
                ["bots"] = "199",
                ["ads"] = "true",
                ["bad"] = "many",
                ["name"] = "Sir Pounce",
            });

            Assert.That(values.HasKey("bots"), Is.True);
            Assert.That(values.HasKey("missing"), Is.False);
            Assert.That(values.GetInt("bots", 1), Is.EqualTo(199));
            Assert.That(values.GetInt("bad", 1), Is.EqualTo(1));
            Assert.That(values.GetInt("missing", 3), Is.EqualTo(3));
            Assert.That(values.GetBool("ads", false), Is.True);
            Assert.That(values.GetBool("bad", true), Is.True);
            Assert.That(values.GetString("name", "x"), Is.EqualTo("Sir Pounce"));
            Assert.That(values.GetString("missing", "x"), Is.EqualTo("x"));
            Assert.That(RemoteValues.Empty.HasKey("bots"), Is.False);
        }

        [Test]
        public void AnalyticsEvent_WithBuildsCopiesAndFormatsInvariant()
        {
            AnalyticsEvent bare = AnalyticsEvent.Named("run_end");

            AnalyticsEvent full = bare.With("quest", 9).With("ranked", true).With("cat", "sir_pounce");

            Assert.That(bare.Parameters, Is.Empty, "the original is untouched");
            Assert.That(full.Name, Is.EqualTo("run_end"));
            Assert.That(full.Parameters["quest"], Is.EqualTo("9"));
            Assert.That(full.Parameters["ranked"], Is.EqualTo("true"));
            Assert.That(full.Parameters["cat"], Is.EqualTo("sir_pounce"));
            Assert.That(full.With("quest", 10).Parameters["quest"], Is.EqualTo("10"), "the last value wins");
        }

        [Test]
        public void AnalyticsEvent_BlankNames_Throw()
        {
            Assert.That(() => AnalyticsEvent.Named(" "), Throws.ArgumentException);
            Assert.That(() => AnalyticsEvent.Named("x").With("", "v"), Throws.ArgumentException);
            Assert.That(() => AnalyticsEvent.Named("x").With("k", (string)null!), Throws.ArgumentNullException);
        }

        [Test]
        public void DailyScore_NormalizesTheDayAndOrdersBestFirst()
        {
            var late = new DailyScore("p", MetaTestKit.Day1.Date.AddHours(23).AddMinutes(59), 9, 1, 10);
            var moreQuests = new DailyScore("p", MetaTestKit.Day1, 10, 0, 0);
            var moreLives = new DailyScore("p", MetaTestKit.Day1, 9, 2, 0);
            var moreTreats = new DailyScore("p", MetaTestKit.Day1, 9, 1, 11);
            var same = new DailyScore("q", MetaTestKit.Day1, 9, 1, 10);

            Assert.That(late.Day, Is.EqualTo(MetaTestKit.Day1.Date));
            Assert.That(DailyScore.CompareBestFirst(moreQuests, late), Is.LessThan(0));
            Assert.That(DailyScore.CompareBestFirst(moreLives, late), Is.LessThan(0));
            Assert.That(DailyScore.CompareBestFirst(moreTreats, late), Is.LessThan(0));
            Assert.That(DailyScore.CompareBestFirst(late, moreQuests), Is.GreaterThan(0));
            Assert.That(DailyScore.CompareBestFirst(late, same), Is.Zero);
            Assert.That(() => new DailyScore(" ", MetaTestKit.Day1, 1, 0, 0), Throws.ArgumentException);
        }

        [Test]
        public void LeaderboardBoard_FindsThePlayerAndRoundsThePercentileUp()
        {
            DailyScore score = new DailyScore("p", MetaTestKit.Day1, 5, 0, 0);
            var entries = new List<LeaderboardEntry>();
            for (int rank = 1; rank <= 150; rank++)
            {
                entries.Add(new LeaderboardEntry(rank, "cat " + rank, score, rank == 2));
            }

            var board = new LeaderboardBoard(MetaTestKit.Day1.AddHours(3), entries);

            Assert.That(board.Day, Is.EqualTo(MetaTestKit.Day1.Date));
            Assert.That(board.Total, Is.EqualTo(150));
            Assert.That(board.PlayerEntry!.Rank, Is.EqualTo(2));
            Assert.That(board.PlayerPercentile, Is.EqualTo(2), "2 of 150 is 1.33%, shown as top 2%");
            Assert.That(new LeaderboardBoard(MetaTestKit.Day1, new[] { new LeaderboardEntry(1, "a", score, true) }).PlayerPercentile, Is.EqualTo(100));
            Assert.That(new LeaderboardBoard(MetaTestKit.Day1, Array.Empty<LeaderboardEntry>()).PlayerPercentile, Is.Null);
            Assert.That(() => new LeaderboardEntry(0, "a", score, false), Throws.TypeOf<ArgumentOutOfRangeException>());
        }

        [Test]
        public void SlotReadResult_StatesCarryWhatTheyPromise()
        {
            ProfileSettings value = ProfileSettings.Default;

            SlotReadResult<ProfileSettings> loaded = SlotReadResult<ProfileSettings>.Loaded(value);
            SlotReadResult<ProfileSettings> recovered = SlotReadResult<ProfileSettings>.Recovered(value);
            SlotReadResult<ProfileSettings> corrupt = SlotReadResult<ProfileSettings>.Corrupt("why");

            Assert.That(SlotReadResult<ProfileSettings>.Missing.HasValue, Is.False);
            Assert.That(loaded.HasValue, Is.True);
            Assert.That(loaded.Status, Is.EqualTo(SlotReadStatus.Loaded));
            Assert.That(recovered.Status, Is.EqualTo(SlotReadStatus.RecoveredFromBackup));
            Assert.That(corrupt.HasValue, Is.False);
            Assert.That(corrupt.Detail, Is.EqualTo("why"));
            Assert.That(() => SlotReadResult<ProfileSettings>.Loaded(null!), Throws.ArgumentNullException);
        }

        [Test]
        public void ProfileLoadResult_OnlyANewerSaveBlocksSaving()
        {
            ProfileModel profile = MetaTestKit.Profile();

            foreach (ProfileLoadSource source in Enum.GetValues(typeof(ProfileLoadSource)))
            {
                var result = new ProfileLoadResult(profile, source, string.Empty);
                Assert.That(result.CanSave, Is.EqualTo(source != ProfileLoadSource.BlockedByNewerSave), source.ToString());
            }
        }

        [Test]
        public void PurchaseTypes_GuardTheirInputs()
        {
            var receipt = new PurchaseReceipt(ProductId.YarnPack, "r-1");

            Assert.That(PurchaseOutcome.Purchased(receipt).Receipt, Is.EqualTo(receipt));
            Assert.That(PurchaseOutcome.Cancelled.Receipt, Is.Null);
            Assert.That(PurchaseOutcome.UnknownProduct.Status, Is.EqualTo(StorePurchaseStatus.UnknownProduct));
            Assert.That(() => PurchaseOutcome.Purchased(null!), Throws.ArgumentNullException);
            Assert.That(() => new PurchaseReceipt(ProductId.YarnPack, " "), Throws.ArgumentException);
            Assert.That(() => new StoreListing(ProductId.YarnPack, null!), Throws.ArgumentNullException);
        }

        [Test]
        public void IdentityAndShareTypes_GuardTheirInputs()
        {
            Assert.That(new PlayerIdentity("abc", false).IsAnonymous, Is.False);
            Assert.That(() => new PlayerIdentity("", true), Throws.ArgumentException);
            Assert.That(() => new ShareCard(" ", "link"), Throws.ArgumentException);
            Assert.That(() => new ShareCard("text", null!), Throws.ArgumentNullException);
            Assert.That(() => RunResumeResult.Resumed(null!), Throws.ArgumentNullException);
            Assert.That(RunResumeResult.Discarded("gone").Detail, Is.EqualTo("gone"));
        }
    }
}
