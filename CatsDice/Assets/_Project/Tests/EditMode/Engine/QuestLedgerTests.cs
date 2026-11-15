using System.Collections.Generic;
using CatsDice.Core.Actions;
using CatsDice.Core.Engine;
using CatsDice.Core.Rules;
using CatsDice.Core.State;
using CatsDice.Tests.EditMode.Support;
using NUnit.Framework;

namespace CatsDice.Tests.EditMode.Engine
{
    /// <summary>The quest ledger agrees with the engine's own payout and tribute rules.</summary>
    [TestFixture]
    public sealed class QuestLedgerTests
    {
        private static QuestLedger LedgerOf(RunEngine engine) => QuestLedger.For(engine.State, engine.Rules);

        [Test]
        public void For_FreshQuestOne_WinPaysExactlyTheTribute()
        {
            QuestLedger ledger = LedgerOf(new RunEngine(EngineTestKit.Setup(1)));
            Assert.That(ledger.Loan, Is.EqualTo(1));
            Assert.That(ledger.TributeIfWon, Is.EqualTo(2));
            Assert.That(ledger.TributeIfLost, Is.EqualTo(2));
            Assert.That(ledger.CollectIfWonByMark, Is.EqualTo(2));
            Assert.That(ledger.CollectIfWonOnOpening, Is.EqualTo(2));
            Assert.That(ledger.CollectIfWon, Is.EqualTo(2));
            Assert.That(ledger.KeptIfWon, Is.EqualTo(0));
            Assert.That(ledger.ShortIfWon, Is.EqualTo(0));
            Assert.That(ledger.WinCoversTribute, Is.True);
            Assert.That(ledger.CuriosityHeld, Is.False);
        }

        [Test]
        public void For_RichQuestAllOnCharge_KeepsTheSurplus()
        {
            RunEngine engine = EngineTestKit.Scripted(EngineTestKit.RichOpening());
            engine.OpenRichQuestTwo();
            QuestLedger ledger = LedgerOf(engine);
            Assert.That(ledger.Loan, Is.EqualTo(3));
            Assert.That(ledger.TributeIfWon, Is.EqualTo(4));
            Assert.That(ledger.CollectIfWon, Is.EqualTo(64));
            Assert.That(ledger.KeptIfWon, Is.EqualTo(60));
        }

        [Test]
        public void For_PledgeOnMouseHunt_PaysMoreByTheMarkThanOnTheOpening()
        {
            RunEngine engine = EngineTestKit.Scripted(EngineTestKit.RichOpening());
            engine.OpenRichQuestTwo();
            engine.Accept(new PledgeTreat(StandardDeeds.MouseHunt));
            QuestLedger ledger = LedgerOf(engine);
            Assert.That(ledger.CollectIfWonByMark, Is.EqualTo(65), "31 on Charge! pays 62, 1 on Mouse Hunt pays 3.");
            Assert.That(ledger.CollectIfWonOnOpening, Is.EqualTo(62), "Mouse Hunt does not pay on the opening roll.");
            Assert.That(ledger.CollectIfWon, Is.EqualTo(62));
            Assert.That(ledger.KeptIfWon, Is.EqualTo(58));
        }

        [Test]
        public void For_PledgeOnLuckySeven_UsesTheLeanestWinningOpening()
        {
            RunEngine engine = EngineTestKit.Scripted(EngineTestKit.RichOpening());
            engine.OpenRichQuestTwo();
            engine.Accept(new PledgeTreat(StandardDeeds.LuckySeven));
            QuestLedger ledger = LedgerOf(engine);
            Assert.That(ledger.CollectIfWonByMark, Is.EqualTo(62));
            Assert.That(ledger.CollectIfWonOnOpening, Is.EqualTo(62), "An eleven wins without paying Lucky Seven.");
        }

