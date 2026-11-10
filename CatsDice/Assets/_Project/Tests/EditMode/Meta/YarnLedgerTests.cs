using System;
using System.Collections.Generic;
using CatsDice.Meta.Yarn;
using CatsDice.Tests.EditMode.Support;
using NUnit.Framework;

namespace CatsDice.Tests.EditMode.Meta
{
    /// <summary>The ledger never goes negative, records every move with a reason, and restores only from a consistent chain.</summary>
    public sealed class YarnLedgerTests
    {
        [Test]
        public void Grant_AddsAnEntryAndRaisesTheBalance()
        {
            var ledger = new YarnLedger();

            YarnEntry entry = ledger.Grant(12, YarnReason.RunReward, MetaTestKit.Day1);

            Assert.That(ledger.Balance, Is.EqualTo(12));
            Assert.That(entry.Sequence, Is.EqualTo(1));
            Assert.That(entry.Reason, Is.EqualTo(YarnReason.RunReward));
            Assert.That(entry.BalanceAfter, Is.EqualTo(12));
            Assert.That(entry.UtcTime, Is.EqualTo(MetaTestKit.Day1));
        }

        [Test]
        public void TrySpend_WithinBalance_TakesItAndChainsTheSequence()
        {
            var ledger = new YarnLedger();
            ledger.Grant(30, YarnReason.RunReward, MetaTestKit.Day1);

            bool spent = ledger.TrySpend(30, YarnReason.CatUnlock, MetaTestKit.Day(1));

            Assert.That(spent, Is.True);
            Assert.That(ledger.Balance, Is.EqualTo(0));
            Assert.That(ledger.Entries.Count, Is.EqualTo(2));
            Assert.That(ledger.Entries[1].Sequence, Is.EqualTo(2));
            Assert.That(ledger.Entries[1].Delta, Is.EqualTo(-30));
        }

        [Test]
        public void TrySpend_OverBalance_RefusedAndNothingWritten()
        {
            var ledger = new YarnLedger();
            ledger.Grant(10, YarnReason.RunReward, MetaTestKit.Day1);

            bool spent = ledger.TrySpend(11, YarnReason.CatUnlock, MetaTestKit.Day1);

            Assert.That(spent, Is.False);
            Assert.That(ledger.Balance, Is.EqualTo(10));
            Assert.That(ledger.Entries.Count, Is.EqualTo(1));
        }

        [Test]
        public void Grant_ZeroOrNegative_Throws()
        {
            var ledger = new YarnLedger();

            Assert.That(() => ledger.Grant(0, YarnReason.RunReward, MetaTestKit.Day1), Throws.TypeOf<ArgumentOutOfRangeException>());
            Assert.That(() => ledger.TrySpend(-1, YarnReason.CatUnlock, MetaTestKit.Day1), Throws.TypeOf<ArgumentOutOfRangeException>());
        }

        [Test]
        public void Restore_FromItsOwnEntries_RebuildsTheSameLedger()
        {
            var ledger = new YarnLedger();
            ledger.Grant(30, YarnReason.RunReward, MetaTestKit.Day1);
            ledger.TrySpend(12, YarnReason.CatUnlock, MetaTestKit.Day(1));

            var restored = new YarnLedger(ledger.Entries);

            Assert.That(restored.Balance, Is.EqualTo(18));
            Assert.That(restored.Entries, Is.EqualTo(ledger.Entries));
        }

        [Test]
        public void Restore_WithABrokenChain_Throws()
        {
            var entries = new List<YarnEntry>
            {
                new YarnEntry(1, MetaTestKit.Day1, 10, YarnReason.RunReward, 10),
                new YarnEntry(2, MetaTestKit.Day1, 5, YarnReason.RunReward, 99),
            };

            Assert.That(() => new YarnLedger(entries), Throws.TypeOf<ArgumentException>().With.Message.Contains("balance"));
        }

        [Test]
        public void Restore_WithASequenceGap_Throws()
        {
            var entries = new List<YarnEntry>
            {
                new YarnEntry(1, MetaTestKit.Day1, 10, YarnReason.RunReward, 10),
                new YarnEntry(3, MetaTestKit.Day1, 5, YarnReason.RunReward, 15),
            };

            Assert.That(() => new YarnLedger(entries), Throws.TypeOf<ArgumentException>().With.Message.Contains("sequence"));
        }

        [Test]
        public void YarnEntry_NegativeBalanceOrZeroDelta_Throws()
        {
            Assert.That(() => new YarnEntry(1, MetaTestKit.Day1, -5, YarnReason.CatUnlock, -5), Throws.TypeOf<ArgumentOutOfRangeException>());
            Assert.That(() => new YarnEntry(1, MetaTestKit.Day1, 0, YarnReason.CatUnlock, 0), Throws.TypeOf<ArgumentOutOfRangeException>());
        }

        [Test]
        public void YarnReason_EqualById()
        {
            Assert.That(new YarnReason("run_reward"), Is.EqualTo(YarnReason.RunReward));
            Assert.That(() => new YarnReason(" "), Throws.TypeOf<ArgumentException>());
        }
    }
}
