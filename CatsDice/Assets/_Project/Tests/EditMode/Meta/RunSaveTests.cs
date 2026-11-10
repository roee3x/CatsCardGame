using CatsDice.Core.Engine;
using CatsDice.Core.Replay;
using CatsDice.Core.Rules;
using CatsDice.Core.Simulation;
using CatsDice.Core.State;
using CatsDice.Meta;
using CatsDice.Meta.Save;
using CatsDice.Tests.EditMode.Support;
using NUnit.Framework;
using UnityEngine;

namespace CatsDice.Tests.EditMode.Meta
{
    /// <summary>A run in progress is saved as setup plus action log and comes back in the same state by replay.</summary>
    public sealed class RunSaveTests
    {
        private const ulong Seed = 2026UL;

        [Test]
        public void Capture_ThenRestore_ReachesTheSameState()
        {
            RunEngine engine = PlayedEngine(12);

            RunSave save = RunSaves.Capture(engine, RunContent.Standard, MetaTestKit.Day1);
            RunEngine restored = RunSaves.Restore(save, RunContent.Standard);

            Assert.That(save.Actions.Length, Is.EqualTo(engine.Log.Count));
            Assert.That(save.Seed, Is.EqualTo(Seed));
            Assert.That(restored.State.Phase, Is.EqualTo(engine.State.Phase));
            Assert.That(restored.State.Quest, Is.EqualTo(engine.State.Quest));
            Assert.That(restored.State.Treats, Is.EqualTo(engine.State.Treats));
            Assert.That(restored.State.LivesRemaining, Is.EqualTo(engine.State.LivesRemaining));
            Assert.That(restored.State.LastRoll, Is.EqualTo(engine.State.LastRoll));
            Assert.That(restored.Log.Count, Is.EqualTo(engine.Log.Count));
        }

        [Test]
        public void Save_RoundTripsThroughJsonUtility_WithAFullWidthSeed()
        {
            var save = new RunSave { RulesVersion = 1, Cat = "sir_pounce", Seed = ulong.MaxValue - 5UL, AllowBorrowLife = false, Actions = new[] { "roll", "accept" } };

            RunSave read = JsonUtility.FromJson<RunSave>(JsonUtility.ToJson(save));

            Assert.That(read.Seed, Is.EqualTo(save.Seed));
            Assert.That(read.AllowBorrowLife, Is.False);
            Assert.That(read.Actions, Is.EqualTo(save.Actions));
        }

        [Test]
        public void Capture_RankedRun_KeepsBorrowLifeOff()
        {
            var engine = new RunEngine(EngineTestKit.Setup(Seed, RunOptions.Ranked));

            RunSave save = RunSaves.Capture(engine, RunContent.Standard, MetaTestKit.Day1);
            RunEngine restored = RunSaves.Restore(save, RunContent.Standard);

            Assert.That(save.AllowBorrowLife, Is.False);
            Assert.That(restored.Setup.Options.AllowBorrowLife, Is.False);
            Assert.That(save.RulesVersion, Is.EqualTo(StandardRules.Version));
        }

        [Test]
        public void Restore_OtherRulesVersion_Throws()
        {
            RunSave save = RunSaves.Capture(PlayedEngine(3), RunContent.Standard, MetaTestKit.Day1);
            save.RulesVersion += 1;

            Assert.That(() => RunSaves.Restore(save, RunContent.Standard), Throws.TypeOf<SaveFormatException>().With.Message.Contains("version"));
        }

        [Test]
        public void Restore_UnknownOrMissingCat_Throws()
        {
            RunSave save = RunSaves.Capture(PlayedEngine(3), RunContent.Standard, MetaTestKit.Day1);

            save.Cat = "ghost";
            Assert.That(() => RunSaves.Restore(save, RunContent.Standard), Throws.TypeOf<SaveFormatException>().With.Message.Contains("ghost"));
            save.Cat = string.Empty;
            Assert.That(() => RunSaves.Restore(save, RunContent.Standard), Throws.TypeOf<SaveFormatException>());
        }

        [Test]
        public void Restore_UnreadableActionLine_Throws()
        {
            RunSave save = RunSaves.Capture(PlayedEngine(3), RunContent.Standard, MetaTestKit.Day1);
            save.Actions = new[] { "dance" };

            Assert.That(() => RunSaves.Restore(save, RunContent.Standard), Throws.TypeOf<SaveFormatException>());
        }

        [Test]
        public void Restore_ActionTheRulesRefuse_ThrowsReplayException()
        {
            RunSave save = RunSaves.Capture(PlayedEngine(3), RunContent.Standard, MetaTestKit.Day1);
            save.Actions = new[] { "continue" };

            Assert.That(() => RunSaves.Restore(save, RunContent.Standard), Throws.TypeOf<ReplayException>());
        }

        /// <summary>An engine on a fixed seed after a number of all-on-Charge! actions, still mid-run.</summary>
        private static RunEngine PlayedEngine(int actions)
        {
            var engine = new RunEngine(EngineTestKit.Setup(Seed));
            var strategy = new AllOnDefaultStrategy();
            for (int i = 0; i < actions && engine.State.Phase != QuestPhase.RunEnded; i++)
            {
                engine.Accept(strategy.Next(engine));
            }

            return engine;
        }
    }
}
