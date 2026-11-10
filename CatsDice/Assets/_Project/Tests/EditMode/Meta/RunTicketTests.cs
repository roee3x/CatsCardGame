using CatsDice.Core.Rules;
using CatsDice.Meta.Daily;
using CatsDice.Meta.Runs;
using CatsDice.Tests.EditMode.Support;
using NUnit.Framework;

namespace CatsDice.Tests.EditMode.Meta
{
    /// <summary>A ticket is practice or the ranked attempt of one UTC day, and compares by that day alone.</summary>
    public sealed class RunTicketTests
    {
        [Test]
        public void Tickets_CompareByDay()
        {
            DailyQuest quest = DailyCalendar.For(MetaTestKit.Day1, StandardCats.All);

            RunTicket ranked = RunTicket.RankedDaily(quest);

            Assert.That(ranked, Is.EqualTo(RunTicket.RankedDailyOn(MetaTestKit.Day1.AddHours(5))));
            Assert.That(ranked, Is.Not.EqualTo(RunTicket.Practice));
            Assert.That(ranked.IsRankedDaily, Is.True);
            Assert.That(ranked.DailyDay, Is.EqualTo(quest.Day));
            Assert.That(RunTicket.Practice.IsRankedDaily, Is.False);
            Assert.That(RunTicket.Practice.DailyDay, Is.Null);
        }
    }
}
