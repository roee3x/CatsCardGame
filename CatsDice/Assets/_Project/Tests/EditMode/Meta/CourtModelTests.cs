using System;
using System.Collections.Generic;
using CatsDice.Core.Rules;
using CatsDice.Meta.Court;
using CatsDice.Meta.Yarn;
using CatsDice.Tests.EditMode.Support;
using NUnit.Framework;

namespace CatsDice.Tests.EditMode.Meta
{
    /// <summary>The Court: the starter is always owned, unlocking spends through the ledger, selection needs ownership.</summary>
    public sealed class CourtModelTests
    {
        [Test]
        public void New_OwnsAndSelectsTheStarter()
        {
            var court = new CourtModel(CourtCatalog.Standard);

            Assert.That(court.Unlocked, Is.EqualTo(new[] { StandardCats.SirPounce }));
            Assert.That(court.Selected, Is.EqualTo(StandardCats.SirPounce));
        }

        [Test]
        public void Unlock_WithEnoughYarn_SpendsThePriceAndOwnsTheCat()
        {
            var court = new CourtModel(CourtCatalog.Standard);
            var yarn = new YarnLedger();
            yarn.Grant(30, YarnReason.RunReward, MetaTestKit.Day1);

            UnlockOutcome outcome = court.Unlock(StandardCats.DameBiscuit, yarn, MetaTestKit.Day1);

            Assert.That(outcome, Is.EqualTo(UnlockOutcome.Unlocked));
            Assert.That(court.IsUnlocked(StandardCats.DameBiscuit), Is.True);
            Assert.That(yarn.Balance, Is.EqualTo(0));
            Assert.That(yarn.Entries[1].Reason, Is.EqualTo(YarnReason.CatUnlock));
        }

        [Test]
        public void Unlock_WithoutEnoughYarn_RefusedAndLedgerUntouched()
        {
            var court = new CourtModel(CourtCatalog.Standard);
            var yarn = new YarnLedger();
            yarn.Grant(29, YarnReason.RunReward, MetaTestKit.Day1);

            UnlockOutcome outcome = court.Unlock(StandardCats.DameBiscuit, yarn, MetaTestKit.Day1);

            Assert.That(outcome, Is.EqualTo(UnlockOutcome.NotEnoughYarn));
            Assert.That(court.IsUnlocked(StandardCats.DameBiscuit), Is.False);
            Assert.That(yarn.Entries.Count, Is.EqualTo(1));
        }

        [Test]
        public void Unlock_OwnedOrUnpricedCat_ChangesNothing()
        {
            var court = new CourtModel(CourtCatalog.Standard);
            var yarn = new YarnLedger();
            yarn.Grant(100, YarnReason.RunReward, MetaTestKit.Day1);

            Assert.That(court.Unlock(StandardCats.SirPounce, yarn, MetaTestKit.Day1), Is.EqualTo(UnlockOutcome.AlreadyUnlocked));
            Assert.That(court.Unlock(new CatId("stray"), yarn, MetaTestKit.Day1), Is.EqualTo(UnlockOutcome.NotForSale));
            Assert.That(yarn.Balance, Is.EqualTo(100));
        }

        [Test]
        public void Select_OwnedCatOnly()
        {
            var court = new CourtModel(CourtCatalog.Standard);

            bool locked = court.Select(StandardCats.Midnight);
            court.Grant(StandardCats.Midnight);
            bool owned = court.Select(StandardCats.Midnight);

            Assert.That(locked, Is.False);
            Assert.That(owned, Is.True);
            Assert.That(court.Selected, Is.EqualTo(StandardCats.Midnight));
        }

        [Test]
        public void Restore_WithASelectionThatIsNotOwned_Throws()
        {
            Assert.That(
                () => new CourtModel(CourtCatalog.Standard, new List<CatId>(), StandardCats.Midnight),
                Throws.TypeOf<ArgumentException>());
        }

        [Test]
        public void CourtCatalog_RejectsAPricedStarterAndFreePrices()
        {
            Assert.That(
                () => new CourtCatalog(StandardCats.SirPounce, new Dictionary<CatId, int> { [StandardCats.SirPounce] = 10 }),
                Throws.TypeOf<ArgumentException>());
            Assert.That(
                () => new CourtCatalog(StandardCats.SirPounce, new Dictionary<CatId, int> { [StandardCats.Midnight] = 0 }),
                Throws.TypeOf<ArgumentException>());
        }
    }
}
