using System.Linq;
using CatsDice.Core.Actions;
using CatsDice.Core.Engine;
using CatsDice.Core.Rules;
using CatsDice.Core.State;
using CatsDice.Tests.EditMode.Support;
using NUnit.Framework;

namespace CatsDice.Tests.EditMode.Engine
{
    [TestFixture]
    public sealed class PadChoiceTests
    {
        private static Pad Cheapest(RunEngine engine) => PadChoice.Cheapest(engine.State, engine.Rules.Rules);

        [Test]
        public void Cheapest_NoArtsOwned_PicksTheFirstToe()
        {
            Assert.That(Cheapest(new RunEngine(EngineTestKit.Setup(1))), Is.EqualTo(Pad.Toe1));
        }

        [Test]
        public void Cheapest_ArtOnTheFirstToe_PicksTheNextBarePad()
        {
            RunEngine engine = EngineTestKit.Scripted(EngineTestKit.RichOpening());
            engine.OpenRichQuestTwo();
            engine.Accept(new BuyArt(StandardArts.PawSwat));
            Assert.That(Cheapest(engine), Is.EqualTo(Pad.Toe2));
        }

        [Test]
        public void Cheapest_EveryPadCarriesAnArt_PicksTheCheapestToLose()
        {
            RunEngine engine = EngineTestKit.Scripted(EngineTestKit.RichOpening());
            engine.OpenRichQuestTwo();
            foreach (ArtDefinition art in StandardArts.All)
            {
                engine.Accept(new BuyArt(art.Id));
            }

            Pad chosen = Cheapest(engine);
            int cheapest = StandardArts.All.Min(art => art.Cost);
            Assert.That(StandardArts.All.First(art => art.Pad == chosen).Cost, Is.EqualTo(cheapest));
        }

        [Test]
        public void Cheapest_FirstToeLost_SkipsIt()
        {
            RunEngine engine = EngineTestKit.Scripted(2, 1);
            engine.Accept(RollDice.Instance);
            Assume.That(engine.State.Phase, Is.EqualTo(QuestPhase.LifeLoss));
            engine.Accept(new ForfeitPad(Pad.Toe1));
            engine.Accept(ContinueToNextQuest.Instance);
            Assert.That(Cheapest(engine), Is.EqualTo(Pad.Toe2));
        }
    }
}
