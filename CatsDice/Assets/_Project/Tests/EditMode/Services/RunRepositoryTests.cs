using System.IO;
using CatsDice.Core.State;
using CatsDice.Meta;
using CatsDice.Meta.Runs;
using CatsDice.Meta.Save;
using CatsDice.Services.Abstractions;
using CatsDice.Services.Save;
using CatsDice.Tests.EditMode.Support;
using NUnit.Framework;

namespace CatsDice.Tests.EditMode.Services
{
    /// <summary>A run in progress comes back by replay, and a run that will not replay is dropped with its reason.</summary>
    public sealed class RunRepositoryTests
    {
        private const ulong Seed = 777UL;

        private string _directory = string.Empty;
        private JsonSlotStore<RunSave> _slot = null!;
        private RunRepository _repository = null!;

        [SetUp]
        public void SetUp()
        {
            _directory = ServicesTestKit.ScratchDirectory();
            _slot = new JsonSlotStore<RunSave>(_directory, "run");
            _repository = new RunRepository(_slot);
        }

        [TearDown]
        public void TearDown() => ServicesTestKit.DeleteDirectory(_directory);

        [Test]
        public void TryResume_NothingSaved_NothingSaved()
        {
            RunResumeResult result = _repository.TryResume(RunContent.Standard);

            Assert.That(result.Status, Is.EqualTo(RunResumeStatus.NothingSaved));
            Assert.That(result.Run, Is.Null);
        }

        [Test]
        public void Save_ThenTryResume_ResumedInTheSameState()
        {
            ActiveRun run = ServicesTestKit.PlayedRun(Seed, 12);

            _repository.Save(run, RunContent.Standard, MetaTestKit.Day1);
            RunResumeResult result = _repository.TryResume(RunContent.Standard);

            Assert.That(result.Status, Is.EqualTo(RunResumeStatus.Resumed));
            Assert.That(result.Run!.Ticket, Is.EqualTo(RunTicket.Practice));
            Assert.That(result.Run.Engine.Log.Count, Is.EqualTo(run.Engine.Log.Count));
            Assert.That(result.Run.Engine.State.Quest, Is.EqualTo(run.Engine.State.Quest));
            Assert.That(result.Run.Engine.State.Treats, Is.EqualTo(run.Engine.State.Treats));
            Assert.That(result.Run.Engine.State.Phase, Is.EqualTo(run.Engine.State.Phase));
        }

        [Test]
        public void Save_Twice_ResumesTheLatest()
        {
            ActiveRun run = ServicesTestKit.PlayedRun(Seed, 3);
            _repository.Save(run, RunContent.Standard, MetaTestKit.Day1);
            ActiveRun later = ServicesTestKit.PlayedRun(Seed, 8);

            _repository.Save(later, RunContent.Standard, MetaTestKit.Day1);
            RunResumeResult result = _repository.TryResume(RunContent.Standard);

            Assert.That(result.Run!.Engine.Log.Count, Is.EqualTo(later.Engine.Log.Count));
        }

        [Test]
        public void TryResume_RunThatEnded_StillResumesSoTheCallerCanClose()
        {
            ActiveRun run = ServicesTestKit.PlayedRun(Seed, 10_000);
            Assume.That(run.Engine.State.Phase, Is.EqualTo(QuestPhase.RunEnded));

            _repository.Save(run, RunContent.Standard, MetaTestKit.Day1);
            RunResumeResult result = _repository.TryResume(RunContent.Standard);

            Assert.That(result.Status, Is.EqualTo(RunResumeStatus.Resumed));
            Assert.That(result.Run!.Engine.State.Phase, Is.EqualTo(QuestPhase.RunEnded));
        }

        [Test]
        public void TryResume_UnreadableActionLine_DiscardedAndCleared()
        {
            RunSave save = RunSaves.Capture(ServicesTestKit.PlayedRun(Seed, 3), RunContent.Standard, MetaTestKit.Day1);
            save.Actions = new[] { "bogus" };
            _slot.Write(save);

            RunResumeResult result = _repository.TryResume(RunContent.Standard);

            Assert.That(result.Status, Is.EqualTo(RunResumeStatus.Discarded));
            Assert.That(result.Detail, Is.Not.Empty);
            Assert.That(_slot.Read().Status, Is.EqualTo(SlotReadStatus.Missing), "the unusable save is gone");
            Assert.That(File.Exists(Path.Combine(_directory, "run.corrupt.json")), Is.True, "but kept aside");
        }

        [Test]
        public void TryResume_ActionTheEngineRejects_Discarded()
        {
            RunSave save = RunSaves.Capture(ServicesTestKit.PlayedRun(Seed, 3), RunContent.Standard, MetaTestKit.Day1);
            save.Actions = new[] { "continue" };
            _slot.Write(save);

            RunResumeResult result = _repository.TryResume(RunContent.Standard);

            Assert.That(result.Status, Is.EqualTo(RunResumeStatus.Discarded));
            Assert.That(_slot.Read().Status, Is.EqualTo(SlotReadStatus.Missing));
        }

        [Test]
        public void TryResume_RulesVersionMismatch_DiscardedWithTheReason()
        {
            RunSave save = RunSaves.Capture(ServicesTestKit.PlayedRun(Seed, 3), RunContent.Standard, MetaTestKit.Day1);
            save.RulesVersion += 1;
            _slot.Write(save);

            RunResumeResult result = _repository.TryResume(RunContent.Standard);

            Assert.That(result.Status, Is.EqualTo(RunResumeStatus.Discarded));
            Assert.That(result.Detail, Does.Contain("rules version"));
        }

        [Test]
        public void TryResume_CorruptFile_Discarded()
        {
            File.WriteAllText(Path.Combine(_directory, "run.json"), "garbage");

            RunResumeResult result = _repository.TryResume(RunContent.Standard);

            Assert.That(result.Status, Is.EqualTo(RunResumeStatus.Discarded));
            Assert.That(result.Detail, Does.Contain("current:"));
            Assert.That(_slot.Read().Status, Is.EqualTo(SlotReadStatus.Missing));
        }

        [Test]
        public void Clear_ThenTryResume_NothingSaved()
        {
            _repository.Save(ServicesTestKit.PlayedRun(Seed, 3), RunContent.Standard, MetaTestKit.Day1);

            _repository.Clear();

            Assert.That(_repository.TryResume(RunContent.Standard).Status, Is.EqualTo(RunResumeStatus.NothingSaved));
        }

        [Test]
        public void Ctor_NullSlot_Throws()
        {
            Assert.That(() => new RunRepository(null!), Throws.ArgumentNullException);
        }
    }
}
