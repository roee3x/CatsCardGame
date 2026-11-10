using System;
using System.Linq;
using CatsDice.Data;
using CatsDice.Meta;
using CatsDice.Meta.Court;
using CatsDice.Meta.Store;
using CatsDice.Meta.Yarn;

namespace CatsDice.Presentation.App
{
    /// <summary>Builds the content parameter objects of Meta from the content catalog asset, so the game plays the data that was authored.</summary>
    public static class ContentBuilder
    {
        /// <summary>The run content: rules, version, roster and plans from the catalog.</summary>
        /// <param name="catalog">The content catalog.</param>
        /// <returns>The run content.</returns>
        public static RunContent BuildRun(IContentCatalog catalog)
        {
            if (catalog is null)
            {
                throw new ArgumentNullException(nameof(catalog));
            }

            return new RunContent(
                catalog.Rules,
                catalog.RulesAsset.Version,
                catalog.Cats.Select(cat => cat.ToDefinition()).ToList(),
                catalog.Plans.Select(plan => plan.ToDefinition()).ToList());
        }

        /// <summary>The meta content over a run content, with the standard reward, Court and store catalogs until they become data.</summary>
        /// <param name="run">The run content.</param>
        /// <returns>The meta content.</returns>
        public static MetaContent BuildMeta(RunContent run) =>
            new MetaContent(run ?? throw new ArgumentNullException(nameof(run)), RewardPolicy.Standard, CourtCatalog.Standard, StoreCatalog.Standard);
    }
}
