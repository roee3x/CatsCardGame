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
    /// <summary>The main loop: opening roll, Mark hunt, winnings, tribute, next quest.</summary>
    public sealed class QuestFlowTests
    {
        [Test]
        public void NewRun_OpensQuestOne_WithOneTreatOnCharge()
        {
            RunEngine engine = EngineTestKit.Scripted();

            Assert.That(engine.State.Phase, Is.EqualTo(QuestPhase.Pledging));
            Assert.That(engine.State.Quest, Is.EqualTo(1));
            Assert.That(engine.State.Treats, Is.EqualTo(1));
            Assert.That(engine.State.PledgeOn(StandardDeeds.Charge), Is.EqualTo(1));
            Assert.That(engine.State.LivesRemaining, Is.EqualTo(5));
            Assert.That(engine.State.Rank, Is.EqualTo(StandardRanks.Hairball));
            Assert.That(engine.StartEvents.Single<QuestStarted>().Treats, Is.EqualTo(1));
            Assert.That(engine.StartEvents.Single<RankReached>().Rank, Is.EqualTo(StandardRanks.Hairball));
        }

        [Test]
        public void OpeningSeven_WinsQuest_TributeTakesEverything()
        {
            RunEngine engine = EngineTestKit.Scripted(3, 4);

            var events = engine.Accept(RollDice.Instance);

            Assert.That(events.Single<OpeningResolved>().Result, Is.EqualTo(OpeningResult.Won));
            Assert.That(events.Single<DeedResolved>().Collected, Is.EqualTo(2));
            Assert.That(events.Single<QuestResolved>().Winnings, Is.EqualTo(2));
            TributePaid tribute = events.Single<TributePaid>();
            Assert.That(tribute.Owed, Is.EqualTo(2));
            Assert.That(tribute.Paid, Is.EqualTo(2));
            Assert.That(tribute.Carried, Is.EqualTo(0));
            Assert.That(events.Single<QuestEnded>().LivesRemaining, Is.EqualTo(5));
            Assert.That(engine.State.Phase, Is.EqualTo(QuestPhase.QuestEnd));
        }

        [Test]
        public void ContinueAfterWin_OpensQuestTwo_WithALoanOfThree()
        {
            RunEngine engine = EngineTestKit.Scripted(5, 6);
            engine.Accept(RollDice.Instance);

            var events = engine.Accept(ContinueToNextQuest.Instance);

            Assert.That(events.Single<QuestStarted>().Quest, Is.EqualTo(2));
            Assert.That(events.Single<QuestStarted>().Loan, Is.EqualTo(3));
            Assert.That(engine.State.Treats, Is.EqualTo(3));
            Assert.That(engine.State.PledgeOn(StandardDeeds.Charge), Is.EqualTo(3));
            Assert.That(engine.State.Mark, Is.Null);
            Assert.That(engine.State.LastRoll, Is.Null);
        }

        [Test]
        public void OpeningTwo_LosesQuest_ShortfallCostsALife()
        {
            RunEngine engine = EngineTestKit.Scripted(1, 1);
            engine.Accept(new PledgeTreat(StandardDeeds.MouseHunt));

            var events = engine.Accept(RollDice.Instance);

            Assert.That(events.Single<OpeningResolved>().Result, Is.EqualTo(OpeningResult.Lost));
            Assert.That(events.Single<QuestResolved>().Winnings, Is.EqualTo(0));
            Assert.That(events.Single<TributePaid>().Shortfall, Is.EqualTo(2));
            Assert.That(events.Single<LifeLossPending>().Reason, Is.EqualTo(LifeLossReason.Shortfall));
            Assert.That(engine.State.Phase, Is.EqualTo(QuestPhase.LifeLoss));
        }

        [Test]
        public void ForfeitPad_TakesTheFirstHazard_ThenEndsTheQuest()
        {
            RunEngine engine = EngineTestKit.Scripted(1, 2);
            engine.Accept(RollDice.Instance);

            var events = engine.Accept(new ForfeitPad(Pad.Toe3));

            LifeLost lost = events.Single<LifeLost>();
            Assert.That(lost.Pad, Is.EqualTo(Pad.Toe3));
            Assert.That(lost.Hazard, Is.EqualTo(StandardHazards.Bath));
            Assert.That(lost.LostArt, Is.Null);
            Assert.That(lost.LivesRemaining, Is.EqualTo(4));
            Assert.That(engine.State.IsIntact(Pad.Toe3), Is.False);
            Assert.That(engine.State.Phase, Is.EqualTo(QuestPhase.QuestEnd));
            Assert.That(events.Single<QuestEnded>().CarriedTreats, Is.EqualTo(0));
        }

        [Test]
        public void OpeningFour_SetsMark_ThenHittingItWins()
        {
            RunEngine engine = EngineTestKit.Scripted(1, 3, 2, 2);

            var opening = engine.Accept(RollDice.Instance);
            Assert.That(opening.Single<OpeningResolved>().Result, Is.EqualTo(OpeningResult.MarkSet));
            Assert.That(engine.State.Mark, Is.EqualTo(4));
            Assert.That(engine.State.Phase, Is.EqualTo(QuestPhase.MarkHunt));

            var hunt = engine.Accept(RollDice.Instance);
            Assert.That(hunt.Single<MarkRollResolved>().Result, Is.EqualTo(MarkRollResult.Hit));
            Assert.That(hunt.Single<QuestResolved>().WonByMark, Is.True);
            Assert.That(engine.State.Phase, Is.EqualTo(QuestPhase.QuestEnd));
        }

        [Test]
        public void MarkHunt_Miss_RollsAgain_SevenOutLoses()
        {
            RunEngine engine = EngineTestKit.Scripted(4, 4, 5, 4, 3, 4);
            engine.Accept(RollDice.Instance);

            var miss = engine.Accept(RollDice.Instance);
            Assert.That(miss.Single<MarkRollResolved>().Result, Is.EqualTo(MarkRollResult.Miss));
            Assert.That(engine.State.Phase, Is.EqualTo(QuestPhase.MarkHunt));

            var sevenOut = engine.Accept(RollDice.Instance);
            Assert.That(sevenOut.Single<MarkRollResolved>().Result, Is.EqualTo(MarkRollResult.SevenOut));
            Assert.That(sevenOut.Single<QuestResolved>().Outcome, Is.EqualTo(QuestOutcome.Lost));
            Assert.That(engine.State.Phase, Is.EqualTo(QuestPhase.LifeLoss));
        }

        [Test]
        public void MouseHunt_PaysOnlyWhenWonByMark()
        {
            RunEngine byMark = EngineTestKit.Scripted(EngineTestKit.RichOpening(2, 3, 2, 3));
            byMark.OpenRichQuestTwo();
            byMark.Accept(new PledgeTreat(StandardDeeds.MouseHunt));
            byMark.Accept(RollDice.Instance);
            var won = byMark.Accept(RollDice.Instance);
            DeedResolved mouseHunt = won.OfType<DeedResolved>().Single(deed => deed.Deed == StandardDeeds.MouseHunt);
            Assert.That(mouseHunt.Won, Is.True);
            Assert.That(mouseHunt.Bounty, Is.EqualTo(2));

            RunEngine byOpening = EngineTestKit.Scripted(EngineTestKit.RichOpening(3, 4));
            byOpening.OpenRichQuestTwo();
            byOpening.Accept(new PledgeTreat(StandardDeeds.MouseHunt));
            var openingWin = byOpening.Accept(RollDice.Instance);
            DeedResolved lostMouseHunt = openingWin.OfType<DeedResolved>().Single(deed => deed.Deed == StandardDeeds.MouseHunt);
            Assert.That(lostMouseHunt.Won, Is.False);
            Assert.That(openingWin.Single<QuestResolved>().Winnings, Is.EqualTo(62));
        }

        [Test]
        public void CatsEyes_PaysOnDoubleOnes_EvenThoughTheQuestIsLost()
        {
            RunEngine engine = EngineTestKit.Scripted(1, 1);
            engine.Accept(new PledgeTreat(StandardDeeds.CatsEyes));

            var events = engine.Accept(RollDice.Instance);

            Assert.That(events.Single<OpeningResolved>().Result, Is.EqualTo(OpeningResult.Lost));
            DeedResolved catsEyes = events.Single<DeedResolved>();
            Assert.That(catsEyes.Won, Is.True);
            Assert.That(catsEyes.Collected, Is.EqualTo(31));
            Assert.That(events.Single<TributePaid>().Carried, Is.EqualTo(29));
            events.None<LifeLossPending>();
            Assert.That(engine.State.Phase, Is.EqualTo(QuestPhase.QuestEnd));
        }

        [Test]
        public void LuckySevenAndEleventhHour_PayOnTheirOpenings()
        {
            RunEngine seven = EngineTestKit.Scripted(EngineTestKit.RichOpening(3, 4));
            seven.OpenRichQuestTwo();
            seven.Accept(new PledgeTreat(StandardDeeds.LuckySeven));
            seven.Accept(new PledgeTreat(StandardDeeds.EleventhHour));
            var sevenEvents = seven.Accept(RollDice.Instance);
            Assert.That(sevenEvents.OfType<DeedResolved>().Single(deed => deed.Deed == StandardDeeds.LuckySeven).Bounty, Is.EqualTo(4));
            Assert.That(sevenEvents.OfType<DeedResolved>().Single(deed => deed.Deed == StandardDeeds.EleventhHour).Won, Is.False);
            Assert.That(sevenEvents.Single<QuestResolved>().Winnings, Is.EqualTo(30 * 2 + 5));

            RunEngine eleven = EngineTestKit.Scripted(EngineTestKit.RichOpening(5, 6));
            eleven.OpenRichQuestTwo();
            eleven.Accept(new PledgeTreat(StandardDeeds.EleventhHour));
            var elevenEvents = eleven.Accept(RollDice.Instance);
            Assert.That(elevenEvents.OfType<DeedResolved>().Single(deed => deed.Deed == StandardDeeds.EleventhHour).Bounty, Is.EqualTo(15));
        }

        [Test]
        public void QuestNumber_ReachingSix_AwardsSquire()
        {
            RunEngine engine = EngineTestKit.Scripted(3, 4, 3, 4, 3, 4, 3, 4, 3, 4);
            for (int quest = 1; quest <= 4; quest++)
            {
                engine.Accept(RollDice.Instance);
                engine.Accept(ContinueToNextQuest.Instance).None<RankReached>();
            }

            engine.Accept(RollDice.Instance);
            var events = engine.Accept(ContinueToNextQuest.Instance);

            Assert.That(engine.State.Quest, Is.EqualTo(6));
            Assert.That(events.Single<RankReached>().Rank, Is.EqualTo(StandardRanks.Squire));
            Assert.That(engine.State.Rank, Is.EqualTo(StandardRanks.Squire));
        }

        [Test]
        public void AbandonRun_EndsWithTheQuestReached()
        {
            RunEngine engine = EngineTestKit.Scripted(3, 4);
            engine.Accept(RollDice.Instance);
            engine.Accept(ContinueToNextQuest.Instance);

            var events = engine.Accept(AbandonRun.Instance);

            RunSummary summary = events.Single<RunEnded>().Summary;
            Assert.That(summary.Reason, Is.EqualTo(RunEndReason.Abandoned));
            Assert.That(summary.QuestReached, Is.EqualTo(2));
            Assert.That(summary.Seed, Is.EqualTo(EngineTestKit.Seed));
            Assert.That(engine.State.Phase, Is.EqualTo(QuestPhase.RunEnded));
            engine.Reject(RollDice.Instance, RejectionReason.RunEnded);
            engine.Reject(AbandonRun.Instance, RejectionReason.RunEnded);
        }
    }
}
