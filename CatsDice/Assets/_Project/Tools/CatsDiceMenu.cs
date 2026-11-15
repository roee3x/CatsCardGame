using System.Collections.Generic;
using CatsDice.Tools.Art;
using CatsDice.Tools.Balance;
using CatsDice.Tools.Content;
using CatsDice.Tools.Localization;
using UnityEditor;
using UnityEngine;

namespace CatsDice.Tools
{
    /// <summary>The CatsDice menu: content and pixel art generation, validation, localization round trips and the balance report.</summary>
    public static class CatsDiceMenu
    {
        /// <summary>Writes the standard content assets and text tables from Core.</summary>
        [MenuItem("CatsDice/Content/Generate Standard Content")]
        public static void GenerateStandardContent() => Debug.Log(ContentBootstrap.Run());

        /// <summary>Checks every content asset and text table and lists every problem at once.</summary>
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

        /// <summary>Exports every text table to CSV, one file per table, one column per locale.</summary>
        [MenuItem("CatsDice/Localization/Export CSV")]
        public static void ExportCsv()
        {
            IReadOnlyList<string> files = LocalizationCsv.ExportAll(ContentPaths.CsvDirectory);
            Debug.Log($"Exported {files.Count} CSV file(s) to {ContentPaths.CsvDirectory}.");
        }

        /// <summary>Imports the CSV files back into the tables, adding any new locale column as a locale.</summary>
        [MenuItem("CatsDice/Localization/Import CSV")]
        public static void ImportCsv()
        {
            CsvImportResult result = LocalizationCsv.ImportAll(ContentPaths.CsvDirectory);
            Debug.Log($"Read {result.Files.Count} CSV file(s) from {ContentPaths.CsvDirectory}; {result.Changed.Count} differed from the tables and were imported.");
        }

        /// <summary>Writes every sprite as a PNG with pixel-art import settings.</summary>
        [MenuItem("CatsDice/Art/Generate Pixel Art")]
        public static void GeneratePixelArt() => Debug.Log(ArtBootstrap.Run());

        /// <summary>Plays every standard strategy through the engine and logs the comparison as Markdown.</summary>
        [MenuItem("CatsDice/Balance/Log Report")]
        public static void LogBalanceReport() => Debug.Log(BalanceReportTool.Markdown());
    }
}
