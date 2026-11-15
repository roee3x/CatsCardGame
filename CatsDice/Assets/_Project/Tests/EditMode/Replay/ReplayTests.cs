using System;
using System.Linq;
using CatsDice.Core.Actions;
using CatsDice.Core.Engine;
using CatsDice.Core.Events;
using CatsDice.Core.Replay;
using CatsDice.Core.Rules;
using CatsDice.Core.Simulation;
using CatsDice.Core.State;
using CatsDice.Tests.EditMode.Support;
using NUnit.Framework;

namespace CatsDice.Tests.EditMode.Replay
{
    public sealed class ReplayTests
    {
        private static readonly IRunAction[] s_everyAction =
        {
            new PledgeTreat(StandardDeeds.MouseHunt),
            new UnpledgeTreat(StandardDeeds.CatsEyes),
            new BuyArt(StandardArts.PawSwat),
            new RefundArt(StandardArts.Zoomies),
            new ApplyQuickPlan(StandardPlans.Wild),
            RollDice.Instance,
            AcceptRoll.Instance,
            new UseReroll(StandardArts.PawSwat, null),
            new UseReroll(StandardArts.WhiskerTwitch, 1),
            new NudgeDie(0, 1),
            new NudgeDie(1, -1),
            new ForfeitPad(Pad.BigPad),
            ContinueToNextQuest.Instance,
            BorrowLife.Instance,
            EndRun.Instance,
            AbandonRun.Instance,
        };

        [Test]
        public void Codec_RoundTrips_EveryAction()
        {
            foreach (IRunAction action in s_everyAction)
            {
                string text = RunActionCodec.Encode(action);
                IRunAction decoded = RunActionCodec.Decode(text);
                Assert.That(decoded, Is.EqualTo(action), text);
            }
        }

        [Test]
        public void Codec_TextForms_AreStable()
        {
            Assert.That(RunActionCodec.Encode(new PledgeTreat(StandardDeeds.MouseHunt)), Is.EqualTo("pledge:mouse_hunt"));
            Assert.That(RunActionCodec.Encode(new UseReroll(StandardArts.WhiskerTwitch, 1)), Is.EqualTo("reroll:whisker_twitch:1"));
            Assert.That(RunActionCodec.Encode(new UseReroll(StandardArts.PawSwat, null)), Is.EqualTo("reroll:paw_swat"));
            Assert.That(RunActionCodec.Encode(new ForfeitPad(Pad.BigPad)), Is.EqualTo("forfeit:bigpad"));
            Assert.That(RunActionCodec.Encode(RollDice.Instance), Is.EqualTo("roll"));
            Assert.That(RunActionCodec.Encode(new NudgeDie(0, 1)), Is.EqualTo("nudge:0:up"));
            Assert.That(RunActionCodec.Encode(new NudgeDie(1, -1)), Is.EqualTo("nudge:1:down"));
            Assert.That(() => RunActionCodec.Encode(new NudgeDie(0, 0)), Throws.TypeOf<ArgumentOutOfRangeException>(), "a direction the engine would refuse never encodes as a valid line");
        }

        [Test]
        public void Codec_BadText_Throws()
        {
            Assert.That(() => RunActionCodec.Decode("nap"), Throws.TypeOf<FormatException>());
            Assert.That(() => RunActionCodec.Decode("pledge"), Throws.TypeOf<FormatException>());
            Assert.That(() => RunActionCodec.Decode("forfeit:tail"), Throws.TypeOf<FormatException>());
            Assert.That(() => RunActionCodec.Decode("reroll:paw_swat:x"), Throws.TypeOf<FormatException>());
            Assert.That(() => RunActionCodec.Decode(" "), Throws.TypeOf<FormatException>());
            Assert.That(() => RunActionCodec.Decode("roll:accept"), Throws.TypeOf<FormatException>(), "trailing segment");
            Assert.That(() => RunActionCodec.Decode("pledge:mouse_hunt:3"), Throws.TypeOf<FormatException>(), "extra argument");
            Assert.That(() => RunActionCodec.Decode("forfeit:4"), Throws.TypeOf<FormatException>(), "numeric pad");
            Assert.That(() => RunActionCodec.Decode("reroll:paw_swat:-1"), Throws.TypeOf<FormatException>(), "negative die index");
            Assert.That(() => RunActionCodec.Decode("pledge::"), Throws.TypeOf<FormatException>(), "empty argument");
            Assert.That(() => RunActionCodec.Decode("nudge:0"), Throws.TypeOf<FormatException>(), "nudge without a direction");
            Assert.That(() => RunActionCodec.Decode("nudge:0:left"), Throws.TypeOf<FormatException>(), "nudge sideways");
            Assert.That(() => RunActionCodec.Decode("nudge:x:up"), Throws.TypeOf<FormatException>(), "nudge of no die");
        }

