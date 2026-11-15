using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using CatsDice.Core.Engine;
using CatsDice.Core.Rules;
using CatsDice.Core.Traits;
using CatsDice.Data;
using CatsDice.Data.Localization;
using CatsDice.Tools.Localization;
using UnityEditor;
using UnityEditor.Localization;
using UnityEngine.Localization;
using UnityEngine.Localization.Tables;

namespace CatsDice.Tools.Content
{
    /// <summary>
    /// Checks the content the way a build would use it: every list slot is filled, the rules build and validate, every
    /// cat's traits and every plan compile against them, ids are unique, every text reference on every asset points at a
    /// key with English text, keys follow <c>table.screen.element</c>, every locale has every table with text for every
    /// key, and the Smart String flag matches the text. Problems are reported, never thrown, so one broken asset does
    /// not hide the rest.
    /// </summary>
    public static class ContentValidator
    {
        #region Fields

        private static readonly Regex s_keyPattern = new Regex("^[a-z]+(\\.[a-z0-9_]+)+$", RegexOptions.Compiled);

        /// <summary>A traitless cat, so plans are checked against the rules alone and a broken cat never blames a plan.</summary>
        private static readonly CatDefinition s_referenceCat = new CatDefinition(new CatId("validator"), Array.Empty<TraitDefinition>());

        #endregion

        #region Public Methods

        /// <summary>Validates the catalog at its standard path, rebuilding the rules from the assets as they are now.</summary>
        /// <returns>The problems found; empty when the content is sound.</returns>
        public static IReadOnlyList<string> ValidateProject()
        {
            ContentCatalog? catalog = AssetDatabase.LoadAssetAtPath<ContentCatalog>(ContentPaths.Catalog);
            if (catalog == null)
            {
                return new[] { $"No content catalog at {ContentPaths.Catalog}. Run CatsDice > Content > Generate Standard Content." };
            }

            catalog.ResetRulesCache();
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
            Gathered content = Gathered.From(problems, catalog);
            if (content.Complete)
            {
                RulesDefinition? rules = CheckRules(problems, catalog);
                if (rules != null)
                {
                    CheckCats(problems, content, rules);
                    CheckRooms(problems, rules);
                    CheckPlans(problems, content, rules);
                }
            }

            CheckUniqueIds(problems, content);
            CheckTextReferences(problems, content);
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

        private static void CheckCats(List<string> problems, Gathered content, RulesDefinition rules)
        {
            foreach (CatAsset cat in content.Cats)
            {
                try
                {
                    TraitPipeline.Default.Build(rules, cat.ToDefinition(), HouseUpgrades(rules));
                }
                catch (Exception ex)
                {
                    problems.Add($"Cat '{cat.Id}' does not play on these rules with the whole House conquered: {ex.Message}");
                }
            }
        }

        private static void CheckRooms(List<string> problems, RulesDefinition rules)
        {
            foreach (RoomDefinition room in rules.Rooms)
            {
                try
                {
                    TraitPipeline.Default.Build(rules, s_referenceCat, room);
                }
                catch (Exception ex)
                {
                    problems.Add($"Room '{room.Id}' does not play on these rules: {ex.Message}");
                }
            }

            CheckHouse(problems, rules);
        }

        /// <summary>The whole House conquered is the strongest run; the table the engine builds at run start must still build in every room.</summary>
        private static void CheckHouse(List<string> problems, RulesDefinition rules)
        {
            try
            {
                _ = new RoomRulesTable(rules, s_referenceCat, HouseUpgrades(rules));
            }
            catch (Exception ex)
            {
                problems.Add($"The House does not play on these rules with every room conquered: {ex.Message}");
            }
        }

        private static void CheckPlans(List<string> problems, Gathered content, RulesDefinition rules)
        {
            foreach (QuickPlanAsset plan in content.Plans)
            {
                try
                {
                    QuickPlanDefinition definition = plan.ToDefinition();
                    new RunSetup(rules, s_referenceCat, 1UL) { Plans = new[] { definition } }.Validate();
                }
                catch (Exception ex)
                {
                    problems.Add($"Plan '{plan.Id}' does not run on these rules: {ex.Message}");
                }
            }
        }

        private static void CheckUniqueIds(List<string> problems, Gathered content)
        {
            Duplicates(problems, "Deed", content.Deeds);
            Duplicates(problems, "Art", content.Arts);
            Duplicates(problems, "rank", content.Ranks);
            Duplicates(problems, "hazard", content.Hazards);
            Duplicates(problems, "room", content.Rooms);
            Duplicates(problems, "cat", content.Cats);
            Duplicates(problems, "plan", content.Plans);
        }

        private static void Duplicates(List<string> problems, string kind, IEnumerable<ContentAsset> assets)
        {
            foreach (string id in assets.GroupBy(asset => asset.Id).Where(group => group.Count() > 1).Select(group => group.Key))
            {
                problems.Add($"{kind} id '{id}' is used by more than one asset.");
            }
        }

        private static void CheckTextReferences(List<string> problems, Gathered content)
        {
            foreach (ContentAsset asset in content.All)
            {
                CheckReference(problems, asset, "DisplayName", asset.DisplayName);
                CheckReference(problems, asset, "Description", asset.Description);
            }

            foreach (HazardAsset hazard in content.Hazards)
            {
                CheckReference(problems, hazard, "CodexTitle", hazard.CodexTitle);
                CheckReference(problems, hazard, "CodexTale", hazard.CodexTale);
            }

            foreach (CatAsset cat in content.Cats)
            {
                CheckReference(problems, cat, "Title", cat.Title);
                CheckReference(problems, cat, "TraitSummary", cat.TraitSummary);
            }

            foreach (RoomAsset room in content.Rooms)
            {
                CheckReference(problems, room, "UpgradeName", room.UpgradeName);
                CheckReference(problems, room, "UpgradeDescription", room.UpgradeDescription);
            }
        }

        /// <summary>Every room's upgrade, as the engine folds them in for a run with the whole House conquered.</summary>
        private static TraitDefinition[] HouseUpgrades(RulesDefinition rules) => rules.Rooms.SelectMany(room => room.Upgrade).ToArray();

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
                problems.Add($"{where}: entry '{reference.TableEntryReference}' is not in table '{collection.TableCollectionName}'.");
                return;
            }

