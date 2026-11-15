using CatsDice.Core.Actions;
using CatsDice.Core.Engine;
using CatsDice.Core.Events;
using CatsDice.Core.State;
using CatsDice.Presentation.Run;
using CatsDice.Tests.EditMode.Support;
using NUnit.Framework;

namespace CatsDice.Tests.EditMode.Presentation
{
    /// <summary>The quest summary rebuilt from a resumed state names the roll that decided the quest.</summary>
    [TestFixture]
    public sealed class QuestSummaryViewModelTests
    {
        [Test]
        public void FromState_QuestWonOnDoubles_ReportsDoublesHit()
        {
            RunEngine engine = EngineTestKit.Scripted(4, 4, 2, 2);
            engine.Accept(RollDice.Instance);
            engine.Accept(RollDice.Instance);

            QuestSummaryViewModel summary = QuestSummaryViewModel.FromState(engine.State);

            Assert.That(summary.Outcome, Is.EqualTo(QuestOutcome.Won));
            Assert.That(summary.MarkRoll, Is.EqualTo(MarkRollResult.DoublesHit));
            Assert.That(summary.Total, Is.EqualTo(4));
            Assert.That(summary.Mark, Is.EqualTo(8));
            Assert.That(summary.WonByMark, Is.True);
            Assert.That(summary.RoomConquered, Is.Null);
        }

        [Test]
        public void FromState_QuestWonOnTheMark_ReportsHit()
        {
            RunEngine engine = EngineTestKit.Scripted(4, 4, 5, 3);
            engine.Accept(RollDice.Instance);
            engine.Accept(RollDice.Instance);

            QuestSummaryViewModel summary = QuestSummaryViewModel.FromState(engine.State);

            Assert.That(summary.MarkRoll, Is.EqualTo(MarkRollResult.Hit));
            Assert.That(summary.Total, Is.EqualTo(8));
            Assert.That(summary.WonByMark, Is.True);
        }

        [Test]
        public void FromState_SevenOut_ReportsSevenOut()
        {
            RunEngine engine = EngineTestKit.Scripted(4, 4, 3, 4);
            engine.Accept(RollDice.Instance);
            engine.Accept(RollDice.Instance);

            QuestSummaryViewModel summary = QuestSummaryViewModel.FromState(engine.State);

            Assert.That(summary.Outcome, Is.EqualTo(QuestOutcome.Lost));
            Assert.That(summary.MarkRoll, Is.EqualTo(MarkRollResult.SevenOut));
            Assert.That(summary.Total, Is.EqualTo(7));
            Assert.That(summary.WonByMark, Is.False);
        }
    }
}
