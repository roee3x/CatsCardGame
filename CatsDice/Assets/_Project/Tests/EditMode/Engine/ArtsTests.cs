using System.Linq;
using CatsDice.Core.Actions;
using CatsDice.Core.Engine;
using CatsDice.Core.Events;
using CatsDice.Core.Rules;
using CatsDice.Core.State;
using CatsDice.Tests.EditMode.Support;
using NUnit.Framework;

namespace CatsDice.Tests.EditMode.Engine
{
    /// <summary>The five Knightly Arts, each on the rich quest 2 (31 Treats).</summary>
    public sealed class ArtsTests
    {
        [Test]
        public void PawSwat_RerollsBothDice_ThenResolves()
        {
            RunEngine engine = EngineTestKit.Scripted(EngineTestKit.RichOpening(1, 1, 3, 4));
            engine.OpenRichQuestTwo();
            engine.Accept(new BuyArt(StandardArts.PawSwat));

            var rolled = engine.Accept(RollDice.Instance);
            DiceRolled pending = rolled.Single<DiceRolled>();
            Assert.That(pending.AwaitingDecision, Is.True);
            Assert.That(pending.Roll.Total, Is.EqualTo(2));
            Assert.That(engine.State.Phase, Is.EqualTo(QuestPhase.RollPending));
            rolled.None<OpeningResolved>();

            var rerolled = engine.Accept(new UseReroll(StandardArts.PawSwat, null));
            Assert.That(rerolled.Single<ArtConsumed>().Reason, Is.EqualTo(ArtConsumedReason.Reroll));
            Assert.That(rerolled.Single<RerollUsed>().Before.Total, Is.EqualTo(2));
            DiceRolled after = rerolled.Single<DiceRolled>();
            Assert.That(after.IsReroll, Is.True);
            Assert.That(after.AwaitingDecision, Is.False);
            Assert.That(after.Roll.Total, Is.EqualTo(7));
            Assert.That(rerolled.Single<OpeningResolved>().Result, Is.EqualTo(OpeningResult.Won));
            Assert.That(engine.State.Owns(StandardArts.PawSwat), Is.False);
        }

        [Test]
        public void WhiskerTwitch_RerollsOneDie_KeepsTheOther()
        {
            RunEngine engine = EngineTestKit.Scripted(EngineTestKit.RichOpening(2, 1, 5));
            engine.OpenRichQuestTwo();
            engine.Accept(new BuyArt(StandardArts.WhiskerTwitch));
            engine.Accept(RollDice.Instance);

            var rerolled = engine.Accept(new UseReroll(StandardArts.WhiskerTwitch, 1));

            DiceRoll after = rerolled.Single<DiceRolled>().Roll;
            Assert.That(after.Die1, Is.EqualTo(2));
            Assert.That(after.Die2, Is.EqualTo(5));
            Assert.That(rerolled.Single<RerollUsed>().DieIndex, Is.EqualTo(1));
            Assert.That(rerolled.Single<OpeningResolved>().Result, Is.EqualTo(OpeningResult.Won));
        }

        [Test]
        public void AcceptRoll_KeepsTheDice_AndRerollArtStays()
        {
            RunEngine engine = EngineTestKit.Scripted(EngineTestKit.RichOpening(3, 4));
            engine.OpenRichQuestTwo();
            engine.Accept(new BuyArt(StandardArts.PawSwat));
            engine.Accept(RollDice.Instance);

            var accepted = engine.Accept(AcceptRoll.Instance);

            Assert.That(accepted.Single<OpeningResolved>().Result, Is.EqualTo(OpeningResult.Won));
            Assert.That(engine.State.Owns(StandardArts.PawSwat), Is.True);
            Assert.That(engine.State.Phase, Is.EqualTo(QuestPhase.QuestEnd));
        }

        [Test]
        public void TwoRerollArts_SecondRollStillWaits()
        {
            RunEngine engine = EngineTestKit.Scripted(EngineTestKit.RichOpening(1, 1, 1, 2, 6));
            engine.OpenRichQuestTwo();
            engine.Accept(new BuyArt(StandardArts.PawSwat));
            engine.Accept(new BuyArt(StandardArts.WhiskerTwitch));
            engine.Accept(RollDice.Instance);

            var first = engine.Accept(new UseReroll(StandardArts.PawSwat, null));
            Assert.That(first.Single<DiceRolled>().AwaitingDecision, Is.True);
            Assert.That(engine.State.Phase, Is.EqualTo(QuestPhase.RollPending));

            var second = engine.Accept(new UseReroll(StandardArts.WhiskerTwitch, 0));
            Assert.That(second.Single<DiceRolled>().Roll.Total, Is.EqualTo(8));
            Assert.That(second.Single<DiceRolled>().AwaitingDecision, Is.True, "The third landing fills Whisker Sense, which holds a roll it could improve.");
            second.None<OpeningResolved>();

            var kept = engine.Accept(AcceptRoll.Instance);
            Assert.That(kept.Single<OpeningResolved>().Result, Is.EqualTo(OpeningResult.MarkSet));
            Assert.That(engine.State.Mark, Is.EqualTo(8));
        }

