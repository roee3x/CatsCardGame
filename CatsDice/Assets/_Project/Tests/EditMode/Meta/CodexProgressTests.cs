using CatsDice.Core.Rules;
using CatsDice.Meta.Codex;
using NUnit.Framework;

namespace CatsDice.Tests.EditMode.Meta
{
    /// <summary>The codex unlocks a hazard once and keeps the order of first meeting.</summary>
    public sealed class CodexProgressTests
    {
        [Test]
        public void Record_FirstMeetingUnlocks_RepeatDoesNot()
        {
            var codex = new CodexProgress();

            bool first = codex.Record(StandardHazards.Cucumber);
            bool again = codex.Record(StandardHazards.Cucumber);

            Assert.That(first, Is.True);
            Assert.That(again, Is.False);
            Assert.That(codex.Has(StandardHazards.Cucumber), Is.True);
            Assert.That(codex.Has(StandardHazards.Bath), Is.False);
            Assert.That(codex.Count, Is.EqualTo(1));
        }

        [Test]
        public void Met_KeepsTheOrderOfFirstMeeting()
        {
            var codex = new CodexProgress();
            codex.Record(StandardHazards.TheDragon);
            codex.Record(StandardHazards.Bath);
            codex.Record(StandardHazards.TheDragon);

            Assert.That(codex.Met, Is.EqualTo(new[] { StandardHazards.TheDragon, StandardHazards.Bath }));
        }
    }
}
