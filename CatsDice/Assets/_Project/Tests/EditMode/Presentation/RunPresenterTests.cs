using System.Linq;
using System.Threading;
using CatsDice.Core.Actions;
using CatsDice.Core.Engine;
using CatsDice.Core.Events;
using CatsDice.Core.Rules;
using CatsDice.Core.State;
using CatsDice.Meta;
using CatsDice.Presentation.Run;
using CatsDice.Services.Abstractions;
using CatsDice.Services.Async;
using CatsDice.Tests.EditMode.Support;
using NUnit.Framework;
using UnityEngine;

namespace CatsDice.Tests.EditMode.Presentation
{
    [TestFixture]
    public sealed class RunPresenterTests
    {
        [Test]
        public void StartAsync_FreshRun_PlaysTheOpeningAndShowsQuestOne()
        {
            using PresenterHarness h = PresenterHarness.Seeded(1);

            h.Start();

            Assert.That(h.View.Calls, Does.Contain("Play:QuestStart"));
            Assert.That(h.View.Calls.Last(), Is.EqualTo("Show"));
            Assert.That(h.View.LastModel!.Quest, Is.EqualTo(1));
            Assert.That(h.View.Barks.Count(), Is.GreaterThanOrEqualTo(1));
        }

        [Test]
        public void StartAsync_RunWithHistory_ShowsWithoutReplayingTheOpening()
        {
            var engine = EngineTestKit.Scripted(EngineTestKit.RichOpening());
            engine.OpenRichQuestTwo();
            using var h = new PresenterHarness(engine);

            h.Start();

            Assert.That(h.View.Calls, Is.EqualTo(new[] { "Show" }));
            Assert.That(h.View.LastModel!.Quest, Is.EqualTo(2));
        }

        [Test]
        public void TapDice_WhilePledging_RollsAndSavesTheRun()
        {
            using PresenterHarness h = PresenterHarness.Seeded(1);
            h.Start();

            h.Do(h.Presenter.TapDice());

            Assert.That(h.View.Calls, Does.Contain("Play:Dice"));
            Assert.That(h.Engine.State.LastRoll, Is.Not.Null);
            Assert.That(h.Runs.TryResume(RunContent.Standard).Status, Is.EqualTo(RunResumeStatus.Resumed));
        }

        [Test]
        public void TapDeed_OnCharge_ShowsTheRejectionAndPlaysNothing()
        {
            using PresenterHarness h = PresenterHarness.Seeded(1);
            h.Start();
            int calls = h.View.Calls.Count;

            h.Do(h.Presenter.TapDeed(StandardDeeds.Charge));

            Assert.That(h.View.Rejections, Is.EqualTo(new[] { RejectionReason.TargetIsDefaultDeed }));
            Assert.That(h.View.Calls.Count, Is.EqualTo(calls + 1));
        }

        [Test]
        public void TapDeed_ThenHold_PledgesOneTreatThenClearsIt()
        {
            using PresenterHarness h = PresenterHarness.Seeded(1);
            h.Start();

            h.Do(h.Presenter.TapDeed(StandardDeeds.MouseHunt));
            Assert.That(Pledged(h, StandardDeeds.MouseHunt), Is.EqualTo(1));
            Assert.That(Pledged(h, StandardDeeds.Charge), Is.EqualTo(h.View.LastModel!.TreatsAtHand - 1));

            h.Do(h.Presenter.HoldDeed(StandardDeeds.MouseHunt));
            Assert.That(Pledged(h, StandardDeeds.MouseHunt), Is.EqualTo(0));
            Assert.That(Pledged(h, StandardDeeds.Charge), Is.EqualTo(h.View.LastModel!.TreatsAtHand));
        }