        [Test]
        public void UseReroll_Rejections()
        {
            RunEngine engine = EngineTestKit.Scripted(EngineTestKit.RichOpening(3, 3));
            engine.OpenRichQuestTwo();
            engine.Accept(new BuyArt(StandardArts.PawSwat));
            engine.Accept(new BuyArt(StandardArts.WhiskerTwitch));
            engine.Accept(new BuyArt(StandardArts.Zoomies));
            engine.Accept(RollDice.Instance);

            engine.Reject(new UseReroll(new ArtId("nap"), null), RejectionReason.UnknownArt);
            engine.Reject(new UseReroll(StandardArts.Curiosity, null), RejectionReason.ArtNotOwned);
            engine.Reject(new UseReroll(StandardArts.Zoomies, null), RejectionReason.ArtNotReroll);
            engine.Reject(new UseReroll(StandardArts.WhiskerTwitch, null), RejectionReason.DieIndexRequired);
            engine.Reject(new UseReroll(StandardArts.WhiskerTwitch, 2), RejectionReason.DieIndexOutOfRange);
            engine.Reject(new UseReroll(StandardArts.PawSwat, 0), RejectionReason.DieIndexNotAllowed);
        }

        [Test]
        public void Reroll_WorksDuringTheMarkHunt()
        {
            RunEngine engine = EngineTestKit.Scripted(EngineTestKit.RichOpening(2, 2, 3, 4, 2, 2));
            engine.OpenRichQuestTwo();
            engine.Accept(new BuyArt(StandardArts.PawSwat));
            engine.Accept(RollDice.Instance);
            engine.Accept(AcceptRoll.Instance);
            Assert.That(engine.State.Mark, Is.EqualTo(4));

            var hunt = engine.Accept(RollDice.Instance);
            Assert.That(hunt.Single<DiceRolled>().Stage, Is.EqualTo(RollStage.Mark));
            Assert.That(hunt.Single<DiceRolled>().Roll.Total, Is.EqualTo(7));
            Assert.That(engine.State.Phase, Is.EqualTo(QuestPhase.RollPending));

            var saved = engine.Accept(new UseReroll(StandardArts.PawSwat, null));
            Assert.That(saved.Single<MarkRollResolved>().Result, Is.EqualTo(MarkRollResult.Hit));
        }

        [Test]
        public void LandOnYourFeet_TurnsALosingOpeningIntoTheMark()
        {
            RunEngine engine = EngineTestKit.Scripted(EngineTestKit.RichOpening(1, 2, 1, 2));
            engine.OpenRichQuestTwo();
            engine.Accept(new BuyArt(StandardArts.LandOnYourFeet));

            var opening = engine.Accept(RollDice.Instance);
            Assert.That(opening.Single<OpeningResolved>().Result, Is.EqualTo(OpeningResult.LandedOnFeet));
            Assert.That(opening.Single<ArtConsumed>().Reason, Is.EqualTo(ArtConsumedReason.LandedOnFeet));
            Assert.That(engine.State.Mark, Is.EqualTo(3));
            Assert.That(engine.State.Owns(StandardArts.LandOnYourFeet), Is.False);

            var hunt = engine.Accept(RollDice.Instance);
            Assert.That(hunt.Single<QuestResolved>().Winnings, Is.EqualTo(62));
        }

        [Test]
        public void Zoomies_DoublesTheBestWinningBounty_Once()
        {
            RunEngine engine = EngineTestKit.Scripted(EngineTestKit.RichOpening(2, 2, 1, 3));
            engine.OpenRichQuestTwo();
            engine.Accept(new BuyArt(StandardArts.Zoomies));
            for (int i = 0; i < 5; i++)
            {
                engine.Accept(new PledgeTreat(StandardDeeds.MouseHunt));
            }

            engine.Accept(RollDice.Instance);
            var won = engine.Accept(RollDice.Instance);

            DeedResolved charge = won.OfType<DeedResolved>().Single(deed => deed.Deed == StandardDeeds.Charge);
            DeedResolved mouseHunt = won.OfType<DeedResolved>().Single(deed => deed.Deed == StandardDeeds.MouseHunt);
            Assert.That(charge.Stake, Is.EqualTo(23));
            Assert.That(charge.Doubled, Is.True);
            Assert.That(charge.Bounty, Is.EqualTo(46));
            Assert.That(mouseHunt.Doubled, Is.False);
            Assert.That(mouseHunt.Bounty, Is.EqualTo(10));
            Assert.That(won.Single<QuestResolved>().Winnings, Is.EqualTo(23 + 46 + 5 + 10));
            Assert.That(won.Single<ArtConsumed>().Reason, Is.EqualTo(ArtConsumedReason.DoubledBounty));
            Assert.That(engine.State.Owns(StandardArts.Zoomies), Is.False);
        }

