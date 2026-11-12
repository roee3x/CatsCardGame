using System.Linq;
using CatsDice.Core.Engine;
using CatsDice.Core.Simulation;
using CatsDice.Core.State;
using CatsDice.Tests.EditMode.Support;
using NUnit.Framework;

namespace CatsDice.Tests.EditMode.Simulation
{
    /// <summary>Every scripted player the balance report compares plays whole runs, deterministically, and its records add up.</summary>
    [TestFixture]
    public sealed class StandardStrategiesTests
    {
        private const int Runs = 300;

        private static SimulationResult Simulate(NamedStrategy named, ulong seed = 7UL) =>
            new BalanceSimulator().Simulate(EngineTestKit.Setup(seed, RunOptions.Ranked), named.Create(), Runs);

        private static NamedStrategy Named(string name) => StandardStrategies.All.Single(strategy => strategy.Name == name);

        [Test]
        public void All_Names_AreUniqueAndDescribed()
        {
            Assert.That(StandardStrategies.All.Select(strategy => strategy.Name).Distinct().Count(), Is.EqualTo(StandardStrategies.All.Count));
            Assert.That(StandardStrategies.All.All(strategy => strategy.Description.Length > 0), Is.True);
        }

        [Test]
        public void All_EveryStrategy_EndsEveryRunWithFiveLivesLost()
        {
            foreach (NamedStrategy named in StandardStrategies.All)
            {
                SimulationResult result = Simulate(named);
                Assert.That(result.Runs, Is.EqualTo(Runs), named.Name);
                foreach (RunRecord record in result.Records)
                {
                    Assert.That(record.QuestsPlayed, Is.EqualTo(record.Score), named.Name);
                    Assert.That(record.LivesLost, Is.EqualTo(5), named.Name);
                    Assert.That(record.QuestsLost, Is.LessThanOrEqualTo(record.QuestsPlayed), named.Name);
                    Assert.That(record.LivesLostOnWonQuests, Is.LessThanOrEqualTo(record.LivesLost), named.Name);
                }
            }
        }

        [Test]
        public void All_EveryStrategy_IsReproducibleFromTheSeed()
        {
            foreach (NamedStrategy named in StandardStrategies.All)
            {
                SimulationResult first = Simulate(named);
                SimulationResult second = Simulate(named);
                Assert.That(first.Scores, Is.EqualTo(second.Scores), named.Name);
                Assert.That(first.QuestLossShare, Is.EqualTo(second.QuestLossShare), named.Name);
            }
        }

        [Test]
        public void Steady_NeverBuysAnArtNorLosesALifeOnAWonQuest()
        {
            SimulationResult result = Simulate(Named("steady"));
            Assert.That(result.MeanArtsBought, Is.EqualTo(0));
            Assert.That(result.MeanLivesLostOnWonQuests, Is.EqualTo(0));
            Assert.That(result.QuestLossShare, Is.InRange(0.40, 0.60));
        }

        [Test]
        public void SurplusArts_WithoutASideDeed_PlaysExactlyLikeSteady()
        {
            Assert.That(Simulate(Named("surplus_arts")).Scores, Is.EqualTo(Simulate(Named("steady")).Scores),
                "Everything on Charge! never carries a Treat, so there is never surplus to buy an Art from.");
        }

        [Test]
        public void OneOnMouseHunt_SometimesLosesALifeOnAWonQuest_AndBuysArts()
        {
            SimulationResult result = Simulate(Named("one_on_mouse_hunt"));
            Assert.That(result.MeanLivesLostOnWonQuests, Is.GreaterThan(0), "A Treat off Charge! leaves an opening win short of the tribute.");
            Assert.That(result.MeanArtsBought, Is.GreaterThan(0), "Mouse Hunt bounties carry over and buy Arts.");
        }

        [Test]
        public void HunterPlan_BuysArtsFromTheLoan_AndLosesLivesOnWonQuests()
        {
            SimulationResult result = Simulate(Named("hunter_plan"));
            Assert.That(result.MeanArtsBought, Is.GreaterThan(0));
            Assert.That(result.MeanLivesLostOnWonQuests, Is.GreaterThan(0));
        }
    }
}