            StringTable? source = collection.GetTable(new LocaleIdentifier(LocalizationBootstrap.SourceLocaleCode)) as StringTable;
            StringTableEntry? value = source?.GetEntry(shared.Id);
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

            IReadOnlyList<Locale> locales = LocalizationEditorSettings.GetLocales();
            if (locales.All(locale => locale.Identifier.Code != LocalizationBootstrap.SourceLocaleCode))
            {
                problems.Add($"The source locale '{LocalizationBootstrap.SourceLocaleCode}' is not registered.");
            }

            foreach (StringTableCollection collection in collections)
            {
                string name = collection.TableCollectionName;
                foreach (SharedTableData.SharedTableEntry shared in collection.SharedData.Entries)
                {
                    if (!s_keyPattern.IsMatch(shared.Key) || !shared.Key.StartsWith(name + TextTables.Separator, StringComparison.Ordinal))
                    {
                        problems.Add($"Key '{shared.Key}' in table '{name}' does not follow '{name}.screen.element'.");
                    }
                }

                foreach (Locale locale in locales)
                {
                    CheckTable(problems, collection, locale.Identifier);
                }
            }

            if (LocalizationEditorSettings.GetPseudoLocales().Count == 0)
            {
                problems.Add("No pseudo-locale is registered; development builds cannot flag hardcoded text.");
            }
        }

