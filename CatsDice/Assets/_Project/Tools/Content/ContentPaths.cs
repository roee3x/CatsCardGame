using System.IO;
using UnityEngine;

namespace CatsDice.Tools.Content
{
    /// <summary>Where the generated content lives. The only place that spells these paths out.</summary>
    public static class ContentPaths
    {
        /// <summary>Root of all authored and generated content.</summary>
        public const string Root = "Assets/_Project/Content";

        /// <summary>The content catalog, the one asset the game loads.</summary>
        public const string Catalog = Root + "/ContentCatalog.asset";

        /// <summary>Folder of the data assets.</summary>
        public const string Data = Root + "/Data";

        /// <summary>The standard rules asset.</summary>
        public const string RulesAsset = Data + "/StandardRules.rules.asset";

        /// <summary>Folder of the Deed assets.</summary>
        public const string Deeds = Data + "/Deeds";

        /// <summary>Folder of the Art assets.</summary>
        public const string Arts = Data + "/Arts";

        /// <summary>Folder of the rank assets.</summary>
        public const string Ranks = Data + "/Ranks";

        /// <summary>Folder of the hazard assets.</summary>
        public const string Hazards = Data + "/Hazards";

        /// <summary>Folder of the room assets.</summary>
        public const string Rooms = Data + "/Rooms";

        /// <summary>Folder of the cat assets.</summary>
        public const string Cats = Data + "/Cats";

        /// <summary>Folder of the Quick Plan assets.</summary>
        public const string Plans = Data + "/Plans";

        /// <summary>Folder of the Localization settings, locales and tables.</summary>
        public const string Localization = Root + "/Localization";

        /// <summary>The Localization settings asset.</summary>
        public const string LocalizationSettings = Localization + "/LocalizationSettings.asset";

        /// <summary>Folder of the locale assets.</summary>
        public const string Locales = Localization + "/Locales";

        /// <summary>Folder of the string table collections.</summary>
        public const string Tables = Localization + "/Tables";

        /// <summary>The repo-level folder the CSV export writes to and the import reads from.</summary>
        public static string CsvDirectory => Path.GetFullPath(Path.Combine(Application.dataPath, "..", "..", "localization"));
    }
}
