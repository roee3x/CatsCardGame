using System;
using System.Linq;
using CatsDice.Core.Rules;
using CatsDice.Meta.Daily;
using CatsDice.Tests.EditMode.Support;
using NUnit.Framework;

namespace CatsDice.Tests.EditMode.Meta
{
    /// <summary>The Quest of the Day is the same for everyone on a UTC day; one ranked attempt per day; streaks count consecutive days.</summary>
    public sealed class DailyTests
    {
        [Test]
        public void For_TwoMomentsOfOneDay_GiveTheSameQuest()
        {
            DailyQuest morning = DailyCalendar.For(new DateTime(2026, 11, 10, 0, 0, 1, DateTimeKind.Utc), StandardCats.All);
            DailyQuest night = DailyCalendar.For(new DateTime(2026, 11, 10, 23, 59, 59, DateTimeKind.Utc), StandardCats.All);

            Assert.That(night, Is.EqualTo(morning));
            Assert.That(morning.Day, Is.EqualTo(new DateTime(2026, 11, 10, 0, 0, 0, DateTimeKind.Utc)));
            Assert.That(morning.Day.Kind, Is.EqualTo(DateTimeKind.Utc));
        }

        [Test]
        public void For_ConsecutiveDays_GiveDifferentSeedsAndARosterCat()
        {
            DailyQuest first = DailyCalendar.For(MetaTestKit.Day1, StandardCats.All);
            DailyQuest second = DailyCalendar.For(MetaTestKit.Day(1), StandardCats.All);

            Assert.That(second.Seed, Is.Not.EqualTo(first.Seed));
            Assert.That(StandardCats.All.Select(cat => cat.Id), Does.Contain(first.Cat));
            Assert.That(StandardCats.All.Select(cat => cat.Id), Does.Contain(second.Cat));
        }

        [Test]
        public void BeginAttempt_SecondTimeOnTheSameDay_Refused()
        {
            var daily = new DailyProgress();

            DailyAttemptResult first = daily.BeginAttempt(MetaTestKit.Day1);
            DailyAttemptResult second = daily.BeginAttempt(MetaTestKit.Day1.AddHours(5));

            Assert.That(first.Accepted, Is.True);
            Assert.That(first.Streak, Is.EqualTo(1));
            Assert.That(second.Accepted, Is.False);
            Assert.That(daily.Attempts, Is.EqualTo(1));
            Assert.That(daily.CanAttempt(MetaTestKit.Day1), Is.False);
            Assert.That(daily.CanAttempt(MetaTestKit.Day(1)), Is.True);
        }

        [Test]
        public void BeginAttempt_ConsecutiveDays_GrowTheStreak_AGapResetsIt()
        {
            var daily = new DailyProgress();

            daily.BeginAttempt(MetaTestKit.Day1);
            DailyAttemptResult nextDay = daily.BeginAttempt(MetaTestKit.Day(1));
            DailyAttemptResult afterGap = daily.BeginAttempt(MetaTestKit.Day(3));

            Assert.That(nextDay.Streak, Is.EqualTo(2));
            Assert.That(afterGap.Streak, Is.EqualTo(1));
            Assert.That(daily.Attempts, Is.EqualTo(3));
        }

        [Test]
        public void BeginAttempt_ClockSetBack_RefusedAndNothingMoves()
        {
            var daily = new DailyProgress();
            daily.BeginAttempt(MetaTestKit.Day1);
            daily.BeginAttempt(MetaTestKit.Day(1));

            DailyAttemptResult earlier = daily.BeginAttempt(MetaTestKit.Day1);

            Assert.That(earlier.Accepted, Is.False);
            Assert.That(daily.CanAttempt(MetaTestKit.Day1), Is.False);
            Assert.That(daily.LastAttemptDay, Is.EqualTo(DailyCalendar.DayOf(MetaTestKit.Day(1))));
            Assert.That(daily.Streak, Is.EqualTo(2));
            Assert.That(daily.Attempts, Is.EqualTo(2));
            Assert.That(daily.StreakAsOf(MetaTestKit.Day1), Is.EqualTo(2));
        }

        [Test]
        public void StreakAsOf_AliveTodayAndTomorrow_ZeroAfterThat()
        {
            var daily = new DailyProgress();
            daily.BeginAttempt(MetaTestKit.Day1);
            daily.BeginAttempt(MetaTestKit.Day(1));

            Assert.That(daily.StreakAsOf(MetaTestKit.Day(1)), Is.EqualTo(2));
            Assert.That(daily.StreakAsOf(MetaTestKit.Day(2)), Is.EqualTo(2));
            Assert.That(daily.StreakAsOf(MetaTestKit.Day(3)), Is.EqualTo(0));
            Assert.That(new DailyProgress().StreakAsOf(MetaTestKit.Day1), Is.EqualTo(0));
        }

        [Test]
        public void RecordScore_OnlyAHigherQuestIsANewBest()
        {
            var daily = new DailyProgress();

            Assert.That(daily.RecordScore(7), Is.True);
            Assert.That(daily.RecordScore(7), Is.False);
            Assert.That(daily.RecordScore(5), Is.False);
            Assert.That(daily.RecordScore(8), Is.True);
            Assert.That(daily.BestQuest, Is.EqualTo(8));
        }

        [Test]
        public void AreConsecutive_IgnoresTheTimeOfDay()
        {
            Assert.That(DailyCalendar.AreConsecutive(MetaTestKit.Day1.AddHours(11), MetaTestKit.Day(1).AddHours(-11)), Is.True);
            Assert.That(DailyCalendar.AreConsecutive(MetaTestKit.Day1, MetaTestKit.Day(2)), Is.False);
            Assert.That(DailyCalendar.AreConsecutive(MetaTestKit.Day(1), MetaTestKit.Day1), Is.False);
        }
    }
}
