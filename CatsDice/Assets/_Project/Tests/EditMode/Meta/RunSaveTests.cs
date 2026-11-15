using System.Linq;
using System.Reflection;
using CatsDice.Core.Engine;
using CatsDice.Core.Replay;
using CatsDice.Core.Rules;
using CatsDice.Core.Simulation;
using CatsDice.Core.State;
using CatsDice.Meta;
using CatsDice.Meta.Daily;
using CatsDice.Meta.Runs;
using CatsDice.Meta.Save;
using CatsDice.Tests.EditMode.Support;
using NUnit.Framework;
using UnityEngine;

namespace CatsDice.Tests.EditMode.Meta
{
    /// <summary>A run in progress is saved as setup, ticket and action log, and comes back in the same state by replay.</summary>
    public sealed class RunSaveTests
    {
        private const ulong Seed = 2026UL;

        [Test]
        public void Capture_ThenRestore_ReachesTheSameState()
        {
            ActiveRun run = Played(12);

            RunSave save = RunSaves.Capture(run, RunContent.Standard, MetaTestKit.Day1);
            ActiveRun restored = RunSaves.Restore(save, RunContent.Standard);

            RunEngine engine = run.Engine;
            Assert.That(save.Actions.Length, Is.EqualTo(engine.Log.Count));
            Assert.That(save.Seed, Is.EqualTo(Seed));
            Assert.That(save.DailyDay, Is.Empty);
            Assert.That(restored.Ticket, Is.EqualTo(RunTicket.Practice));
            Assert.That(restored.Engine.State.Phase, Is.EqualTo(engine.State.Phase));
            Assert.That(restored.Engine.State.Quest, Is.EqualTo(engine.State.Quest));
            Assert.That(restored.Engine.State.Treats, Is.EqualTo(engine.State.Treats));
            Assert.That(restored.Engine.State.LivesRemaining, Is.EqualTo(engine.State.LivesRemaining));
            Assert.That(restored.Engine.State.LastRoll, Is.EqualTo(engine.State.LastRoll));
            Assert.That(restored.Engine.Log.Count, Is.EqualTo(engine.Log.Count));
        }

        [Test]
        public void Capture_RankedDaily_KeepsTheTicketAndBorrowLifeOff()
        {
            DailyQuest quest = DailyCalendar.For(MetaTestKit.Day1, StandardCats.All);
            var run = new ActiveRun(new RunEngine(EngineTestKit.Setup(quest.Seed, RunOptions.Ranked)), RunTicket.RankedDaily(quest));

            RunSave save = RunSaves.Capture(run, RunContent.Standard, MetaTestKit.Day1);
            ActiveRun restored = RunSaves.Restore(save, RunContent.Standard);

            Assert.That(save.Options.AllowBorrowLife, Is.False);
            Assert.That(save.DailyDay, Is.Not.Empty);
            Assert.That(save.RulesVersion, Is.EqualTo(StandardRules.Version));
            Assert.That(restored.Ticket, Is.EqualTo(run.Ticket));
            Assert.That(restored.Ticket.IsRankedDaily, Is.True);
            Assert.That(restored.Engine.Setup.Options.AllowBorrowLife, Is.False);
        }

        [Test]
        public void Capture_WithConqueredRooms_RestoresTheHouseTheRunStartedWith()
        {
            RunOptions options = RunOptions.Ranked with { ConqueredRooms = new[] { StandardRooms.Kitchen, StandardRooms.Garden } };
            var run = new ActiveRun(new RunEngine(EngineTestKit.Setup(Seed, options)), RunTicket.Practice);

            RunSave save = RunSaves.Capture(run, RunContent.Standard, MetaTestKit.Day1);
            string json = JsonUtility.ToJson(save);
            ActiveRun restored = RunSaves.Restore(JsonUtility.FromJson<RunSave>(json), RunContent.Standard);

            Assert.That(save.Options.ConqueredRooms, Is.EqualTo(new[] { "garden", "kitchen" }), "the options keep the rooms in key order");
            Assert.That(json, Does.Contain("\"ConqueredRooms\":[\"garden\",\"kitchen\"]"));
            Assert.That(restored.Engine.Setup.Options, Is.EqualTo(options));
            Assert.That(restored.Engine.Rules.Rules.WhiskerSenseNotches, Is.EqualTo(2));
            Assert.That(restored.Engine.Rules.Rules.GetArt(StandardArts.WhiskerTwitch).Cost, Is.EqualTo(StandardRooms.GardenTwitchCost));
        }

