using CatsDice.Data;
using CatsDice.Tools.Content;
using NUnit.Framework;
using UnityEditor;

namespace CatsDice.Tests.EditMode.Support
{
    /// <summary>Loads the generated content catalog, or marks the test inconclusive with the command that creates it.</summary>
    internal static class ContentFixture
    {
        public static ContentCatalog LoadCatalog()
        {
            ContentCatalog? catalog = AssetDatabase.LoadAssetAtPath<ContentCatalog>(ContentPaths.Catalog);
            Assume.That(catalog, Is.Not.Null, $"No content catalog at {ContentPaths.Catalog}. Run CatsDice > Content > Generate Standard Content first.");
            return catalog!;
        }
    }
}
