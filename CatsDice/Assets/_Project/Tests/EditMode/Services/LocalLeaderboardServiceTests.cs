using System;
using System.Linq;
using System.Threading;
using CatsDice.Services.Abstractions;
using CatsDice.Services.Local;
using CatsDice.Tests.EditMode.Support;
using NUnit.Framework;

namespace CatsDice.Tests.EditMode.Services
{
    /// <summary>The offline board: a deterministic bot field per day, the player's best score ranked among them.</summary>
    public sealed class LocalLeaderboardServiceTests
    {
        private const int Bots = 199;
        private const string Player = "player-1";

        private static readonly PlayerIdentity s_player = new PlayerIdentity(Player, true);

        [Test]
        public void ReadAsync_NoSubmissions_HasTheBotFieldInOrder()
        {
            var board = new LocalLeaderboardService();

            LeaderboardBoard result = ServicesTestKit.Sync(board.ReadAsync(MetaTestKit.Day1, s_player, CancellationToken.None));

            Assert.That(result.Total, Is.EqualTo(Bots));
            Assert.That(result.PlayerEntry, Is.Null);
            Assert.That(result.PlayerPercentile, Is.Null);
            Assert.That(result.Entries.Select(entry => entry.Rank), Is.EqualTo(Enumerable.Range(1, Bots)));
            Assert.That(result.Entries, Has.All.Property("DisplayName").Not.Empty);
            Assert.That(result.Entries, Has.All.Property("IsPlayer").False);
            for (int i = 1; i < result.Entries.Count; i++)
            {
                Assert.That(DailyScore.CompareBestFirst(result.Entries[i - 1].Score, result.Entries[i].Score), Is.LessThanOrEqualTo(0), "entry " + i);
            }
        }

        [Test]
        public void ReadAsync_BotScores_StayInsideTheGamesRange()
        {
            LeaderboardBoard result = ServicesTestKit.Sync(new LocalLeaderboardService().ReadAsync(MetaTestKit.Day1, s_player, CancellationToken.None));

            Assert.That(result.Entries.Select(entry => entry.Score.QuestReached), Has.All.InRange(2, 17));
            Assert.That(result.Entries.Select(entry => entry.Score.LivesLeft), Has.All.InRange(0, 2));
            Assert.That(result.Entries.Select(entry => entry.Score.Treats), Has.All.InRange(0, 30));
            Assert.That(result.Entries.Select(entry => entry.DisplayName).Distinct().Count(), Is.EqualTo(Bots), "every bot has its own name");
        }

        [Test]
        public void ReadAsync_SameDay_IsTheSameFieldOnEveryDevice()
        {
            LeaderboardBoard first = ServicesTestKit.Sync(new LocalLeaderboardService().ReadAsync(MetaTestKit.Day1, s_player, CancellationToken.None));
            LeaderboardBoard second = ServicesTestKit.Sync(new LocalLeaderboardService().ReadAsync(MetaTestKit.Day1.AddHours(9), s_player, CancellationToken.None));

            Assert.That(Dump(second), Is.EqualTo(Dump(first)));
        }

        [Test]
        public void ReadAsync_AnotherDay_IsAnotherField()
        {
            var board = new LocalLeaderboardService();

            LeaderboardBoard day1 = ServicesTestKit.Sync(board.ReadAsync(MetaTestKit.Day1, s_player, CancellationToken.None));
            LeaderboardBoard day2 = ServicesTestKit.Sync(board.ReadAsync(MetaTestKit.Day(1), s_player, CancellationToken.None));

            Assert.That(Dump(day2), Is.Not.EqualTo(Dump(day1)));
            Assert.That(day2.Day, Is.EqualTo(MetaTestKit.Day(1).Date));
        }

        [Test]
        public void SubmitAsync_TopScore_RanksFirstAndIsMarked()
        {
            var board = new LocalLeaderboardService();

            ServicesTestKit.Sync(board.SubmitAsync(new DailyScore(Player, MetaTestKit.Day1, 20, 5, 99), CancellationToken.None));
            LeaderboardBoard result = ServicesTestKit.Sync(board.ReadAsync(MetaTestKit.Day1, s_player, CancellationToken.None));

            Assert.That(result.Total, Is.EqualTo(Bots + 1));
            Assert.That(result.PlayerEntry!.Rank, Is.EqualTo(1));
            Assert.That(result.PlayerEntry.IsPlayer, Is.True);
            Assert.That(result.PlayerEntry.DisplayName, Is.Empty, "the presenter names the player");
            Assert.That(result.PlayerPercentile, Is.EqualTo(1));
            Assert.That(result.Entries.Count(entry => entry.IsPlayer), Is.EqualTo(1));
        }