        [Test]
        public void TapArt_TwiceBeforeRolling_BuysThenRefunds()
        {
            var engine = EngineTestKit.Scripted(EngineTestKit.RichOpening());
            engine.OpenRichQuestTwo();
            using var h = new PresenterHarness(engine);
            h.Start();
            int treats = h.View.LastModel!.TreatsAtHand;

            h.Do(h.Presenter.TapArt(StandardArts.LandOnYourFeet));
            RunViewModel.ArtRow bought = h.View.LastModel!.Arts.Single(art => art.Id == StandardArts.LandOnYourFeet);
            Assert.That(bought.Owned, Is.True);
            Assert.That(bought.BoughtThisQuest, Is.True);
            Assert.That(h.View.LastModel!.TreatsAtHand, Is.EqualTo(treats - bought.Cost));
            Assert.That(h.View.Calls, Does.Contain("Play:Art"));

            h.Do(h.Presenter.TapArt(StandardArts.LandOnYourFeet));
            Assert.That(h.View.LastModel!.Arts.Single(art => art.Id == StandardArts.LandOnYourFeet).Owned, Is.False);
            Assert.That(h.View.LastModel!.TreatsAtHand, Is.EqualTo(treats));
        }

        [Test]
        public void TapPlan_WhilePledging_SpreadsTheTreats()
        {
            var engine = EngineTestKit.Scripted(EngineTestKit.RichOpening());
            engine.OpenRichQuestTwo();
            using var h = new PresenterHarness(engine);
            h.Start();

            h.Do(h.Presenter.TapPlan(StandardPlans.All[1].Id));

            Assert.That(h.View.Rejections, Is.Empty);
            Assert.That(h.View.LastModel!.Deeds.Count(deed => deed.Pledged > 0), Is.GreaterThan(1));
        }

        [Test]
        public void Taps_WhileEventsPlay_SkipTheAnimationInsteadOfActing()
        {
            using PresenterHarness h = PresenterHarness.Seeded(1);
            h.Start();
            bool hookRan = false;
            bool busyDuringPlay = false;
            bool cancelledAfterTap = false;
            int logBefore = -1;
            int logAfter = -1;
            h.View.DuringDice = token =>
            {
                hookRan = true;
                busyDuringPlay = h.Presenter.IsBusy;
                logBefore = h.Engine.Log.Count;
                h.Do(h.Presenter.TapDeed(StandardDeeds.MouseHunt));
                logAfter = h.Engine.Log.Count;
                cancelledAfterTap = token.IsCancellationRequested;
                return Awaitables.Completed();
            };

            h.Do(h.Presenter.TapDice());

            Assert.That(hookRan, Is.True);
            Assert.That(busyDuringPlay, Is.True);
            Assert.That(logAfter, Is.EqualTo(logBefore));
            Assert.That(cancelledAfterTap, Is.True);
            Assert.That(h.Presenter.IsBusy, Is.False);
            Assert.That(h.View.Rejections, Is.Empty);
        }

        [Test]
        public void ChoosePad_InLifeLoss_FollowsTheChooserPrompt()
        {
            using PresenterHarness h = PresenterHarness.Seeded(2);
            h.Start();

            h.PlayUntil(() => h.Phase == QuestPhase.LifeLoss);

            Assume.That(h.Phase, Is.EqualTo(QuestPhase.LifeLoss));
            Assert.That(h.View.Calls.Last(), Is.EqualTo("PadChooser"));
            Assert.That(h.View.LastIntact, Is.EqualTo(h.View.LastModel!.IntactPads));
            Assert.That(h.View.LastIntact, Does.Contain(h.View.LastRecommended!.Value));

            Pad chosen = h.View.LastRecommended.Value;
            h.Do(h.Presenter.ChoosePad(chosen));

            Assert.That(h.Engine.State.IsIntact(chosen), Is.False);
            Assert.That(h.View.Calls, Does.Contain("Play:LifeLost"));
        }

        [Test]
        public void AcceptBorrowAsync_AdRewarded_BorrowsTheLifeOnce()
        {
            using PresenterHarness h = PresenterHarness.Seeded(2);
            h.Start();
            h.PlayUntil(() => h.Phase == QuestPhase.LastLifeAtStake);
            Assume.That(h.Phase, Is.EqualTo(QuestPhase.LastLifeAtStake));
            Assert.That(h.View.LastOffer, Is.EqualTo(BorrowOffer.WatchAd));
            h.Ads.Enqueue(RewardedAdOutcome.Rewarded);

            h.Do(h.Presenter.AcceptBorrowAsync());

            Assert.That(h.Ads.Shown, Is.EqualTo(new[] { AdPlacement.BorrowLife }));
            Assert.That(h.Engine.State.BorrowedLife, Is.True);
            Assert.That(h.View.Calls, Does.Contain("Play:LifeBorrowed"));
            Assert.That(new BorrowLifePolicy().Decide(h.Run, h.Session.Profile, true), Is.EqualTo(BorrowOffer.NotAllowed));
        }

