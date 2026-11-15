using CatsDice.Core.Actions;
using CatsDice.Core.Engine;
using CatsDice.Core.Events;
using CatsDice.Core.Rules;
using CatsDice.Core.State;
using CatsDice.Tests.EditMode.Support;
using NUnit.Framework;

namespace CatsDice.Tests.EditMode.Engine
{
    /// <summary>
    /// Whisker Sense: one notch per dice landing, three notches hold the roll for a nudge of one die by one face, the
    /// meter empties on the nudge and when a quest opens. Quests 1 to 5 play in the living room, where doubles hit the
    /// Mark, so the hunts below avoid doubles unless they mean to win.
    /// </summary>
    [TestFixture]
    public sealed class WhiskerSenseTests
    {
        [Test]
        public void Rolls_FillOneNotchEach_AndTheThirdRollWaits()
        {
            RunEngine engine = EngineTestKit.Scripted(4, 4, 1, 2, 4, 5);

            var opening = engine.Accept(RollDice.Instance);
            Assert.That(opening.Single<WhiskerNotchFilled>().Notches, Is.EqualTo(1));
            Assert.That(opening.Single<WhiskerNotchFilled>().Needed, Is.EqualTo(3));
            Assert.That(opening.Single<WhiskerNotchFilled>().IsFull, Is.False);
            Assert.That(opening.Single<DiceRolled>().AwaitingDecision, Is.False);
            Assert.That(engine.State.Mark, Is.EqualTo(8));

            var miss = engine.Accept(RollDice.Instance);
            Assert.That(miss.Single<WhiskerNotchFilled>().Notches, Is.EqualTo(2));
            Assert.That(miss.Single<MarkRollResolved>().Result, Is.EqualTo(MarkRollResult.Miss));
            Assert.That(engine.State.WhiskerNotches, Is.EqualTo(2));

            var third = engine.Accept(RollDice.Instance);
            Assert.That(third.Single<WhiskerNotchFilled>().IsFull, Is.True);
            Assert.That(third.Single<DiceRolled>().AwaitingDecision, Is.True);
            third.None<MarkRollResolved>();
            Assert.That(engine.State.Phase, Is.EqualTo(QuestPhase.RollPending));
            Assert.That(engine.State.WhiskerNotches, Is.EqualTo(3));
        }

        [Test]
        public void NudgeDown_OnAFullMeter_TurnsTheDieOntoTheMark_AndTheMeterEmpties()
        {
            RunEngine engine = EngineTestKit.Scripted(4, 4, 1, 2, 4, 5);
            engine.Accept(RollDice.Instance);
            engine.Accept(RollDice.Instance);
            engine.Accept(RollDice.Instance);

            var nudged = engine.Accept(new NudgeDie(0, -1));

            DieNudged nudge = nudged.Single<DieNudged>();
            Assert.That(nudge.DieIndex, Is.EqualTo(0));
            Assert.That(nudge.Direction, Is.EqualTo(-1));
            Assert.That(nudge.Before, Is.EqualTo(new DiceRoll(4, 5)));
            Assert.That(nudge.After, Is.EqualTo(new DiceRoll(3, 5)));
            Assert.That(nudge.NotchesLeft, Is.EqualTo(0));
            nudged.None<DiceRolled>();
            Assert.That(nudged.Single<MarkRollResolved>().Result, Is.EqualTo(MarkRollResult.Hit));
            Assert.That(nudged.Single<QuestResolved>().WonByMark, Is.True);
            Assert.That(engine.State.LastRoll, Is.EqualTo(new DiceRoll(3, 5)));
            Assert.That(engine.State.WhiskerNotches, Is.EqualTo(0));
        }

        [Test]
        public void NudgeUp_OnAFullMeter_TurnsTheDieOntoTheMark()
        {
            RunEngine engine = EngineTestKit.Scripted(4, 5, 1, 2, 2, 6);
            engine.Accept(RollDice.Instance);
            engine.Accept(RollDice.Instance);
            engine.Accept(RollDice.Instance);
            Assume.That(engine.State.Mark, Is.EqualTo(9));

            var nudged = engine.Accept(new NudgeDie(0, 1));

            Assert.That(nudged.Single<DieNudged>().After, Is.EqualTo(new DiceRoll(3, 6)));
            Assert.That(nudged.Single<MarkRollResolved>().Result, Is.EqualTo(MarkRollResult.Hit));
        }

        [Test]
        public void Nudge_MayLandOnASeven_AndLosesTheQuest()
        {
            RunEngine engine = EngineTestKit.Scripted(4, 4, 1, 2, 2, 4);
            engine.Accept(RollDice.Instance);
            engine.Accept(RollDice.Instance);
            engine.Accept(RollDice.Instance);

            var nudged = engine.Accept(new NudgeDie(1, 1));

            Assert.That(nudged.Single<DieNudged>().After.Total, Is.EqualTo(7));
            Assert.That(nudged.Single<MarkRollResolved>().Result, Is.EqualTo(MarkRollResult.SevenOut));
            Assert.That(nudged.Single<QuestResolved>().WonByMark, Is.False);
        }

