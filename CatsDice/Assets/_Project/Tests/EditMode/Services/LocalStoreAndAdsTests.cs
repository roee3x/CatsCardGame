using System;
using System.Collections.Generic;
using System.Threading;
using CatsDice.Meta.Profile;
using CatsDice.Meta.Store;
using CatsDice.Services.Abstractions;
using CatsDice.Services.Local;
using CatsDice.Services.Save;
using CatsDice.Tests.EditMode.Support;
using NUnit.Framework;

namespace CatsDice.Tests.EditMode.Services
{
    /// <summary>The scripted ads and the local store answer at once and feed the profile the way the live services will.</summary>
    public sealed class LocalStoreAndAdsTests
    {
        private static readonly CancellationToken s_cancelled = new CancellationToken(true);

        private string _directory = string.Empty;

        [SetUp]
        public void SetUp() => _directory = ServicesTestKit.ScratchDirectory();

        [TearDown]
        public void TearDown() => ServicesTestKit.DeleteDirectory(_directory);

        [Test]
        public void ShowRewardedAsync_NothingScripted_RewardedAndLogged()
        {
            var ads = new ScriptedAdsService();

            RewardedAdOutcome outcome = ServicesTestKit.Sync(ads.ShowRewardedAsync(AdPlacement.BorrowLife, CancellationToken.None));

            Assert.That(outcome, Is.EqualTo(RewardedAdOutcome.Rewarded));
            Assert.That(ads.IsReady(AdPlacement.BorrowLife), Is.True);
            Assert.That(ads.Shown, Is.EqualTo(new[] { AdPlacement.BorrowLife }));
        }

        [Test]
        public void ShowRewardedAsync_Scripted_PlaysInOrderThenRewardedAgain()
        {
            var ads = new ScriptedAdsService();
            ads.Enqueue(RewardedAdOutcome.Dismissed);
            ads.Enqueue(RewardedAdOutcome.Failed);

            var outcomes = new List<RewardedAdOutcome>();
            for (int i = 0; i < 3; i++)
            {
                outcomes.Add(ServicesTestKit.Sync(ads.ShowRewardedAsync(AdPlacement.LuckyCharm, CancellationToken.None)));
            }

            Assert.That(outcomes, Is.EqualTo(new[] { RewardedAdOutcome.Dismissed, RewardedAdOutcome.Failed, RewardedAdOutcome.Rewarded }));
        }

        [Test]
        public void SetReady_False_NotReadyEverywhere()
        {
            var ads = new ScriptedAdsService();
            ads.Enqueue(RewardedAdOutcome.Rewarded);

            ads.SetReady(false);

            Assert.That(ads.IsReady(AdPlacement.StreakSaver), Is.False);
            Assert.That(ServicesTestKit.Sync(ads.ShowRewardedAsync(AdPlacement.StreakSaver, CancellationToken.None)), Is.EqualTo(RewardedAdOutcome.NotReady));
            ads.SetReady(true);
            Assert.That(ServicesTestKit.Sync(ads.ShowRewardedAsync(AdPlacement.StreakSaver, CancellationToken.None)), Is.EqualTo(RewardedAdOutcome.Rewarded), "the script waited");
        }

        [Test]
        public void ShowRewardedAsync_Cancelled_Throws()
        {
            var ads = new ScriptedAdsService();

            Assert.That(() => ads.ShowRewardedAsync(AdPlacement.BorrowLife, s_cancelled), Throws.InstanceOf<OperationCanceledException>());
            Assert.That(ads.Shown, Is.Empty);
        }

        [Test]
        public void Listings_MirrorTheCatalogWithPlaceholderPrices()
        {
            LocalPurchaseService store = NewStore();

            Assert.That(store.Listings.Count, Is.EqualTo(StoreCatalog.Standard.Products.Count));
            Assert.That(store.Listings[0].Product, Is.EqualTo(StoreCatalog.Standard.Products[0].Id));
            Assert.That(store.Listings, Has.Some.Matches<StoreListing>(listing => listing.Product == ProductId.RemoveAds && listing.PriceText == "$2.99"));
        }

        [Test]
        public void Listings_ProductWithoutAPrice_ShowsTheDefault()
        {
            var store = new LocalPurchaseService(StoreCatalog.Standard, new Dictionary<ProductId, string>(), ReceiptSlot());

            Assert.That(store.Listings, Has.All.Property("PriceText").EqualTo("$0.99"));
        }

