using System;
using System.IO;
using CatsDice.Core.Rules;
using CatsDice.Meta;
using CatsDice.Meta.Profile;
using CatsDice.Meta.Runs;
using CatsDice.Meta.Save;
using CatsDice.Services.Abstractions;
using CatsDice.Services.Save;
using CatsDice.Tests.EditMode.Support;
using NUnit.Framework;

namespace CatsDice.Tests.EditMode.Services
{
    /// <summary>The profile loads from the current save, then the backup, then starts fresh; a newer save is never overwritten.</summary>
    public sealed class ProfileRepositoryTests
    {
        private string _directory = string.Empty;
        private JsonSlotStore<ProfileSave> _slot = null!;
        private ProfileRepository _repository = null!;

        [SetUp]
        public void SetUp()
        {
            _directory = ServicesTestKit.ScratchDirectory();
            _slot = new JsonSlotStore<ProfileSave>(_directory, "profile");
            _repository = new ProfileRepository(_slot);
        }

        [TearDown]
        public void TearDown() => ServicesTestKit.DeleteDirectory(_directory);

        [Test]
        public void Load_NothingSaved_Fresh()
        {
            ProfileLoadResult result = _repository.Load(MetaContent.Standard);

            Assert.That(result.Source, Is.EqualTo(ProfileLoadSource.Fresh));
            Assert.That(result.CanSave, Is.True);
            Assert.That(result.Detail, Is.Empty);
            Assert.That(result.Profile.Court.Selected, Is.EqualTo(StandardCats.SirPounce));
        }

        [Test]
        public void Save_ThenLoad_LoadedWithTheSameProfile()
        {
            ProfileModel profile = Played();

            _repository.Save(profile, MetaTestKit.Day(1));
            ProfileLoadResult result = _repository.Load(MetaContent.Standard);

            Assert.That(result.Source, Is.EqualTo(ProfileLoadSource.Loaded));
            Assert.That(MetaTestKit.Dump(result.Profile), Is.EqualTo(MetaTestKit.Dump(profile)));
        }

        [Test]
        public void Load_SaveFromANewerBuild_BlockedAndNeverOverwritten()
        {
            _slot.Write(new ProfileSave { Version = ProfileModel.CurrentVersion + 1 });

            ProfileLoadResult result = _repository.Load(MetaContent.Standard);

            Assert.That(result.Source, Is.EqualTo(ProfileLoadSource.BlockedByNewerSave));
            Assert.That(result.CanSave, Is.False);
            Assert.That(result.Detail, Does.Contain("newer").Or.Contain("version"));
            Assert.That(() => _repository.Save(result.Profile, MetaTestKit.Day1), Throws.InvalidOperationException);
            Assert.That(_slot.Read().Value!.Version, Is.EqualTo(ProfileModel.CurrentVersion + 1), "the file on disk is untouched");
        }

        [Test]
        public void Load_AfterABlock_AGoodSaveUnblocks()
        {
            _slot.Write(new ProfileSave { Version = ProfileModel.CurrentVersion + 1 });
            _repository.Load(MetaContent.Standard);
            _slot.Clear();
            _slot.Write(ProfileSaves.Capture(Played(), MetaTestKit.Day1));

            ProfileLoadResult result = _repository.Load(MetaContent.Standard);

            Assert.That(result.Source, Is.EqualTo(ProfileLoadSource.Loaded));
            Assert.That(() => _repository.Save(result.Profile, MetaTestKit.Day(2)), Throws.Nothing);
        }

        [Test]
        public void Load_CorruptFileWithoutBackup_ResetAfterCorruption()
        {
            File.WriteAllText(Path.Combine(_directory, "profile.json"), "garbage");

            ProfileLoadResult result = _repository.Load(MetaContent.Standard);

            Assert.That(result.Source, Is.EqualTo(ProfileLoadSource.ResetAfterCorruption));
            Assert.That(result.CanSave, Is.True);
            Assert.That(result.Detail, Is.Not.Empty);
            Assert.That(result.Profile.Stats.Runs, Is.Zero);
            Assert.That(File.Exists(Path.Combine(_directory, "profile.corrupt.json")), Is.True);
        }

