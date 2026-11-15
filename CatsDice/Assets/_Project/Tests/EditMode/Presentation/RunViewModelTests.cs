using System.Linq;
using CatsDice.Core.Actions;
using CatsDice.Core.Engine;
using CatsDice.Core.Rules;
using CatsDice.Core.State;
using CatsDice.Meta.Runs;
using CatsDice.Presentation.Run;
using CatsDice.Tests.EditMode.Support;
using NUnit.Framework;

namespace CatsDice.Tests.EditMode.Presentation
{
    [TestFixture]
    public sealed class RunViewModelTests
    {
        [Test]
        public void From_FreshRun_ReportsQuestOneWithEverythingOnCharge()
        {
            RunViewModel model = RunViewModel.From(new ActiveRun(new RunEngine(EngineTestKit.Setup(1)), RunTicket.Practice));

            Assert.That(model.Phase, Is.EqualTo(QuestPhase.Pledging));
            Assert.That(model.Quest, Is.EqualTo(1));
            Assert.That(model.Loan, Is.EqualTo(1));
            Assert.That(model.Treats, Is.EqualTo(1));
            Assert.That(model.CarriedTreats, Is.EqualTo(0));
            Assert.That(model.Ledger.TributeIfWon, Is.EqualTo(StandardRules.Default.TributeMultiplier * model.Loan));
            Assert.That(model.Ledger.CollectIfWon, Is.EqualTo(model.Ledger.TributeIfWon), "All on Charge!, a win pays exactly the tribute.");
            Assert.That(model.Ledger.KeptIfWon, Is.EqualTo(0));
            Assert.That(model.Ledger.WinCoversTribute, Is.True);
            Assert.That(model.TributeMultiplier, Is.EqualTo(StandardRules.Default.TributeMultiplier));
            Assert.That(model.CuriosityTributeMultiplier, Is.EqualTo(StandardRules.Default.CuriosityTributeMultiplier));
            Assert.That(model.WinningOpenings, Is.EqualTo(StandardRules.Default.WinningOpenings.OrderBy(total => total)));
            Assert.That(model.SevenOutTotal, Is.EqualTo(StandardRules.Default.SevenOutTotal));
            Assert.That(model.Mark, Is.Null);
            Assert.That(model.LastRoll, Is.Null);
            Assert.That(model.LivesRemaining, Is.EqualTo(5));
            Assert.That(model.CanPledge, Is.True);
            Assert.That(model.CanRoll, Is.True);
            Assert.That(model.CanAccept, Is.False);
            Assert.That(model.AllowsBorrow, Is.True);
        }

        [Test]
        public void From_FreshRun_ListsTheStandardDeedsArtsPadsAndPlans()
        {
            RunViewModel model = RunViewModel.From(new ActiveRun(new RunEngine(EngineTestKit.Setup(1)), RunTicket.Practice));

            Assert.That(model.Deeds.Count, Is.EqualTo(StandardDeeds.All.Count));
            RunViewModel.DeedRow charge = model.Deeds.Single(deed => deed.IsDefault);
            Assert.That(charge.Id, Is.EqualTo(StandardDeeds.Charge));
            Assert.That(charge.Pledged, Is.EqualTo(model.Treats));
            Assert.That(model.PledgedTotal, Is.EqualTo(model.Treats));

            Assert.That(model.Arts.Count, Is.EqualTo(StandardArts.All.Count));
            Assert.That(model.Arts.All(art => !art.Owned && art.PadIntact), Is.True);
            Assert.That(model.Arts.Count(art => art.IsReroll), Is.EqualTo(2));

            Assert.That(model.Pads.Count, Is.EqualTo(5));
            Assert.That(model.IntactPads, Is.EqualTo(new[] { Pad.Toe1, Pad.Toe2, Pad.Toe3, Pad.Toe4, Pad.BigPad }));
            Assert.That(model.Plans, Is.EqualTo(StandardPlans.All.Select(plan => plan.Id)));
        }

        [Test]
        public void From_RankedOptions_DoesNotAllowBorrowing()
        {
            RunViewModel model = RunViewModel.From(new ActiveRun(new RunEngine(EngineTestKit.Setup(1, RunOptions.Ranked)), RunTicket.Practice));

            Assert.That(model.AllowsBorrow, Is.False);
        }

