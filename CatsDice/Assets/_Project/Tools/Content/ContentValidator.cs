using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using CatsDice.Core.Engine;
using CatsDice.Core.Rules;
using CatsDice.Core.Traits;
using CatsDice.Data;
using CatsDice.Tools.Localization;
using UnityEditor;
using UnityEditor.Localization;
using UnityEngine.Localization;
using UnityEngine.Localization.Tables;

namespace CatsDice.Tools.Content
{
    /// <summary>
    /// Checks the content the way a build would use it: the rules build and validate, every cat's traits and every
    /// plan compile against them, ids are unique, every text reference on every asset points at a key with English
    /// text, keys follow <c>area.screen.element</c>, and every key has a value in every locale.
    /// </summary>
    public static class ContentValidator
    {
        #region Fields

        private static readonly Regex s_keyPattern = new Regex("^[a-z]+(\\.[a-z0-9_]+)+$", RegexOptions.Compiled);

        #endregion

        #region Public Methods

        /// <summary>Validates the catalog at its standard path.</summary>
        /// <returns>The problems found; empty when the content is sound.</returns>
        public static IReadOnlyList<string> ValidateProject()
        {
            ContentCatalog? catalog = AssetDatabase.LoadAssetAtPath<ContentCatalog>(ContentPaths.Catalog);
            if (catalog == null)
            {
                return new[] { $"No content catalog at {ContentPaths.Catalog}. Run CatsDice > Content > Generate Standard Content." };
            }

            return Validate(catalog);
        }

        /// <summary>Validates a catalog.</summary>
        /// <param name="catalog">The catalog.</param>
        /// <returns>The problems found; empty when the content is sound.</returns>
        public static IReadOnlyList<string> Validate(IContentCatalog catalog)
        {
            if (catalog is null)
            {
                throw new ArgumentNullException(nameof(catalog));
            }

            var problems = new List<string>();
            RulesDefinition? rules = CheckRules(problems, catalog);
            if (rules != null)
            {
                CheckCatsAndPlans(problems, catalog, rules);
            }

            CheckUniqueIds(problems, catalog);
            CheckTextReferences(problems, catalog);
            CheckTables(problems);
            return problems;
        }

        #endregion

        #region Private Methods

        private static RulesDefinition? CheckRules(List<string> problems, IContentCatalog catalog)
        {
            try
            {
                return catalog.Rules;
            }
            catch (Exception ex)
            {
                problems.Add($"The rules do not build: {ex.Message}");
                return null;
            }
        }

        private static void CheckCatsAndPlans(List<string> problems, IContentCatalog catalog, RulesDefinition rules)
        {
            QuickPlanDefinition[] plans = catalog.Plans.Select(plan => plan.ToDefinition()).ToArray();
            foreach (CatAsset cat in catalog.Cats)
            {
                try
                {
                    CatDefinition definition = cat.ToDefinition();
                    TraitPipeline.Default.Build(rules, definition);
                    new RunSetup(rules, definition, 1UL) { Plans = plans }.Validate();
                }
                catch (Exception ex)
                {
                    problems.Add($"Cat '{cat.Id}' does not play on these rules: {ex.Message}");
                }
            }
        }

        private static void CheckUniqueIds(List<string> problems, IContentCatalog catalog)
        {
            RulesAsset rules = catalog.RulesAsset;
            Duplicates(problems, "Deed", rules.Deeds);
            Duplicates(problems, "Art", rules.Arts);
            Duplicates(problems, "rank", rules.Ranks);
            Duplicates(problems, "hazard", rules.LifeLossHazards);
            Duplicates(problems, "cat", catalog.Cats);
            Duplicates(problems, "plan", catalog.Plans);
        }

        private static void Duplicates(List<string> problems, string kind, IEnumerable<ContentAsset> assets)
        {
            foreach (string id in assets.GroupBy(asset => asset.Id).Where(group => group.Count() > 1).Select(group => group.Key))
            {
                problems.Add($"{kind} id '{id}' is used by more than one asset.");
            }
        }

        private static void CheckTextReferences(List<string> problems, IContentCatalog catalog)
        {
            RulesAsset rules = catalog.RulesAsset;
            foreach (ContentAsset asset in rules.Deeds.Concat<ContentAsset>(rules.Arts).Concat(rules.Ranks).Concat(rules.LifeLossHazards).Concat(catalog.Cats).Concat(catalog.Plans))
            {
                CheckReference(problems, asset, "DisplayName", asset.DisplayName);
                CheckReference(problems, asset, "Description", asset.Description);
            }

            foreach (HazardAsset hazard in rules.LifeLossHazards)
            {
                CheckReference(problems, hazard, "CodexTitle", hazard.CodexTitle);
                CheckReference(problems, hazard, "CodexTale", hazard.CodexTale);
            }

            foreach (CatAsset cat in catalog.Cats)
            {
                CheckReference(problems, cat, "Title", cat.Title);
                CheckReference(problems, cat, "TraitSummary", cat.TraitSummary);
            }
        }

        private static void CheckReference(List<string> problems, ContentAsset owner, string field, LocalizedString reference)
        {
            string where = $"{owner.GetType().Name} '{owner.Id}'.{field}";
            if (reference.IsEmpty)
            {
                problems.Add($"{where} has no table entry.");
                return;
            }

            StringTableCollection? collection = LocalizationEditorSettings.GetStringTableCollection(reference.TableReference);
            if (collection == null)
            {
                problems.Add($"{where}: table '{reference.TableReference}' does not exist.");
                return;
            }

            SharedTableData.SharedTableEntry? shared = collection.SharedData.GetEntryFromReference(reference.TableEntryReference);
            if (shared == null)
            {
                problems.Add($"{where}: key '{reference.TableEntryReference}' is not in table '{collection.TableCollectionName}'.");
                return;
            }

            StringTable? source = collection.GetTable(new LocaleIdentifier(LocalizationBootstrap.SourceLocaleCode)) as StringTable;
            StringTableEntry? value = source?.GetEntry(shared.Key);
            if (value == null || string.IsNullOrWhiteSpace(value.Value))
            {
                problems.Add($"{where}: '{shared.Key}' has no English text.");
            }
        }

        private static void CheckTables(List<string> problems)
        {
            IReadOnlyCollection<StringTableCollection> collections = LocalizationEditorSettings.GetStringTableCollections();
            if (collections.Count == 0)
            {
                problems.Add("No string table collections exist. Run CatsDice > Content > Generate Standard Content.");
                return;
            }

            foreach (StringTableCollection collection in collections)
            {
                string name = collection.TableCollectionName;
                foreach (SharedTableData.SharedTableEntry shared in collection.SharedData.Entries)
                {
                    if (!s_keyPattern.IsMatch(shared.Key) || !shared.Key.StartsWith(name + ".", StringComparison.Ordinal))
                    {
                        problems.Add($"Key '{shared.Key}' in table '{name}' does not follow '{name}.screen.element'.");
                    }

                    foreach (StringTable table in collection.StringTables)
                    {
                        StringTableEntry? value = table.GetEntry(shared.Key);
                        if (value == null || string.IsNullOrWhiteSpace(value.Value))
                        {
                            problems.Add($"'{shared.Key}' has no text in locale '{table.LocaleIdentifier.Code}'.");
                        }
                    }
                }
            }

            if (LocalizationEditorSettings.GetPseudoLocales().Count == 0)
            {
                problems.Add("No pseudo-locale is registered; development builds cannot flag hardcoded text.");
            }
        }

        #endregion
    }
}
