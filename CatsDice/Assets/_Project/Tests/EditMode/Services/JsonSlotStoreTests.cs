using System;
using System.IO;
using CatsDice.Services.Abstractions;
using CatsDice.Services.Local;
using CatsDice.Services.Save;
using CatsDice.Tests.EditMode.Support;
using NUnit.Framework;

namespace CatsDice.Tests.EditMode.Services
{
    /// <summary>A slot keeps the current and the last good file, and a damaged current file falls back to the backup.</summary>
    public sealed class JsonSlotStoreTests
    {
        private const string Slot = "slot";

        private string _directory = string.Empty;
        private JsonSlotStore<IdentitySave> _store = null!;

        [SetUp]
        public void SetUp()
        {
            _directory = ServicesTestKit.ScratchDirectory();
            _store = new JsonSlotStore<IdentitySave>(_directory, Slot);
        }

        [TearDown]
        public void TearDown() => ServicesTestKit.DeleteDirectory(_directory);

        [Test]
        public void Read_NothingWritten_Missing()
        {
            SlotReadResult<IdentitySave> read = _store.Read();

            Assert.That(read.Status, Is.EqualTo(SlotReadStatus.Missing));
            Assert.That(read.HasValue, Is.False);
            Assert.That(_store.ReadBackup().Status, Is.EqualTo(SlotReadStatus.Missing));
        }

        [Test]
        public void Write_ThenRead_LoadedWithTheValue()
        {
            _store.Write(new IdentitySave { Id = "first" });

            SlotReadResult<IdentitySave> read = _store.Read();

            Assert.That(read.Status, Is.EqualTo(SlotReadStatus.Loaded));
            Assert.That(read.Value!.Id, Is.EqualTo("first"));
            Assert.That(File.Exists(Current), Is.True);
            Assert.That(_store.ReadBackup().Value!.Id, Is.EqualTo("first"), "the first write seeds the backup");
            Assert.That(File.Exists(Temp), Is.False, "the temporary file is renamed away");
        }

        [Test]
        public void Write_Twice_KeepsThePreviousAsBackup()
        {
            _store.Write(new IdentitySave { Id = "first" });
            _store.Write(new IdentitySave { Id = "second" });

            Assert.That(_store.Read().Value!.Id, Is.EqualTo("second"));
            Assert.That(_store.ReadBackup().Status, Is.EqualTo(SlotReadStatus.Loaded));
            Assert.That(_store.ReadBackup().Value!.Id, Is.EqualTo("first"));
        }

        [Test]
        public void Read_CurrentTruncated_RecoversFromBackupAndKeepsACorruptCopy()
        {
            _store.Write(new IdentitySave { Id = "first" });
            _store.Write(new IdentitySave { Id = "second" });
            string content = File.ReadAllText(Current);
            File.WriteAllText(Current, content.Substring(0, content.Length / 2));

            SlotReadResult<IdentitySave> read = _store.Read();

            Assert.That(read.Status, Is.EqualTo(SlotReadStatus.RecoveredFromBackup));
            Assert.That(read.Value!.Id, Is.EqualTo("first"));
            Assert.That(File.Exists(Corrupt), Is.True);
        }

        [Test]
        public void Read_CurrentMissingAfterACrash_RecoversFromBackup()
        {
            _store.Write(new IdentitySave { Id = "first" });
            _store.Write(new IdentitySave { Id = "second" });
            File.Delete(Current);

            SlotReadResult<IdentitySave> read = _store.Read();

            Assert.That(read.Status, Is.EqualTo(SlotReadStatus.RecoveredFromBackup));
            Assert.That(read.Value!.Id, Is.EqualTo("first"));
        }

        [Test]
        public void Read_GarbageWithoutBackup_CorruptWithDetail()
        {
            File.WriteAllText(Current, "not a save at all");

            SlotReadResult<IdentitySave> read = _store.Read();

            Assert.That(read.Status, Is.EqualTo(SlotReadStatus.Corrupt));
            Assert.That(read.HasValue, Is.False);
            Assert.That(read.Detail, Does.Contain("current:").And.Contain("backup: missing"));
            Assert.That(File.Exists(Corrupt), Is.True);
        }