        [Test]
        public void HuntSeven_OnAFullMeter_DoesNotWait_SinceNoNudgeMovesIt()
        {
            RunEngine engine = EngineTestKit.Scripted(4, 4, 1, 2, 3, 4);
            engine.Accept(RollDice.Instance);
            engine.Accept(RollDice.Instance);

            var seven = engine.Accept(RollDice.Instance);

            Assert.That(seven.Single<WhiskerNotchFilled>().IsFull, Is.True);
            Assert.That(seven.Single<DiceRolled>().AwaitingDecision, Is.False);
            Assert.That(seven.Single<MarkRollResolved>().Result, Is.EqualTo(MarkRollResult.SevenOut));
            Assert.That(engine.State.Phase, Is.Not.EqualTo(QuestPhase.RollPending));
        }

        [Test]
        public void Nudge_Rejections_ThenANudgeThatFits()
        {
            RunEngine engine = EngineTestKit.Scripted(4, 4, 1, 2, 6, 3);
            engine.Accept(RollDice.Instance);
            engine.Accept(RollDice.Instance);
            engine.Reject(new NudgeDie(0, 1), RejectionReason.WrongPhase);

            engine.Accept(RollDice.Instance);
            Assume.That(engine.State.Phase, Is.EqualTo(QuestPhase.RollPending));

            engine.Reject(new NudgeDie(2, 1), RejectionReason.DieIndexOutOfRange);
            engine.Reject(new NudgeDie(-1, 1), RejectionReason.DieIndexOutOfRange);
            engine.Reject(new NudgeDie(0, 2), RejectionReason.NudgeDirectionInvalid);
            engine.Reject(new NudgeDie(0, 0), RejectionReason.NudgeDirectionInvalid);
            engine.Reject(new NudgeDie(0, 1), RejectionReason.NudgeOffTheDie);
            Assert.That(engine.State.WhiskerNotches, Is.EqualTo(3), "A refused nudge keeps the meter.");

            var nudged = engine.Accept(new NudgeDie(0, -1));
            Assert.That(nudged.Single<MarkRollResolved>().Result, Is.EqualTo(MarkRollResult.Hit));
        }

        [Test]
        public void Nudge_BeforeTheMeterIsFull_WhileARerollArtHoldsTheRoll_IsNotReady()
        {
            RunEngine engine = EngineTestKit.Scripted(EngineTestKit.RichOpening(4, 4));
            engine.OpenRichQuestTwo();
            engine.Accept(new BuyArt(StandardArts.PawSwat));
            engine.Accept(RollDice.Instance);
            Assume.That(engine.State.Phase, Is.EqualTo(QuestPhase.RollPending));
            Assume.That(engine.State.WhiskerNotches, Is.EqualTo(1));

            engine.Reject(new NudgeDie(0, 1), RejectionReason.WhiskerSenseNotReady);
        }

        [Test]
        public void Nudge_OnAHuntSevenHeldByARerollArt_CannotMoveTheSeven()
        {
            RunEngine engine = EngineTestKit.Scripted(EngineTestKit.RichOpening(4, 4, 1, 2, 3, 4, 4, 4));
            engine.OpenRichQuestTwo();
            engine.Accept(new BuyArt(StandardArts.PawSwat));
            engine.Accept(RollDice.Instance);
            engine.Accept(AcceptRoll.Instance);
            engine.Accept(RollDice.Instance);
            engine.Accept(AcceptRoll.Instance);
            engine.Accept(RollDice.Instance);
            Assume.That(engine.State.LastRoll!.Total, Is.EqualTo(7));
            Assume.That(engine.State.WhiskerNotches, Is.EqualTo(3));

            engine.Reject(new NudgeDie(0, 1), RejectionReason.CannotNudgeOffSeven);

            var saved = engine.Accept(new UseReroll(StandardArts.PawSwat, null));
            Assert.That(saved.Single<MarkRollResolved>().Result, Is.EqualTo(MarkRollResult.Hit), "4+4 is the Mark; the winning reroll is read at once although the meter is full.");
        }

        [Test]
        public void Nudge_WhileARerollArtRemains_LeavesTheRollWaiting()
        {
            RunEngine engine = EngineTestKit.Scripted(EngineTestKit.RichOpening(4, 4, 1, 2, 2, 4));
            engine.OpenRichQuestTwo();
            engine.Accept(new BuyArt(StandardArts.PawSwat));
            engine.Accept(RollDice.Instance);
            engine.Accept(AcceptRoll.Instance);
            engine.Accept(RollDice.Instance);
            engine.Accept(AcceptRoll.Instance);
            engine.Accept(RollDice.Instance);

            var nudged = engine.Accept(new NudgeDie(1, -1));

            Assert.That(nudged.Single<DieNudged>().After, Is.EqualTo(new DiceRoll(2, 3)));
            nudged.None<MarkRollResolved>();
            Assert.That(engine.State.Phase, Is.EqualTo(QuestPhase.RollPending));
            Assert.That(engine.State.WhiskerNotches, Is.EqualTo(0));
            engine.Reject(new NudgeDie(1, -1), RejectionReason.WhiskerSenseNotReady);

            var kept = engine.Accept(AcceptRoll.Instance);
            Assert.That(kept.Single<MarkRollResolved>().Result, Is.EqualTo(MarkRollResult.Miss));
            Assert.That(engine.State.Owns(StandardArts.PawSwat), Is.True);
        }

