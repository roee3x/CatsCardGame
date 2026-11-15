using System.Collections.Generic;
using System.Linq;
using CatsDice.Core.Rules;
using CatsDice.Data;
using CatsDice.Tests.EditMode.Support;
using CatsDice.Tools.Content;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Localization;

namespace CatsDice.Tests.EditMode.Content
{
    /// <summary>The validator reports broken content as problems, never as exceptions, and names the asset at fault.</summary>
    public sealed class ContentValidatorTests
    {
        private readonly List<ScriptableObject> _scratch = new List<ScriptableObject>();

        [TearDown]
        public void TearDown()
        {
            foreach (ScriptableObject asset in _scratch)
            {
                Object.DestroyImmediate(asset);
            }

            _scratch.Clear();
        }

        [Test]
        public void Validate_CatalogWithoutRules_ReportsInsteadOfThrowing()
        {
            ContentCatalog catalog = Scratch<ContentCatalog>();

            IReadOnlyList<string> problems = ContentValidator.Validate(catalog);

            Assert.That(problems, Has.Some.Matches<string>(problem => problem.Contains("no rules asset")));
        }

        [Test]
        public void Validate_EmptyDeedSlot_ReportsTheSlotInsteadOfThrowing()
        {
            ContentCatalog real = ContentFixture.LoadCatalog();
            RulesAsset rules = Scratch<RulesAsset>();
            rules.Define(real.RulesAsset.Version, new[] { real.RulesAsset.Deeds[0], null! }, real.RulesAsset.Arts, real.RulesAsset.Ranks, real.RulesAsset.LifeLossHazards, real.RulesAsset.Deeds[0]);
            ContentCatalog catalog = Catalog(rules, real.Cats, real.Plans);

            IReadOnlyList<string> problems = ContentValidator.Validate(catalog);

            Assert.That(problems, Has.Some.Matches<string>(problem => problem.Contains("Deed list slot 1 is empty")));
            Assert.That(problems, Has.None.Matches<string>(problem => problem.StartsWith("The rules do not build")), "an empty slot is reported as such, not as a rules failure");
        }

        [Test]
        public void Validate_PlanWithAnUnknownDeed_NamesThePlanAndNoCat()
        {
            ContentCatalog real = ContentFixture.LoadCatalog();
            QuickPlanAsset plan = Scratch<QuickPlanAsset>();
            plan.SetIdentity("stray_plan", new LocalizedString(), new LocalizedString());
            plan.Define(new[] { new PlanStepEntry(new PlanStep(PlanStepKind.PledgeFixed, "nope", 1)) });
            ContentCatalog catalog = Catalog(real.RulesAsset, real.Cats, new[] { plan });

            IReadOnlyList<string> problems = ContentValidator.Validate(catalog);

            Assert.That(problems, Has.Some.Matches<string>(problem => problem.StartsWith("Plan 'stray_plan'") && problem.Contains("nope")));
            Assert.That(problems, Has.None.Matches<string>(problem => problem.StartsWith("Cat ")));
        }

        [Test]
        public void Validate_PlanStepThatDoesNotCompile_ReportsThePlanInsteadOfThrowing()
        {
            ContentCatalog real = ContentFixture.LoadCatalog();
            QuickPlanAsset plan = Scratch<QuickPlanAsset>();
            plan.SetIdentity("blank_plan", new LocalizedString(), new LocalizedString());
            plan.Define(new[] { new PlanStepEntry() });
            ContentCatalog catalog = Catalog(real.RulesAsset, real.Cats, new[] { plan });

            IReadOnlyList<string> problems = ContentValidator.Validate(catalog);

            Assert.That(problems, Has.Some.Matches<string>(problem => problem.StartsWith("Plan 'blank_plan'")));
        }

        [Test]
        public void Validate_RoomWithATwistOnAWinningOpening_NamesTheRoomAndNoCat()
        {
            ContentCatalog real = ContentFixture.LoadCatalog();
            RoomAsset hallway = Scratch<RoomAsset>();
            hallway.SetIdentity(StandardRooms.Hallway.Value, new LocalizedString(), new LocalizedString());
            hallway.Define(9, 3, real.RulesAsset.LifeLossHazards[2], new[] { new TraitEntry(new TraitDefinition(TraitKind.ExtraLosingOpening, null, 7)) }, System.Array.Empty<TraitEntry>(), new LocalizedString(), new LocalizedString());
            RulesAsset rules = Scratch<RulesAsset>();
            rules.Define(real.RulesAsset.Version, real.RulesAsset.Deeds, real.RulesAsset.Arts, real.RulesAsset.Ranks, real.RulesAsset.LifeLossHazards, real.RulesAsset.Deeds[0]);
            rules.DefineRooms(real.RulesAsset.Rooms.Select(room => room.Id == StandardRooms.Hallway.Value ? hallway : room).ToArray());
            ContentCatalog catalog = Catalog(rules, real.Cats, real.Plans);

            IReadOnlyList<string> problems = ContentValidator.Validate(catalog);

            Assert.That(problems, Has.Some.Matches<string>(problem => problem.StartsWith("Room 'hallway' does not play") && problem.Contains("7")));
            Assert.That(problems, Has.None.Matches<string>(problem => problem.StartsWith("Cat '")), "a room's twist is the room's problem, not every cat's");
        }

        private ContentCatalog Catalog(RulesAsset rules, IReadOnlyList<CatAsset> cats, IReadOnlyList<QuickPlanAsset> plans)
        {
            ContentCatalog catalog = Scratch<ContentCatalog>();
            catalog.Define(rules, cats.ToArray(), plans.ToArray());
            return catalog;
        }

        private TAsset Scratch<TAsset>() where TAsset : ScriptableObject
        {
            var asset = ScriptableObject.CreateInstance<TAsset>();
            _scratch.Add(asset);
            return asset;
        }
    }
}
