using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using CatsDice.Core.Events;
using CatsDice.Core.Rules;
using CatsDice.Core.State;
using CatsDice.Meta.Profile;
using CatsDice.Presentation.Run;
using CatsDice.Presentation.UI;
using CatsDice.Tests.PlayMode.Support;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using Object = UnityEngine.Object;

namespace CatsDice.Tests.PlayMode
{
    [TestFixture]
    public sealed class RunScreenTests
    {
        private GameObject _gameObject = null!;
        private RunScreen _screen = null!;

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            _gameObject = new GameObject("RunScreen");
            var document = _gameObject.AddComponent<UIDocument>();
            document.panelSettings = PlayModeTestKit.LoadAsset<PanelSettings>(PlayModeTestKit.PanelSettingsPath);
            document.visualTreeAsset = PlayModeTestKit.LoadAsset<VisualTreeAsset>(PlayModeTestKit.RunScreenUxmlPath);
            _screen = _gameObject.AddComponent<RunScreen>();
            _screen.Construct(new InstantDelay());
            yield return null;
        }

        [TearDown]
        public void TearDown() => Object.Destroy(_gameObject);

        private VisualElement Root => _screen.Root ?? throw new InvalidOperationException("The screen did not bind.");

        [Test]
        public void Show_FreshRun_BuildsTheTrayAndArmsTheDice()
        {
            RunViewModel model = PlayModeTestKit.FreshModel(1);

            _screen.Show(model);

            Assert.That(Root.Q<VisualElement>("deeds").childCount, Is.EqualTo(model.Deeds.Count));
            Assert.That(Root.Q<VisualElement>("arts").childCount, Is.EqualTo(model.Arts.Count));
            Assert.That(Root.Q<VisualElement>("plans").childCount, Is.EqualTo(model.Plans.Count));
            Assert.That(Root.Q<VisualElement>("pads").childCount, Is.EqualTo(model.Pads.Count));
            Assert.That(Root.Q<Button>("dice-button").enabledSelf, Is.True);
            Assert.That(PlayModeTestKit.IsHidden(Root.Q<Button>("reroll-both")), Is.True);
            Assert.That(PlayModeTestKit.IsHidden(Root.Q<Button>("reroll-one")), Is.True);
            Assert.That(PlayModeTestKit.IsHidden(Root.Q<Label>("pledge-hint")), Is.False);
            Assert.That(PlayModeTestKit.IsHidden(Root.Q<VisualElement>("pad-chooser")), Is.True);
            Assert.That(PlayModeTestKit.IsHidden(Root.Q<VisualElement>("run-end")), Is.True);
            Assert.That(_screen.Model, Is.SameAs(model));
        }

        [Test]
        public void Show_Twice_KeepsTheSameCards()
        {
            RunViewModel model = PlayModeTestKit.FreshModel(1);
            _screen.Show(model);
            VisualElement firstDeed = Root.Q<VisualElement>("deeds")[0];

            _screen.Show(PlayModeTestKit.FreshModel(2));

            Assert.That(Root.Q<VisualElement>("deeds")[0], Is.SameAs(firstDeed));
        }

        [Test]
        public void ShowBorrowOffer_AdNotReady_KeepsAcceptDisabled()
        {
            _screen.Show(PlayModeTestKit.FreshModel(1));

            _screen.ShowBorrowOffer(BorrowOffer.AdNotReady);
            Assert.That(PlayModeTestKit.IsHidden(Root.Q<VisualElement>("borrow")), Is.False);
            Assert.That(Root.Q<Button>("borrow-accept").enabledSelf, Is.False);

            _screen.ShowBorrowOffer(BorrowOffer.WatchAd);
            Assert.That(Root.Q<Button>("borrow-accept").enabledSelf, Is.True);

            _screen.ShowBorrowOffer(BorrowOffer.NotAllowed);
            Assert.That(PlayModeTestKit.IsHidden(Root.Q<Button>("borrow-accept")), Is.True);
        }

        [Test]
        public void ShowPadChooser_ListsTheIntactPadsAndMarksTheRecommended()
        {
            RunViewModel model = PlayModeTestKit.FreshModel(1);
            _screen.Show(model);

            _screen.ShowPadChooser(model.IntactPads, Pad.Toe2);

            VisualElement options = Root.Q<VisualElement>("pad-options");
            Assert.That(PlayModeTestKit.IsHidden(Root.Q<VisualElement>("pad-chooser")), Is.False);
            Assert.That(options.childCount, Is.EqualTo(model.IntactPads.Count));
            List<Button> recommended = options.Query<Button>(className: "recommended").ToList();
            Assert.That(recommended.Count, Is.EqualTo(1));
        }

