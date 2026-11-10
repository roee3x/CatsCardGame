using System;
using System.Collections.Generic;
using CatsDice.Core.Rules;
using CatsDice.Meta;
using CatsDice.Meta.Court;
using CatsDice.Meta.Store;
using CatsDice.Meta.Yarn;
using NUnit.Framework;

namespace CatsDice.Tests.EditMode.Meta
{
    /// <summary>The content bundle refuses to name a cat the roster does not have.</summary>
    public sealed class MetaContentTests
    {
        [Test]
        public void Standard_Builds_WithTheRulesVersionFromCore()
        {
            MetaContent content = MetaContent.Standard;

            Assert.That(content.Run.RulesVersion, Is.EqualTo(StandardRules.Version));
            Assert.That(content.Run.Roster.Count, Is.EqualTo(StandardCats.All.Count));
            Assert.That(content.Store.Products.Count, Is.EqualTo(3));
        }

        [Test]
        public void Constructor_PricedCatOffTheRoster_Throws()
        {
            var court = new CourtCatalog(StandardCats.SirPounce, new Dictionary<CatId, int> { [new CatId("ghost")] = 10 });

            Assert.That(
                () => new MetaContent(RunContent.Standard, RewardPolicy.Standard, court, StoreCatalog.Standard),
                Throws.TypeOf<ArgumentException>().With.Message.Contains("ghost").And.Property("ParamName").EqualTo("court"));
        }

        [Test]
        public void Constructor_SoldCatOffTheRoster_Throws()
        {
            var store = new StoreCatalog(new[]
            {
                new StoreProduct(new ProductId("ghost_pack"), 0, Array.Empty<EntitlementId>(), new[] { new CatId("ghost") }),
            });

            Assert.That(
                () => new MetaContent(RunContent.Standard, RewardPolicy.Standard, CourtCatalog.Standard, store),
                Throws.TypeOf<ArgumentException>().With.Message.Contains("ghost").And.Property("ParamName").EqualTo("store"));
        }

        [Test]
        public void StoreCatalog_RejectsARepeatedProduct()
        {
            StoreProduct product = StoreCatalog.Standard.Products[0];

            Assert.That(() => new StoreCatalog(new[] { product, product }), Throws.TypeOf<ArgumentException>());
        }
    }
}
