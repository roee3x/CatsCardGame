using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using CatsDice.Core.Time;
using CatsDice.Services.Abstractions;
using CatsDice.Services.Async;
using CatsDice.Services.Local;
using CatsDice.Services.Save;
using CatsDice.Services.Time;
using CatsDice.Tests.EditMode.Support;
using NUnit.Framework;

namespace CatsDice.Tests.EditMode.Services
{
    /// <summary>Identity, remote values, analytics, sharing, the clock and the completed awaitables.</summary>
    public sealed class LocalSmallServicesTests
    {
        private string _directory = string.Empty;

        [SetUp]
        public void SetUp() => _directory = ServicesTestKit.ScratchDirectory();

        [TearDown]
        public void TearDown() => ServicesTestKit.DeleteDirectory(_directory);

        [Test]
        public void SignInAsync_FirstTime_MakesAnAnonymousIdAndSavesIt()
        {
            var slot = new JsonSlotStore<IdentitySave>(_directory, "identity");
            var auth = new LocalAuthService(slot);
            Assume.That(auth.Current, Is.Null);

            PlayerIdentity identity = ServicesTestKit.Sync(auth.SignInAsync(CancellationToken.None));

            Assert.That(identity.Id, Is.Not.Empty);
            Assert.That(identity.IsAnonymous, Is.True);
            Assert.That(auth.Current, Is.EqualTo(identity));
            Assert.That(auth.ResetDetail, Is.Empty);
            Assert.That(slot.Read().Value!.Id, Is.EqualTo(identity.Id));
        }

        [Test]
        public void SignInAsync_NextLaunch_KeepsTheSameId()
        {
            var slot = new JsonSlotStore<IdentitySave>(_directory, "identity");
            PlayerIdentity first = ServicesTestKit.Sync(new LocalAuthService(slot).SignInAsync(CancellationToken.None));

            var again = new LocalAuthService(slot);
            PlayerIdentity second = ServicesTestKit.Sync(again.SignInAsync(CancellationToken.None));
            PlayerIdentity third = ServicesTestKit.Sync(again.SignInAsync(CancellationToken.None));

            Assert.That(second.Id, Is.EqualTo(first.Id));
            Assert.That(third, Is.SameAs(second));
        }

        [Test]
        public void SignInAsync_BlankIdentity_MakesANewIdAndSaysWhy()
        {
            var slot = new JsonSlotStore<IdentitySave>(_directory, "identity");
            slot.Write(new IdentitySave { Id = string.Empty });
            var auth = new LocalAuthService(slot);

            PlayerIdentity identity = ServicesTestKit.Sync(auth.SignInAsync(CancellationToken.None));

            Assert.That(identity.Id, Is.Not.Empty);
            Assert.That(auth.ResetDetail, Does.Contain("blank"));
            Assert.That(slot.Read().Value!.Id, Is.EqualTo(identity.Id));
        }

        [Test]
        public void SignInAsync_DamagedIdentityFile_MakesANewIdAndSaysWhy()
        {
            File.WriteAllText(Path.Combine(_directory, "identity.json"), "damaged");
            var slot = new JsonSlotStore<IdentitySave>(_directory, "identity");
            var auth = new LocalAuthService(slot);

            PlayerIdentity identity = ServicesTestKit.Sync(auth.SignInAsync(CancellationToken.None));

            Assert.That(identity.Id, Is.Not.Empty);
            Assert.That(auth.ResetDetail, Does.Contain("current:"));
            Assert.That(slot.Read().Value!.Id, Is.EqualTo(identity.Id));
            Assert.That(File.Exists(Path.Combine(_directory, "identity.corrupt.json")), Is.True);
        }

        [Test]
        public void SignInAsync_Cancelled_Throws()
        {
            var auth = new LocalAuthService(new JsonSlotStore<IdentitySave>(_directory, "identity"));

            Assert.That(() => auth.SignInAsync(new CancellationToken(true)), Throws.InstanceOf<OperationCanceledException>());
            Assert.That(auth.Current, Is.Null);
        }

        [Test]
        public void RemoteConfig_ServesTheSnapshotAndReplacesIt()
        {
            var values = new RemoteValues(new Dictionary<string, string> { ["daily_bots"] = "150" });
            var config = new LocalRemoteConfigService(values);

            ServicesTestKit.Sync(config.FetchAsync(CancellationToken.None));
            int before = config.Values.GetInt("daily_bots", 0);
            config.Replace(RemoteValues.Empty);

            Assert.That(before, Is.EqualTo(150));
            Assert.That(config.Values.GetInt("daily_bots", 7), Is.EqualTo(7));
            Assert.That(() => config.FetchAsync(new CancellationToken(true)), Throws.InstanceOf<OperationCanceledException>());
            Assert.That(() => new LocalRemoteConfigService(null!), Throws.ArgumentNullException);
        }

        [Test]
        public void Analytics_KeepsTheLastEventsAndCountsThemAll()
        {
            var analytics = new RecordingAnalyticsService();

            for (int i = 0; i < RecordingAnalyticsService.Capacity + 5; i++)
            {
                analytics.Track(AnalyticsEvent.Named("roll").With("n", i));
            }

            Assert.That(analytics.Count, Is.EqualTo(RecordingAnalyticsService.Capacity + 5));
            Assert.That(analytics.Events.Count, Is.EqualTo(RecordingAnalyticsService.Capacity));
            Assert.That(analytics.Events[0].Parameters["n"], Is.EqualTo("5"), "the oldest were dropped");
            Assert.That(() => analytics.Track(null!), Throws.ArgumentNullException);
        }

        [Test]
        public void Share_RemembersTheLastCard()
        {
            var share = new RecordingShareService();
            var card = new ShareCard("Sir Pounce reached quest 9!", "catsdice://daily/2026-11-10");

            bool shared = ServicesTestKit.Sync(share.ShareAsync(card, CancellationToken.None));

            Assert.That(shared, Is.True);
            Assert.That(share.LastCard, Is.EqualTo(card));
            Assert.That(share.Count, Is.EqualTo(1));
            Assert.That(() => share.ShareAsync(card, new CancellationToken(true)), Throws.InstanceOf<OperationCanceledException>());
        }

        [Test]
        public void SystemClock_ReadsUtcNow()
        {
            IClock clock = new SystemClock();

            DateTime now = clock.UtcNow;

            Assert.That(now.Kind, Is.EqualTo(DateTimeKind.Utc));
            Assert.That((DateTime.UtcNow - now).Duration(), Is.LessThan(TimeSpan.FromSeconds(5)));
        }

        [Test]
        public void Awaitables_CompleteAtOnce()
        {
            Assert.That(ServicesTestKit.Sync(Awaitables.FromResult(42)), Is.EqualTo(42));
            Assert.That(ServicesTestKit.Sync(Awaitables.FromResult<string?>(null)), Is.Null);
            Assert.That(() => ServicesTestKit.Sync(Awaitables.Completed()), Throws.Nothing);
        }
    }
}