        [Test]
        public void PurchaseAsync_CatalogProduct_PurchasedWithSequentialReceipts()
        {
            LocalPurchaseService store = NewStore();

            PurchaseOutcome first = ServicesTestKit.Sync(store.PurchaseAsync(ProductId.YarnPack, CancellationToken.None));
            PurchaseOutcome second = ServicesTestKit.Sync(store.PurchaseAsync(ProductId.RemoveAds, CancellationToken.None));

            Assert.That(first.Status, Is.EqualTo(StorePurchaseStatus.Purchased));
            Assert.That(first.Receipt!.Product, Is.EqualTo(ProductId.YarnPack));
            Assert.That(first.Receipt.ReceiptId, Is.EqualTo("local-1"));
            Assert.That(second.Receipt!.ReceiptId, Is.EqualTo("local-2"));
            Assert.That(store.Receipts, Is.EqualTo(new[] { first.Receipt, second.Receipt }));
        }

        [Test]
        public void PurchaseAsync_UnknownProduct_UnknownProductAndNoReceipt()
        {
            LocalPurchaseService store = NewStore();

            PurchaseOutcome outcome = ServicesTestKit.Sync(store.PurchaseAsync(new ProductId("golden_bowl"), CancellationToken.None));

            Assert.That(outcome.Status, Is.EqualTo(StorePurchaseStatus.UnknownProduct));
            Assert.That(outcome.Receipt, Is.Null);
            Assert.That(store.Receipts, Is.Empty);
        }

        [Test]
        public void RestoreAsync_ReturnsEveryReceiptIssued()
        {
            LocalPurchaseService store = NewStore();
            ServicesTestKit.Sync(store.PurchaseAsync(ProductId.StarterPack, CancellationToken.None));
            ServicesTestKit.Sync(store.PurchaseAsync(ProductId.YarnPack, CancellationToken.None));

            IReadOnlyList<PurchaseReceipt> restored = ServicesTestKit.Sync(store.RestoreAsync(CancellationToken.None));

            Assert.That(restored, Is.EqualTo(store.Receipts));
        }

        [Test]
        public void RestoreAsync_AfterARelaunch_StillReturnsTheReceiptsAndNumberingContinues()
        {
            LocalPurchaseService first = NewStore();
            ServicesTestKit.Sync(first.PurchaseAsync(ProductId.RemoveAds, CancellationToken.None));
            ServicesTestKit.Sync(first.PurchaseAsync(ProductId.YarnPack, CancellationToken.None));

            LocalPurchaseService relaunched = NewStore();
            IReadOnlyList<PurchaseReceipt> restored = ServicesTestKit.Sync(relaunched.RestoreAsync(CancellationToken.None));
            PurchaseOutcome next = ServicesTestKit.Sync(relaunched.PurchaseAsync(ProductId.YarnPack, CancellationToken.None));

            Assert.That(restored, Is.EqualTo(first.Receipts));
            Assert.That(next.Receipt!.ReceiptId, Is.EqualTo("local-3"));
        }

        [Test]
        public void PurchaseAsync_Receipt_AppliesToTheProfileOnce()
        {
            LocalPurchaseService store = NewStore();
            ProfileModel profile = MetaTestKit.Profile();
            PurchaseReceipt receipt = ServicesTestKit.Sync(store.PurchaseAsync(ProductId.YarnPack, CancellationToken.None)).Receipt!;

            PurchaseResult applied = profile.ApplyPurchase(receipt.Product, receipt.ReceiptId, MetaTestKit.Day1);
            PurchaseResult again = profile.ApplyPurchase(receipt.Product, receipt.ReceiptId, MetaTestKit.Day1);

            Assert.That(applied.Status, Is.EqualTo(PurchaseStatus.Applied));
            Assert.That(applied.YarnGranted, Is.EqualTo(100));
            Assert.That(again.Status, Is.EqualTo(PurchaseStatus.DuplicateReceipt));
            Assert.That(profile.Yarn.Balance, Is.EqualTo(100));
        }

        [Test]
        public void PurchaseAsync_Cancelled_Throws()
        {
            LocalPurchaseService store = NewStore();

            Assert.That(() => store.PurchaseAsync(ProductId.YarnPack, s_cancelled), Throws.InstanceOf<OperationCanceledException>());
            Assert.That(() => store.RestoreAsync(s_cancelled), Throws.InstanceOf<OperationCanceledException>());
        }

        [Test]
        public void Ctor_Nulls_Throw()
        {
            Assert.That(() => new LocalPurchaseService(null!, LocalPurchaseService.PlaceholderPrices, ReceiptSlot()), Throws.ArgumentNullException);
            Assert.That(() => new LocalPurchaseService(StoreCatalog.Standard, null!, ReceiptSlot()), Throws.ArgumentNullException);
            Assert.That(() => new LocalPurchaseService(StoreCatalog.Standard, LocalPurchaseService.PlaceholderPrices, null!), Throws.ArgumentNullException);
        }

        private LocalPurchaseService NewStore() => new LocalPurchaseService(StoreCatalog.Standard, LocalPurchaseService.PlaceholderPrices, ReceiptSlot());

        private JsonSlotStore<ReceiptsSave> ReceiptSlot() => new JsonSlotStore<ReceiptsSave>(_directory, "receipts");
    }
}