        [Test]
        public void Restore_UnknownConqueredRoom_ThrowsSaveFormatException()
        {
            RunSave save = RunSaves.Capture(Played(2), RunContent.Standard, MetaTestKit.Day1);
            save.Options.ConqueredRooms = new[] { "attic" };

            Assert.That(() => RunSaves.Restore(save, RunContent.Standard), Throws.TypeOf<SaveFormatException>().With.Message.Contains("attic"));
        }

        [Test]
        public void Save_RoundTripsThroughJsonUtility_WithAFullWidthSeed()
        {
            var save = new RunSave
            {
                RulesVersion = 1,
                Cat = "sir_pounce",
                Seed = ulong.MaxValue - 5UL,
                Options = new RunOptionsSave { AllowBorrowLife = false },
                DailyDay = "2026-11-10T00:00:00.0000000Z",
                Actions = new[] { "roll", "accept" },
            };

            RunSave read = JsonUtility.FromJson<RunSave>(JsonUtility.ToJson(save));

            Assert.That(read.Seed, Is.EqualTo(save.Seed));
            Assert.That(read.Options.AllowBorrowLife, Is.False);
            Assert.That(read.DailyDay, Is.EqualTo(save.DailyDay));
            Assert.That(read.Actions, Is.EqualTo(save.Actions));
        }

        [Test]
        public void RunOptionsSave_MirrorsEveryRunOption()
        {
            var options = typeof(RunOptions).GetProperties(BindingFlags.Public | BindingFlags.Instance).Select(property => property.Name);
            var saved = typeof(RunOptionsSave).GetFields(BindingFlags.Public | BindingFlags.Instance).Select(field => field.Name);

            Assert.That(saved, Is.EquivalentTo(options), "Every RunOptions property needs a RunOptionsSave field, or saves drop it.");
        }

        [Test]
        public void Restore_OtherRulesVersion_Throws()
        {
            RunSave save = RunSaves.Capture(Played(3), RunContent.Standard, MetaTestKit.Day1);
            save.RulesVersion += 1;

            Assert.That(() => RunSaves.Restore(save, RunContent.Standard), Throws.TypeOf<SaveFormatException>().With.Message.Contains("version"));
        }

        [Test]
        public void Restore_UnknownOrMissingCat_Throws()
        {
            RunSave save = RunSaves.Capture(Played(3), RunContent.Standard, MetaTestKit.Day1);

            save.Cat = "ghost";
            Assert.That(() => RunSaves.Restore(save, RunContent.Standard), Throws.TypeOf<SaveFormatException>().With.Message.Contains("ghost"));
            save.Cat = string.Empty;
            Assert.That(() => RunSaves.Restore(save, RunContent.Standard), Throws.TypeOf<SaveFormatException>());
        }

        [Test]
        public void Restore_UnreadableActionLine_Throws()
        {
            RunSave save = RunSaves.Capture(Played(3), RunContent.Standard, MetaTestKit.Day1);
            save.Actions = new[] { "dance" };

            Assert.That(() => RunSaves.Restore(save, RunContent.Standard), Throws.TypeOf<SaveFormatException>().With.Message.Contains("action line"));
        }

        [Test]
        public void Restore_UnreadableDailyDay_Throws()
        {
            RunSave save = RunSaves.Capture(Played(3), RunContent.Standard, MetaTestKit.Day1);
            save.DailyDay = "someday";

            Assert.That(() => RunSaves.Restore(save, RunContent.Standard), Throws.TypeOf<SaveFormatException>().With.Message.Contains("daily day"));
        }

        [Test]
        public void Restore_ActionTheRulesRefuse_ThrowsReplayException()
        {
            RunSave save = RunSaves.Capture(Played(3), RunContent.Standard, MetaTestKit.Day1);
            save.Actions = new[] { "continue" };

            Assert.That(() => RunSaves.Restore(save, RunContent.Standard), Throws.TypeOf<ReplayException>());
        }

        /// <summary>A practice run on a fixed seed after a number of all-on-Charge! actions, still mid-run.</summary>
        private static ActiveRun Played(int actions)
        {
            var engine = new RunEngine(EngineTestKit.Setup(Seed));
            var strategy = new AllOnDefaultStrategy();
            for (int i = 0; i < actions && engine.State.Phase != QuestPhase.RunEnded; i++)
            {
                engine.Accept(strategy.Next(engine));
            }

            return new ActiveRun(engine, RunTicket.Practice);
        }
    }
}