        [Test]
        public void Meter_EmptiesWhenTheNextQuestOpens()
        {
            RunEngine engine = EngineTestKit.Scripted(4, 4, 1, 2, 4, 5, 6, 6);
            engine.Accept(RollDice.Instance);
            engine.Accept(RollDice.Instance);
            engine.Accept(RollDice.Instance);
            engine.Accept(new NudgeDie(0, -1));
            Assume.That(engine.State.Phase, Is.EqualTo(QuestPhase.QuestEnd));

            engine.Accept(ContinueToNextQuest.Instance);
            Assert.That(engine.State.WhiskerNotches, Is.EqualTo(0));

            var opening = engine.Accept(RollDice.Instance);
            Assert.That(opening.Single<WhiskerNotchFilled>().Notches, Is.EqualTo(1));
        }

        [Test]
        public void Reroll_FillsANotchToo_AndAFullMeterHoldsEveryRollUntilItIsSpent()
        {
            RunEngine engine = EngineTestKit.Scripted(EngineTestKit.RichOpening(4, 4, 1, 2, 2, 4, 1, 3));
            engine.OpenRichQuestTwo();
            engine.Accept(new BuyArt(StandardArts.PawSwat));
            engine.Accept(RollDice.Instance);
            engine.Accept(AcceptRoll.Instance);
            engine.Accept(RollDice.Instance);
            Assume.That(engine.State.WhiskerNotches, Is.EqualTo(2));

            var rerolled = engine.Accept(new UseReroll(StandardArts.PawSwat, null));

            Assert.That(rerolled.Single<WhiskerNotchFilled>().IsFull, Is.True);
            rerolled.None<MarkRollResolved>();
            Assert.That(engine.State.Phase, Is.EqualTo(QuestPhase.RollPending), "The meter holds the rerolled dice although the Art is spent.");
            Assert.That(engine.State.Owns(StandardArts.PawSwat), Is.False);

            var kept = engine.Accept(AcceptRoll.Instance);
            Assert.That(kept.Single<MarkRollResolved>().Result, Is.EqualTo(MarkRollResult.Miss));
            Assert.That(engine.State.WhiskerNotches, Is.EqualTo(3), "Keeping the roll keeps the meter.");

            var next = engine.Accept(RollDice.Instance);
            next.None<WhiskerNotchFilled>();
            Assert.That(next.Single<DiceRolled>().AwaitingDecision, Is.True);
            Assert.That(engine.State.Phase, Is.EqualTo(QuestPhase.RollPending));
        }

        [Test]
        public void WinningRoll_OnAFullMeter_IsReadAtOnce_SinceNothingNeedsANudge()
        {
            RunEngine engine = EngineTestKit.Scripted(4, 4, 1, 2, 1, 3, 5, 3);
            engine.Accept(RollDice.Instance);
            engine.Accept(RollDice.Instance);
            engine.Accept(RollDice.Instance);
            engine.Accept(AcceptRoll.Instance);
            Assume.That(engine.State.WhiskerNotches, Is.EqualTo(3));

            var hit = engine.Accept(RollDice.Instance);

            Assert.That(hit.Single<DiceRolled>().AwaitingDecision, Is.False);
            Assert.That(hit.Single<MarkRollResolved>().Result, Is.EqualTo(MarkRollResult.Hit));
        }

        [Test]
        public void Rules_WithTheSenseOff_NeverFillNorHold()
        {
            RulesDefinition rules = StandardRules.Default with { WhiskerSenseNotches = 0 };
            var setup = new RunSetup(rules, StandardCats.All[0], 1UL) { Plans = StandardPlans.All };
            var engine = new RunEngine(setup, new ScriptedRandomSource(new[] { 4, 4, 1, 2, 4, 5, 3, 4 }));

            for (int roll = 0; roll < 4; roll++)
            {
                var events = engine.Accept(RollDice.Instance);
                events.None<WhiskerNotchFilled>();
                Assert.That(events.Single<DiceRolled>().AwaitingDecision, Is.False);
            }

            Assert.That(engine.State.WhiskerNotches, Is.EqualTo(0));
            Assert.That(engine.State.Phase, Is.Not.EqualTo(QuestPhase.RollPending));
            Assert.That(engine.State.LastRoll!.Total, Is.EqualTo(7), "The fourth roll was read at once as a seven.");
        }

        [Test]
        public void Rules_WithNegativeNotches_DoNotValidate()
        {
            RulesDefinition rules = StandardRules.Default with { WhiskerSenseNotches = -1 };
            Assert.That(() => rules.Validate(), Throws.TypeOf<RulesValidationException>().With.Message.Contains("Whisker Sense"));
        }
    }
}
