using System.Linq;
using CatsDice.Core.Actions;
using CatsDice.Core.Engine;
using CatsDice.Core.Events;
using CatsDice.Core.Plans;
using CatsDice.Core.Rules;
using CatsDice.Tests.EditMode.Support;
using NUnit.Framework;

namespace CatsDice.Tests.EditMode.Plans
{
    public sealed class QuickPlanTests
    {
        [Test]
        public void Compile_Steady_PutsEverythingOnCharge()
        {
            var compiler = new PlanCompiler();

            Allocation allocation = compiler.Compile(Plan(StandardPlans.Steady), StandardRules.Default, 31, AllArts());

            Assert.That(allocation.ArtsToBuy, Is.Empty);
            Assert.That(allocation.Pledges.Count(), Is.EqualTo(1));
            Assert.That(allocation.Pledges[StandardDeeds.Charge], Is.EqualTo(31));
        }

        [Test]
        public void Compile_Hunter_BuysWhiskerTwitch_ThenSplitsTheRest()
        {
            var compiler = new PlanCompiler();

            Allocation allocation = compiler.Compile(Plan(StandardPlans.Hunter), StandardRules.Default, 31, AllArts());

            Assert.That(allocation.ArtsToBuy, Is.EqualTo(new[] { StandardArts.WhiskerTwitch }));
            Assert.That(allocation.Pledges[StandardDeeds.MouseHunt], Is.EqualTo(14));
            Assert.That(allocation.Pledges[StandardDeeds.Charge], Is.EqualTo(14));
            Assert.That(allocation.PledgedTotal + 3, Is.EqualTo(31));
        }

        [Test]
        public void Compile_Wild_SpreadsTheLongShots()
        {
            var compiler = new PlanCompiler();

            Allocation allocation = compiler.Compile(Plan(StandardPlans.Wild), StandardRules.Default, 31, AllArts());

            Assert.That(allocation.ArtsToBuy, Is.EqualTo(new[] { StandardArts.Zoomies }));
            Assert.That(allocation.Pledges[StandardDeeds.CatsEyes], Is.EqualTo(5));
            Assert.That(allocation.Pledges[StandardDeeds.EleventhHour], Is.EqualTo(5));
            Assert.That(allocation.Pledges[StandardDeeds.LuckySeven], Is.EqualTo(5));
            Assert.That(allocation.Pledges[StandardDeeds.Charge], Is.EqualTo(12));
            Assert.That(allocation.PledgedTotal + 4, Is.EqualTo(31));
        }

        [Test]
        public void Compile_TooPoorForTheArt_SkipsIt()
        {
            var compiler = new PlanCompiler();

            Allocation allocation = compiler.Compile(Plan(StandardPlans.Hunter), StandardRules.Default, 2, AllArts());

            Assert.That(allocation.ArtsToBuy, Is.Empty);
            Assert.That(allocation.Pledges[StandardDeeds.MouseHunt], Is.EqualTo(1));
            Assert.That(allocation.Pledges[StandardDeeds.Charge], Is.EqualTo(1));
        }

        [Test]
        public void Compile_ArtNotPurchasable_SkipsIt()
        {
            var compiler = new PlanCompiler();

            Allocation allocation = compiler.Compile(Plan(StandardPlans.Wild), StandardRules.Default, 31, new[] { StandardArts.PawSwat });

            Assert.That(allocation.ArtsToBuy, Is.Empty);
            Assert.That(allocation.PledgedTotal, Is.EqualTo(31));
        }

        [Test]
        public void Compile_OneTreat_EverythingOnCharge()
        {
            var compiler = new PlanCompiler();

            Allocation allocation = compiler.Compile(Plan(StandardPlans.Wild), StandardRules.Default, 1, AllArts());

            Assert.That(allocation.ArtsToBuy, Is.Empty);
            Assert.That(allocation.Pledges[StandardDeeds.Charge], Is.EqualTo(1));
        }

