using System.Linq;
using CatsDice.Core.Rules;
using CatsDice.Data;
using CatsDice.Tools.Content;
using CatsDice.Tests.EditMode.Support;
using NUnit.Framework;

namespace CatsDice.Tests.EditMode.Content
{
    /// <summary>
    /// The generated assets and the code that defines the standard content must agree. A failure here means someone
    /// edited an asset by hand or changed Core without regenerating: either regenerate, or record the deliberate
    /// divergence in the vault and update Core.
    /// </summary>
    public sealed class ContentParityTests
    {
        [Test]
        public void Catalog_Rules_MatchStandardRules()
        {
            ContentCatalog catalog = ContentFixture.LoadCatalog();

            Assert.That(RulesDump.Dump(catalog.Rules), Is.EqualTo(RulesDump.Dump(StandardRules.Default)));
        }

        [Test]
        public void Catalog_Cats_MatchStandardCats()
        {
            ContentCatalog catalog = ContentFixture.LoadCatalog();

            string fromAssets = RulesDump.Dump(catalog.Cats.Select(cat => cat.ToDefinition()));
            Assert.That(fromAssets, Is.EqualTo(RulesDump.Dump(StandardCats.All)));
        }

        [Test]
        public void Catalog_Plans_MatchStandardPlans()
        {
            ContentCatalog catalog = ContentFixture.LoadCatalog();

            string fromAssets = RulesDump.Dump(catalog.Plans.Select(plan => plan.ToDefinition()));
            Assert.That(fromAssets, Is.EqualTo(RulesDump.Dump(StandardPlans.All)));
        }

        [Test]
        public void Catalog_RulesVersion_MatchesTheBootstrap()
        {
            ContentCatalog catalog = ContentFixture.LoadCatalog();

            Assert.That(catalog.RulesAsset.Version, Is.EqualTo(ContentBootstrap.RulesVersion));
        }

        [Test]
        public void Catalog_Lookups_FindEveryStandardId()
        {
            ContentCatalog catalog = ContentFixture.LoadCatalog();
            RulesDefinition rules = StandardRules.Default;

            foreach (DeedDefinition deed in rules.Deeds)
            {
                Assert.That(catalog.FindDeed(deed.Id), Is.Not.Null, deed.Id.Value);
            }

            foreach (ArtDefinition art in rules.Arts)
            {
                Assert.That(catalog.FindArt(art.Id), Is.Not.Null, art.Id.Value);
            }

            foreach (RankDefinition rank in rules.Ranks)
            {
                Assert.That(catalog.FindRank(rank.Id), Is.Not.Null, rank.Id.Value);
            }

            foreach (HazardId hazard in rules.LifeLossHazards)
            {
                Assert.That(catalog.FindHazard(hazard), Is.Not.Null, hazard.Value);
            }

            foreach (RoomDefinition room in rules.Rooms)
            {
                Assert.That(catalog.FindRoom(room.Id), Is.Not.Null, room.Id.Value);
            }

            foreach (CatDefinition cat in StandardCats.All)
            {
                Assert.That(catalog.FindCat(cat.Id), Is.Not.Null, cat.Id.Value);
            }

            foreach (QuickPlanDefinition plan in StandardPlans.All)
            {
                Assert.That(catalog.FindPlan(plan.Id), Is.Not.Null, plan.Id.Value);
            }

            Assert.That(catalog.FindDeed(new DeedId("nap")), Is.Null);
        }

        [Test]
        public void Catalog_AssetFileNames_FollowTheNamingRule()
        {
            ContentCatalog catalog = ContentFixture.LoadCatalog();

            foreach (ContentAsset asset in catalog.RulesAsset.Deeds.Concat<ContentAsset>(catalog.RulesAsset.Arts).Concat(catalog.RulesAsset.Rooms).Concat(catalog.Cats))
            {
                Assert.That(asset.name, Does.Match("^[A-Z][A-Za-z]+\\.(deed|art|room|cat)$"), asset.name);
            }
        }
    }
}
