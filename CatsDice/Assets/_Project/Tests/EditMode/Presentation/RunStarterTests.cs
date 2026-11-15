using System;
using CatsDice.Core.Rules;
using CatsDice.Core.State;
using CatsDice.Meta;
using CatsDice.Meta.Daily;
using CatsDice.Meta.Profile;
using CatsDice.Meta.Runs;
using CatsDice.Meta.Save;
using CatsDice.Presentation.App;
using CatsDice.Presentation.Run;
using CatsDice.Services.Save;
using CatsDice.Tests.EditMode.Support;
using NUnit.Framework;

namespace CatsDice.Tests.EditMode.Presentation
{
    /// <summary>Every run the starter makes carries the profile's House: practice and ranked alike, with only the rooms the content still has.</summary>
    public sealed class RunStarterTests
    {
        private string _directory = null!;
        private ProfileSession _session = null!;

        [SetUp]
        public void SetUp()
        {
            _directory = ServicesTestKit.ScratchDirectory();
            var profiles = new ProfileRepository(new JsonSlotStore<ProfileSave>(_directory, "profile"));
            _session = new ProfileSession(profiles, MetaContent.Standard, new FixedClock());
            _session.Load();
        }

        [TearDown]
        public void TearDown() => ServicesTestKit.DeleteDirectory(_directory);

        [Test]
        public void StartPractice_FreshProfile_CarriesNoRoom()
        {
            ActiveRun run = new RunStarter(RunContent.Standard, _session).StartPractice();

            Assert.That(run.Engine.Setup.Options.ConqueredRooms, Is.Empty);
            Assert.That(run.Engine.Setup.Options.AllowBorrowLife, Is.True);
            Assert.That(run.Engine.Rules.Rules.WhiskerSenseNotches, Is.EqualTo(3));
        }

        [Test]
        public void Start_RankedTicket_CarriesTheHouseAndKeepsBorrowLifeOff()
        {
            Conquer(StandardRooms.LivingRoom, StandardRooms.Kitchen);
            DailyQuest quest = _session.Profile.DailyQuestFor(MetaTestKit.Day1);

            ActiveRun run = new RunStarter(RunContent.Standard, _session).Start(quest.Seed, RunOptions.Ranked, RunTicket.RankedDaily(quest));

            Assert.That(run.Engine.Setup.Options.ConqueredRooms, Is.EqualTo(new[] { StandardRooms.Kitchen, StandardRooms.LivingRoom }), "key order, not conquest order");
            Assert.That(run.Engine.Setup.Options.AllowBorrowLife, Is.False);
            Assert.That(run.Engine.Setup.Seed, Is.EqualTo(quest.Seed));
            Assert.That(run.Engine.Rules.Rules.WhiskerSenseNotches, Is.EqualTo(2));
            Assert.That(run.Engine.Rules.WhiskerRerollNotches, Is.EqualTo(1));
        }

        [Test]
        public void Start_RoomTheContentNoLongerHas_GrantsNothing()
        {
            Conquer(new RoomId("attic"), StandardRooms.Garden);

            ActiveRun run = new RunStarter(RunContent.Standard, _session).StartPractice();

            Assert.That(run.Engine.Setup.Options.ConqueredRooms, Is.EqualTo(new[] { StandardRooms.Garden }));
            Assert.That(run.Engine.Rules.Rules.GetArt(StandardArts.WhiskerTwitch).Cost, Is.EqualTo(StandardRooms.GardenTwitchCost));
        }

        private void Conquer(params RoomId[] rooms)
        {
            RunSummary summary = MetaTestKit.Summary(12, StandardRanks.Champion) with { RoomsConquered = rooms };
            _session.Profile.CompleteRun(summary, Array.Empty<HazardId>(), RunTicket.Practice, MetaTestKit.Day1);
        }
    }
}