        [Test]
        public void From_FreshRun_ShowsAnEmptyThreeNotchMeter()
        {
            RunViewModel model = RunViewModel.From(new ActiveRun(new RunEngine(EngineTestKit.Setup(1)), RunTicket.Practice));

            Assert.That(model.WhiskerNotchesNeeded, Is.EqualTo(3));
            Assert.That(model.WhiskerNotches, Is.EqualTo(0));
            Assert.That(model.CanNudge, Is.False);
            Assert.That(model.NudgeBlockedBySeven, Is.False);
        }

        [Test]
        public void From_RollHeldByAFullMeter_CanNudge()
        {
            RunEngine engine = EngineTestKit.Scripted(4, 4, 1, 2, 4, 5);
            engine.Accept(RollDice.Instance);
            engine.Accept(RollDice.Instance);
            engine.Accept(RollDice.Instance);

            RunViewModel model = RunViewModel.From(new ActiveRun(engine, RunTicket.Practice));

            Assert.That(model.WhiskerNotches, Is.EqualTo(3));
            Assert.That(model.CanAccept, Is.True);
            Assert.That(model.CanNudge, Is.True);
            Assert.That(model.NudgeBlockedBySeven, Is.False);
        }

        [Test]
        public void From_WinningRollHeldByARerollArt_WithAFullMeter_DoesNotInviteANudge()
        {
            RunEngine engine = EngineTestKit.Scripted(EngineTestKit.RichOpening(4, 4, 1, 2, 3, 5));
            engine.OpenRichQuestTwo();
            engine.Accept(new BuyArt(StandardArts.PawSwat));
            engine.Accept(RollDice.Instance);
            engine.Accept(AcceptRoll.Instance);
            engine.Accept(RollDice.Instance);
            engine.Accept(AcceptRoll.Instance);
            engine.Accept(RollDice.Instance);
            Assume.That(engine.State.LastRoll!.Total, Is.EqualTo(engine.State.Mark));

            RunViewModel model = RunViewModel.From(new ActiveRun(engine, RunTicket.Practice));

            Assert.That(model.CanAccept, Is.True);
            Assert.That(model.WhiskerNotches, Is.EqualTo(3));
            Assert.That(model.CanNudge, Is.False, "A roll that already wins is kept, not nudged.");
            Assert.That(model.NudgeBlockedBySeven, Is.False);
        }

        [Test]
        public void From_HuntSevenHeldByARerollArt_WithAFullMeter_IsBlockedBySeven()
        {
            RunEngine engine = EngineTestKit.Scripted(EngineTestKit.RichOpening(4, 4, 1, 2, 3, 4));
            engine.OpenRichQuestTwo();
            engine.Accept(new BuyArt(StandardArts.PawSwat));
            engine.Accept(RollDice.Instance);
            engine.Accept(AcceptRoll.Instance);
            engine.Accept(RollDice.Instance);
            engine.Accept(AcceptRoll.Instance);
            engine.Accept(RollDice.Instance);

            RunViewModel model = RunViewModel.From(new ActiveRun(engine, RunTicket.Practice));

            Assert.That(model.CanAccept, Is.True);
            Assert.That(model.CanNudge, Is.False);
            Assert.That(model.NudgeBlockedBySeven, Is.True);
        }

        [Test]
        public void From_AfterBuyingAnArt_ShowsItOwnedOnItsPad()
        {
            RunEngine engine = EngineTestKit.Scripted(EngineTestKit.RichOpening());
            engine.OpenRichQuestTwo();
            engine.Accept(new CatsDice.Core.Actions.BuyArt(StandardArts.PawSwat));

            RunViewModel model = RunViewModel.From(new ActiveRun(engine, RunTicket.Practice));

            RunViewModel.ArtRow pawSwat = model.Arts.Single(art => art.Id == StandardArts.PawSwat);
            Assert.That(pawSwat.Owned, Is.True);
            Assert.That(pawSwat.BoughtThisQuest, Is.True);
            Assert.That(pawSwat.IsReroll, Is.True);
            Assert.That(model.Pads.Single(pad => pad.Pad == pawSwat.Pad).Art, Is.EqualTo(StandardArts.PawSwat));
            Assert.That(model.SpentOnArts, Is.EqualTo(pawSwat.Cost));
            Assert.That(model.Treats, Is.EqualTo(32));
            Assert.That(model.TreatsAtHand, Is.EqualTo(32 - pawSwat.Cost));
            Assert.That(model.PledgedTotal, Is.EqualTo(model.TreatsAtHand));
        }
    }
}
