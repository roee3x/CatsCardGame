using CatsDice.Core.Engine;
using CatsDice.Core.Rules;
using CatsDice.Core.Simulation;
using CatsDice.Core.State;
using CatsDice.Tests.EditMode.Support;
using NUnit.Framework;

namespace CatsDice.Tests.EditMode.Simulation
{
    /// <summary>
    /// Frozen whole runs on fixed seeds: the outcome and the full event sequence (as a line count and a hash of the
    /// trace). A change here means the dice, the rules, the event order or an event's fields changed, which breaks saved
    /// runs and the shared daily quest. Update the numbers only with a vault decision; the failing test prints the trace.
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

        [TestCase(1UL, 159, 7674057835668954924UL)]
        [TestCase(2026UL, 185, 726696979643411935UL)]
        [TestCase(20261110UL, 139, 5326168100396031219UL)]
        public void AllOnDefault_FixedSeed_EmitsTheFrozenEventSequence(ulong seed, int lines, ulong hash)
        {
            EventTrace trace = EventTrace.Record(EngineTestKit.Setup(seed, RunOptions.Ranked), new AllOnDefaultStrategy());

            string report = $"seed {seed}: {trace.Lines.Count} lines, hash {trace.Hash}UL\n{trace.Head(40)}";
            Assert.That(trace.Lines.Count, Is.EqualTo(lines), report);
            Assert.That(trace.Hash, Is.EqualTo(hash), report);
        }
    }
}
