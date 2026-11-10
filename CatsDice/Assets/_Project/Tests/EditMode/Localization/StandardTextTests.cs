using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using CatsDice.Data.Localization;
using CatsDice.Tools.Localization;
using NUnit.Framework;
using UnityEditor.Localization;
using UnityEngine.Localization;
using UnityEngine.Localization.Tables;

namespace CatsDice.Tests.EditMode.Localization
{
    /// <summary>The English source text is well formed, and the generated tables carry all of it.</summary>
    public sealed class StandardTextTests
    {
        private const string KeyPattern = @"^[a-z]+(\.[a-z0-9_]+)+$";

        [Test]
        public void EveryTable_HasEntries_WithUniqueWellFormedKeys()
        {
            Assert.That(StandardText.Tables.Keys, Is.EquivalentTo(TextTables.All));
            foreach (string table in TextTables.All)
            {
                IReadOnlyList<TextEntry> entries = StandardText.Tables[table];
                Assert.That(entries.Count, Is.GreaterThan(0), table);

                string[] keys = entries.Select(entry => entry.Key).ToArray();
                Assert.That(keys.Distinct().Count(), Is.EqualTo(keys.Length), $"duplicate keys in {table}: {string.Join(", ", keys.GroupBy(k => k).Where(g => g.Count() > 1).Select(g => g.Key))}");

                foreach (TextEntry entry in entries)
                {
                    Assert.That(entry.Key, Does.Match(KeyPattern), entry.Key);
                    Assert.That(entry.Table, Is.EqualTo(table), entry.Key);
                }
            }
        }

        [Test]
        public void EveryEntry_HasBalancedSmartStringBraces()
        {
            foreach (TextEntry entry in StandardText.Tables.Values.SelectMany(entries => entries))
            {
                int open = entry.Value.Count(c => c == '{');
                int close = entry.Value.Count(c => c == '}');
                Assert.That(open, Is.EqualTo(close), $"{entry.Key}: {entry.Value}");
                Assert.That(entry.IsSmart, Is.EqualTo(open > 0), entry.Key);
            }
        }

        [Test]
        public void EveryEntry_AvoidsCasinoAndDeathVocabulary()
        {
            var banned = new Regex("\\b(bet|bets|wager|casino|gamble|gambling|odds|jackpot|die|died|death|kill|blood|money|cash|dollar)\\b", RegexOptions.IgnoreCase);

            foreach (TextEntry entry in StandardText.Tables.Values.SelectMany(entries => entries))
            {
                Assert.That(banned.IsMatch(entry.Value), Is.False, $"{entry.Key}: {entry.Value}");
            }
        }

        [Test]
        public void GeneratedTables_ContainEveryStandardKey_WithEnglishText()
        {
            foreach (string table in TextTables.All)
            {
                StringTableCollection? collection = LocalizationEditorSettings.GetStringTableCollection(table);
                Assume.That(collection, Is.Not.Null, $"table '{table}' missing; run CatsDice > Content > Generate Standard Content.");

                var english = collection!.GetTable(new LocaleIdentifier(LocalizationBootstrap.SourceLocaleCode)) as StringTable;
                Assert.That(english, Is.Not.Null, table);

                foreach (TextEntry entry in StandardText.Tables[table])
                {
                    StringTableEntry? value = english!.GetEntry(entry.Key);
                    Assert.That(value, Is.Not.Null, entry.Key);
                    Assert.That(value!.Value, Is.Not.Empty, entry.Key);
                    Assert.That(value.IsSmart, Is.EqualTo(entry.IsSmart), entry.Key);
                }
            }
        }
    }
}