        [Test]
        public void ShowPadChooser_Tap_RaisesPadChosen()
        {
            RunViewModel model = PlayModeTestKit.FreshModel(1);
            _screen.Show(model);
            _screen.ShowPadChooser(model.IntactPads, Pad.Toe1);
            Pad? chosen = null;
            _screen.PadChosen += pad => chosen = pad;

            PlayModeTestKit.Submit(Root.Q<VisualElement>("pad-options")[2].Q<Button>());

            Assert.That(chosen, Is.EqualTo(Pad.Toe3));
        }

        [Test]
        public void ShowQuestSummary_HidesTheLinesWithoutAValue()
        {
            _screen.Show(PlayModeTestKit.FreshModel(1));
            var summary = new QuestSummaryViewModel
            {
                Quest = 1,
                Outcome = QuestOutcome.Lost,
                TributeOwed = 2,
                TributePaid = 0,
                LifeLost = true,
                Hazard = StandardRules.Default.LifeLossHazards[0],
            };

            _screen.ShowQuestSummary(summary);

            Assert.That(PlayModeTestKit.IsHidden(Root.Q<VisualElement>("summary")), Is.False);
            Assert.That(PlayModeTestKit.IsHidden(Root.Q<Label>("summary-winnings")), Is.True);
            Assert.That(PlayModeTestKit.IsHidden(Root.Q<Label>("summary-tribute")), Is.True);
            Assert.That(PlayModeTestKit.IsHidden(Root.Q<Label>("summary-shortfall")), Is.False);
            Assert.That(PlayModeTestKit.IsHidden(Root.Q<Label>("summary-life")), Is.False);
            Assert.That(PlayModeTestKit.IsHidden(Root.Q<Label>("summary-art")), Is.True);
            Assert.That(PlayModeTestKit.IsHidden(Root.Q<Label>("summary-carried")), Is.True);
            Assert.That(PlayModeTestKit.IsHidden(Root.Q<Label>("summary-cause")), Is.True);
        }

        [Test]
        public void ShowQuestSummary_WithACause_ShowsTheCauseLine()
        {
            _screen.Show(PlayModeTestKit.FreshModel(1));
            var summary = new QuestSummaryViewModel
            {
                Quest = 1,
                Outcome = QuestOutcome.Won,
                Opening = OpeningResult.MarkSet,
                MarkRoll = MarkRollResult.Hit,
                Total = 8,
                Mark = 8,
                WonByMark = true,
                Winnings = 2,
                TributeOwed = 2,
                TributePaid = 2,
            };

            _screen.ShowQuestSummary(summary);

            Assert.That(PlayModeTestKit.IsHidden(Root.Q<Label>("summary-cause")), Is.False);
            Assert.That(PlayModeTestKit.IsHidden(Root.Q<Label>("summary-shortfall")), Is.True);
        }

        [Test]
        public void Show_Pledging_ShowsThePromptAndTheLedgerWithCardSubtitles()
        {
            RunViewModel model = PlayModeTestKit.FreshModel(1);

            _screen.Show(model);

            Assert.That(PlayModeTestKit.IsHidden(Root.Q<Label>("prompt")), Is.False);
            Assert.That(PlayModeTestKit.IsHidden(Root.Q<VisualElement>("ledger")), Is.False);
            Assert.That(PlayModeTestKit.IsInvisible(Root.Q<Label>("verdict")), Is.True);
            Assert.That(Root.Q<VisualElement>("deeds").Query<Label>(className: "card-desc").ToList().Count, Is.EqualTo(model.Deeds.Count));
            Assert.That(Root.Q<VisualElement>("arts").Query<Label>(className: "card-desc").ToList().Count, Is.EqualTo(model.Arts.Count));
        }

