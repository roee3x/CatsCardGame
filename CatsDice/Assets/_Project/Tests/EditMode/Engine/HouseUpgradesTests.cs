using System.Linq;
using CatsDice.Core.Actions;
using CatsDice.Core.Engine;
using CatsDice.Core.Events;
using CatsDice.Core.Rules;
using CatsDice.Core.State;
using CatsDice.Core.Traits;
using CatsDice.Tests.EditMode.Support;
using NUnit.Framework;

namespace CatsDice.Tests.EditMode.Engine
{
    /// <summary>
    /// The House across runs: each conquered room's upgrade on Whisker Sense, carried into a run by its options and applied
    /// in every room. Quests 1 to 5 play in the Living Room, where doubles hit the Mark.
    /// </summary>
    [TestFixture]
    public sealed class HouseUpgradesTests
    {
        private static readonly RoomId[] s_wholeHouse = StandardRooms.All.Select(room => room.Id).ToArray();

        [Test]
        public void StandardRooms_EachHoldsOneUpgrade_AndTheWholeHouseBuildsInEveryRoom()
        {
            Assert.That(StandardRooms.All.Select(room => room.Upgrade.Count), Is.All.EqualTo(1));

            RoomRulesTable table = EngineTestKit.Setup(1UL, Conquered(s_wholeHouse)).BuildRoomRules();

            Assert.That(table.Base.Rules.WhiskerSenseNotches, Is.EqualTo(2));
            Assert.That(table.Base.WhiskerStartingNotches, Is.EqualTo(1));
            Assert.That(table.Base.WhiskerNotchesAfterNudge, Is.EqualTo(1));
            Assert.That(table.Base.WhiskerRerollNotches, Is.EqualTo(1));
            Assert.That(table.Base.Rules.GetArt(StandardArts.WhiskerTwitch).Cost, Is.EqualTo(2));
            foreach (RoomDefinition room in StandardRooms.All)
            {
                Assert.That(table.For(room.Id).Rules.WhiskerSenseNotches, Is.EqualTo(2), room.Id.Value);
                Assert.That(table.For(room.Id).WhiskerStartingNotches, Is.EqualTo(1), room.Id.Value);
            }
        }

        [Test]
        public void FreshHouse_ChangesNothing()
        {
            EffectiveRules fresh = EngineTestKit.Setup(1UL).BuildRoomRules().Base;

            Assert.That(fresh.Rules.WhiskerSenseNotches, Is.EqualTo(3));
            Assert.That(fresh.WhiskerStartingNotches, Is.EqualTo(0));
            Assert.That(fresh.WhiskerNotchesAfterNudge, Is.EqualTo(0));
            Assert.That(fresh.WhiskerRerollNotches, Is.EqualTo(0));
            Assert.That(fresh.Rules.GetArt(StandardArts.WhiskerTwitch).Cost, Is.EqualTo(3));
        }

        [Test]
        public void KeenWhiskers_TheKitchen_FillsTheMeterInTwoLandings()
        {
            RunEngine engine = Engine(Conquered(StandardRooms.Kitchen), 4, 4, 1, 2);
            engine.Accept(RollDice.Instance);

            var second = engine.Accept(RollDice.Instance);

            WhiskerNotchFilled notch = second.Single<WhiskerNotchFilled>();
            Assert.That(notch.Notches, Is.EqualTo(2));
            Assert.That(notch.Needed, Is.EqualTo(2));
            Assert.That(notch.IsFull, Is.True);
            Assert.That(second.Single<DiceRolled>().AwaitingDecision, Is.True);
            Assert.That(engine.State.Phase, Is.EqualTo(QuestPhase.RollPending));

            var nudged = engine.Accept(new NudgeDie(0, 1));
            Assert.That(nudged.Single<DieNudged>().After, Is.EqualTo(new DiceRoll(2, 2)));
            Assert.That(nudged.Single<MarkRollResolved>().Result, Is.EqualTo(MarkRollResult.DoublesHit));
            Assert.That(engine.State.WhiskerNotches, Is.EqualTo(0));
        }

        [Test]
        public void HeadStart_TheBedroom_OpensEveryQuestWithOneNotch()
        {
            RunEngine engine = Engine(Conquered(StandardRooms.Bedroom), 4, 4, 1, 2);
            Assert.That(engine.State.WhiskerNotches, Is.EqualTo(1));

            var opening = engine.Accept(RollDice.Instance);
            Assert.That(opening.Single<WhiskerNotchFilled>().Notches, Is.EqualTo(2));

            var second = engine.Accept(RollDice.Instance);
            Assert.That(second.Single<WhiskerNotchFilled>().IsFull, Is.True);
            Assert.That(second.Single<DiceRolled>().AwaitingDecision, Is.True);
        }

        [Test]
        public void Afterglow_TheHallway_LeavesOneNotchAfterANudge()
        {
            RunEngine engine = Engine(Conquered(StandardRooms.Hallway), 4, 4, 1, 2, 4, 5);
            engine.Accept(RollDice.Instance);
            engine.Accept(RollDice.Instance);
            engine.Accept(RollDice.Instance);

            var nudged = engine.Accept(new NudgeDie(0, -1));

            Assert.That(nudged.Single<MarkRollResolved>().Result, Is.EqualTo(MarkRollResult.Hit));
            Assert.That(nudged.Single<DieNudged>().NotchesLeft, Is.EqualTo(1));
            Assert.That(engine.State.WhiskerNotches, Is.EqualTo(1));
        }

        [Test]
        public void QuickStudy_TheLivingRoom_FillsTwoNotchesOnARerolledLanding()
        {
            RunEngine engine = Engine(Conquered(StandardRooms.LivingRoom), EngineTestKit.RichOpening(1, 1, 3, 4));
            engine.OpenRichQuestTwo();
            engine.Accept(new BuyArt(StandardArts.PawSwat));
            Assert.That(engine.Accept(RollDice.Instance).Single<WhiskerNotchFilled>().Notches, Is.EqualTo(1));

            var rerolled = engine.Accept(new UseReroll(StandardArts.PawSwat, null));

            WhiskerNotchFilled notch = rerolled.Single<WhiskerNotchFilled>();
            Assert.That(notch.Notches, Is.EqualTo(3));
            Assert.That(notch.IsFull, Is.True);
            Assert.That(rerolled.Single<OpeningResolved>().Result, Is.EqualTo(OpeningResult.Won), "a winning roll is read at once, full meter or not");
        }

        [Test]
        public void TwitchDiscount_TheGarden_SellsWhiskerTwitchForTwo()
        {
            RunEngine engine = Engine(Conquered(StandardRooms.Garden));

            Assert.That(engine.Rules.Rules.GetArt(StandardArts.WhiskerTwitch).Cost, Is.EqualTo(StandardRooms.GardenTwitchCost));
            Assert.That(engine.Rules.Rules.WhiskerSenseNotches, Is.EqualTo(3));
        }

        private static RunOptions Conquered(params RoomId[] rooms) => RunOptions.Default with { ConqueredRooms = rooms };

        private static RunEngine Engine(RunOptions options, params int[] faces) => EngineTestKit.Scripted(StandardCats.All[0], options, faces);
    }
}
