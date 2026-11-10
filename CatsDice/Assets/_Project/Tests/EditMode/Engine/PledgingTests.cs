using CatsDice.Core.Actions;
using CatsDice.Core.Engine;
using CatsDice.Core.Events;
using CatsDice.Core.Random;
using CatsDice.Core.Rules;
using CatsDice.Core.State;
using CatsDice.Tests.EditMode.Support;
using NUnit.Framework;

namespace CatsDice.Tests.EditMode.Engine
{
    /// <summary>Pledging, buying and refunding before the roll, and the every-Treat-is-placed invariant.</summary>
    public sealed class PledgingTests
    {
        [Test]
        public void PledgeTreat_MovesOneFromCharge()
        {
            RunEngine engine = EngineTestKit.Scripted(EngineTestKit.RichOpening());
            engine.OpenRichQuestTwo();

            var events = engine.Accept(new PledgeTreat(StandardDeeds.MouseHunt));

            Assert.That(events.Single<PledgesChanged>().Pledges[StandardDeeds.MouseHunt], Is.EqualTo(1));
            Assert.That(engine.State.PledgeOn(StandardDeeds.Charge), Is.EqualTo(30));
            Assert.That(engine.State.PledgedTotal, Is.EqualTo(31));
        }

        [Test]
        public void UnpledgeTreat_MovesOneBackToCharge()
        {
            RunEngine engine = EngineTestKit.Scripted(EngineTestKit.RichOpening());
            engine.OpenRichQuestTwo();
            engine.Accept(new PledgeTreat(StandardDeeds.LuckySeven));

            engine.Accept(new UnpledgeTreat(StandardDeeds.LuckySeven));

            Assert.That(engine.State.PledgeOn(StandardDeeds.LuckySeven), Is.EqualTo(0));
            Assert.That(engine.State.Pledges.ContainsKey(StandardDeeds.LuckySeven), Is.False);
            Assert.That(engine.State.PledgeOn(StandardDeeds.Charge), Is.EqualTo(31));
        }

        [Test]
        public void Pledge_Rejections()
        {
            RunEngine engine = EngineTestKit.Scripted();

            engine.Reject(new PledgeTreat(StandardDeeds.Charge), RejectionReason.TargetIsDefaultDeed);
            engine.Reject(new PledgeTreat(new DeedId("nap")), RejectionReason.UnknownDeed);
            engine.Reject(new UnpledgeTreat(StandardDeeds.MouseHunt), RejectionReason.NothingToMove);
            engine.Accept(new PledgeTreat(StandardDeeds.MouseHunt));
            engine.Reject(new PledgeTreat(StandardDeeds.CatsEyes), RejectionReason.NothingToMove);
        }

        [Test]
        public void BuyArt_TakesTheCostFromCharge()
        {
            RunEngine engine = EngineTestKit.Scripted(EngineTestKit.RichOpening());
            engine.OpenRichQuestTwo();

            var events = engine.Accept(new BuyArt(StandardArts.Zoomies));

            Assert.That(events.Single<ArtBought>().Cost, Is.EqualTo(4));
            Assert.That(engine.State.Owns(StandardArts.Zoomies), Is.True);
            Assert.That(engine.State.SpentOnArts, Is.EqualTo(4));
            Assert.That(engine.State.PledgeOn(StandardDeeds.Charge), Is.EqualTo(27));
            Assert.That(engine.State.PledgedTotal + engine.State.SpentOnArts, Is.EqualTo(engine.State.Treats));
        }

        [Test]
        public void BuyArt_Rejections()
        {
            RunEngine engine = EngineTestKit.Scripted();

            engine.Reject(new BuyArt(new ArtId("nap")), RejectionReason.UnknownArt);
            engine.Reject(new BuyArt(StandardArts.PawSwat), RejectionReason.NotEnoughTreats);
            engine.Accept(new BuyArt(StandardArts.Curiosity));
            engine.Reject(new BuyArt(StandardArts.Curiosity), RejectionReason.ArtAlreadyOwned);
            Assert.That(engine.State.PledgedTotal, Is.EqualTo(0));
        }