        [Test]
        public void ShowBark_Baron_ShowsHisBubbleAndNotPounces()
        {
            _screen.Show(PlayModeTestKit.FreshModel(1));

            _screen.ShowBark(BarkSpeaker.Baron, BarkMood.TributePaid, BarkSelector.BaronKeyPrefix + "tribute_paid_01");

            Assert.That(PlayModeTestKit.IsInvisible(Root.Q<Label>("baron-bark")), Is.False);
            Assert.That(PlayModeTestKit.IsInvisible(Root.Q<Label>("bark")), Is.True);
            Assert.That(Root.Q<VisualElement>("baron").ClassListContains("baron-awake"), Is.True, "the Baron wakes to speak");
        }

        [Test]
        public void ShowBark_Pounce_PosesHimByTheMood()
        {
            _screen.Show(PlayModeTestKit.FreshModel(1));
            VisualElement pounce = Root.Q<VisualElement>("pounce");

            _screen.ShowBark(BarkSpeaker.Pounce, BarkMood.RollBad, BarkSelector.KeyPrefix + "roll_bad_01");
            Assert.That(pounce.ClassListContains("pose-grumpy"), Is.True);

            _screen.ShowBark(BarkSpeaker.Pounce, BarkMood.RollGood, BarkSelector.KeyPrefix + "roll_good_01");
            Assert.That(pounce.ClassListContains("pose-happy"), Is.True);
            Assert.That(pounce.ClassListContains("pose-grumpy"), Is.False, "one pose at a time");

            _screen.ShowBark(BarkSpeaker.Pounce, BarkMood.QuestStart, BarkSelector.KeyPrefix + "quest_start_01");
            Assert.That(pounce.ClassListContains("pose-happy"), Is.False, "a neutral line returns him to idle");
        }

        [Test]
        public void ShowBark_Baron_DozesOffWhenTheScreenUnbinds()
        {
            _screen.Show(PlayModeTestKit.FreshModel(1));
            _screen.ShowBark(BarkSpeaker.Baron, BarkMood.TributePaid, BarkSelector.BaronKeyPrefix + "tribute_paid_01");
            Assert.That(Root.Q<VisualElement>("baron").ClassListContains("baron-awake"), Is.True);

            _screen.enabled = false;
            _screen.enabled = true;

            Assert.That(Root.Q<VisualElement>("baron").ClassListContains("baron-awake"), Is.False, "an unbind mid-bark must not leave the Baron awake for the run");
        }

        [UnityTest]
        public IEnumerator Bound_TextUsesThePixelFont()
        {
            _screen.Show(PlayModeTestKit.FreshModel(1));
            yield return null;

            IResolvedStyle style = Root.Q<Label>("hud-quest").resolvedStyle;

            Assert.That(style.unityFontDefinition.fontAsset, Is.Null, "the theme's font asset must not win over the pixel font");
            Assert.That(style.unityFont, Is.Not.Null);
            Assert.That(style.unityFont.name, Is.EqualTo("Silkscreen-Regular"));
        }

        [UnityTest]
        public IEnumerator PlayBossQuestAsync_ShowsTheHazardIcon()
        {
            _screen.Show(PlayModeTestKit.FreshModel(1));

            yield return PlayModeTestKit.Complete(_screen.PlayBossQuestAsync(StandardRooms.Kitchen, StandardHazards.VetCarrier, 3, 6, CancellationToken.None), 5f, "the boss banner");

            VisualElement icon = Root.Q<VisualElement>("banner-icon");
            Assert.That(icon.ClassListContains("hidden"), Is.False);
            Assert.That(icon.ClassListContains("hazard-vet_carrier"), Is.True);
            Assert.That(PlayModeTestKit.IsInvisible(Root.Q<VisualElement>("banner-row")), Is.False);

            yield return PlayModeTestKit.Complete(_screen.PlayRoomEnteredAsync(StandardRooms.Hallway, CancellationToken.None), 5f, "the room banner");
            Assert.That(icon.ClassListContains("hidden"), Is.True, "a plain banner carries no icon");
        }

        [UnityTest]
        public IEnumerator PlayOpeningAsync_ShowsTheVerdictUntilTheNextQuestStarts()
        {
            _screen.Show(PlayModeTestKit.FreshModel(1));

            Awaitable play = _screen.PlayOpeningAsync(OpeningResult.MarkSet, 6, 6, CancellationToken.None);
            yield return PlayModeTestKit.Until(() => play.IsCompleted, 5f, "the verdict");
            Assert.That(PlayModeTestKit.IsInvisible(Root.Q<Label>("verdict")), Is.False);

            Awaitable start = _screen.PlayQuestStartAsync(2, 2, 0, CancellationToken.None);
            yield return PlayModeTestKit.Until(() => start.IsCompleted, 5f, "the next quest");

            Assert.That(PlayModeTestKit.IsInvisible(Root.Q<Label>("verdict")), Is.True);
        }

