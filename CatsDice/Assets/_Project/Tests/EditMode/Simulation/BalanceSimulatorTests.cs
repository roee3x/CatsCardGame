using CatsDice.Core.Engine;
using CatsDice.Core.Simulation;
using CatsDice.Core.State;
using CatsDice.Tests.EditMode.Support;
using NUnit.Framework;

namespace CatsDice.Tests.EditMode.Simulation
{
    /// <summary>
    /// The engine's odds against the Monte Carlo numbers in the vault ("Source Game - Rules Summary"): all Treats on
    /// Charge!, mean about 9.9 quests, median 9, about 8 percent of runs reach quest 15.
    /// </summary>
    public sealed class BalanceSimulatorTests
    {
        private const int Runs = 10_000;

        [Test]
        public void AllOnDefault_MatchesTheMonteCarloBaseline()
        {
            var simulator = new BalanceSimulator();
            RunSetup template = EngineTestKit.Setup(1_000UL, RunOptions.Ranked);

            SimulationResult result = simulator.Simulate(template, new AllOnDefaultStrategy(), Runs);

            Assert.That(result.Runs, Is.EqualTo(Runs));
            Assert.That(result.Mean, Is.InRange(9.5, 10.3));
            Assert.That(result.Median, Is.InRange(8, 10));
            Assert.That(result.Percentile(90), Is.InRange(13, 16));
            Assert.That(result.ShareReaching(15), Is.InRange(0.05, 0.12));
            Assert.That(result.Scores[0], Is.GreaterThanOrEqualTo(5), "Five lives mean at least five quests.");
        }

        [Test]
        public void Simulate_SameTemplate_IsReproducible()
        {
            var simulator = new BalanceSimulator();
            RunSetup template = EngineTestKit.Setup(5UL, RunOptions.Ranked);

            SimulationResult first = simulator.Simulate(template, new AllOnDefaultStrategy(), 200);
            SimulationResult second = simulator.Simulate(template, new AllOnDefaultStrategy(), 200);

            Assert.That(first.Scores, Is.EqualTo(second.Scores));
        }

        [Test]
        public void SimulationResult_Statistics()
        {
            var result = new SimulationResult(new[] { 9, 5, 7, 11, 13 });

            Assert.That(result.Mean, Is.EqualTo(9.0));
            Assert.That(result.Median, Is.EqualTo(9));
            Assert.That(result.Max, Is.EqualTo(13));
            Assert.That(result.Percentile(0), Is.EqualTo(5));
            Assert.That(result.Percentile(100), Is.EqualTo(13));
            Assert.That(result.ShareReaching(11), Is.EqualTo(0.4));
        }
    }
}
