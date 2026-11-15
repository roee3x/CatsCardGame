using System.Collections.Generic;
using System.Linq;
using CatsDice.Data.Localization;
using CatsDice.Presentation.Run;
using CatsDice.Tools.Localization;
using NUnit.Framework;

namespace CatsDice.Tests.EditMode.Presentation
{
    [TestFixture]
    public sealed class BarkSelectorTests
    {
        [Test]
        public void Next_SameSeed_SameSequence()
        {
            var first = new BarkSelector(11);
            var second = new BarkSelector(11);

            IEnumerable<string> a = Enumerable.Range(0, 20).Select(_ => first.Next(BarkMood.RollGood)).ToList();
            IEnumerable<string> b = Enumerable.Range(0, 20).Select(_ => second.Next(BarkMood.RollGood)).ToList();

            Assert.That(a, Is.EqualTo(b));
        }

        [Test]
        public void Next_PoolWithSeveralLines_NeverRepeatsTheLastOne()
        {
            var barks = new BarkSelector(5);
            string last = barks.Next(BarkMood.RollGood);

            for (int i = 0; i < 200; i++)
            {
                string next = barks.Next(BarkMood.RollGood);
                Assert.That(next, Is.Not.EqualTo(last));
                last = next;
            }
        }

        [Test]
        public void Next_EveryMood_ReturnsAKeyFromThePounceTable()
        {
            var barks = new BarkSelector(7);
            HashSet<string> known = StandardText.Tables[TextTables.Barks].Select(entry => entry.Key).ToHashSet();

            foreach (BarkMood mood in System.Enum.GetValues(typeof(BarkMood)))
            {
                string key = barks.Next(mood);
                Assert.That(key, Does.StartWith(BarkSelector.KeyPrefix));
                Assert.That(known, Does.Contain(key), $"{mood} picked {key}, which has no source text.");
            }
        }

        [Test]
        public void Next_BaronEveryMoodWithLines_ReturnsAKeyFromTheBaronTable()
        {
            var barks = new BarkSelector(7);
            HashSet<string> known = StandardText.Tables[TextTables.Barks].Select(entry => entry.Key).ToHashSet();

            foreach (BarkMood mood in System.Enum.GetValues(typeof(BarkMood)))
            {
                if (!BarkSelector.Has(BarkSpeaker.Baron, mood))
                {
                    continue;
                }

                string key = barks.Next(BarkSpeaker.Baron, mood);
                Assert.That(key, Does.StartWith(BarkSelector.BaronKeyPrefix));
                Assert.That(known, Does.Contain(key), $"The Baron picked {key} for {mood}, which has no source text.");
            }
        }

        [Test]
        public void Has_TheBaronSpeaksAtTheTributeAndTheRunEndButNotAtRolls()
        {
            Assert.That(BarkSelector.Has(BarkSpeaker.Baron, BarkMood.TributePaid), Is.True);
            Assert.That(BarkSelector.Has(BarkSpeaker.Baron, BarkMood.TributeShort), Is.True);
            Assert.That(BarkSelector.Has(BarkSpeaker.Baron, BarkMood.RunEnd), Is.True);
            Assert.That(BarkSelector.Has(BarkSpeaker.Baron, BarkMood.QuestStart), Is.True);
            Assert.That(BarkSelector.Has(BarkSpeaker.Baron, BarkMood.BorrowOffer), Is.True);
            Assert.That(BarkSelector.Has(BarkSpeaker.Baron, BarkMood.BossQuest), Is.True);
            Assert.That(BarkSelector.Has(BarkSpeaker.Baron, BarkMood.RoomConquered), Is.True);
            Assert.That(BarkSelector.Has(BarkSpeaker.Baron, BarkMood.Nudge), Is.True);
            Assert.That(BarkSelector.Has(BarkSpeaker.Pounce, BarkMood.WhiskerSenseReady), Is.True);
            Assert.That(BarkSelector.Has(BarkSpeaker.Pounce, BarkMood.Nudge), Is.True);
            Assert.That(BarkSelector.Has(BarkSpeaker.Baron, BarkMood.WhiskerSenseReady), Is.False, "The Baron does not notice the whiskers.");
            Assert.That(BarkSelector.Has(BarkSpeaker.Baron, BarkMood.RollGood), Is.False);
            Assert.That(BarkSelector.Has(BarkSpeaker.Baron, BarkMood.LifeLost), Is.False, "Only moods the presenter gives the Baron have pools.");
            Assert.That(BarkSelector.Has(BarkSpeaker.Pounce, BarkMood.RollGood), Is.True);
        }

        [Test]
        public void Next_BaronMoodWithoutLines_Throws()
        {
            var barks = new BarkSelector(1);

            Assert.That(() => barks.Next(BarkSpeaker.Baron, BarkMood.RollGood), Throws.TypeOf<System.ArgumentOutOfRangeException>());
        }

        [Test]
        public void Next_TwoSpeakersSameMood_KeepSeparateLastLines()
        {
            var barks = new BarkSelector(3);

            for (int i = 0; i < 50; i++)
            {
                string pounce = barks.Next(BarkSpeaker.Pounce, BarkMood.TributePaid);
                string baron = barks.Next(BarkSpeaker.Baron, BarkMood.TributePaid);
                Assert.That(pounce, Does.StartWith(BarkSelector.KeyPrefix));
                Assert.That(baron, Does.StartWith(BarkSelector.BaronKeyPrefix));
            }
        }

        [Test]
        public void AllKeys_EveryKey_HasSourceText()
        {
            HashSet<string> known = StandardText.Tables[TextTables.Barks].Select(entry => entry.Key).ToHashSet();
            List<string> keys = BarkSelector.AllKeys().ToList();

            Assert.That(keys.Count(), Is.GreaterThan(0));
            Assert.That(keys.Where(key => !known.Contains(key)), Is.Empty);
            Assert.That(keys.Distinct().Count(), Is.EqualTo(keys.Count));
        }

        [Test]
        public void EveryBark_IsAPlainLineWithoutVariables()
        {
            IEnumerable<string> withVariables = StandardText.Tables[TextTables.Barks]
                .Where(entry => entry.Value.Contains("{"))
                .Select(entry => entry.Key);

            Assert.That(withVariables, Is.Empty, "A bark is shown by key alone; a {placeholder} would fail to format on screen.");
        }
    }
}
