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
    /// <summary>Losing lives, the borrowed life, and the end of the run.</summary>
    public sealed class LivesTests
    {
        private static readonly Pad[] s_padOrder = { Pad.Toe1, Pad.Toe2, Pad.Toe3, Pad.Toe4, Pad.BigPad };

        [Test]
        public void FifthLoss_WithBorrowAllowed_AsksBeforeTheEnd()
        {
            RunEngine engine = LoseQuests(RunOptions.Default, 4);

            var fifth = engine.Accept(RollDice.Instance);

            Assert.That(fifth.Single<LastLifeAtStake>().Reason, Is.EqualTo(LifeLossReason.Shortfall));
            fifth.None<LifeLost>();
            Assert.That(engine.State.Phase, Is.EqualTo(QuestPhase.LastLifeAtStake));
            Assert.That(engine.State.LivesRemaining, Is.EqualTo(1));
        }

        [Test]
        public void BorrowLife_KeepsTheLastPad_Once()
        {
            RunEngine engine = LoseQuests(RunOptions.Default, 4, 2);
            engine.Accept(RollDice.Instance);

            var borrowed = engine.Accept(BorrowLife.Instance);
            Assert.That(borrowed.Single<LifeBorrowed>().LivesRemaining, Is.EqualTo(1));
            Assert.That(borrowed.Single<QuestEnded>().LivesRemaining, Is.EqualTo(1));
            Assert.That(engine.State.BorrowedLife, Is.True);
            Assert.That(engine.State.Phase, Is.EqualTo(QuestPhase.QuestEnd));

            engine.Accept(ContinueToNextQuest.Instance);
            var ended = engine.Accept(RollDice.Instance);
            ended.None<LastLifeAtStake>();
            Assert.That(ended.Single<LifeLost>().Hazard, Is.EqualTo(StandardHazards.ConeOfShame));
            RunSummary summary = ended.Single<RunEnded>().Summary;
            Assert.That(summary.Reason, Is.EqualTo(RunEndReason.OutOfLives));
            Assert.That(summary.QuestReached, Is.EqualTo(6));
            Assert.That(summary.LivesLost, Is.EqualTo(5));
            Assert.That(summary.BorrowedLife, Is.True);
            Assert.That(engine.State.Phase, Is.EqualTo(QuestPhase.RunEnded));
        }

        [Test]
        public void EndRun_LetsTheLastPadGo()
        {
            RunEngine engine = LoseQuests(RunOptions.Default, 4);
            engine.Accept(RollDice.Instance);

            var ended = engine.Accept(EndRun.Instance);

            Assert.That(ended.Single<LifeLost>().Pad, Is.EqualTo(Pad.BigPad));
            Assert.That(ended.Single<RunEnded>().Summary.QuestReached, Is.EqualTo(5));
            Assert.That(engine.State.LivesRemaining, Is.EqualTo(0));
            Assert.That(engine.State.Summary, Is.Not.Null);
        }

        [Test]
        public void RankedRun_EndsOnTheFifthLoss_WithoutAsking()
        {
            RunEngine engine = LoseQuests(RunOptions.Ranked, 4);

            var fifth = engine.Accept(RollDice.Instance);

            fifth.None<LastLifeAtStake>();
            Assert.That(fifth.Single<RunEnded>().Summary.Reason, Is.EqualTo(RunEndReason.OutOfLives));
            Assert.That(engine.State.Phase, Is.EqualTo(QuestPhase.RunEnded));
            engine.Reject(BorrowLife.Instance, RejectionReason.RunEnded);
        }

        [Test]
        public void ForfeitPad_LostPad_IsRejected()
        {
            RunEngine engine = LoseQuests(RunOptions.Default, 1);
            engine.Accept(RollDice.Instance);

            engine.Reject(new ForfeitPad(Pad.Toe1), RejectionReason.PadNotIntact);
            engine.Accept(new ForfeitPad(Pad.BigPad));
            Assert.That(engine.State.IntactPads, Is.EqualTo(3));
        }

        [Test]
        public void Hazards_FollowTheOrderOfLosses()
        {
            RunEngine engine = LoseQuests(RunOptions.Default, 4);

            HazardId[] hazards = Enumerable.Range(0, 4).Select(i => engine.State.Pads[s_padOrder[i]].LostTo!).ToArray();

            Assert.That(hazards, Is.EqualTo(StandardHazards.LifeLossOrder.Take(4)));
        }

        [Test]
        public void SirChonk_LosesTheBonusLifeFirst_AndOwesOneMore()
        {
            RunEngine engine = EngineTestKit.Scripted(StandardCats.Find(StandardCats.SirChonk)!, RunOptions.Default, 3, 4);
            Assert.That(engine.State.LivesRemaining, Is.EqualTo(6));

            var won = engine.Accept(RollDice.Instance);

            TributePaid tribute = won.Single<TributePaid>();
            Assert.That(tribute.Owed, Is.EqualTo(3));
            Assert.That(tribute.Shortfall, Is.EqualTo(1));
            LifeLost lost = won.Single<LifeLost>();
            Assert.That(lost.Pad, Is.Null);
            Assert.That(lost.Hazard, Is.EqualTo(StandardHazards.Bath));
            Assert.That(lost.LivesRemaining, Is.EqualTo(5));
            won.None<LifeLossPending>();
            Assert.That(engine.State.IntactPads, Is.EqualTo(5));
            Assert.That(engine.State.Phase, Is.EqualTo(QuestPhase.QuestEnd));
        }

        [Test]
        public void DameBiscuit_PaysTwoForWhiskerTwitch()
        {
            RunEngine engine = EngineTestKit.Scripted(StandardCats.Find(StandardCats.DameBiscuit)!, RunOptions.Default, EngineTestKit.RichOpening());
            engine.OpenRichQuestTwo();

            var bought = engine.Accept(new BuyArt(StandardArts.WhiskerTwitch));

            Assert.That(bought.Single<ArtBought>().Cost, Is.EqualTo(2));
            Assert.That(engine.Rules.Rules.GetArt(StandardArts.WhiskerTwitch).Cost, Is.EqualTo(2));
            Assert.That(StandardRules.Default.GetArt(StandardArts.WhiskerTwitch).Cost, Is.EqualTo(3));
        }

        [Test]
        public void Midnight_CatsEyesPaysForty()
        {
            RunEngine engine = EngineTestKit.Scripted(StandardCats.Find(StandardCats.Midnight)!, RunOptions.Default, 1, 1);
            engine.Accept(new PledgeTreat(StandardDeeds.CatsEyes));

            var events = engine.Accept(RollDice.Instance);

            Assert.That(events.Single<DeedResolved>().Bounty, Is.EqualTo(40));
            Assert.That(events.Single<TributePaid>().Carried, Is.EqualTo(39));
        }

        /// <summary>Loses quests in a row by rolling twelve and forfeiting pads in order, then opens the next quest with more twelves scripted.</summary>
        private static RunEngine LoseQuests(RunOptions options, int losses, int rollsLeft = 1)
        {
            int[] faces = Enumerable.Repeat(new[] { 6, 6 }, losses + rollsLeft).SelectMany(pair => pair).ToArray();
            RunEngine engine = EngineTestKit.Scripted(StandardCats.All[0], options, faces);
            for (int i = 0; i < losses; i++)
            {
                engine.Accept(RollDice.Instance);
                engine.Accept(new ForfeitPad(s_padOrder[i]));
                engine.Accept(ContinueToNextQuest.Instance);
            }

            Assert.That(engine.State.LivesRemaining, Is.EqualTo(5 - losses));
            return engine;
        }
    }
}
