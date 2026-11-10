using System.Collections.Generic;
using CatsDice.Tools.Content;
using CatsDice.Tools.Localization;
using UnityEditor;
using UnityEngine;

namespace CatsDice.Tools
{
    /// <summary>The <c>CatsDice</c> menu. Every item is one call into a static tool, so the same work runs from the Pipeline.</summary>
    public static class CatsDiceMenu
    {
        /// <summary>Generates or updates the standard content and the English tables.</summary>
        [MenuItem("CatsDice/Content/Generate Standard Content")]
        public static void GenerateStandardContent() => Debug.Log(ContentBootstrap.Run());

        /// <summary>Validates the content catalog and the tables.</summary>
        [MenuItem("CatsDice/Content/Validate")]
        public static void ValidateContent()
        {
            IReadOnlyList<string> problems = ContentValidator.ValidateProject();
            if (problems.Count == 0)
            {
                Debug.Log("CatsDice content is valid.");
                return;
            }

            Debug.LogError($"CatsDice content has {problems.Count} problem(s):\n" + string.Join("\n", problems));
        }

        /// <summary>Exports every string table to the repo's localization folder.</summary>
        [MenuItem("CatsDice/Localization/Export CSV")]
        public static void ExportCsv()
        {
            IReadOnlyList<string> files = LocalizationCsv.ExportAll(ContentPaths.CsvDirectory);
            Debug.Log($"Exported {files.Count} CSV file(s) to {ContentPaths.CsvDirectory}.");
        }

        /// <summary>Imports every CSV from the repo's localization folder.</summary>
        [MenuItem("CatsDice/Localization/Import CSV")]
        public static void ImportCsv()
        {
            CsvImportResult result = LocalizationCsv.ImportAll(ContentPaths.CsvDirectory);
            Debug.Log($"Read {result.Files.Count} CSV file(s) from {ContentPaths.CsvDirectory}; {result.Changed.Count} differed from the tables and were imported.");
        }
    }
}
