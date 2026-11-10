using CatsDice.Core.Engine;
using CatsDice.Core.Rules;
using CatsDice.Core.Simulation;
using CatsDice.Core.State;
using CatsDice.Tests.EditMode.Support;
using NUnit.Framework;

namespace CatsDice.Tests.EditMode.Simulation
{
    /// <summary>
    /// Frozen outcomes of whole runs on fixed seeds. A change here means the dice, the rules or the action flow changed,
    /// which breaks saved runs and the shared daily quest. Update the numbers only with a vault decision.
    /// </summary>
    public sealed class GoldenSeedTests
    {
        [TestCase(1UL, 14, "champion", 55)]
        [TestCase(2026UL, 12, "champion", 71)]
        [TestCase(20261110UL, 8, "squire", 55)]
        public void AllOnDefault_FixedSeed_ReachesTheFrozenQuest(ulong seed, int questReached, string rank, int actions)
        {
            RunEngine engine = new RunEngine(EngineTestKit.Setup(seed, RunOptions.Ranked));
            var strategy = new AllOnDefaultStrategy();
            int guard = 0;
            while (engine.State.Phase != QuestPhase.RunEnded && guard++ < 10_000)
            {
                engine.Accept(strategy.Next(engine));
            }

            Assert.That(engine.State.Summary, Is.Not.Null);
            Assert.That(engine.State.Summary!.QuestReached, Is.EqualTo(questReached));
            Assert.That(engine.State.Summary.Rank, Is.EqualTo(new RankId(rank)));
            Assert.That(engine.Log.Count, Is.EqualTo(actions));
        }
    }
}
