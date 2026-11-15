using System;

namespace CatsDice.Meta.Save
{
    /// <summary>
    /// The whole profile as saved: a versioned, flat tree of public fields and arrays, so Unity's JSON utility can write
    /// and read it without custom converters. Only <see cref="ProfileSaves"/> and <see cref="ProfileMigrations"/> touch it.
    /// </summary>
    [Serializable]
    public sealed class ProfileSave
    {
        /// <summary>The save format version; see <see cref="Profile.ProfileModel.CurrentVersion"/>.</summary>
        public int Version;

        /// <summary>When the save was written, as a round-trip ("o") UTC timestamp.</summary>
        public string SavedUtc = string.Empty;

        /// <summary>The ledger, oldest first.</summary>
        public YarnEntrySave[] Yarn = Array.Empty<YarnEntrySave>();

        /// <summary>The Court.</summary>
        public CourtSave Court = new CourtSave();

        /// <summary>Hazard ids met, in order.</summary>
        public string[] Codex = Array.Empty<string>();

        /// <summary>The daily standing.</summary>
        public DailySave Daily = new DailySave();

        /// <summary>Room ids conquered, in order of first conquest. Since version 2.</summary>
        public string[] House = Array.Empty<string>();

        /// <summary>Purchases.</summary>
        public StoreSave Store = new StoreSave();

        /// <summary>The switches.</summary>
        public SettingsSave Settings = new SettingsSave();

        /// <summary>Lifetime counters.</summary>
        public StatsSave Stats = new StatsSave();

        /// <summary>Tutorial step ids seen, in order.</summary>
        public string[] TutorialSeen = Array.Empty<string>();
    }
}
