using System;
using System.IO;
using CatsDice.Services.Abstractions;
using UnityEngine;

namespace CatsDice.Services.Save
{
    /// <summary>
    /// A slot as two files in a directory: <c>&lt;name&gt;.json</c> (current) and <c>&lt;name&gt;.last.json</c> (last good),
    /// each a checksummed header plus the JSON the Unity serializer writes. A write lands in a temporary file first and
    /// only renames change the slot, so a kill mid-save leaves the old copy or the new one readable, never half of one.
    /// The first write also seeds the backup, so a slot written once still has two copies, and a current file that
    /// fails its checks never becomes the backup. Damaged files are kept aside as <c>&lt;name&gt;.corrupt.json</c> and
    /// <c>&lt;name&gt;.last.corrupt.json</c> for support.
    /// </summary>
    /// <typeparam name="T">The save DTO: a serializable class with public fields.</typeparam>
    public sealed class JsonSlotStore<T> : ISaveSlot<T>
        where T : class
    {
        #region Constants

        private const string CurrentSuffix = ".json";
        private const string BackupSuffix = ".last.json";
        private const string TempSuffix = ".json.tmp";
        private const string CorruptSuffix = ".corrupt.json";
        private const string CorruptBackupSuffix = ".last.corrupt.json";

        #endregion

        #region Fields

        private readonly string _directory;
        private readonly string _current;
        private readonly string _backup;
        private readonly string _temp;
        private readonly string _corruptCurrent;
        private readonly string _corruptBackup;

        #endregion

        #region Constructors

        /// <summary>Creates a slot. Nothing is touched on disk until the first read or write.</summary>
        /// <param name="directory">The folder the files live in; created on the first write.</param>
        /// <param name="slotName">The file name stem, such as <c>profile</c>.</param>
        public JsonSlotStore(string directory, string slotName)
        {
            if (string.IsNullOrWhiteSpace(directory))
            {
                throw new ArgumentException("A slot needs a directory.", nameof(directory));
            }

            if (string.IsNullOrWhiteSpace(slotName) || slotName.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
            {
                throw new ArgumentException("A slot needs a plain file name.", nameof(slotName));
            }

            _directory = directory;
            _current = Path.Combine(directory, slotName + CurrentSuffix);
            _backup = Path.Combine(directory, slotName + BackupSuffix);
            _temp = Path.Combine(directory, slotName + TempSuffix);
            _corruptCurrent = Path.Combine(directory, slotName + CorruptSuffix);
            _corruptBackup = Path.Combine(directory, slotName + CorruptBackupSuffix);
        }

        #endregion

        #region Public Methods

        /// <inheritdoc />
        public SlotReadResult<T> Read()
        {
            if (!File.Exists(_current) && !File.Exists(_backup))
            {
                return SlotReadResult<T>.Missing;
            }

            ReadFailure currentFailure = TryRead(_current, out T? value, out string currentDetail);
            if (currentFailure == ReadFailure.None)
            {
                return SlotReadResult<T>.Loaded(value!);
            }

            QuarantineIfDamaged(SlotCopy.Current, currentFailure);
            ReadFailure backupFailure = TryRead(_backup, out value, out string backupDetail);
            if (backupFailure == ReadFailure.None)
            {
                return SlotReadResult<T>.Recovered(value!);
            }

            QuarantineIfDamaged(SlotCopy.Backup, backupFailure);
            return SlotReadResult<T>.Corrupt($"current: {currentDetail}; backup: {backupDetail}");
        }

        /// <inheritdoc />
        public SlotReadResult<T> ReadBackup()
        {
            if (!File.Exists(_backup))
            {
                return SlotReadResult<T>.Missing;
            }

            return TryRead(_backup, out T? value, out string detail) == ReadFailure.None
                ? SlotReadResult<T>.Loaded(value!)
                : SlotReadResult<T>.Corrupt("backup: " + detail);
        }

        /// <inheritdoc />
        public void Write(T value)
        {
            if (value is null)
            {
                throw new ArgumentNullException(nameof(value));
            }

            Directory.CreateDirectory(_directory);
            File.WriteAllText(_temp, SaveFile.Encode(JsonUtility.ToJson(value)));
            RetireCurrent();
            File.Move(_temp, _current);
            if (!File.Exists(_backup))
            {
                File.Copy(_current, _backup);
            }
        }

        /// <inheritdoc />
        public void Clear()
        {
            File.Delete(_temp);
            File.Delete(_current);
            File.Delete(_backup);
        }

        /// <inheritdoc />
        public void Quarantine(SlotCopy copy)
        {
            string source = copy == SlotCopy.Backup ? _backup : _current;
            if (!File.Exists(source))
            {
                return;
            }

            string target = copy == SlotCopy.Backup ? _corruptBackup : _corruptCurrent;
            try
            {
                File.Copy(source, target, true);
            }
            catch (IOException ex)
            {
                WarnQuarantineFailed(source, ex);
            }
            catch (UnauthorizedAccessException ex)
            {
                WarnQuarantineFailed(source, ex);
            }
        }

        #endregion

        #region Private Methods

        /// <summary>Moves a readable current file into the backup slot; a damaged one is dropped so it never replaces the last good copy.</summary>
        private void RetireCurrent()
        {
            if (!File.Exists(_current))
            {
                return;
            }

            if (TryRead(_current, out _, out _) == ReadFailure.None)
            {
                File.Delete(_backup);
                File.Move(_current, _backup);
            }
            else
            {
                File.Delete(_current);
            }
        }

        /// <summary>Keeps a damaged file aside; a file that is merely locked or missing is left alone.</summary>
        private void QuarantineIfDamaged(SlotCopy copy, ReadFailure failure)
        {
            if (failure == ReadFailure.Damaged)
            {
                Quarantine(copy);
            }
        }

        private static void WarnQuarantineFailed(string path, Exception ex) =>
            Debug.LogWarning($"CatsDice save: could not keep a copy of '{path}' aside: {ex.Message}");

        /// <summary>Reads and checks one file. The detail says why when it cannot be used.</summary>
        private static ReadFailure TryRead(string path, out T? value, out string detail)
        {
            value = null;
            if (!File.Exists(path))
            {
                detail = "missing";
                return ReadFailure.Missing;
            }

            string content;
            try
            {
                content = File.ReadAllText(path);
            }
            catch (IOException ex)
            {
                detail = Unreadable(ex);
                return ReadFailure.Unreadable;
            }
            catch (UnauthorizedAccessException ex)
            {
                detail = Unreadable(ex);
                return ReadFailure.Unreadable;
            }

            if (!SaveFile.TryDecode(content, out string json, out detail))
            {
                return ReadFailure.Damaged;
            }

            try
            {
                value = JsonUtility.FromJson<T>(json);
            }
            catch (ArgumentException ex)
            {
                detail = "not JSON: " + ex.Message;
                return ReadFailure.Damaged;
            }

            if (value is null)
            {
                detail = "empty JSON";
                return ReadFailure.Damaged;
            }

            detail = string.Empty;
            return ReadFailure.None;
        }

        private static string Unreadable(Exception ex) => "unreadable: " + ex.Message;

        #endregion

        #region Nested Types

        /// <summary>Why a file could not be used: a damaged file is kept aside, a locked or missing one is not.</summary>
        private enum ReadFailure
        {
            None,
            Missing,
            Unreadable,
            Damaged,
        }

        #endregion
    }
}