        [Test]
        public void Read_BodyEdited_ChecksumCatchesIt()
        {
            _store.Write(new IdentitySave { Id = "first" });
            File.Delete(Backup);
            File.WriteAllText(Current, File.ReadAllText(Current).Replace("first", "fIrst"));

            SlotReadResult<IdentitySave> read = _store.Read();

            Assert.That(read.Status, Is.EqualTo(SlotReadStatus.Corrupt));
            Assert.That(read.Detail, Does.Contain("checksum"));
        }

        [Test]
        public void Read_BothFilesDamaged_CorruptNamesBoth()
        {
            _store.Write(new IdentitySave { Id = "first" });
            _store.Write(new IdentitySave { Id = "second" });
            File.WriteAllText(Current, "x");
            File.WriteAllText(Backup, "y");

            SlotReadResult<IdentitySave> read = _store.Read();

            Assert.That(read.Status, Is.EqualTo(SlotReadStatus.Corrupt));
            Assert.That(read.Detail, Does.Contain("current: no header line").And.Contain("backup: no header line"));
            Assert.That(File.Exists(Corrupt), Is.True);
            Assert.That(File.Exists(CorruptBackup), Is.True);
        }

        [Test]
        public void Write_AfterADamagedCurrent_KeepsTheLastGoodBackup()
        {
            _store.Write(new IdentitySave { Id = "first" });
            _store.Write(new IdentitySave { Id = "second" });
            File.WriteAllText(Current, "damaged");

            _store.Write(new IdentitySave { Id = "third" });

            Assert.That(_store.Read().Value!.Id, Is.EqualTo("third"));
            Assert.That(_store.ReadBackup().Value!.Id, Is.EqualTo("first"), "a damaged current never becomes the backup");
        }

        [Test]
        public void Quarantine_Backup_KeepsItsOwnCopy()
        {
            _store.Write(new IdentitySave { Id = "first" });

            _store.Quarantine(SlotCopy.Backup);

            Assert.That(File.Exists(CorruptBackup), Is.True);
            Assert.That(File.Exists(Corrupt), Is.False);
        }

        [Test]
        public void Quarantine_NothingThere_DoesNothing()
        {
            Assert.That(() => _store.Quarantine(SlotCopy.Current), Throws.Nothing);
            Assert.That(File.Exists(Corrupt), Is.False);
        }

        [Test]
        public void Clear_RemovesTheSlotButKeepsTheCorruptCopy()
        {
            _store.Write(new IdentitySave { Id = "first" });
            _store.Write(new IdentitySave { Id = "second" });
            _store.Quarantine(SlotCopy.Current);

            _store.Clear();

            Assert.That(_store.Read().Status, Is.EqualTo(SlotReadStatus.Missing));
            Assert.That(File.Exists(Current), Is.False);
            Assert.That(File.Exists(Backup), Is.False);
            Assert.That(File.Exists(Corrupt), Is.True);
        }

        [Test]
        public void Write_AfterClear_StartsOver()
        {
            _store.Write(new IdentitySave { Id = "first" });
            _store.Clear();
            _store.Write(new IdentitySave { Id = "again" });

            Assert.That(_store.Read().Value!.Id, Is.EqualTo("again"));
            Assert.That(_store.ReadBackup().Value!.Id, Is.EqualTo("again"));
        }

        [Test]
        public void Write_Null_Throws()
        {
            Assert.That(() => _store.Write(null!), Throws.ArgumentNullException);
        }

        [TestCase("")]
        [TestCase("   ")]
        [TestCase("a/b")]
        public void Ctor_BadSlotName_Throws(string slotName)
        {
            Assert.That(() => new JsonSlotStore<IdentitySave>(_directory, slotName), Throws.ArgumentException.With.Property("ParamName").EqualTo("slotName"));
        }

        [Test]
        public void Ctor_BlankDirectory_Throws()
        {
            Assert.That(() => new JsonSlotStore<IdentitySave>(" ", Slot), Throws.ArgumentException.With.Property("ParamName").EqualTo("directory"));
        }

        private string Current => Path.Combine(_directory, Slot + ".json");

        private string Backup => Path.Combine(_directory, Slot + ".last.json");

        private string Temp => Path.Combine(_directory, Slot + ".json.tmp");

        private string Corrupt => Path.Combine(_directory, Slot + ".corrupt.json");

        private string CorruptBackup => Path.Combine(_directory, Slot + ".last.corrupt.json");
    }
}
