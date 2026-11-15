using CatsDice.Core.Rules;
using CatsDice.Meta.House;
using NUnit.Framework;

namespace CatsDice.Tests.EditMode.Meta
{
    /// <summary>The House records a room once and keeps the order of first conquest.</summary>
    public sealed class HouseProgressTests
    {
        [Test]
        public void Record_FirstConquestCounts_RepeatDoesNot()
        {
            var house = new HouseProgress();

            bool first = house.Record(StandardRooms.Kitchen);
            bool again = house.Record(StandardRooms.Kitchen);

            Assert.That(first, Is.True);
            Assert.That(again, Is.False);
            Assert.That(house.Has(StandardRooms.Kitchen), Is.True);
            Assert.That(house.Has(StandardRooms.LivingRoom), Is.False);
            Assert.That(house.Count, Is.EqualTo(1));
        }

        [Test]
        public void Conquered_KeepsTheOrderOfFirstConquest_AndRestoreDropsRepeats()
        {
            var house = new HouseProgress(new[] { StandardRooms.Garden, StandardRooms.LivingRoom, StandardRooms.Garden });

            Assert.That(house.Conquered, Is.EqualTo(new[] { StandardRooms.Garden, StandardRooms.LivingRoom }));
        }
    }
}
