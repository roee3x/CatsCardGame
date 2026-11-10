using System;

namespace CatsDice.Meta.Save
{
    /// <summary>
    /// A run in progress as saved: its setup, what it counts for, and the encoded action log. Restoring replays the log
    /// through the engine, so the saved state can never disagree with the rules. Pure data for the serializer.
    /// </summary>
    [Serializable]
    public sealed class RunSave
    {
        /// <summary>The rules version the run was recorded under; it only restores under the same one.</summary>
        public int RulesVersion;

        /// <summary>The cat id.</summary>
        public string Cat = string.Empty;

        /// <summary>The seed the dice were drawn from.</summary>
        public ulong Seed;

        /// <summary>The engine options the run was started with.</summary>
        public RunOptionsSave Options = new RunOptionsSave();

        /// <summary>The UTC day of the Quest of the Day this run is the ranked attempt of, as a round-trip ("o") timestamp; empty for practice.</summary>
        public string DailyDay = string.Empty;

        /// <summary>The accepted actions, oldest first, as the action codec writes them.</summary>
        public string[] Actions = Array.Empty<string>();

        /// <summary>When the save was written, as a round-trip ("o") UTC timestamp.</summary>
        public string SavedUtc = string.Empty;
    }
}