        [Test]
        public void ShowRunEnd_ShowsTheOverlayWithoutShare()
        {
            _screen.Show(PlayModeTestKit.FreshModel(1));
            var summary = new RunSummary(StandardCats.All[0].Id, 1UL, 4, StandardRules.Default.Ranks[0].Id, RunEndReason.OutOfLives);
            var end = new RunEndViewModel(summary, new RunCompletion(0, Array.Empty<HazardId>(), true, false, Array.Empty<RoomId>()), 4, false);

            _screen.ShowRunEnd(end);

            Assert.That(PlayModeTestKit.IsHidden(Root.Q<VisualElement>("run-end")), Is.False);
            Assert.That(PlayModeTestKit.IsHidden(Root.Q<Button>("share")), Is.True);
            Assert.That(PlayModeTestKit.IsHidden(Root.Q<Button>("again")), Is.False);
            Assert.That(Root.Q<VisualElement>("run-end-unlocks").childCount, Is.EqualTo(0));
        }

        [Test]
        public void ShowRunEnd_WithRoomsConqueredForTheFirstTime_ShowsOneUnlockLineEach()
        {
            _screen.Show(PlayModeTestKit.FreshModel(1));
            var summary = new RunSummary(StandardCats.All[0].Id, 1UL, 9, StandardRules.Default.Ranks[2].Id, RunEndReason.OutOfLives)
            {
                RoomsConquered = new[] { StandardRooms.LivingRoom, StandardRooms.Kitchen },
            };
            var completion = new RunCompletion(5, Array.Empty<HazardId>(), true, false, new[] { StandardRooms.LivingRoom, StandardRooms.Kitchen });

            _screen.ShowRunEnd(new RunEndViewModel(summary, completion, 9, false));

            VisualElement unlocks = Root.Q<VisualElement>("run-end-unlocks");
            Assert.That(unlocks.childCount, Is.EqualTo(2));
            Assert.That(unlocks.Query<Label>(className: "unlock").ToList().Count, Is.EqualTo(2));
        }

        [Test]
        public void ShowRejection_ShowsTheToast()
        {
            _screen.Show(PlayModeTestKit.FreshModel(1));

            _screen.ShowRejection(RejectionReason.NotEnoughTreats);

            Assert.That(PlayModeTestKit.IsInvisible(Root.Q<Label>("toast")), Is.False);
        }

        [Test]
        public void Show_FreshRun_ShowsAnEmptyWhiskerMeter()
        {
            _screen.Show(PlayModeTestKit.FreshModel(1));

            VisualElement meter = Root.Q<VisualElement>("whisker-meter");
            Assert.That(PlayModeTestKit.IsHidden(Root.Q<VisualElement>("whisker")), Is.False);
            Assert.That(meter.childCount, Is.EqualTo(3));
            Assert.That(meter.Children().Count(notch => notch.ClassListContains("whisker-notch-filled")), Is.EqualTo(0));
            Assert.That(meter.ClassListContains("whisker-meter-full"), Is.False);
            Assert.That(PlayModeTestKit.IsHidden(Root.Q<Label>("nudge-hint")), Is.True);
            Assert.That(Root.Q<VisualElement>("die-0").ClassListContains("die-nudgeable"), Is.False);
        }

        [Test]
        public void Show_RollHeldByAFullMeter_MarksTheDiceNudgeableAndShowsTheHint()
        {
            RunViewModel model = RunViewModel.From(PlayModeTestKit.RunHeldByAFullMeter());
            Assume.That(model.CanNudge, Is.True);

            _screen.Show(model);

            Assert.That(Root.Q<VisualElement>("die-0").ClassListContains("die-nudgeable"), Is.True);
            Assert.That(Root.Q<VisualElement>("die-1").ClassListContains("die-nudgeable"), Is.True);
            Assert.That(Root.Q<VisualElement>("whisker-meter").ClassListContains("whisker-meter-full"), Is.True);
            Assert.That(PlayModeTestKit.IsHidden(Root.Q<Label>("nudge-hint")), Is.False);
            Assert.That(PlayModeTestKit.IsHidden(Root.Q<Label>("prompt")), Is.False);
            Assert.That(Root.Q<Button>("dice-button").enabledSelf, Is.True);
        }