        [Test]
        public void Zoomies_StaysWhenNothingWins()
        {
            RunEngine engine = EngineTestKit.Scripted(EngineTestKit.RichOpening(6, 6));
            engine.OpenRichQuestTwo();
            engine.Accept(new BuyArt(StandardArts.Zoomies));

            var lost = engine.Accept(RollDice.Instance);

            lost.None<ArtConsumed>();
            Assert.That(engine.State.Owns(StandardArts.Zoomies), Is.True);
        }

        [Test]
        public void Curiosity_OnAWonQuest_HalvesTheTribute()
        {
            RunEngine engine = EngineTestKit.Scripted(EngineTestKit.RichOpening(3, 4));
            engine.OpenRichQuestTwo();
            engine.Accept(new BuyArt(StandardArts.Curiosity));

            var won = engine.Accept(RollDice.Instance);

            TributePaid tribute = won.Single<TributePaid>();
            Assert.That(tribute.CuriosityApplied, Is.True);
            Assert.That(tribute.Owed, Is.EqualTo(2));
            Assert.That(tribute.Carried, Is.EqualTo(60));
            Assert.That(won.Single<ArtConsumed>().Reason, Is.EqualTo(ArtConsumedReason.Curiosity));
            won.None<LifeLossPending>();
        }

        [Test]
        public void Curiosity_OnALostQuest_CostsALifeOnTopOfTheShortfall()
        {
            RunEngine engine = EngineTestKit.Scripted(EngineTestKit.RichOpening(1, 1));
            engine.OpenRichQuestTwo();
            engine.Accept(new BuyArt(StandardArts.Curiosity));

            var lost = engine.Accept(RollDice.Instance);
            Assert.That(lost.Single<TributePaid>().CuriosityApplied, Is.False);
            Assert.That(lost.Single<TributePaid>().Shortfall, Is.EqualTo(4));
            Assert.That(engine.State.PendingLifeLosses, Is.EqualTo(new[] { LifeLossReason.Shortfall, LifeLossReason.Curiosity }));

            var first = engine.Accept(new ForfeitPad(Pad.Toe1));
            Assert.That(first.Single<LifeLost>().Reason, Is.EqualTo(LifeLossReason.Shortfall));
            Assert.That(first.Single<LifeLossPending>().Reason, Is.EqualTo(LifeLossReason.Curiosity));
            Assert.That(engine.State.Phase, Is.EqualTo(QuestPhase.LifeLoss));

            var second = engine.Accept(new ForfeitPad(Pad.Toe2));
            Assert.That(second.Single<LifeLost>().Hazard, Is.EqualTo(StandardHazards.VetCarrier));
            Assert.That(engine.State.LivesRemaining, Is.EqualTo(3));
            Assert.That(engine.State.Phase, Is.EqualTo(QuestPhase.QuestEnd));
        }

        [Test]
        public void LosingAPad_TakesItsArt()
        {
            RunEngine engine = EngineTestKit.Scripted(EngineTestKit.RichOpening(6, 6));
            engine.OpenRichQuestTwo();
            engine.Accept(new BuyArt(StandardArts.Zoomies));
            engine.Accept(RollDice.Instance);

            var lost = engine.Accept(new ForfeitPad(Pad.Toe4));

            Assert.That(lost.Single<LifeLost>().LostArt, Is.EqualTo(StandardArts.Zoomies));
            Assert.That(lost.Single<ArtConsumed>().Reason, Is.EqualTo(ArtConsumedReason.PadLost));
            Assert.That(engine.State.Owns(StandardArts.Zoomies), Is.False);
        }

        [Test]
        public void UnusedArts_PersistIntoTheNextQuest()
        {
            RunEngine engine = EngineTestKit.Scripted(EngineTestKit.RichOpening(3, 4));
            engine.OpenRichQuestTwo();
            engine.Accept(new BuyArt(StandardArts.PawSwat));
            engine.Accept(RollDice.Instance);
            engine.Accept(AcceptRoll.Instance);
            engine.Accept(ContinueToNextQuest.Instance);

            Assert.That(engine.State.Owns(StandardArts.PawSwat), Is.True);
            Assert.That(engine.State.ArtsBoughtThisQuest, Is.Empty);
            Assert.That(engine.State.SpentOnArts, Is.EqualTo(0));
        }
    }
}