        [Test]
        public void For_CuriosityHeld_TributeIsOnceIfWonAndTwiceIfLost()
        {
            RunEngine engine = EngineTestKit.Scripted(EngineTestKit.RichOpening());
            engine.OpenRichQuestTwo();
            engine.Accept(new BuyArt(StandardArts.Curiosity));
            QuestLedger ledger = LedgerOf(engine);
            Assert.That(ledger.CuriosityHeld, Is.True);
            Assert.That(ledger.TributeIfWon, Is.EqualTo(2));
            Assert.That(ledger.TributeIfLost, Is.EqualTo(4));
            Assert.That(ledger.CollectIfWon, Is.EqualTo(62));
            Assert.That(ledger.KeptIfWon, Is.EqualTo(60));
        }

        [Test]
        public void For_ZoomiesHeld_DoublesTheBestBounty()
        {
            RunEngine engine = EngineTestKit.Scripted(EngineTestKit.RichOpening());
            engine.OpenRichQuestTwo();
            engine.Accept(new BuyArt(StandardArts.Zoomies));
            QuestLedger ledger = LedgerOf(engine);
            Assert.That(ledger.CollectIfWon, Is.EqualTo(84), "28 on Charge!: the stake back plus a doubled bounty of 56.");
        }

        [Test]
        public void For_ArtBoughtFromTheLoan_EvenAWinIsShort()
        {
            RunEngine engine = new RunEngine(EngineTestKit.Setup(1));
            engine.Accept(new BuyArt(StandardArts.Curiosity));
            QuestLedger ledger = LedgerOf(engine);
            Assert.That(ledger.CollectIfWon, Is.EqualTo(0));
            Assert.That(ledger.TributeIfWon, Is.EqualTo(1));
            Assert.That(ledger.ShortIfWon, Is.EqualTo(1));
            Assert.That(ledger.KeptIfWon, Is.EqualTo(0));
            Assert.That(ledger.WinCoversTribute, Is.False);
        }

        [Test]
        public void For_CatWithExtraTribute_OwesTheExtra()
        {
            RunEngine engine = EngineTestKit.Scripted(StandardCats.All[2], RunOptions.Default);
            QuestLedger ledger = LedgerOf(engine);
            Assert.That(ledger.TributeIfWon, Is.EqualTo(3));
            Assert.That(ledger.CollectIfWon, Is.EqualTo(2));
            Assert.That(ledger.ShortIfWon, Is.EqualTo(1));
            Assert.That(ledger.WinCoversTribute, Is.False);
        }

        [Test]
        public void For_ExplicitPledgesAndArts_MatchesTheLedgerOfTheState()
        {
            RunEngine engine = EngineTestKit.Scripted(EngineTestKit.RichOpening());
            engine.OpenRichQuestTwo();
            engine.Accept(new CatsDice.Core.Actions.BuyArt(StandardArts.Zoomies));
            engine.Accept(new CatsDice.Core.Actions.PledgeTreat(StandardDeeds.MouseHunt));

            QuestLedger fromState = QuestLedger.For(engine.State, engine.Rules);
            QuestLedger whatIf = QuestLedger.For(engine.State.Terms, engine.State.Pledges, engine.State.Owns, engine.Rules);

            Assert.That(whatIf, Is.EqualTo(fromState));
        }

        [Test]
        public void For_DefaultDeedLessAnArtsCost_SaysWhetherChargeAloneStillCoversTheTribute()
        {
            RunEngine engine = EngineTestKit.Scripted(EngineTestKit.RichOpening());
            engine.OpenRichQuestTwo();
            DeedId charge = engine.Rules.Rules.DefaultDeed;
            int onCharge = engine.State.PledgeOn(charge);

            QuestLedger affordable = QuestLedger.For(engine.State.Terms, new Dictionary<DeedId, int> { [charge] = onCharge - 2 }, _ => false, engine.Rules);
            QuestLedger ruinous = QuestLedger.For(engine.State.Terms, new Dictionary<DeedId, int> { [charge] = 1 }, _ => false, engine.Rules);

            Assert.That(affordable.WinCoversTribute, Is.True);
            Assert.That(ruinous.WinCoversTribute, Is.False);
            Assert.That(ruinous.ShortIfWon, Is.EqualTo(ruinous.TributeIfWon - ruinous.CollectIfWon));
        }
    }
}
