using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using CatsDice.Tools.Localization;
using NUnit.Framework;
using UnityEditor.Localization;
using UnityEngine.Localization.Tables;

namespace CatsDice.Tests.EditMode.Localization
{
    /// <summary>The translator's CSV round trip: export shape, header contract, and an unchanged import changing nothing.</summary>
    public sealed class CsvRoundTripTests
    {
        private string _directory = string.Empty;

        [SetUp]
        public void SetUp()
        {
            _directory = Path.Combine(Path.GetTempPath(), "catsdice-l10n-" + Guid.NewGuid().ToString("N"));
            Assume.That(LocalizationEditorSettings.GetStringTableCollections().Count, Is.GreaterThan(0), "no tables; run CatsDice > Content > Generate Standard Content.");
        }

        [TearDown]
        public void TearDown()
        {
            if (Directory.Exists(_directory))
            {
                Directory.Delete(_directory, true);
            }
        }

        [Test]
        public void Export_WritesOneFilePerTable_WithTheHeaderContract()
        {
            IReadOnlyList<string> files = LocalizationCsv.ExportAll(_directory);

            Assert.That(files.Count, Is.EqualTo(LocalizationEditorSettings.GetStringTableCollections().Count));
            foreach (string file in files)
            {
                string name = Path.GetFileNameWithoutExtension(file);
                StringTableCollection collection = LocalizationEditorSettings.GetStringTableCollection(name);
                string[] lines = File.ReadAllLines(file, Encoding.UTF8);

                Assert.That(lines[0], Does.StartWith("Key,Id,Shared Comments,en"), file);
                Assert.That(LocalizationCsv.ReadLocaleCodes(file), Is.EqualTo(LocalizationCsv.LocaleCodes(collection)), file);
                Assert.That(CountRecords(file), Is.EqualTo(collection.SharedData.Entries.Count), file);
            }
        }

        [Test]
        public void Import_OfAnUnchangedExport_WritesNothing()
        {
            string before = DumpTables();
            LocalizationCsv.ExportAll(_directory);

            CsvImportResult result = LocalizationCsv.ImportAll(_directory);

            Assert.That(result.Files.Count, Is.EqualTo(LocalizationEditorSettings.GetStringTableCollections().Count));
            Assert.That(result.Changed, Is.Empty, "a file equal to a fresh export must not be written back into the tables");
            Assert.That(DumpTables(), Is.EqualTo(before));
        }

        [Test]
        public void ReadLocaleCodes_RejectsAColumnThatIsNotALocale()
        {
            string file = WriteHeader("Key,Id,Shared Comments,en,Notes for Bob");

            Assert.That(() => LocalizationCsv.ReadLocaleCodes(file), Throws.TypeOf<FormatException>().With.Message.Contains("Notes for Bob"));
        }

        [Test]
        public void ReadLocaleCodes_RejectsAWordThatLooksLikeACodeButIsNoCulture()
        {
            string file = WriteHeader("Key,Id,Shared Comments,en,Bob");

            Assert.That(() => LocalizationCsv.ReadLocaleCodes(file), Throws.TypeOf<FormatException>().With.Message.Contains("Bob"));
        }

        [Test]
        public void ReadLocaleCodes_RejectsARepeatedLocaleColumn()
        {
            string file = WriteHeader("Key,Id,Shared Comments,en,fr,FR");

            Assert.That(() => LocalizationCsv.ReadLocaleCodes(file), Throws.TypeOf<FormatException>().With.Message.Contains("more than once"));
        }

        [Test]
        public void ReadHeader_MatchesTheFixedColumnsIgnoringCase()
        {
            string file = WriteHeader("key,ID,shared comments,en");

            CsvHeader header = LocalizationCsv.ReadHeader(file);

            Assert.That(header.LocaleCodes, Is.EqualTo(new[] { "en" }));
            Assert.That(header.KeyField, Is.EqualTo("key"));
            Assert.That(header.IdField, Is.EqualTo("ID"));
            Assert.That(header.CommentsField, Is.EqualTo("shared comments"));
        }

        [Test]
        public void ReadLocaleCodes_AcceptsRegionCodes()
        {
            string file = WriteHeader("Key,Id,Shared Comments,en,pt-BR,fr");

            Assert.That(LocalizationCsv.ReadLocaleCodes(file), Is.EqualTo(new[] { "en", "pt-BR", "fr" }));
        }

        private string WriteHeader(string header)
        {
            Directory.CreateDirectory(_directory);
            string file = Path.Combine(_directory, "ui.csv");
            File.WriteAllText(file, header + "\n", Encoding.UTF8);
            return file;
        }

        private static string DumpTables()
        {
            var text = new StringBuilder();
            foreach (StringTableCollection collection in LocalizationEditorSettings.GetStringTableCollections().OrderBy(c => c.TableCollectionName, StringComparer.Ordinal))
            {
                foreach (SharedTableData.SharedTableEntry shared in collection.SharedData.Entries.OrderBy(entry => entry.Key, StringComparer.Ordinal))
                {
                    foreach (StringTable table in collection.StringTables.OrderBy(t => t.LocaleIdentifier.Code, StringComparer.Ordinal))
                    {
                        StringTableEntry? value = table.GetEntry(shared.Key);
                        text.AppendLine($"{collection.TableCollectionName}|{shared.Key}|{table.LocaleIdentifier.Code}|{value?.Value}|{value?.IsSmart}");
                    }
                }
            }

            return text.ToString();
        }

        /// <summary>Counts CSV records after the header, honouring quoted fields that span lines.</summary>
        private static int CountRecords(string file)
        {
            string content = File.ReadAllText(file, Encoding.UTF8);
            int records = 0;
            bool quoted = false;
            bool lineHasContent = false;
            foreach (char c in content)
            {
                if (c == '"')
                {
                    quoted = !quoted;
                    lineHasContent = true;
                }
                else if (c == '\n' && !quoted)
                {
                    if (lineHasContent)
                    {
                        records++;
                    }

                    lineHasContent = false;
                }
                else if (c != '\r')
                {
                    lineHasContent = true;
                }
            }

            if (lineHasContent)
            {
                records++;
            }

            return records - 1;
        }
    }
}
