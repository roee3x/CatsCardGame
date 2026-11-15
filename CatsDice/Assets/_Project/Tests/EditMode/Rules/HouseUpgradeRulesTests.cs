using System.Linq;
using CatsDice.Core.Engine;
using CatsDice.Core.Rules;
using CatsDice.Core.State;
using CatsDice.Core.Traits;
using CatsDice.Tests.EditMode.Support;
using NUnit.Framework;

namespace CatsDice.Tests.EditMode.Rules
{
    /// <summary>What the House upgrades may do to the rules: the meter keeps a notch, never opens full, never refills itself, and sleeps with the sense off.</summary>
    public sealed class HouseUpgradeRulesTests
    {
        private static readonly CatDefinition s_cat = StandardCats.All[0];

        [Test]
        public void Upgrade_ThatLeavesNoNotch_DoesNotBuild()
        {
            TraitDefinition[] upgrades = { new TraitDefinition(TraitKind.WhiskerNotches, null, -3) };

            Assert.That(() => TraitPipeline.Default.Build(StandardRules.Default, s_cat, upgrades), Throws.TypeOf<RulesValidationException>().With.Message.Contains("fewer than one notch"));
        }

        [Test]
        public void Upgrades_ThatOpenAQuestFull_DoNotBuild()
        {
            TraitDefinition[] upgrades =
            {
                new TraitDefinition(TraitKind.WhiskerNotches, null, -1),
                new TraitDefinition(TraitKind.WhiskerStartingNotches, null, 2),
            };

            Assert.That(() => TraitPipeline.Default.Build(StandardRules.Default, s_cat, upgrades), Throws.TypeOf<RulesValidationException>().With.Message.Contains("never need a roll"));
        }

        [Test]
        public void Upgrades_ThatRefillTheMeterOnTheNudge_DoNotBuild()
        {
            TraitDefinition[] upgrades = { new TraitDefinition(TraitKind.WhiskerNotchesAfterNudge, null, 3) };

            Assert.That(() => TraitPipeline.Default.Build(StandardRules.Default, s_cat, upgrades), Throws.TypeOf<RulesValidationException>().With.Message.Contains("never empty"));
        }

        [Test]
        public void Upgrade_WithANegativeCount_DoesNotBuild()
        {
            Assert.That(() => TraitPipeline.Default.Build(StandardRules.Default, s_cat, new[] { new TraitDefinition(TraitKind.WhiskerStartingNotches, null, -1) }), Throws.TypeOf<RulesValidationException>());
            Assert.That(() => TraitPipeline.Default.Build(StandardRules.Default, s_cat, new[] { new TraitDefinition(TraitKind.WhiskerNotchesAfterNudge, null, -1) }), Throws.TypeOf<RulesValidationException>());
            Assert.That(() => TraitPipeline.Default.Build(StandardRules.Default, s_cat, new[] { new TraitDefinition(TraitKind.WhiskerRerollNotches, null, -1) }), Throws.TypeOf<RulesValidationException>());
        }

        [Test]
        public void Upgrades_WithTheSenseOff_ChangeNothingButTheArt()
        {
            RulesDefinition off = StandardRules.Default with { WhiskerSenseNotches = 0 };
            TraitDefinition[] upgrades = StandardRooms.All.SelectMany(room => room.Upgrade).ToArray();

            EffectiveRules effective = TraitPipeline.Default.Build(off, s_cat, upgrades);

            Assert.That(effective.Rules.WhiskerSenseNotches, Is.EqualTo(0));
            Assert.That(effective.WhiskerStartingNotches, Is.EqualTo(0));
            Assert.That(effective.WhiskerNotchesAfterNudge, Is.EqualTo(0));
            Assert.That(effective.WhiskerRerollNotches, Is.EqualTo(0));
            Assert.That(effective.Rules.GetArt(StandardArts.WhiskerTwitch).Cost, Is.EqualTo(StandardRooms.GardenTwitchCost));
        }

        [Test]
        public void Upgrades_ApplyBeforeTheRoomTwist_AndAfterTheCat()
        {
            TraitDefinition[] upgrades = { new TraitDefinition(TraitKind.WhiskerNotches, null, 2) };

            EffectiveRules hallway = TraitPipeline.Default.Build(StandardRules.Default, s_cat, upgrades, StandardRules.Default.FindRoom(StandardRooms.Hallway)!);

            Assert.That(hallway.Rules.WhiskerSenseNotches, Is.EqualTo(5));
            Assert.That(hallway.Rules.LosingOpenings, Does.Contain(StandardRooms.HallwayLosingOpening), "the twist still applies");
        }

        [Test]
        public void Setup_WithAnUnknownConqueredRoom_DoesNotValidate()
        {
            RunSetup setup = EngineTestKit.Setup(1UL, RunOptions.Default with { ConqueredRooms = new[] { new RoomId("attic") } });

            Assert.That(() => setup.Validate(), Throws.TypeOf<RulesValidationException>().With.Message.Contains("attic"));
        }

        [Test]
        public void Setup_WithARoomListedTwice_CountsItOnce()
        {
            RunSetup setup = EngineTestKit.Setup(1UL, RunOptions.Default with { ConqueredRooms = new[] { StandardRooms.Kitchen, StandardRooms.Kitchen } });

            Assert.That(setup.Options.ConqueredRooms, Is.EqualTo(new[] { StandardRooms.Kitchen }));
            Assert.That(setup.BuildRoomRules().Base.Rules.WhiskerSenseNotches, Is.EqualTo(2));
        }

        [Test]
        public void RunOptions_Equality_ReadsTheRoomsAsASet()
        {
            RunOptions one = RunOptions.Ranked with { ConqueredRooms = new[] { StandardRooms.Kitchen, StandardRooms.Garden } };
            RunOptions same = new RunOptions { AllowBorrowLife = false, ConqueredRooms = new[] { StandardRooms.Garden, StandardRooms.Kitchen, StandardRooms.Garden } };
            RunOptions other = one with { ConqueredRooms = new[] { StandardRooms.Garden } };

            Assert.That(one, Is.EqualTo(same));
            Assert.That(one.GetHashCode(), Is.EqualTo(same.GetHashCode()));
            Assert.That(same.ConqueredRooms, Is.EqualTo(new[] { StandardRooms.Garden, StandardRooms.Kitchen }));
            Assert.That(one, Is.Not.EqualTo(other));
            Assert.That(RunOptions.Ranked.ConqueredRooms, Is.Empty);
            Assert.That(RunOptions.Ranked.AllowBorrowLife, Is.False);
        }
    }
}
