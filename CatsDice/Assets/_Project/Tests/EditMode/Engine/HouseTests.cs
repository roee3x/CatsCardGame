using System.Collections.Generic;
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
    /// <summary>The House in play: entering rooms, the twists, boss quests, conquests, and what the run carries out.</summary>
    public sealed class HouseTests
    {
        [Test]
        public void NewRun_EntersTheLivingRoom_ForFiveQuests()
        {
            RunEngine engine = EngineTestKit.Scripted();

            RoomEntered entered = engine.StartEvents.Single<RoomEntered>();

            Assert.That(entered.Room, Is.EqualTo(StandardRooms.LivingRoom));
            Assert.That(entered.Quest, Is.EqualTo(1));
            Assert.That(entered.LastQuest, Is.EqualTo(5));
            engine.StartEvents.None<BossQuestStarted>();
            Assert.That(engine.State.Room, Is.EqualTo(StandardRooms.LivingRoom));
            Assert.That(engine.State.IsBossQuest, Is.False);
            Assert.That(engine.State.RoomsConquered, Is.Empty);
            Assert.That(engine.Rules.Rules.MarkHitOnDoubles, Is.True);
        }

        [Test]
        public void LivingRoomDoubles_HitTheMark_AndPayMouseHunt()
        {
            RunEngine engine = EngineTestKit.Scripted(4, 4, 2, 2);
            engine.Accept(new PledgeTreat(StandardDeeds.MouseHunt));
            Assert.That(engine.Accept(RollDice.Instance).Single<OpeningResolved>().Mark, Is.EqualTo(8));

            var events = engine.Accept(RollDice.Instance);

            Assert.That(events.Single<MarkRollResolved>().Result, Is.EqualTo(MarkRollResult.DoublesHit));
            Assert.That(events.Single<QuestResolved>().WonByMark, Is.True);
            Assert.That(events.Single<DeedResolved>().Collected, Is.EqualTo(3));
            Assert.That(events.Single<TributePaid>().Carried, Is.EqualTo(1));
            Assert.That(engine.State.Phase, Is.EqualTo(QuestPhase.QuestEnd));
        }

        [Test]
        public void KitchenDoubles_MissTheMark()
        {
            RunEngine engine = WinQuests(5, 4, 4, 2, 2);
            engine.Accept(ContinueToNextQuest.Instance);
            Assume.That(engine.State.Room, Is.EqualTo(StandardRooms.Kitchen));
            engine.Accept(RollDice.Instance);

            var events = engine.Accept(RollDice.Instance);

            Assert.That(events.Single<MarkRollResolved>().Result, Is.EqualTo(MarkRollResult.Miss));
            events.None<QuestResolved>();
            Assert.That(engine.State.Mark, Is.EqualTo(8));
        }

        [Test]
        public void FifthQuest_IsTheLivingRoomBoss_WithDoubledTerms()
        {
            RunEngine engine = WinQuests(4);

            var events = engine.Accept(ContinueToNextQuest.Instance);

            BossQuestStarted boss = events.Single<BossQuestStarted>();
            Assert.That(boss.Room, Is.EqualTo(StandardRooms.LivingRoom));
            Assert.That(boss.Boss, Is.EqualTo(StandardHazards.Bath));
            Assert.That(boss.Quest, Is.EqualTo(5));
            Assert.That(boss.Loan, Is.EqualTo(18));
            Assert.That(boss.Tribute, Is.EqualTo(20));
            Assert.That(boss.Tribute, Is.EqualTo(QuestLedger.For(engine.State, engine.Rules).TributeIfWon), "The banner and the ledger quote one number.");
            events.None<RoomEntered>();
            Assert.That(events.Single<QuestStarted>().Loan, Is.EqualTo(18));
            Assert.That(engine.State.IsBossQuest, Is.True);
            Assert.That(engine.State.Treats, Is.EqualTo(40), "22 carried from four wins plus the doubled loan.");
        }

        [Test]
        public void WinningTheBossQuest_ConquersTheRoom_ThenTheKitchenLendsAndAsksOneMore()
        {
            RunEngine engine = WinQuests(4, 3, 4, 3, 4);
            engine.Accept(ContinueToNextQuest.Instance);

            var won = engine.Accept(RollDice.Instance);

            RoomConquered conquered = won.Single<RoomConquered>();
            Assert.That(conquered.Room, Is.EqualTo(StandardRooms.LivingRoom));
            Assert.That(conquered.Boss, Is.EqualTo(StandardHazards.Bath));
            Assert.That(conquered.Quest, Is.EqualTo(5));
            Assert.That(won.Single<TributePaid>().Owed, Is.EqualTo(20));
            Assert.That(won.Single<TributePaid>().Carried, Is.EqualTo(60));
            Assert.That(engine.State.RoomsConquered, Is.EqualTo(new[] { StandardRooms.LivingRoom }));

            var next = engine.Accept(ContinueToNextQuest.Instance);
            RoomEntered entered = next.Single<RoomEntered>();
            Assert.That(entered.Room, Is.EqualTo(StandardRooms.Kitchen));
            Assert.That(entered.Quest, Is.EqualTo(6));
            Assert.That(entered.LastQuest, Is.EqualTo(8));
            next.None<BossQuestStarted>();
            Assert.That(next.Single<QuestStarted>().Loan, Is.EqualTo(12));
            Assert.That(engine.State.IsBossQuest, Is.False);
            Assert.That(engine.Rules.Rules.MarkHitOnDoubles, Is.False);
            Assert.That(engine.Accept(RollDice.Instance).Single<TributePaid>().Owed, Is.EqualTo(13));
        }

        [Test]
        public void LosingTheBossQuest_GivesThePadToTheBoss_NotToTheNextHazard()
        {
            RunEngine engine = EngineTestKit.Scripted(6, 6, 3, 4, 3, 4, 3, 4, 6, 6);
            engine.Accept(RollDice.Instance);
            engine.Accept(new ForfeitPad(Pad.Toe1));
            engine.Accept(ContinueToNextQuest.Instance);
            for (int quest = 2; quest <= 4; quest++)
            {
                engine.Accept(RollDice.Instance);
                engine.Accept(ContinueToNextQuest.Instance);
            }

            Assume.That(engine.State.IsBossQuest, Is.True);

            var lost = engine.Accept(RollDice.Instance);
            Assert.That(lost.Single<OpeningResolved>().Result, Is.EqualTo(OpeningResult.Lost));
            lost.None<RoomConquered>();
            LifeLost life = engine.Accept(new ForfeitPad(Pad.Toe2)).Single<LifeLost>();

            Assert.That(life.Hazard, Is.EqualTo(StandardHazards.Bath));
            Assert.That(StandardHazards.LifeLossOrder[1], Is.Not.EqualTo(StandardHazards.Bath), "A second loss outside a boss quest goes to the next hazard.");
            Assert.That(engine.State.Pads[Pad.Toe2].LostTo, Is.EqualTo(StandardHazards.Bath));
            Assert.That(engine.State.RoomsConquered, Is.Empty);
        }

        [Test]
        public void OpeningFour_SetsTheMarkInTheLivingRoom_ButLosesInTheHallway()
        {
            RunEngine livingRoom = EngineTestKit.Scripted(1, 3);
            OpeningResolved opening = livingRoom.Accept(RollDice.Instance).Single<OpeningResolved>();
            Assert.That(opening.Result, Is.EqualTo(OpeningResult.MarkSet));
            Assert.That(opening.Mark, Is.EqualTo(4));

            RunEngine hallway = WinQuests(8, 1, 3);
            hallway.Accept(ContinueToNextQuest.Instance);
            Assume.That(hallway.State.Room, Is.EqualTo(StandardRooms.Hallway));
            Assert.That(hallway.State.RoomsConquered, Is.EqualTo(new[] { StandardRooms.LivingRoom, StandardRooms.Kitchen }));

            var events = hallway.Accept(RollDice.Instance);

            Assert.That(events.Single<OpeningResolved>().Result, Is.EqualTo(OpeningResult.Lost));
            Assert.That(events.Single<LifeLossPending>().Reason, Is.EqualTo(LifeLossReason.Shortfall));
        }

        [Test]
        public void Garden_RepeatsEveryThreeQuests_WithDoubledTermsAndItsOwnBoss()
        {
            RunEngine engine = EngineTestKit.Scripted(Sevens(20));
            var starts = new List<IReadOnlyList<IRunEvent>> { engine.StartEvents };
            for (int quest = 1; quest < 20; quest++)
            {
                engine.Accept(RollDice.Instance);
                starts.Add(engine.Accept(ContinueToNextQuest.Instance));
            }

            engine.Accept(RollDice.Instance);

            RoomEntered garden = starts[14].Single<RoomEntered>();
            Assert.That(garden.Room, Is.EqualTo(StandardRooms.Garden));
            Assert.That(garden.LastQuest, Is.EqualTo(17));
            Assert.That(starts[14].Single<QuestStarted>().Loan, Is.EqualTo(58));
            BossQuestStarted firstBoss = starts[16].Single<BossQuestStarted>();
            Assert.That(firstBoss.Boss, Is.EqualTo(StandardHazards.ConeOfShame));
            Assert.That(firstBoss.Loan, Is.EqualTo(132));
            Assert.That(firstBoss.Tribute, Is.EqualTo(136));
            starts[17].None<RoomEntered>();
            starts[17].None<BossQuestStarted>();
            Assert.That(starts[19].Single<BossQuestStarted>().Quest, Is.EqualTo(20));
            Assert.That(
                engine.State.RoomsConquered,
                Is.EqualTo(new[] { StandardRooms.LivingRoom, StandardRooms.Kitchen, StandardRooms.Hallway, StandardRooms.Bedroom, StandardRooms.Garden, StandardRooms.Garden }));
        }

        [Test]
        public void RunEnd_CarriesTheRoomsConqueredAndTheRoomReached()
        {
            RunEngine engine = EngineTestKit.Scripted(StandardCats.All[0], RunOptions.Ranked, 6, 6, 6, 6, 6, 6, 6, 6, 3, 4, 6, 6);
            foreach (Pad pad in new[] { Pad.Toe1, Pad.Toe2, Pad.Toe3, Pad.Toe4 })
            {
                engine.Accept(RollDice.Instance);
                engine.Accept(new ForfeitPad(pad));
                engine.Accept(ContinueToNextQuest.Instance);
            }

            engine.Accept(RollDice.Instance);
            engine.Accept(ContinueToNextQuest.Instance);
            Assume.That(engine.State.Room, Is.EqualTo(StandardRooms.Kitchen));

            RunSummary summary = engine.Accept(RollDice.Instance).Single<RunEnded>().Summary;

            Assert.That(summary.RoomsConquered, Is.EqualTo(new[] { StandardRooms.LivingRoom }));
            Assert.That(summary.RoomReached, Is.EqualTo(StandardRooms.Kitchen));
            Assert.That(summary.QuestReached, Is.EqualTo(6));
            Assert.That(summary.Reason, Is.EqualTo(RunEndReason.OutOfLives));
        }

        /// <summary>Wins quests in a row on opening sevens and leaves the engine at the last quest's end, with more faces scripted.</summary>
        private static RunEngine WinQuests(int wins, params int[] then)
        {
            RunEngine engine = EngineTestKit.Scripted(Sevens(wins).Concat(then).ToArray());
            for (int quest = 1; quest <= wins; quest++)
            {
                engine.Accept(RollDice.Instance);
                if (quest < wins)
                {
                    engine.Accept(ContinueToNextQuest.Instance);
                }
            }

            Assert.That(engine.State.Quest, Is.EqualTo(wins));
            Assert.That(engine.State.LivesRemaining, Is.EqualTo(5));
            return engine;
        }

        private static int[] Sevens(int count) => Enumerable.Repeat(new[] { 3, 4 }, count).SelectMany(pair => pair).ToArray();
    }
}
