using CatsDice.Core.Rules;
using CatsDice.Meta.Yarn;
using CatsDice.Tests.EditMode.Support;
using NUnit.Framework;

namespace CatsDice.Tests.EditMode.Meta
{
    /// <summary>The placeholder reward numbers from the vault note "Meta Models - MVP Scope".</summary>
    public sealed class RewardPolicyTests
    {
        [TestCase(0, "hairball", 0)]
        [TestCase(5, "hairball", 5)]
        [TestCase(6, "squire", 8)]
        [TestCase(9, "knight", 14)]
        [TestCase(12, "champion", 22)]
        [TestCase(15, "nine_lives", 35)]
        public void YarnFor_StandardPolicy_IsQuestsPlusRankBonus(int quest, string rank, int expected)
        {
            int yarn = RewardPolicy.Standard.YarnFor(MetaTestKit.Summary(quest, new RankId(rank)));

            Assert.That(yarn, Is.EqualTo(expected));
        }

        [Test]
        public void YarnFor_UnknownRank_AddsNoBonus()
        {
            int yarn = RewardPolicy.Standard.YarnFor(MetaTestKit.Summary(4, new RankId("mystery")));

            Assert.That(yarn, Is.EqualTo(4));
        }
    }
}
