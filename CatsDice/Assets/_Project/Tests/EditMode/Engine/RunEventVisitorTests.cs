using System.Collections.Generic;
using System.Linq;
using CatsDice.Core.Actions;
using CatsDice.Core.Engine;
using CatsDice.Core.Events;
using CatsDice.Core.Simulation;
using CatsDice.Core.State;
using CatsDice.Tests.EditMode.Support;
using NUnit.Framework;

namespace CatsDice.Tests.EditMode.Engine
{
    [TestFixture]
    public sealed class RunEventVisitorTests
    {
        [Test]
        public void Accept_EveryEventOfAFullRun_ReachesItsOwnVisit()
        {
            var engine = new RunEngine(EngineTestKit.Setup(5));
            var strategy = new AllOnDefaultStrategy();
            var events = new List<IRunEvent>(engine.StartEvents);
            while (engine.State.Phase != QuestPhase.RunEnded)
            {
                events.AddRange(engine.Accept(strategy.Next(engine)));
            }

            var visitor = new NameVisitor();
            List<string> names = events.Select(runEvent => runEvent.Accept(visitor)).ToList();

            Assert.That(names.Count, Is.EqualTo(events.Count));
            Assert.That(names, Does.Contain(nameof(QuestStarted)));
            Assert.That(names, Does.Contain(nameof(DiceRolled)));
            Assert.That(names, Does.Contain(nameof(DeedResolved)));
            Assert.That(names, Does.Contain(nameof(LifeLost)));
            Assert.That(names, Does.Contain(nameof(RoomEntered)));
            Assert.That(names, Does.Contain(nameof(WhiskerNotchFilled)));
            Assert.That(names.Last(), Is.EqualTo(nameof(RunEnded)));
        }

        [Test]
        public void Accept_ActionRejected_VisitsActionRejected()
        {
            var runEvent = new ActionRejected(RollDice.Instance, RejectionReason.WrongPhase);

            Assert.That(runEvent.Accept(new NameVisitor()), Is.EqualTo(nameof(ActionRejected)));
        }

        [Test]
        public void Accept_StartEvents_VisitQuestStartedFirst()
        {
            var engine = new RunEngine(EngineTestKit.Setup(5));

            Assert.That(engine.StartEvents[0].Accept(new NameVisitor()), Is.EqualTo(nameof(QuestStarted)));
        }

        private sealed class NameVisitor : IRunEventVisitor<string>
        {
            public string Visit(ActionRejected runEvent) => nameof(ActionRejected);

            public string Visit(ArtBought runEvent) => nameof(ArtBought);

            public string Visit(ArtConsumed runEvent) => nameof(ArtConsumed);

            public string Visit(ArtRefunded runEvent) => nameof(ArtRefunded);

            public string Visit(BossQuestStarted runEvent) => nameof(BossQuestStarted);

            public string Visit(DeedResolved runEvent) => nameof(DeedResolved);

            public string Visit(DiceRolled runEvent) => nameof(DiceRolled);
            public string Visit(DieNudged runEvent) => nameof(DieNudged);

            public string Visit(LastLifeAtStake runEvent) => nameof(LastLifeAtStake);

            public string Visit(LifeBorrowed runEvent) => nameof(LifeBorrowed);

            public string Visit(LifeLossPending runEvent) => nameof(LifeLossPending);

            public string Visit(LifeLost runEvent) => nameof(LifeLost);

            public string Visit(MarkRollResolved runEvent) => nameof(MarkRollResolved);

            public string Visit(OpeningResolved runEvent) => nameof(OpeningResolved);

            public string Visit(PledgesChanged runEvent) => nameof(PledgesChanged);

            public string Visit(QuestEnded runEvent) => nameof(QuestEnded);

            public string Visit(QuestResolved runEvent) => nameof(QuestResolved);

            public string Visit(QuestStarted runEvent) => nameof(QuestStarted);

            public string Visit(QuickPlanApplied runEvent) => nameof(QuickPlanApplied);

            public string Visit(RankReached runEvent) => nameof(RankReached);

            public string Visit(RerollUsed runEvent) => nameof(RerollUsed);

            public string Visit(RoomConquered runEvent) => nameof(RoomConquered);

            public string Visit(RoomEntered runEvent) => nameof(RoomEntered);

            public string Visit(RunEnded runEvent) => nameof(RunEnded);

            public string Visit(TributePaid runEvent) => nameof(TributePaid);
            public string Visit(WhiskerNotchFilled runEvent) => nameof(WhiskerNotchFilled);
        }
    }
}