        [Test]
        public void Replay_SameSetupAndLog_ReachesTheSameRun()
        {
            RunSetup setup = EngineTestKit.Setup(2026UL);
            RunEngine original = new RunEngine(setup);
            PlayToTheEnd(original, new AllOnDefaultStrategy());

            string[] lines = original.Log.Actions.Select(RunActionCodec.Encode).ToArray();
            RunEngine replayed = RunReplayer.Replay(setup, lines.Select(RunActionCodec.Decode));

            Assert.That(replayed.State.Phase, Is.EqualTo(QuestPhase.RunEnded));
            Assert.That(replayed.State.Summary, Is.EqualTo(original.State.Summary));
            Assert.That(replayed.State.Quest, Is.EqualTo(original.State.Quest));
            Assert.That(replayed.State.LivesLost, Is.EqualTo(original.State.LivesLost));
            Assert.That(replayed.Log.Count, Is.EqualTo(original.Log.Count));
        }

        [Test]
        public void Replay_PartialLog_ResumesMidRun()
        {
            RunSetup setup = EngineTestKit.Setup(7UL);
            RunEngine original = new RunEngine(setup);
            var strategy = new AllOnDefaultStrategy();
            for (int i = 0; i < 9 && original.State.Phase != QuestPhase.RunEnded; i++)
            {
                original.Apply(strategy.Next(original));
            }

            RunEngine resumed = RunReplayer.Replay(setup, original.Log.Actions);

            Assert.That(resumed.State.Phase, Is.EqualTo(original.State.Phase));
            Assert.That(resumed.State.Quest, Is.EqualTo(original.State.Quest));
            Assert.That(resumed.State.CarriedTreats, Is.EqualTo(original.State.CarriedTreats));
            Assert.That(resumed.State.Mark, Is.EqualTo(original.State.Mark));
            Assert.That(resumed.State.LastRoll, Is.EqualTo(original.State.LastRoll));
            Assert.That(resumed.State.Pledges, Is.EqualTo(original.State.Pledges));
        }

        [Test]
        public void Replay_LogFromAnotherRun_Throws()
        {
            RunSetup setup = EngineTestKit.Setup(1UL);

            Assert.That(
                () => RunReplayer.Replay(setup, new IRunAction[] { new ForfeitPad(Pad.Toe1) }),
                Throws.TypeOf<ReplayException>().With.Property("Index").EqualTo(0).And.Property("Reason").EqualTo(RejectionReason.WrongPhase));
        }

        [Test]
        public void Engine_RejectedActions_AreNotLogged()
        {
            RunEngine engine = EngineTestKit.Scripted(3, 4);

            engine.Apply(AcceptRoll.Instance);
            engine.Apply(RollDice.Instance);

            Assert.That(engine.Log.Actions, Is.EqualTo(new IRunAction[] { RollDice.Instance }));
        }

        [Test]
        public void Engine_HandlerThrows_FaultsAndKeepsTheLogClean()
        {
            RunEngine engine = EngineTestKit.Scripted(3);

            Assert.That(() => engine.Apply(RollDice.Instance), Throws.InvalidOperationException);

            Assert.That(engine.IsFaulted, Is.True);
            Assert.That(engine.Log.Count, Is.EqualTo(0));
            Assert.That(() => engine.Apply(AcceptRoll.Instance), Throws.InvalidOperationException);
            Assert.That(() => engine.Validate(RollDice.Instance), Throws.InvalidOperationException);
        }

        private static void PlayToTheEnd(RunEngine engine, IRunStrategy strategy)
        {
            int guard = 0;
            while (engine.State.Phase != QuestPhase.RunEnded && guard++ < 100_000)
            {
                engine.Accept(strategy.Next(engine));
            }
        }
    }
}
