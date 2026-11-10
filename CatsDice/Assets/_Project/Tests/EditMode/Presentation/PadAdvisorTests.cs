using System.Linq;
using CatsDice.Core.Actions;
using CatsDice.Core.Engine;
using CatsDice.Core.Rules;
using CatsDice.Core.State;
using CatsDice.Meta.Runs;
using CatsDice.Presentation.Run;
using CatsDice.Tests.EditMode.Support;
using NUnit.Framework;

namespace CatsDice.Tests.EditMode.Presentation
{
    [TestFixture]
    public sealed class PadAdvisorTests
    {
        private static RunViewModel Model(RunEngine engine) => RunViewModel.From(new ActiveRun(engine, RunTicket.Practice));

        [Test]
        public void Recommend_NoArtsOwned_PicksTheFirstToe()
        {
            Assert.That(PadAdvisor.Recommend(Model(new RunEngine(EngineTestKit.Setup(1)))), Is.EqualTo(Pad.Toe1));
        }

        [Test]
        public void Recommend_ArtOnTheFirstToe_PicksTheNextBarePad()
        {
            RunEngine engine = EngineTestKit.Scripted(EngineTestKit.RichOpening());
            engine.OpenRichQuestTwo();
            engine.Accept(new BuyArt(StandardArts.PawSwat));

            Assert.That(PadAdvisor.Recommend(Model(engine)), Is.EqualTo(Pad.Toe2));
        }

        [Test]
        public void Recommend_EveryPadCarriesAnArt_PicksTheCheapestToLose()
        {
            RunEngine engine = EngineTestKit.Scripted(EngineTestKit.RichOpening());
            engine.OpenRichQuestTwo();
            foreach (ArtDefinition art in StandardArts.All)
            {
                engine.Accept(new BuyArt(art.Id));
            }

            RunViewModel model = Model(engine);
            Pad recommended = PadAdvisor.Recommend(model);

            int cheapest = int.MaxValue;
            foreach (RunViewModel.ArtRow art in model.Arts)
            {
                cheapest = System.Math.Min(cheapest, art.Cost);
            }

            Assert.That(model.Arts.First(art => art.Pad == recommended).Cost, Is.EqualTo(cheapest));
        }
    }
}