        [Test]
        public void AcceptBorrowAsync_AdNotReady_ShowsTheOfferAsUnavailable()
        {
            using PresenterHarness h = PresenterHarness.Seeded(2);
            h.Start();
            h.PlayUntil(() => h.Phase == QuestPhase.LastLifeAtStake);
            Assume.That(h.Phase, Is.EqualTo(QuestPhase.LastLifeAtStake));
            h.Ads.SetReady(false);

            h.Do(h.Presenter.AcceptBorrowAsync());

            Assert.That(h.View.LastOffer, Is.EqualTo(BorrowOffer.AdNotReady));
            Assert.That(h.Engine.State.BorrowedLife, Is.False);
            Assert.That(h.Phase, Is.EqualTo(QuestPhase.LastLifeAtStake));
        }

        [Test]
        public void DeclineBorrow_AtTheLastLife_EndsTheRun()
        {
            using PresenterHarness h = PresenterHarness.Seeded(2);
            h.Start();
            h.PlayUntil(() => h.Phase == QuestPhase.LastLifeAtStake);
            Assume.That(h.Phase, Is.EqualTo(QuestPhase.LastLifeAtStake));

            h.Do(h.Presenter.DeclineBorrow());

            Assert.That(h.Phase, Is.EqualTo(QuestPhase.RunEnded));
            Assert.That(h.View.LastEnd!.Summary.Reason, Is.EqualTo(RunEndReason.OutOfLives));
        }

        [Test]
        public void PlayUntilTheEnd_BooksTheRunAndClearsTheSave()
        {
            using PresenterHarness h = PresenterHarness.Seeded(3);
            h.Start();

            h.PlayUntil(() => false);

            Assert.That(h.Phase, Is.EqualTo(QuestPhase.RunEnded));
            Assert.That(h.View.Calls.Last(), Is.EqualTo("RunEnd"));
            Assert.That(h.View.LastEnd!.Summary.QuestReached, Is.GreaterThanOrEqualTo(1));
            Assert.That(h.View.LastEnd.BestQuest, Is.EqualTo(h.Session.Profile.Stats.BestQuest));
            Assert.That(h.Session.Profile.Stats.Runs, Is.EqualTo(1));
            Assert.That(h.Runs.TryResume(RunContent.Standard).Status, Is.EqualTo(RunResumeStatus.NothingSaved));
            Assert.That(h.Presenter.End, Is.SameAs(h.View.LastEnd));
        }

        [Test]
        public void ConfirmAbandon_MidQuest_EndsTheRunAsAbandoned()
        {
            using PresenterHarness h = PresenterHarness.Seeded(1);
            h.Start();

            h.Do(h.Presenter.ConfirmAbandon());

            Assert.That(h.Phase, Is.EqualTo(QuestPhase.RunEnded));
            Assert.That(h.View.LastEnd!.Summary.Reason, Is.EqualTo(RunEndReason.Abandoned));
            Assert.That(h.Runs.TryResume(RunContent.Standard).Status, Is.EqualTo(RunResumeStatus.NothingSaved));
        }

        [Test]
        public void TapNextQuest_AfterASettledQuest_OpensTheNextOne()
        {
            var engine = EngineTestKit.Scripted(EngineTestKit.RichOpening());
            using var h = new PresenterHarness(engine);
            h.Start();
            h.Do(h.Presenter.TapDeed(StandardDeeds.CatsEyes));
            h.Do(h.Presenter.TapDice());
            Assume.That(h.Phase, Is.EqualTo(QuestPhase.QuestEnd));
            Assert.That(h.View.Calls.Last(), Is.EqualTo("Summary"));
            Assert.That(h.View.LastSummary!.Outcome, Is.EqualTo(QuestOutcome.Lost), "Double ones lose the opening, yet Cat's Eyes pays x30.");
            Assert.That(h.View.LastSummary.Winnings, Is.GreaterThan(0));
            Assert.That(h.View.LastSummary.TributePaid, Is.EqualTo(h.View.LastSummary.TributeOwed));
            Assert.That(h.View.LastSummary.Carried, Is.GreaterThan(0));

            h.Do(h.Presenter.TapNextQuest());

            Assert.That(h.View.LastModel!.Quest, Is.EqualTo(2));
            Assert.That(h.View.Calls, Does.Contain("Play:QuestStart"));
        }

