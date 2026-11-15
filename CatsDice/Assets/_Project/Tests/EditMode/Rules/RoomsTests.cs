using System;
using System.Linq;
using CatsDice.Core.Engine;
using CatsDice.Core.Rules;
using CatsDice.Core.State;
using CatsDice.Core.Traits;
using NUnit.Framework;

namespace CatsDice.Tests.EditMode.Rules
{
    /// <summary>The House on paper: how quests map to rooms, what the rooms must satisfy, and what each twist does to the rules.</summary>
    public sealed class RoomsTests
    {
        private static readonly RoomTable s_table = new RoomTable(StandardRooms.All);
        private static readonly RoomRulesTable s_rules = new RoomRulesTable(StandardRules.Default, StandardCats.All[0]);

        [Test]
        public void StandardRooms_TileTheQuestsFromOne_OnTheRankThresholds()
        {
            Assert.That(StandardRules.Default.Rooms.Count(), Is.EqualTo(5));
            Assert.That(StandardRooms.All[0].FirstQuest, Is.EqualTo(1));
            for (int i = 1; i < StandardRooms.All.Count; i++)
            {
                Assert.That(StandardRooms.All[i].FirstQuest, Is.EqualTo(StandardRooms.All[i - 1].LastQuest + 1), StandardRooms.All[i].Id.Value);
            }

            Assert.That(StandardRooms.All.Select(room => room.FirstQuest), Is.EqualTo(StandardRanks.All.Select(rank => rank.MinQuests)));
            Assert.That(StandardRooms.All.Select(room => room.Boss), Is.EqualTo(StandardHazards.LifeLossOrder));
        }

        [TestCase(1, "living_room", 1, false)]
        [TestCase(4, "living_room", 4, false)]
        [TestCase(5, "living_room", 5, true)]
        [TestCase(6, "kitchen", 1, false)]
        [TestCase(8, "kitchen", 3, true)]
        [TestCase(11, "hallway", 3, true)]
        [TestCase(14, "bedroom", 3, true)]
        [TestCase(15, "garden", 1, false)]
        [TestCase(17, "garden", 3, true)]
        [TestCase(18, "garden", 1, false)]
        [TestCase(20, "garden", 3, true)]
        [TestCase(23, "garden", 3, true)]
        public void StageFor_Quest_PlacesItInTheHouse(int quest, string room, int questInRoom, bool boss)
        {
            RoomStage stage = s_table.StageFor(quest);

            Assert.That(stage.Room.Id, Is.EqualTo(new RoomId(room)));
            Assert.That(stage.QuestInRoom, Is.EqualTo(questInRoom));
            Assert.That(stage.IsBossQuest, Is.EqualTo(boss));
        }

        [Test]
        public void StageFor_QuestBelowOne_Throws()
        {
            Assert.That(() => s_table.StageFor(0), Throws.TypeOf<ArgumentOutOfRangeException>());
            Assert.That(() => new RoomTable(Array.Empty<RoomDefinition>()), Throws.ArgumentException);
        }

        [Test]
        public void Validate_RoomsWithAGap_Throws()
        {
            RoomDefinition[] rooms = Replace(StandardRooms.Kitchen, room => new RoomDefinition(room.Id, 7, 2, room.Boss));
            RulesDefinition rules = StandardRules.Default with { Rooms = rooms };

            Assert.That(() => rules.Validate(), Throws.TypeOf<RulesValidationException>().With.Message.Contains("kitchen"));
        }

        [Test]
        public void Validate_FirstRoomNotAtQuestOne_Throws()
        {
            RulesDefinition rules = StandardRules.Default with { Rooms = StandardRooms.All.Skip(1).ToArray() };

            Assert.That(() => rules.Validate(), Throws.TypeOf<RulesValidationException>().With.Message.Contains("quest 1"));
        }

        [Test]
        public void Validate_NoRooms_Throws()
        {
            RulesDefinition rules = StandardRules.Default with { Rooms = Array.Empty<RoomDefinition>() };

            Assert.That(() => rules.Validate(), Throws.TypeOf<RulesValidationException>().With.Message.Contains("room"));
        }

        [Test]
        public void Validate_DuplicateRoom_Throws()
        {
            RoomDefinition[] rooms = Replace(StandardRooms.Kitchen, room => new RoomDefinition(StandardRooms.LivingRoom, room.FirstQuest, room.Length, room.Boss));
            RulesDefinition rules = StandardRules.Default with { Rooms = rooms };

            Assert.That(() => rules.Validate(), Throws.TypeOf<RulesValidationException>().With.Message.Contains("Duplicate"));
        }

        [Test]
        public void Validate_UnknownBoss_Throws()
        {
            RoomDefinition[] rooms = Replace(StandardRooms.Garden, room => new RoomDefinition(room.Id, room.FirstQuest, room.Length, new HazardId("vacuum")));
            RulesDefinition rules = StandardRules.Default with { Rooms = rooms };

            Assert.That(() => rules.Validate(), Throws.TypeOf<RulesValidationException>().With.Message.Contains("vacuum"));
        }