        [UnityTest]
        public IEnumerator PlayWhiskerNotchAsync_FillsTheNotches_AndPlayNudgeAsync_EmptiesThemAndLandsOnTheRoll()
        {
            _screen.Show(PlayModeTestKit.FreshModel(1));
            VisualElement meter = Root.Q<VisualElement>("whisker-meter");

            yield return PlayModeTestKit.Complete(_screen.PlayWhiskerNotchAsync(2, 3, CancellationToken.None), 5f, "two notches");
            Assert.That(meter.Children().Count(notch => notch.ClassListContains("whisker-notch-filled")), Is.EqualTo(2));
            Assert.That(meter.ClassListContains("whisker-meter-full"), Is.False);

            yield return PlayModeTestKit.Complete(_screen.PlayWhiskerNotchAsync(3, 3, CancellationToken.None), 5f, "the third notch");
            Assert.That(meter.ClassListContains("whisker-meter-full"), Is.True);

            yield return PlayModeTestKit.Complete(_screen.PlayNudgeAsync(0, 1, new DiceRoll(5, 4), 0, CancellationToken.None), 5f, "the nudge");
            Assert.That(Root.Q<VisualElement>("die-0").ClassListContains("die-5"), Is.True);
            Assert.That(Root.Q<VisualElement>("die-1").ClassListContains("die-4"), Is.True);
            Assert.That(meter.Children().Count(notch => notch.ClassListContains("whisker-notch-filled")), Is.EqualTo(0));
            Assert.That(meter.ClassListContains("whisker-meter-full"), Is.False);
        }

        [Test]
        public void DiceButton_Submit_RaisesDiceTapped()
        {
            _screen.Show(PlayModeTestKit.FreshModel(1));
            int taps = 0;
            _screen.DiceTapped += () => taps++;

            PlayModeTestKit.Submit(Root.Q<Button>("dice-button"));

            Assert.That(taps, Is.EqualTo(1));
        }

        [Test]
        public void Abandon_ConfirmFlow_RaisesAbandonConfirmed()
        {
            _screen.Show(PlayModeTestKit.FreshModel(1));
            int confirmed = 0;
            _screen.AbandonConfirmed += () => confirmed++;

            PlayModeTestKit.Submit(Root.Q<Button>("abandon"));
            Assert.That(PlayModeTestKit.IsHidden(Root.Q<VisualElement>("abandon-dialog")), Is.False);
            PlayModeTestKit.Submit(Root.Q<Button>("abandon-confirm"));

            Assert.That(confirmed, Is.EqualTo(1));
            Assert.That(PlayModeTestKit.IsHidden(Root.Q<VisualElement>("abandon-dialog")), Is.True);
        }

        [UnityTest]
        public IEnumerator PlayDiceAsync_LandsOnTheRoll()
        {
            _screen.Show(PlayModeTestKit.FreshModel(1));

            Awaitable play = _screen.PlayDiceAsync(new DiceRoll(3, 4), RollStage.Opening, false, CancellationToken.None);
            yield return PlayModeTestKit.Until(() => play.IsCompleted, 5f, "the dice to land");

            Assert.That(Root.Q<VisualElement>("die-0").ClassListContains("die-3"), Is.True);
            Assert.That(Root.Q<VisualElement>("die-1").ClassListContains("die-4"), Is.True);
            Assert.That(Root.Q<VisualElement>("die-0").ClassListContains("die-blank"), Is.False, "a landed die shows its face, not the blank");
        }

        [UnityTest]
        public IEnumerator PlayDiceAsync_Skipped_StillLandsOnTheRoll()
        {
            _screen.Show(PlayModeTestKit.FreshModel(1));
            using var source = new CancellationTokenSource();
            source.Cancel();

            Awaitable play = _screen.PlayDiceAsync(new DiceRoll(6, 1), RollStage.Mark, true, source.Token);
            yield return PlayModeTestKit.Until(() => play.IsCompleted, 5f, "the skipped dice to land");

            Assert.That(Root.Q<VisualElement>("die-0").ClassListContains("die-6"), Is.True);
            Assert.That(Root.Q<VisualElement>("die-1").ClassListContains("die-1"), Is.True);
        }
    }
}