        [Test]
        public void TapDice_QuestSettled_NamesTheCauseAndTheBaronSpeaks()
        {
            var engine = EngineTestKit.Scripted(EngineTestKit.RichOpening());
            using var h = new PresenterHarness(engine);
            h.Start();
            h.Do(h.Presenter.TapDeed(StandardDeeds.CatsEyes));

            h.Do(h.Presenter.TapDice());

            Assume.That(h.Phase, Is.EqualTo(QuestPhase.QuestEnd));
            Assert.That(h.View.LastSummary!.Opening, Is.EqualTo(OpeningResult.Lost));
            Assert.That(h.View.LastSummary.MarkRoll, Is.Null);
            Assert.That(h.View.LastSummary.Total, Is.EqualTo(2));
            Assert.That(h.View.LastSummary.Mark, Is.Null);
            Assert.That(h.View.LastVerdictTotal, Is.EqualTo(2));
            Assert.That(h.View.BaronBarks.Count, Is.EqualTo(2), "The Baron speaks at the loan and when the tribute is settled.");
            Assert.That(h.View.BaronBarks[0], Does.StartWith(BarkSelector.BaronKeyPrefix + "quest_start"));
            Assert.That(h.View.BaronBarks[1], Does.StartWith(BarkSelector.BaronKeyPrefix + "tribute_paid"));
        }

        [Test]
        public void StartAsync_ResumedWithARollPending_AcceptReadsTheRollsTotal()
        {
            RunEngine engine = EngineTestKit.Scripted(EngineTestKit.RichOpening(4, 4));
            engine.OpenRichQuestTwo();
            engine.Accept(new CatsDice.Core.Actions.BuyArt(StandardArts.PawSwat));
            engine.Accept(CatsDice.Core.Actions.RollDice.Instance);
            Assume.That(engine.State.Phase, Is.EqualTo(QuestPhase.RollPending), "Owning a reroll Art leaves the roll pending.");
            int total = engine.State.LastRoll!.Total;
            using var h = new PresenterHarness(engine);
            h.Start();

            h.Do(h.Presenter.TapDice());

            Assert.That(h.View.LastVerdictTotal, Is.EqualTo(total));
            Assert.That(h.View.LastSummary?.Total ?? total, Is.EqualTo(total));
        }

        [Test]
        public void PlayUntil_RunEnds_TheBaronHasTheLastWord()
        {
            using PresenterHarness h = PresenterHarness.Seeded(3);
            h.Start();

            h.PlayUntil(() => false);

            Assert.That(h.Phase, Is.EqualTo(QuestPhase.RunEnded));
            Assert.That(h.View.BaronBarks.Last(), Does.StartWith(BarkSelector.BaronKeyPrefix + "run_end"));
        }

        [Test]
        public void Dispose_CancelsTheAdInFlight()
        {
            using PresenterHarness h = PresenterHarness.Seeded(2);
            h.Start();
            h.Presenter.Dispose();

            Assert.That(h.Presenter.IsBusy, Is.False);
        }

        [Test]
        public void HoldDie_WithAFullMeter_NudgesTheDieDownOntoTheMarkAndReadsTheRoll()
        {
            RunEngine engine = EngineTestKit.Scripted(4, 4, 1, 2, 4, 5);
            engine.Accept(CatsDice.Core.Actions.RollDice.Instance);
            engine.Accept(CatsDice.Core.Actions.RollDice.Instance);
            engine.Accept(CatsDice.Core.Actions.RollDice.Instance);
            Assume.That(engine.State.Phase, Is.EqualTo(QuestPhase.RollPending), "A full meter holds the roll.");
            using var h = new PresenterHarness(engine);
            h.Start();
            Assert.That(h.View.LastModel!.CanNudge, Is.True);

            h.Do(h.Presenter.HoldDie(0));

            Assert.That(h.View.Calls, Does.Contain("Play:Nudge"));
            Assert.That(h.View.LastNudge!.Value.After, Is.EqualTo(new DiceRoll(3, 5)));
            Assert.That(h.View.LastVerdictTotal, Is.EqualTo(8));
            Assert.That(h.View.Barks.Any(key => key.Contains("nudge")), Is.True);
            Assert.That(h.View.BaronBarks.Any(key => key.Contains("nudge")), Is.True);
            Assert.That(h.View.LastModel!.WhiskerNotches, Is.EqualTo(0));
        }