        [Test]
        public void RoomRules_TwistOnAWinningOpening_Throws()
        {
            RoomDefinition[] rooms = Replace(StandardRooms.Hallway, room => room with { Twist = new[] { new TraitDefinition(TraitKind.ExtraLosingOpening, null, 7) } });
            RulesDefinition rules = StandardRules.Default with { Rooms = rooms };

            Assert.That(() => new RoomRulesTable(rules, StandardCats.All[0]), Throws.TypeOf<RulesValidationException>().With.Message.Contains("7"));
        }

        [Test]
        public void RoomRules_ApplyEachTwist_OnTopOfTheCat()
        {
            Assert.That(s_rules.Base.Rules.MarkHitOnDoubles, Is.False);
            Assert.That(s_rules.For(StandardRooms.LivingRoom).Rules.MarkHitOnDoubles, Is.True);
            EffectiveRules kitchen = s_rules.For(StandardRooms.Kitchen);
            Assert.That(kitchen.ExtraLoanPerQuest, Is.EqualTo(1));
            Assert.That(kitchen.ExtraTributePerQuest, Is.EqualTo(1));
            Assert.That(kitchen.Rules.MarkHitOnDoubles, Is.False);
            Assert.That(s_rules.For(StandardRooms.Hallway).Rules.LosingOpenings, Is.EquivalentTo(new[] { 2, 3, 4, 12 }));
            Assert.That(s_rules.For(StandardRooms.Bedroom).Rules.GetDeed(StandardDeeds.MouseHunt).BountyMultiplier, Is.EqualTo(3));
            Assert.That(s_rules.For(StandardRooms.Garden).LoanAndTributeFactor, Is.EqualTo(2));
            Assert.That(s_rules.For(StandardRooms.Garden).Rules.LosingOpenings, Is.EquivalentTo(new[] { 2, 3, 12 }));
        }

        [Test]
        public void RoomRules_SirChonkInTheKitchen_OwesTwoMoreAndKeepsTheBonusLife()
        {
            var rules = new RoomRulesTable(StandardRules.Default, StandardCats.Find(StandardCats.SirChonk)!);

            EffectiveRules kitchen = rules.For(StandardRooms.Kitchen);

            Assert.That(kitchen.BonusLives, Is.EqualTo(1));
            Assert.That(kitchen.ExtraTributePerQuest, Is.EqualTo(2));
            Assert.That(kitchen.ExtraLoanPerQuest, Is.EqualTo(1));
        }

        [TestCase(1, "living_room", false, 1, 2)]
        [TestCase(4, "living_room", false, 7, 8)]
        [TestCase(5, "living_room", true, 18, 20)]
        [TestCase(6, "kitchen", false, 12, 13)]
        [TestCase(8, "kitchen", true, 31, 33)]
        [TestCase(9, "hallway", false, 17, 18)]
        [TestCase(15, "garden", false, 58, 60)]
        [TestCase(17, "garden", true, 132, 136)]
        public void QuestTerms_For_ScaleWithTheRoomAndTheBoss(int quest, string room, bool boss, int loan, int tribute)
        {
            EffectiveRules rules = s_rules.For(new RoomId(room));

            QuestTerms terms = QuestTerms.For(quest, rules, boss);

            Assert.That(terms.Loan, Is.EqualTo(loan));
            Assert.That(terms.Tribute(rules.Rules.TributeMultiplier, rules.ExtraTributePerQuest), Is.EqualTo(tribute));
        }

        [Test]
        public void QuestTerms_CuriosityOnABossQuest_StillCarriesTheFactor()
        {
            QuestTerms terms = QuestTerms.For(5, s_rules.For(StandardRooms.LivingRoom), true);

            Assert.That(terms.Factor, Is.EqualTo(2));
            Assert.That(terms.Tribute(StandardRules.Default.CuriosityTributeMultiplier, 0), Is.EqualTo(10));
            Assert.That(QuestTerms.None.Loan, Is.EqualTo(0));
            Assert.That(QuestTerms.None.Tribute(2, 0), Is.EqualTo(0));
        }

        [Test]
        public void EffectiveRules_InitBelowTheFloor_Throws()
        {
            EffectiveRules rules = s_rules.Base;

            Assert.That(() => rules with { LoanAndTributeFactor = 0 }, Throws.TypeOf<ArgumentOutOfRangeException>());
            Assert.That(() => rules with { ExtraLoanPerQuest = -1 }, Throws.TypeOf<ArgumentOutOfRangeException>());
            Assert.That((rules with { LoanAndTributeFactor = 3, ExtraLoanPerQuest = 2 }).LoanAndTributeFactor, Is.EqualTo(3));
        }

        private static RoomDefinition[] Replace(RoomId id, Func<RoomDefinition, RoomDefinition> change) =>
            StandardRooms.All.Select(room => room.Id == id ? change(room) : room).ToArray();
    }
}