        [Test]
        public void Load_CurrentWillNotRestore_RecoversFromTheBackup()
        {
            ProfileModel good = Played();
            _slot.Write(ProfileSaves.Capture(good, MetaTestKit.Day1));
            ProfileSave bad = ProfileSaves.Capture(good, MetaTestKit.Day(1));
            bad.Stats.LivesLost = -1;
            _slot.Write(bad);

            ProfileLoadResult result = _repository.Load(MetaContent.Standard);

            Assert.That(result.Source, Is.EqualTo(ProfileLoadSource.RecoveredFromBackup));
            Assert.That(result.Detail, Does.Contain("livesLost"));
            Assert.That(MetaTestKit.Dump(result.Profile), Is.EqualTo(MetaTestKit.Dump(good)));
            Assert.That(File.Exists(Path.Combine(_directory, "profile.corrupt.json")), Is.True);
        }

        [Test]
        public void Load_NeitherFileRestores_ResetAfterCorruptionNamesBoth()
        {
            ProfileSave bad = ProfileSaves.Capture(Played(), MetaTestKit.Day1);
            bad.Stats.LivesLost = -1;
            _slot.Write(bad);
            _slot.Write(bad);

            ProfileLoadResult result = _repository.Load(MetaContent.Standard);

            Assert.That(result.Source, Is.EqualTo(ProfileLoadSource.ResetAfterCorruption));
            Assert.That(result.Detail, Does.Contain("current:").And.Contain("backup:"));
            Assert.That(File.Exists(Path.Combine(_directory, "profile.corrupt.json")), Is.True);
            Assert.That(File.Exists(Path.Combine(_directory, "profile.last.corrupt.json")), Is.True, "the backup that failed is kept aside too");
        }

        [Test]
        public void Load_CurrentDamagedOnDisk_RecoversFromTheBackup()
        {
            ProfileModel good = Played();
            _repository.Save(good, MetaTestKit.Day1);
            _repository.Save(good, MetaTestKit.Day(1));
            File.WriteAllText(Path.Combine(_directory, "profile.json"), "half");

            ProfileLoadResult result = _repository.Load(MetaContent.Standard);

            Assert.That(result.Source, Is.EqualTo(ProfileLoadSource.RecoveredFromBackup));
            Assert.That(MetaTestKit.Dump(result.Profile), Is.EqualTo(MetaTestKit.Dump(good)));
        }

        [Test]
        public void Load_BackupFromANewerBuild_Blocked()
        {
            _slot.Write(new ProfileSave { Version = ProfileModel.CurrentVersion + 1 });
            ProfileSave bad = ProfileSaves.Capture(Played(), MetaTestKit.Day1);
            bad.Stats.LivesLost = -1;
            _slot.Write(bad);

            ProfileLoadResult result = _repository.Load(MetaContent.Standard);

            Assert.That(result.Source, Is.EqualTo(ProfileLoadSource.BlockedByNewerSave));
            Assert.That(() => _repository.Save(result.Profile, MetaTestKit.Day1), Throws.InvalidOperationException);
        }

        [Test]
        public void Ctor_NullSlot_Throws()
        {
            Assert.That(() => new ProfileRepository(null!), Throws.ArgumentNullException);
        }

        /// <summary>A profile with a run behind it, so a round trip has something to lose.</summary>
        private static ProfileModel Played()
        {
            ProfileModel profile = MetaTestKit.Profile();
            profile.CompleteRun(MetaTestKit.Summary(9, StandardRanks.Knight, 3), new[] { StandardHazards.Bath }, RunTicket.Practice, MetaTestKit.Day1);
            profile.MarkTutorialSeen("first_roll");
            return profile;
        }
    }
}