        [Test]
        public void ApplyQuickPlan_ReplacesPurchasesAndPledges()
        {
            RunEngine engine = EngineTestKit.Scripted(EngineTestKit.RichOpening());
            engine.OpenRichQuestTwo();
            engine.Accept(new BuyArt(StandardArts.PawSwat));
            engine.Accept(new PledgeTreat(StandardDeeds.CatsEyes));

            var events = engine.Accept(new ApplyQuickPlan(StandardPlans.Hunter));

            Assert.That(events.Single<ArtRefunded>().Art, Is.EqualTo(StandardArts.PawSwat));
            Assert.That(events.Single<ArtBought>().Art, Is.EqualTo(StandardArts.WhiskerTwitch));
            Assert.That(events.Single<QuickPlanApplied>().Plan, Is.EqualTo(StandardPlans.Hunter));
            Assert.That(engine.State.Owns(StandardArts.PawSwat), Is.False);
            Assert.That(engine.State.Owns(StandardArts.WhiskerTwitch), Is.True);
            Assert.That(engine.State.PledgeOn(StandardDeeds.CatsEyes), Is.EqualTo(0));
            Assert.That(engine.State.PledgeOn(StandardDeeds.MouseHunt), Is.EqualTo(14));
            Assert.That(engine.State.PledgeOn(StandardDeeds.Charge), Is.EqualTo(14));
            Assert.That(engine.State.PledgedTotal + engine.State.SpentOnArts, Is.EqualTo(31));
        }

        [Test]
        public void ApplyQuickPlan_KeepsArtsFromEarlierQuests()
        {
            RunEngine engine = EngineTestKit.Scripted(EngineTestKit.RichOpening(3, 4));
            engine.OpenRichQuestTwo();
            engine.Accept(new BuyArt(StandardArts.WhiskerTwitch));
            engine.Accept(RollDice.Instance);
            engine.Accept(AcceptRoll.Instance);
            engine.Accept(ContinueToNextQuest.Instance);

            var events = engine.Accept(new ApplyQuickPlan(StandardPlans.Hunter));

            events.None<ArtBought>();
            events.None<ArtRefunded>();
            Assert.That(engine.State.Owns(StandardArts.WhiskerTwitch), Is.True);
            Assert.That(engine.State.PledgedTotal, Is.EqualTo(engine.State.Treats));
        }

        [Test]
        public void ApplyQuickPlan_UnknownPlan_IsRejected()
        {
            RunEngine engine = EngineTestKit.Scripted();

            engine.Reject(new ApplyQuickPlan(new PlanId("nap")), RejectionReason.UnknownPlan);
        }

        [Test]
        public void RunSetup_PlanWithUnknownTarget_FailsValidation()
        {
            var broken = new QuickPlanDefinition(new PlanId("broken"), new[] { new PlanStep(PlanStepKind.PledgeFixed, "nap", 1) });
            RunSetup setup = EngineTestKit.Setup(1UL) with { Plans = new[] { broken } };

            Assert.That(() => setup.Validate(), Throws.TypeOf<RulesValidationException>());
        }

        [Test]
        public void RunSetup_PlanPledgingToTheDefaultDeed_FailsValidation()
        {
            var broken = new QuickPlanDefinition(new PlanId("broken"), new[] { new PlanStep(PlanStepKind.PledgePercent, StandardDeeds.Charge.Value, 50) });
            RunSetup setup = EngineTestKit.Setup(1UL) with { Plans = new[] { broken } };

            Assert.That(() => setup.Validate(), Throws.TypeOf<RulesValidationException>().With.Message.Contains("default"));
        }

        private static QuickPlanDefinition Plan(PlanId id) => StandardPlans.All.Single(plan => plan.Id == id);

        private static ArtId[] AllArts() => StandardArts.All.Select(art => art.Id).ToArray();
    }
}
