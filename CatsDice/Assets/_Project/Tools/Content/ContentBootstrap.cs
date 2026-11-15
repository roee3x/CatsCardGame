using System;
using System.Linq;
using CatsDice.Core.Rules;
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
    /// Generates the standard content from the code that defines it: <see cref="StandardRules"/>, <see cref="StandardCats"/>
    /// and <see cref="StandardPlans"/> become assets under <c>Assets/_Project/Content</c>, and <see cref="StandardText"/>
    /// becomes the English string tables. Running it again updates in place and keeps text edited through the CSV.
    /// </summary>
    public static class ContentBootstrap
    {
        #region Constants

        /// <summary>The rules version written into the rules asset; the same number Core and Meta stamp into saves.</summary>
        public const int RulesVersion = StandardRules.Version;

        #endregion

        #region Public Methods

        /// <summary>Generates everything, keeping existing text.</summary>
        /// <returns>A one-line report.</returns>
        public static string Run() => Run(false);

        /// <summary>Generates everything.</summary>
        /// <param name="overwriteText">True to replace table text with the code's version; false to only fill gaps.</param>
        /// <returns>A one-line report.</returns>
        public static string Run(bool overwriteText)
        {
            int textChanges = WriteText(overwriteText);

            RulesDefinition rules = StandardRules.Default;
            DeedAsset[] deeds = rules.Deeds.Select(WriteDeed).ToArray();
            ArtAsset[] arts = rules.Arts.Select(WriteArt).ToArray();
            RankAsset[] ranks = rules.Ranks.Select(WriteRank).ToArray();
            HazardAsset[] hazards = rules.LifeLossHazards.Select(WriteHazard).ToArray();

            RulesAsset rulesAsset = AssetFolders.EnsureAsset<RulesAsset>(ContentPaths.RulesAsset);
            rulesAsset.Define(RulesVersion, deeds, arts, ranks, hazards, deeds.Single(deed => deed.Id == rules.DefaultDeed.Value));
            rulesAsset.DefineRooms(rules.Rooms.Select(room => WriteRoom(room, hazards)).ToArray());
            rulesAsset.CopyKnobs(rules);
            EditorUtility.SetDirty(rulesAsset);

            CatAsset[] cats = StandardCats.All.Select(WriteCat).ToArray();
            QuickPlanAsset[] plans = StandardPlans.All.Select(WritePlan).ToArray();

            ContentCatalog catalog = AssetFolders.EnsureAsset<ContentCatalog>(ContentPaths.Catalog);
            catalog.Define(rulesAsset, cats, plans);
            EditorUtility.SetDirty(catalog);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            return $"Standard content written: {deeds.Length} Deeds, {arts.Length} Arts, {ranks.Length} ranks, {hazards.Length} hazards, " +
                   $"{rulesAsset.Rooms.Length} rooms, {cats.Length} cats, {plans.Length} plans; {textChanges} text entries added or changed across {TextTables.All.Count} tables.";
        }

        #endregion

        #region Private Methods

        private static int WriteText(bool overwrite)
        {
            LocalizationBootstrap.EnsureSettings();
            LocalizationBootstrap.EnsureLocale(LocalizationBootstrap.SourceLocaleCode);
            int changes = 0;
            foreach (string name in TextTables.All)
            {
                StringTableCollection collection = LocalizationBootstrap.EnsureCollection(name);
                changes += LocalizationBootstrap.Populate(collection, StandardText.Tables[name], overwrite);
            }

            LocalizationBootstrap.EnsurePseudoLocale();
            return changes;
        }

        private static DeedAsset WriteDeed(DeedDefinition deed)
        {
            DeedAsset asset = Named<DeedAsset>(ContentPaths.Deeds, ContentKeys.Deed, deed.Id.Value);
            asset.Define(deed.BountyMultiplier, deed.Trigger);
            return asset;
        }

        private static ArtAsset WriteArt(ArtDefinition art)
        {
            ArtAsset asset = Named<ArtAsset>(ContentPaths.Arts, ContentKeys.Art, art.Id.Value);
            asset.Define(art.Cost, art.Effect, art.Pad);
            return asset;
        }

        private static RankAsset WriteRank(RankDefinition rank)
        {
            RankAsset asset = Named<RankAsset>(ContentPaths.Ranks, ContentKeys.Rank, rank.Id.Value);
            asset.Define(rank.MinQuests);
            return asset;
        }

        private static HazardAsset WriteHazard(HazardId hazard)
        {
            HazardAsset asset = Named<HazardAsset>(ContentPaths.Hazards, ContentKeys.Hazard, hazard.Value);
            asset.Define(Text(ContentKeys.CodexTitle(hazard.Value)), Text(ContentKeys.CodexTale(hazard.Value)));
            return asset;
        }

        private static RoomAsset WriteRoom(RoomDefinition room, HazardAsset[] hazards)
        {
            RoomAsset asset = Named<RoomAsset>(ContentPaths.Rooms, ContentKeys.Room, room.Id.Value);
            asset.Define(
                room.FirstQuest,
                room.Length,
                hazards.Single(hazard => hazard.Id == room.Boss.Value),
                room.Twist.Select(trait => new TraitEntry(trait)).ToArray(),
                room.Upgrade.Select(trait => new TraitEntry(trait)).ToArray(),
                Text(ContentKeys.Name(ContentKeys.Upgrade, room.Id.Value)),
                Text(ContentKeys.Description(ContentKeys.Upgrade, room.Id.Value)));
            return asset;
        }

        private static CatAsset WriteCat(CatDefinition cat)
        {
            CatAsset asset = Named<CatAsset>(ContentPaths.Cats, ContentKeys.Cat, cat.Id.Value);
            asset.Define(
                Text(ContentKeys.CatTitle(cat.Id.Value)),
                Text(ContentKeys.CatTrait(cat.Id.Value)),
                cat.Traits.Select(trait => new TraitEntry(trait)).ToArray());
            return asset;
        }

        private static QuickPlanAsset WritePlan(QuickPlanDefinition plan)
        {
            QuickPlanAsset asset = Named<QuickPlanAsset>(ContentPaths.Plans, ContentKeys.Plan, plan.Id.Value);
            asset.Define(plan.Steps.Select(step => new PlanStepEntry(step)).ToArray());
            return asset;
        }

        /// <summary>Loads or creates a content asset and points its name and description at the game table.</summary>
        private static TAsset Named<TAsset>(string folder, string kind, string id) where TAsset : ContentAsset
        {
            TAsset asset = AssetFolders.EnsureAsset<TAsset>($"{folder}/{AssetFolders.ToPascal(id)}.{kind}.asset");
            asset.SetIdentity(id, Text(ContentKeys.Name(kind, id)), Text(ContentKeys.Description(kind, id)));
            EditorUtility.SetDirty(asset);
            return asset;
        }

        /// <summary>
        /// A reference by table name and entry id. The id, not the key text, goes into the asset, so renaming a key through
        /// the CSV round trip (the Id column stays, the Key column changes) leaves every reference attached.
        /// </summary>
        /// <exception cref="InvalidOperationException">The key is not in its table yet; the text is written before the assets.</exception>
        private static LocalizedString Text(string key)
        {
            string table = TextTables.Of(key);
            StringTableCollection collection = LocalizationEditorSettings.GetStringTableCollection(table)
                ?? throw new InvalidOperationException($"Table '{table}' does not exist; the text is written before the assets.");
            long id = collection.SharedData.GetId(key);
            if (id == SharedTableData.EmptyId)
            {
                throw new InvalidOperationException($"Key '{key}' is not in table '{table}'; add it to {nameof(StandardText)} first.");
            }

            return new LocalizedString(table, id);
        }

        #endregion
    }
}
