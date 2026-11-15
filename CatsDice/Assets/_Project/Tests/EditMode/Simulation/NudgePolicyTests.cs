using CatsDice.Core.Actions;
using CatsDice.Core.Engine;
using CatsDice.Core.Rules;
using CatsDice.Core.Simulation;
using CatsDice.Core.State;
using CatsDice.Tests.EditMode.Support;
using NUnit.Framework;

namespace CatsDice.Tests.EditMode.Simulation
{
    /// <summary>The scripted players' nudge policy: a win first, else out of a loss, never on a roll that needs nothing.</summary>
    [TestFixture]
    public sealed class NudgePolicyTests
    {
        [Test]
        public void BestNudge_OnARollThatAlreadyWins_HeldByARerollArt_IsNull()
        {
            RunEngine engine = EngineTestKit.Scripted(EngineTestKit.RichOpening(4, 4, 1, 2, 3, 5));
            engine.OpenRichQuestTwo();
            engine.Accept(new BuyArt(StandardArts.PawSwat));
            engine.Accept(RollDice.Instance);
            engine.Accept(AcceptRoll.Instance);
            engine.Accept(RollDice.Instance);
            engine.Accept(AcceptRoll.Instance);
            engine.Accept(RollDice.Instance);
            Assume.That(engine.State.Phase, Is.EqualTo(QuestPhase.RollPending), "The reroll Art holds the roll.");
            Assume.That(engine.State.LastRoll!.Total, Is.EqualTo(engine.State.Mark));
            Assume.That(WhiskerSense.IsFull(engine), Is.True);

            Assert.That(WhiskerSense.BestNudge(engine, engine.State.LastRoll!), Is.Null);
            var player = new ScriptedStrategy(new StrategyScript { UseWhiskerSense = true, UseRerolls = true });
            Assert.That(player.Next(engine), Is.EqualTo(AcceptRoll.Instance));
        }

        [Test]
        public void BestNudge_OnALosingOpening_EscapesIt_UnlessLandOnYourFeetAlreadySavesIt()
        {
            Assert.That(WhiskerSense.BestNudge(HeldLosingOpening(withLanding: false), new DiceRoll(1, 2)), Is.EqualTo(new NudgeDie(0, 1)));
            Assert.That(WhiskerSense.BestNudge(HeldLosingOpening(withLanding: true), new DiceRoll(1, 2)), Is.Null);
        }

        /// <summary>Quest 2 with two reroll Arts: the opening 1+1 is rerolled to 1+2, then one die to 2, leaving 1+2 (a losing 3) on a full meter.</summary>
        private static RunEngine HeldLosingOpening(bool withLanding)
        {
            RunEngine engine = EngineTestKit.Scripted(EngineTestKit.RichOpening(1, 1, 1, 2, 2));
            engine.OpenRichQuestTwo();
            engine.Accept(new BuyArt(StandardArts.PawSwat));
            engine.Accept(new BuyArt(StandardArts.WhiskerTwitch));
            if (withLanding)
            {
                engine.Accept(new BuyArt(StandardArts.LandOnYourFeet));
            }

            engine.Accept(RollDice.Instance);
            engine.Accept(new UseReroll(StandardArts.PawSwat, null));
            engine.Accept(new UseReroll(StandardArts.WhiskerTwitch, 1));
            Assume.That(engine.State.LastRoll, Is.EqualTo(new DiceRoll(1, 2)));
            Assume.That(engine.State.Phase, Is.EqualTo(QuestPhase.RollPending), "The full meter holds a losing opening.");
            return engine;
        }
    }
}