        [Test]
        public void RefundArt_ReturnsTheCost_OnlyWithinTheQuest()
        {
            RunEngine engine = EngineTestKit.Scripted(EngineTestKit.RichOpening(3, 4));
            engine.OpenRichQuestTwo();
            engine.Accept(new BuyArt(StandardArts.Zoomies));

            var events = engine.Accept(new RefundArt(StandardArts.Zoomies));
            Assert.That(events.Single<ArtRefunded>().Cost, Is.EqualTo(4));
            Assert.That(engine.State.Owns(StandardArts.Zoomies), Is.False);
            Assert.That(engine.State.PledgeOn(StandardDeeds.Charge), Is.EqualTo(31));
            engine.Reject(new RefundArt(StandardArts.Zoomies), RejectionReason.ArtNotOwned);

            engine.Accept(new BuyArt(StandardArts.PawSwat));
            engine.Accept(RollDice.Instance);
            engine.Accept(AcceptRoll.Instance);
            engine.Accept(ContinueToNextQuest.Instance);
            engine.Reject(new RefundArt(StandardArts.PawSwat), RejectionReason.ArtNotBoughtThisQuest);
        }

        [Test]
        public void BuyArt_OnALostPad_IsRejected()
        {
            RunEngine engine = EngineTestKit.Scripted(1, 1);
            engine.Accept(RollDice.Instance);
            engine.Accept(new ForfeitPad(Pad.Toe1));
            engine.Accept(ContinueToNextQuest.Instance);

            engine.Reject(new BuyArt(StandardArts.PawSwat), RejectionReason.PadLost);
        }

        [Test]
        public void Actions_OutOfPhase_AreRejected()
        {
            RunEngine engine = EngineTestKit.Scripted(2, 2);

            engine.Reject(AcceptRoll.Instance, RejectionReason.WrongPhase);
            engine.Reject(ContinueToNextQuest.Instance, RejectionReason.WrongPhase);
            engine.Reject(new ForfeitPad(Pad.Toe1), RejectionReason.WrongPhase);
            engine.Reject(BorrowLife.Instance, RejectionReason.WrongPhase);
            engine.Reject(EndRun.Instance, RejectionReason.WrongPhase);
            engine.Accept(RollDice.Instance);
            engine.Reject(new PledgeTreat(StandardDeeds.MouseHunt), RejectionReason.WrongPhase);
            engine.Reject(new BuyArt(StandardArts.Curiosity), RejectionReason.WrongPhase);
        }

        [Test]
        public void Pledging_RandomLegalActions_KeepEveryTreatPlaced()
        {
            RunEngine engine = EngineTestKit.Scripted(EngineTestKit.RichOpening());
            engine.OpenRichQuestTwo();
            var random = new Pcg32(99UL);
            IRunAction[] moves =
            {
                new PledgeTreat(StandardDeeds.MouseHunt),
                new PledgeTreat(StandardDeeds.CatsEyes),
                new UnpledgeTreat(StandardDeeds.MouseHunt),
                new BuyArt(StandardArts.Zoomies),
                new RefundArt(StandardArts.Zoomies),
                new BuyArt(StandardArts.WhiskerTwitch),
                new ApplyQuickPlan(StandardPlans.Hunter),
                new ApplyQuickPlan(StandardPlans.Steady),
            };

            for (int i = 0; i < 500; i++)
            {
                engine.Apply(moves[random.NextInt(0, moves.Length)]);
                Assert.That(engine.State.PledgedTotal + engine.State.SpentOnArts, Is.EqualTo(engine.State.Treats));
                Assert.That(engine.State.Phase, Is.EqualTo(QuestPhase.Pledging));
            }
        }
    }
}
