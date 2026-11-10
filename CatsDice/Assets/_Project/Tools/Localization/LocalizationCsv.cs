using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.Localization;
using UnityEditor.Localization.Plugins.CSV;
using UnityEditor.Localization.Plugins.CSV.Columns;
using UnityEngine.Localization;

namespace CatsDice.Tools.Localization
{
    /// <summary>
    /// The translator's round trip. Export writes one CSV per collection with the columns <c>Key, Id, Shared Comments</c>
    /// and one column per locale, named by its code. Import reads the same files back; a column whose header is a locale
    /// code the project does not have yet creates that locale and its tables, so a language is added by filling a
    /// spreadsheet column and importing.
    /// </summary>
    public static class LocalizationCsv
    {
        #region Fields

        private static readonly Regex s_localeCode = new Regex("^[A-Za-z]{2,3}(-[A-Za-z0-9]{2,8})*$", RegexOptions.Compiled);
        private static readonly string[] s_fixedHeaders = { "Key", "Id", "Shared Comments" };

        #endregion

        #region Public Methods

        /// <summary>Writes every collection to <c>&lt;directory&gt;/&lt;collection&gt;.csv</c>, UTF-8 with a BOM so Excel opens it cleanly.</summary>
        /// <param name="directory">The folder; created when missing.</param>
        /// <returns>The files written.</returns>
        public static IReadOnlyList<string> ExportAll(string directory)
        {
            Directory.CreateDirectory(directory);
            var written = new List<string>();
            foreach (StringTableCollection collection in Collections())
            {
                string path = Path.Combine(directory, collection.TableCollectionName + ".csv");
                using (var writer = new StreamWriter(path, false, new UTF8Encoding(true)))
                {
                    Csv.Export(writer, collection, Columns(LocaleCodes(collection)));
                }

                written.Add(path);
            }

            return written;
        }

        /// <summary>Reads every <c>*.csv</c> in a folder into the collection of the same name.</summary>
        /// <param name="directory">The folder the export wrote to.</param>
        /// <returns>The files imported.</returns>
        /// <exception cref="InvalidOperationException">A file names a collection that does not exist.</exception>
        /// <exception cref="FormatException">A header is neither a fixed column nor a locale code.</exception>
        public static IReadOnlyList<string> ImportAll(string directory)
        {
            var imported = new List<string>();
            foreach (string path in Directory.GetFiles(directory, "*.csv").OrderBy(p => p, StringComparer.Ordinal))
            {
                string name = Path.GetFileNameWithoutExtension(path);
                StringTableCollection collection = LocalizationEditorSettings.GetStringTableCollection(name)
                    ?? throw new InvalidOperationException($"'{path}' has no string table collection named '{name}'.");

                IReadOnlyList<string> codes = ReadLocaleCodes(path);
                foreach (string code in codes)
                {
                    Locale locale = LocalizationBootstrap.EnsureLocale(code);
                    LocalizationBootstrap.EnsureTable(collection, locale.Identifier);
                }

                using (var reader = new StreamReader(path, Encoding.UTF8, true))
                {
                    Csv.ImportInto(reader, collection, Columns(codes));
                }

                LocalizationBootstrap.MarkChanged(collection);
                imported.Add(path);
            }

            AssetDatabase.SaveAssets();
            return imported;
        }

        /// <summary>The locale codes of a collection's tables: the source locale first, then the rest in code order.</summary>
        /// <param name="collection">The collection.</param>
        /// <returns>The codes.</returns>
        public static IReadOnlyList<string> LocaleCodes(StringTableCollection collection) => collection.StringTables
            .Select(table => table.LocaleIdentifier.Code)
            .Distinct()
            .OrderBy(code => code == LocalizationBootstrap.SourceLocaleCode ? 0 : 1)
            .ThenBy(code => code, StringComparer.Ordinal)
            .ToList();

        /// <summary>Reads the header of a CSV and returns the locale columns it holds, in file order.</summary>
        /// <param name="path">The CSV file.</param>
        /// <returns>The locale codes.</returns>
        /// <exception cref="FormatException">A header is neither a fixed column nor a locale code.</exception>
        public static IReadOnlyList<string> ReadLocaleCodes(string path)
        {
            string? header;
            using (var reader = new StreamReader(path, Encoding.UTF8, true))
            {
                header = reader.ReadLine();
            }

            if (string.IsNullOrWhiteSpace(header))
            {
                throw new FormatException($"'{path}' has no header row.");
            }

            var codes = new List<string>();
            foreach (string raw in header.Split(','))
            {
                string column = raw.Trim().Trim('"');
                if (s_fixedHeaders.Contains(column))
                {
                    continue;
                }

                if (!s_localeCode.IsMatch(column))
                {
                    throw new FormatException($"'{path}': column '{column}' is neither Key, Id, Shared Comments nor a locale code such as fr or pt-BR.");
                }

                codes.Add(column);
            }

            return codes;
        }

        #endregion

        #region Private Methods

        private static IEnumerable<StringTableCollection> Collections() =>
            LocalizationEditorSettings.GetStringTableCollections().OrderBy(collection => collection.TableCollectionName, StringComparer.Ordinal);

        private static List<CsvColumns> Columns(IEnumerable<string> codes)
        {
            var columns = new List<CsvColumns> { new KeyIdColumns { IncludeId = true, IncludeSharedComments = true } };
            foreach (string code in codes)
            {
                columns.Add(new LocaleColumns { LocaleIdentifier = new LocaleIdentifier(code), FieldName = code, IncludeComments = false });
            }

            return columns;
        }

        #endregion
    }
}