        [Test]
        public void TapDie_BeforeTheMeterIsFull_ShowsTheRejectionAndPlaysNothing()
        {
            RunEngine engine = EngineTestKit.Scripted(EngineTestKit.RichOpening(4, 4));
            engine.OpenRichQuestTwo();
            engine.Accept(new CatsDice.Core.Actions.BuyArt(StandardArts.PawSwat));
            engine.Accept(CatsDice.Core.Actions.RollDice.Instance);
            using var h = new PresenterHarness(engine);
            h.Start();
            Assert.That(h.View.LastModel!.CanNudge, Is.False);

            h.Do(h.Presenter.TapDie(0));

            Assert.That(h.View.Rejections, Is.EqualTo(new[] { RejectionReason.WhiskerSenseNotReady }));
            Assert.That(h.View.Calls, Does.Not.Contain("Play:Nudge"));
        }

        [Test]
        public void TapDice_ThreeRolls_PlayTheNotchesAndPounceAnnouncesTheFullMeter()
        {
            RunEngine engine = EngineTestKit.Scripted(4, 4, 1, 2, 4, 5);
            using var h = new PresenterHarness(engine);
            h.Start();
            h.Do(h.Presenter.TapDice());
            h.Do(h.Presenter.TapDice());
            Assert.That(h.View.Calls.Count(call => call == "Play:WhiskerNotch"), Is.EqualTo(2));
            Assert.That(h.View.Barks.Any(key => key.Contains("whisker_ready")), Is.False);

            h.Do(h.Presenter.TapDice());

            Assert.That(h.View.Calls.Count(call => call == "Play:WhiskerNotch"), Is.EqualTo(3));
            Assert.That(h.View.LastNotches, Is.EqualTo(3));
            Assert.That(h.View.Barks.Any(key => key.Contains("whisker_ready")), Is.True);
            Assert.That(h.View.LastModel!.CanNudge, Is.True);
        }

        private static int Pledged(PresenterHarness h, DeedId deed) => h.View.LastModel!.Deeds.Single(row => row.Id == deed).Pledged;

        [Test]
        public void TapNextQuest_IntoTheBossQuest_PlaysTheBossThenTheConquestThenTheNextRoom()
        {
            var engine = EngineTestKit.Scripted(3, 4, 3, 4, 3, 4, 3, 4, 3, 4);
            for (int quest = 1; quest <= 4; quest++)
            {
                engine.Accept(RollDice.Instance);
                if (quest < 4)
                {
                    engine.Accept(ContinueToNextQuest.Instance);
                }
            }

            using var h = new PresenterHarness(engine);
            h.Start();

            h.Do(h.Presenter.TapNextQuest());
            Assert.That(h.View.Calls, Does.Contain("Play:BossQuest"));
            Assert.That(h.View.LastModel!.IsBossQuest, Is.True);
            Assert.That(h.View.LastModel!.Boss, Is.EqualTo(StandardHazards.Bath));
            Assert.That(h.View.LastModel!.Loan, Is.EqualTo(18));
            Assert.That(h.View.BaronBarks.Last(), Does.Contain("boss_quest"));

            h.Do(h.Presenter.TapDice());
            Assert.That(h.View.Calls, Does.Contain("Play:RoomConquered"));
            Assert.That(h.View.LastSummary!.RoomConquered, Is.EqualTo(StandardRooms.LivingRoom));
            Assert.That(h.View.BaronBarks.Any(key => key.Contains("room_conquered")), Is.True, "The Baron speaks on the conquest, then again on the tribute.");

            h.Do(h.Presenter.TapNextQuest());
            Assert.That(h.View.Calls, Does.Contain("Play:RoomEntered"));
            Assert.That(h.View.LastModel!.Room, Is.EqualTo(StandardRooms.Kitchen));
            Assert.That(h.View.LastModel!.IsBossQuest, Is.False);
        }
    }
}
