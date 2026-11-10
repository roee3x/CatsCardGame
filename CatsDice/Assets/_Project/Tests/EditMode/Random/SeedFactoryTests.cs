using System;
using CatsDice.Core.Random;
using NUnit.Framework;

namespace CatsDice.Tests.EditMode.Random
{
    public sealed class SeedFactoryTests
    {
        [Test]
        public void FromText_KnownVectors_MatchFnv1a64()
        {
            Assert.That(SeedFactory.FromText(string.Empty), Is.EqualTo(0xcbf29ce484222325UL));
            Assert.That(SeedFactory.FromText("a"), Is.EqualTo(0xaf63dc4c8601ec8cUL));
        }

        [Test]
        public void Daily_SameUtcDay_SameSeed()
        {
            var morning = new DateTime(2026, 11, 10, 0, 5, 0, DateTimeKind.Utc);
            var night = new DateTime(2026, 11, 10, 23, 55, 0, DateTimeKind.Utc);

            Assert.That(SeedFactory.Daily(morning, "court"), Is.EqualTo(SeedFactory.Daily(night, "court")));
        }

        [Test]
        public void Daily_NextDayOrOtherSalt_DifferentSeed()
        {
            var day = new DateTime(2026, 11, 10, 12, 0, 0, DateTimeKind.Utc);

            Assert.That(SeedFactory.Daily(day, "court"), Is.Not.EqualTo(SeedFactory.Daily(day.AddDays(1), "court")));
            Assert.That(SeedFactory.Daily(day, "court"), Is.Not.EqualTo(SeedFactory.Daily(day, "alley")));
        }
    }
}
