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
    /// A current file that fails its checksum is kept aside as <c>&lt;name&gt;.corrupt.json</c> for support.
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

        #endregion

        #region Fields

        private readonly string _directory;
        private readonly string _current;
        private readonly string _backup;
        private readonly string _temp;
        private readonly string _corrupt;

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
            _corrupt = Path.Combine(directory, slotName + CorruptSuffix);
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

            if (TryRead(_current, out T? value, out string currentDetail))
            {
                return SlotReadResult<T>.Loaded(value!);
            }

            Quarantine();
            return TryRead(_backup, out value, out string backupDetail)
                ? SlotReadResult<T>.Recovered(value!)
                : SlotReadResult<T>.Corrupt($"current: {currentDetail}; backup: {backupDetail}");
        }

        /// <inheritdoc />
        public SlotReadResult<T> ReadBackup()
        {
            if (!File.Exists(_backup))
            {
                return SlotReadResult<T>.Missing;
            }

            return TryRead(_backup, out T? value, out string detail) ? SlotReadResult<T>.Loaded(value!) : SlotReadResult<T>.Corrupt("backup: " + detail);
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
            if (File.Exists(_current))
            {
                File.Delete(_backup);
                File.Move(_current, _backup);
            }

            File.Move(_temp, _current);
        }

        /// <inheritdoc />
        public void Clear()
        {
            File.Delete(_temp);
            File.Delete(_current);
            File.Delete(_backup);
        }

        /// <inheritdoc />
        public void Quarantine()
        {
            if (File.Exists(_current))
            {
                File.Copy(_current, _corrupt, true);
            }
        }

        #endregion

        #region Private Methods

        /// <summary>Reads and checks one file. The detail says why when it cannot be used.</summary>
        private static bool TryRead(string path, out T? value, out string detail)
        {
            value = null;
            if (!File.Exists(path))
            {
                detail = "missing";
                return false;
            }

            string content;
            try
            {
                content = File.ReadAllText(path);
            }
            catch (IOException ex)
            {
                detail = Unreadable(ex);
                return false;
            }
            catch (UnauthorizedAccessException ex)
            {
                detail = Unreadable(ex);
                return false;
            }

            if (!SaveFile.TryDecode(content, out string json, out detail))
            {
                return false;
            }

            try
            {
                value = JsonUtility.FromJson<T>(json);
            }
            catch (ArgumentException ex)
            {
                detail = "not JSON: " + ex.Message;
                return false;
            }

            if (value is null)
            {
                detail = "empty JSON";
                return false;
            }

            detail = string.Empty;
            return true;
        }

        private static string Unreadable(Exception ex) => "unreadable: " + ex.Message;

        #endregion
    }
}
