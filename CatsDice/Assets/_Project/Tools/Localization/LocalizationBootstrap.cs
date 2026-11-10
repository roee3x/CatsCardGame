using System.Collections.Generic;
using System.Linq;
using CatsDice.Data.Localization;
using CatsDice.Tools.Content;
using UnityEditor;
using UnityEditor.Localization;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Metadata;
using UnityEngine.Localization.Pseudo;
using UnityEngine.Localization.Settings;
using UnityEngine.Localization.Tables;

namespace CatsDice.Tools.Localization
{
    /// <summary>
    /// Creates what the Localization package needs, in place: the settings asset, the source locale, the pseudo-locale,
    /// string table collections and their entries. Every method finds before it creates, so running twice changes nothing.
    /// </summary>
    public static class LocalizationBootstrap
    {
        #region Constants

        /// <summary>The locale the text is written in.</summary>
        public const string SourceLocaleCode = "en";

        #endregion

        #region Public Methods

        /// <summary>Finds the project's Localization settings or creates them, and makes them the active ones.</summary>
        /// <returns>The settings.</returns>
        public static LocalizationSettings EnsureSettings()
        {
            LocalizationSettings? settings = LocalizationEditorSettings.ActiveLocalizationSettings;
            if (settings == null)
            {
                string[] guids = AssetDatabase.FindAssets("t:LocalizationSettings", new[] { "Assets" });
                if (guids.Length > 0)
                {
                    settings = AssetDatabase.LoadAssetAtPath<LocalizationSettings>(AssetDatabase.GUIDToAssetPath(guids[0]));
                }
            }

            if (settings == null)
            {
                AssetFolders.Ensure(ContentPaths.Localization);
                settings = ScriptableObject.CreateInstance<LocalizationSettings>();
                settings.name = "LocalizationSettings";
                AssetDatabase.CreateAsset(settings, ContentPaths.LocalizationSettings);
            }

            LocalizationEditorSettings.ActiveLocalizationSettings = settings;
            return settings;
        }

        /// <summary>
        /// Finds a locale by code or creates and registers it. The package lists real locales and pseudo-locales apart
        /// (<c>GetLocales</c> never returns a pseudo-locale), so the search needs no type check.
        /// </summary>
        /// <param name="code">The locale code, for example <c>en</c> or <c>pt-BR</c>.</param>
        /// <returns>The locale.</returns>
        public static Locale EnsureLocale(string code)
        {
            Locale? existing = LocalizationEditorSettings.GetLocales().FirstOrDefault(locale => locale.Identifier.Code == code);
            if (existing != null)
            {
                return existing;
            }

            AssetFolders.Ensure(ContentPaths.Locales);
            Locale created = Locale.CreateLocale(code);
            AssetDatabase.CreateAsset(created, $"{ContentPaths.Locales}/{code}.asset");
            LocalizationEditorSettings.AddLocale(created);
            return created;
        }

        /// <summary>
        /// Finds the pseudo-locale or creates and registers it. It reads the source tables and mangles the text, so any
        /// hardcoded string stands out in a development build. The package lists pseudo-locales apart from the real ones
        /// (<c>GetPseudoLocales</c>, never <c>GetLocales</c>), so no collection ever gets a table for it.
        /// </summary>
        /// <returns>The pseudo-locale.</returns>
        public static PseudoLocale EnsurePseudoLocale()
        {
            PseudoLocale? existing = LocalizationEditorSettings.GetPseudoLocales().FirstOrDefault();
            if (existing != null)
            {
                return existing;
            }

            AssetFolders.Ensure(ContentPaths.Locales);
            PseudoLocale created = PseudoLocale.CreatePseudoLocale();
            AssetDatabase.CreateAsset(created, $"{ContentPaths.Locales}/PseudoLocale.asset");
            LocalizationEditorSettings.AddLocale(created);
            return created;
        }

        /// <summary>Finds a string table collection by name or creates it with a table per real locale.</summary>
        /// <param name="name">The collection name, also the first segment of its keys.</param>
        /// <returns>The collection.</returns>
        public static StringTableCollection EnsureCollection(string name)
        {
            StringTableCollection? existing = LocalizationEditorSettings.GetStringTableCollection(name);
            if (existing != null)
            {
                return existing;
            }

            AssetFolders.Ensure(ContentPaths.Tables);
            return LocalizationEditorSettings.CreateStringTableCollection(name, ContentPaths.Tables, LocalizationEditorSettings.GetLocales().ToList());
        }

        /// <summary>Finds a collection's table for a locale or adds it.</summary>
        /// <param name="collection">The collection.</param>
        /// <param name="locale">The locale.</param>
        /// <returns>The table.</returns>
        public static StringTable EnsureTable(StringTableCollection collection, LocaleIdentifier locale) =>
            collection.GetTable(locale) as StringTable ?? (StringTable)collection.AddNewTable(locale);

        /// <summary>
        /// Writes entries into the source-locale table. Missing keys are added; existing text is kept unless
        /// <paramref name="overwrite"/> is set, so edits made through the CSV survive a rerun. Translator notes are
        /// always refreshed, and the Smart String flag always follows the text that ends up in the table.
        /// </summary>
        /// <param name="collection">The collection.</param>
        /// <param name="entries">The entries.</param>
        /// <param name="overwrite">True to replace existing text with the code's version.</param>
        /// <returns>How many values were added or changed.</returns>
        public static int Populate(StringTableCollection collection, IEnumerable<TextEntry> entries, bool overwrite)
        {
            StringTable table = EnsureTable(collection, new LocaleIdentifier(SourceLocaleCode));
            int changed = 0;
            foreach (TextEntry entry in entries)
            {
                SharedTableData.SharedTableEntry shared = collection.SharedData.GetEntry(entry.Key) ?? collection.SharedData.AddKey(entry.Key);
                SetComment(shared, entry.Context);

                StringTableEntry? value = table.GetEntry(entry.Key);
                if (value == null)
                {
                    value = table.AddEntry(entry.Key, entry.Value);
                    changed++;
                }
                else if (overwrite ? value.Value != entry.Value : string.IsNullOrEmpty(value.Value))
                {
                    value.Value = entry.Value;
                    changed++;
                }

                value.IsSmart = SmartText.HasPlaceholders(value.Value);
            }

            MarkChanged(collection);
            return changed;
        }

        /// <summary>Marks a collection and all its tables dirty and tells the Editor windows.</summary>
        /// <param name="collection">The collection.</param>
        public static void MarkChanged(StringTableCollection collection)
        {
            EditorUtility.SetDirty(collection);
            EditorUtility.SetDirty(collection.SharedData);
            foreach (StringTable table in collection.StringTables)
            {
                EditorUtility.SetDirty(table);
            }

            LocalizationEditorSettings.EditorEvents.RaiseCollectionModified(null, collection);
        }

        #endregion

        #region Private Methods

        private static void SetComment(SharedTableData.SharedTableEntry shared, string text)
        {
            Comment? comment = shared.Metadata.GetMetadata<Comment>();
            if (comment == null)
            {
                shared.Metadata.AddMetadata(new Comment { CommentText = text });
            }
            else
            {
                comment.CommentText = text;
            }
        }

        #endregion
    }
}