        private static void CheckTable(List<string> problems, StringTableCollection collection, LocaleIdentifier locale)
        {
            string name = collection.TableCollectionName;
            if (!(collection.GetTable(locale) is StringTable table))
            {
                problems.Add($"Table '{name}' has no '{locale.Code}' table; import the CSV with that column or add the locale to every table.");
                return;
            }

            foreach (SharedTableData.SharedTableEntry shared in collection.SharedData.Entries)
            {
                StringTableEntry? value = table.GetEntry(shared.Id);
                if (value == null || string.IsNullOrWhiteSpace(value.Value))
                {
                    problems.Add($"'{shared.Key}' has no text in locale '{locale.Code}'.");
                }
                else if (value.IsSmart != SmartText.HasPlaceholders(value.Value))
                {
                    problems.Add($"'{shared.Key}' in locale '{locale.Code}' is marked Smart={value.IsSmart} but its text {(value.IsSmart ? "has no" : "has a")} placeholder.");
                }
            }
        }

        #endregion

        #region Nested Types

        /// <summary>The assets a catalog actually holds. Empty slots and a missing rules asset are reported here and skipped everywhere else.</summary>
        private sealed class Gathered
        {
            private Gathered(
                bool complete,
                IReadOnlyList<DeedAsset> deeds,
                IReadOnlyList<ArtAsset> arts,
                IReadOnlyList<RankAsset> ranks,
                IReadOnlyList<HazardAsset> hazards,
                IReadOnlyList<RoomAsset> rooms,
                IReadOnlyList<CatAsset> cats,
                IReadOnlyList<QuickPlanAsset> plans)
            {
                Complete = complete;
                Deeds = deeds;
                Arts = arts;
                Ranks = ranks;
                Hazards = hazards;
                Rooms = rooms;
                Cats = cats;
                Plans = plans;
            }

            /// <summary>True when the rules asset exists and no slot is empty, so the rules can be built.</summary>
            public bool Complete { get; }

            public IReadOnlyList<DeedAsset> Deeds { get; }

            public IReadOnlyList<ArtAsset> Arts { get; }

            public IReadOnlyList<RankAsset> Ranks { get; }

            public IReadOnlyList<HazardAsset> Hazards { get; }

            public IReadOnlyList<RoomAsset> Rooms { get; }

            public IReadOnlyList<CatAsset> Cats { get; }

            public IReadOnlyList<QuickPlanAsset> Plans { get; }

            public IEnumerable<ContentAsset> All => Deeds.Concat<ContentAsset>(Arts).Concat(Ranks).Concat(Hazards).Concat(Rooms).Concat(Cats).Concat(Plans);

            public static Gathered From(List<string> problems, IContentCatalog catalog)
            {
                RulesAsset? rules = TryRules(problems, catalog);
                int before = problems.Count;
                IReadOnlyList<DeedAsset> deeds = Present(problems, "Deed", rules?.Deeds);
                IReadOnlyList<ArtAsset> arts = Present(problems, "Art", rules?.Arts);
                IReadOnlyList<RankAsset> ranks = Present(problems, "rank", rules?.Ranks);
                IReadOnlyList<HazardAsset> hazards = Present(problems, "hazard", rules?.LifeLossHazards);
                IReadOnlyList<RoomAsset> rooms = Present(problems, "room", rules?.Rooms);
                IReadOnlyList<CatAsset> cats = Present(problems, "cat", catalog.Cats);
                IReadOnlyList<QuickPlanAsset> plans = Present(problems, "plan", catalog.Plans);
                return new Gathered(rules != null && problems.Count == before, deeds, arts, ranks, hazards, rooms, cats, plans);
            }

            private static RulesAsset? TryRules(List<string> problems, IContentCatalog catalog)
            {
                try
                {
                    return catalog.RulesAsset;
                }
                catch (InvalidOperationException ex)
                {
                    problems.Add(ex.Message);
                    return null;
                }
            }

            private static IReadOnlyList<TAsset> Present<TAsset>(List<string> problems, string kind, IReadOnlyList<TAsset>? assets) where TAsset : ContentAsset
            {
                var present = new List<TAsset>();
                if (assets is null)
                {
                    return present;
                }

                for (int i = 0; i < assets.Count; i++)
                {
                    if (assets[i] == null)
                    {
                        problems.Add($"{kind} list slot {i} is empty.");
                    }
                    else
                    {
                        present.Add(assets[i]);
                    }
                }

                return present;
            }
        }

        #endregion
    }
}
