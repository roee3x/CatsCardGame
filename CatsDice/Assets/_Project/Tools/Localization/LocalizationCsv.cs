using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.Localization;
using UnityEditor.Localization.Plugins.CSV;
using UnityEngine.Localization;
using UnityEngine.Localization.Tables;

namespace CatsDice.Tools.Localization
{
    /// <summary>
    /// The translator's round trip. Export writes one CSV per collection with the columns <c>Key, Id, Shared Comments</c>
    /// and one column per locale, named by its code. Import reads the same files back: a file whose content equals a fresh
    /// export is skipped, so an unchanged import writes nothing; a column whose header is a locale code the project does
    /// not have yet creates that locale and its tables, so a language is added by filling a spreadsheet column.
    /// </summary>
    public static class LocalizationCsv
    {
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
                File.WriteAllText(path, Export(collection, CsvHeader.Standard(LocaleCodes(collection))), new UTF8Encoding(true));
                written.Add(path);
            }

            return written;
        }

        /// <summary>Reads every <c>*.csv</c> in a folder into the collection of the same name.</summary>
        /// <param name="directory">The folder the export wrote to.</param>
        /// <returns>The files read and the subset that changed the tables.</returns>
        /// <exception cref="InvalidOperationException">A file names a collection that does not exist.</exception>
        /// <exception cref="FormatException">A header is neither a fixed column nor a known locale code.</exception>
        public static CsvImportResult ImportAll(string directory)
        {
            var files = new List<string>();
            var changed = new List<string>();
            bool createdAssets = false;
            foreach (string path in Directory.GetFiles(directory, "*.csv").OrderBy(p => p, StringComparer.Ordinal))
            {
                string name = Path.GetFileNameWithoutExtension(path);
                StringTableCollection collection = LocalizationEditorSettings.GetStringTableCollection(name)
                    ?? throw new InvalidOperationException($"'{path}' has no string table collection named '{name}'.");

                CsvHeader header = ReadHeader(path);
                foreach (string code in header.LocaleCodes)
                {
                    createdAssets |= EnsureLocaleTable(collection, code);
                }

                files.Add(path);
                string content = File.ReadAllText(path, Encoding.UTF8);
                if (SameText(content, Export(collection, header)))
                {
                    continue;
                }

                using (var reader = new StringReader(content))
                {
                    Csv.ImportInto(reader, collection, header.Columns());
                }

                changed.Add(path);
            }

            if (createdAssets)
            {
                AssetDatabase.SaveAssets();
            }

            return new CsvImportResult(files, changed);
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

        /// <summary>Reads the header row of a CSV.</summary>
        /// <param name="path">The CSV file.</param>
        /// <returns>The header.</returns>
        /// <exception cref="FormatException">The file has no header, or a column is neither a fixed column nor a known locale code.</exception>
        public static CsvHeader ReadHeader(string path)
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

            try
            {
                return CsvHeader.Parse(header!);
            }
            catch (FormatException ex)
            {
                throw new FormatException($"'{path}': {ex.Message}", ex);
            }
        }

        /// <summary>Reads the header of a CSV and returns the locale columns it holds, in file order.</summary>
        /// <param name="path">The CSV file.</param>
        /// <returns>The locale codes.</returns>
        /// <exception cref="FormatException">The file has no header, or a column is neither a fixed column nor a known locale code.</exception>
        public static IReadOnlyList<string> ReadLocaleCodes(string path) => ReadHeader(path).LocaleCodes;

        #endregion

        #region Private Methods

        private static IEnumerable<StringTableCollection> Collections() =>
            LocalizationEditorSettings.GetStringTableCollections().OrderBy(collection => collection.TableCollectionName, StringComparer.Ordinal);

        private static string Export(StringTableCollection collection, CsvHeader header)
        {
            using (var writer = new StringWriter())
            {
                Csv.Export(writer, collection, header.Columns());
                return writer.ToString();
            }
        }

        /// <summary>Makes sure the locale and its table in the collection exist.</summary>
        /// <returns>True when something had to be created.</returns>
        private static bool EnsureLocaleTable(StringTableCollection collection, string code)
        {
            var identifier = new LocaleIdentifier(code);
            bool existed = LocalizationEditorSettings.GetLocales().Any(locale => locale.Identifier == identifier) && collection.GetTable(identifier) != null;
            Locale locale = LocalizationBootstrap.EnsureLocale(code);
            LocalizationBootstrap.EnsureTable(collection, locale.Identifier);
            return !existed;
        }

        /// <summary>Compares two CSV texts ignoring line endings and trailing whitespace, so a re-saved but unchanged file still counts as unchanged.</summary>
        private static bool SameText(string left, string right) => Normalize(left) == Normalize(right);

        private static string Normalize(string text) => text.Replace("\r\n", "\n").TrimEnd();

        #endregion
    }
}
