using System;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace CatsDice.Tools.Content
{
    /// <summary>Creates asset folders and assets in place, so generation can run again without duplicating anything.</summary>
    internal static class AssetFolders
    {
        /// <summary>Creates a folder and its parents under <c>Assets</c> when missing.</summary>
        /// <param name="folder">The folder path, for example <c>Assets/_Project/Content/Data</c>.</param>
        public static void Ensure(string folder)
        {
            if (string.IsNullOrWhiteSpace(folder) || !folder.StartsWith("Assets", StringComparison.Ordinal))
            {
                throw new ArgumentException($"'{folder}' is not under Assets.", nameof(folder));
            }

            string[] parts = folder.Split('/');
            var current = new StringBuilder(parts[0]);
            for (int i = 1; i < parts.Length; i++)
            {
                string parent = current.ToString();
                current.Append('/').Append(parts[i]);
                if (!AssetDatabase.IsValidFolder(current.ToString()))
                {
                    AssetDatabase.CreateFolder(parent, parts[i]);
                }
            }
        }

        /// <summary>Loads the asset at a path, or creates it there.</summary>
        /// <typeparam name="TAsset">The asset type.</typeparam>
        /// <param name="path">The asset path, ending in <c>.asset</c>.</param>
        /// <returns>The existing or new asset.</returns>
        public static TAsset EnsureAsset<TAsset>(string path) where TAsset : ScriptableObject
        {
            TAsset? existing = AssetDatabase.LoadAssetAtPath<TAsset>(path);
            if (existing != null)
            {
                return existing;
            }

            Ensure(path.Substring(0, path.LastIndexOf('/')));
            TAsset created = ScriptableObject.CreateInstance<TAsset>();
            AssetDatabase.CreateAsset(created, path);
            return created;
        }

        /// <summary>Turns a snake_case id into the PascalCase file stem the naming rules want.</summary>
        /// <param name="id">The id, for example <c>paw_swat</c>.</param>
        /// <returns>The stem, for example <c>PawSwat</c>.</returns>
        public static string ToPascal(string id)
        {
            var builder = new StringBuilder(id.Length);
            bool upper = true;
            foreach (char c in id)
            {
                if (c == '_' || c == '-' || c == ' ')
                {
                    upper = true;
                    continue;
                }

                builder.Append(upper ? char.ToUpperInvariant(c) : c);
                upper = false;
            }

            return builder.ToString();
        }
    }
}