        [Test]
        public void SubmitAsync_WeakScore_RanksNearTheBottom()
        {
            var board = new LocalLeaderboardService();

            ServicesTestKit.Sync(board.SubmitAsync(new DailyScore(Player, MetaTestKit.Day1, 1, 0, 0), CancellationToken.None));
            LeaderboardBoard result = ServicesTestKit.Sync(board.ReadAsync(MetaTestKit.Day1, s_player, CancellationToken.None));

            Assert.That(result.PlayerEntry!.Rank, Is.GreaterThan(Bots / 2));
            Assert.That(result.PlayerPercentile, Is.InRange(50, 100));
        }

        [Test]
        public void SubmitAsync_WorseScoreLater_KeepsTheBest()
        {
            var board = new LocalLeaderboardService(0);

            ServicesTestKit.Sync(board.SubmitAsync(new DailyScore(Player, MetaTestKit.Day1, 10, 1, 4), CancellationToken.None));
            ServicesTestKit.Sync(board.SubmitAsync(new DailyScore(Player, MetaTestKit.Day1, 5, 0, 0), CancellationToken.None));
            LeaderboardBoard afterWorse = ServicesTestKit.Sync(board.ReadAsync(MetaTestKit.Day1, s_player, CancellationToken.None));
            ServicesTestKit.Sync(board.SubmitAsync(new DailyScore(Player, MetaTestKit.Day1, 10, 2, 0), CancellationToken.None));
            LeaderboardBoard afterBetter = ServicesTestKit.Sync(board.ReadAsync(MetaTestKit.Day1, s_player, CancellationToken.None));

            Assert.That(afterWorse.Total, Is.EqualTo(1));
            Assert.That(afterWorse.PlayerEntry!.Score.QuestReached, Is.EqualTo(10));
            Assert.That(afterWorse.PlayerEntry.Score.LivesLeft, Is.EqualTo(1));
            Assert.That(afterBetter.PlayerEntry!.Score.LivesLeft, Is.EqualTo(2), "more lives left beats the same quest");
        }

        [Test]
        public void SubmitAsync_LateEvening_CountsForThatUtcDayOnly()
        {
            var board = new LocalLeaderboardService(0);
            DateTime evening = MetaTestKit.Day1.Date.AddHours(23);

            ServicesTestKit.Sync(board.SubmitAsync(new DailyScore(Player, evening, 7, 0, 0), CancellationToken.None));

            Assert.That(ServicesTestKit.Sync(board.ReadAsync(MetaTestKit.Day1.Date.AddHours(5), s_player, CancellationToken.None)).Total, Is.EqualTo(1));
            Assert.That(ServicesTestKit.Sync(board.ReadAsync(MetaTestKit.Day(1).Date.AddHours(1), s_player, CancellationToken.None)).Total, Is.Zero);
        }

        [Test]
        public void ReadAsync_OtherPlayersOnThisDevice_ShowUnderTheirIds()
        {
            var board = new LocalLeaderboardService(0);
            ServicesTestKit.Sync(board.SubmitAsync(new DailyScore("friend", MetaTestKit.Day1, 9, 0, 0), CancellationToken.None));
            ServicesTestKit.Sync(board.SubmitAsync(new DailyScore(Player, MetaTestKit.Day1, 8, 0, 0), CancellationToken.None));

            LeaderboardBoard result = ServicesTestKit.Sync(board.ReadAsync(MetaTestKit.Day1, s_player, CancellationToken.None));

            Assert.That(result.Entries[0].DisplayName, Is.EqualTo("friend"));
            Assert.That(result.Entries[0].IsPlayer, Is.False);
            Assert.That(result.PlayerEntry!.Rank, Is.EqualTo(2));
        }

        [Test]
        public void Cancelled_Throws()
        {
            var board = new LocalLeaderboardService();
            var cancelled = new CancellationToken(true);

            Assert.That(() => board.SubmitAsync(new DailyScore(Player, MetaTestKit.Day1, 1, 0, 0), cancelled), Throws.InstanceOf<OperationCanceledException>());
            Assert.That(() => board.ReadAsync(MetaTestKit.Day1, s_player, cancelled), Throws.InstanceOf<OperationCanceledException>());
        }

        [Test]
        public void Ctor_NegativeBots_Throws()
        {
            Assert.That(() => new LocalLeaderboardService(-1), Throws.TypeOf<ArgumentOutOfRangeException>());
        }

        private static string Dump(LeaderboardBoard board) =>
            string.Join("|", board.Entries.Select(entry => $"{entry.Rank}:{entry.DisplayName}:{entry.Score.QuestReached}/{entry.Score.LivesLeft}/{entry.Score.Treats}"));
    }
}
