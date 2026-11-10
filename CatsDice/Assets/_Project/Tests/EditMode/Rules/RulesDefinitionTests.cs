using System.Linq;
using CatsDice.Core.Rules;
using NUnit.Framework;

namespace CatsDice.Tests.EditMode.Rules
{
    public sealed class RulesDefinitionTests
    {
        [Test]
        public void StandardRules_Validate_Passes()
        {
            Assert.That(() => StandardRules.Create(), Throws.Nothing);
            Assert.That(StandardRules.Default.Deeds.Count(), Is.EqualTo(5));
            Assert.That(StandardRules.Default.Arts.Count(), Is.EqualTo(5));
            Assert.That(StandardRules.Default.Ranks.Count(), Is.EqualTo(5));
            Assert.That(StandardRules.Default.LifeLossHazards.Count(), Is.EqualTo(5));
        }

        [Test]
        public void StandardRules_Numbers_MatchTheSourceGame()
        {
            RulesDefinition rules = StandardRules.Default;
            Assert.That(rules.GetDeed(StandardDeeds.Charge).BountyMultiplier, Is.EqualTo(1));
            Assert.That(rules.GetDeed(StandardDeeds.MouseHunt).BountyMultiplier, Is.EqualTo(2));
            Assert.That(rules.GetDeed(StandardDeeds.LuckySeven).BountyMultiplier, Is.EqualTo(4));
            Assert.That(rules.GetDeed(StandardDeeds.EleventhHour).BountyMultiplier, Is.EqualTo(15));
            Assert.That(rules.GetDeed(StandardDeeds.CatsEyes).BountyMultiplier, Is.EqualTo(30));
            Assert.That(rules.GetArt(StandardArts.PawSwat).Cost, Is.EqualTo(2));
            Assert.That(rules.GetArt(StandardArts.WhiskerTwitch).Cost, Is.EqualTo(3));
            Assert.That(rules.GetArt(StandardArts.LandOnYourFeet).Cost, Is.EqualTo(1));
            Assert.That(rules.GetArt(StandardArts.Zoomies).Cost, Is.EqualTo(4));
            Assert.That(rules.GetArt(StandardArts.Curiosity).Cost, Is.EqualTo(1));
            Assert.That(rules.TributeMultiplier, Is.EqualTo(2));
            Assert.That(rules.CuriosityTributeMultiplier, Is.EqualTo(1));
            Assert.That(rules.WinningOpenings, Is.EquivalentTo(new[] { 7, 11 }));
            Assert.That(rules.LosingOpenings, Is.EquivalentTo(new[] { 2, 3, 12 }));
            Assert.That(rules.SevenOutTotal, Is.EqualTo(7));
        }

        [Test]
        public void Validate_TwoArtsOnOnePad_Throws()
        {
            ArtDefinition[] arts = StandardArts.All
                .Select(art => art.Id == StandardArts.Zoomies ? new ArtDefinition(art.Id, art.Cost, art.Effect, Pad.Toe1) : art)
                .ToArray();
            RulesDefinition rules = StandardRules.Default with { Arts = arts };

            Assert.That(() => rules.Validate(), Throws.TypeOf<RulesValidationException>().With.Message.Contains("pads"));
        }

        [Test]
        public void Validate_DefaultDeedNotQuestWon_Throws()
        {
            RulesDefinition rules = StandardRules.Default with { DefaultDeed = StandardDeeds.MouseHunt };

            Assert.That(() => rules.Validate(), Throws.TypeOf<RulesValidationException>());
        }

        [Test]
        public void Validate_UnknownDefaultDeed_Throws()
        {
            RulesDefinition rules = StandardRules.Default with { DefaultDeed = new DeedId("nap") };

            Assert.That(() => rules.Validate(), Throws.TypeOf<RulesValidationException>());
        }

        [Test]
        public void Validate_RanksOutOfOrder_Throws()
        {
            RankDefinition[] ranks = StandardRanks.All.Reverse().ToArray();
            RulesDefinition rules = StandardRules.Default with { Ranks = ranks };

            Assert.That(() => rules.Validate(), Throws.TypeOf<RulesValidationException>());
        }

        [Test]
        public void Validate_OverlappingOpenings_Throws()
        {
            RulesDefinition rules = StandardRules.Default with { LosingOpenings = new[] { 2, 7 } };

            Assert.That(() => rules.Validate(), Throws.TypeOf<RulesValidationException>());
        }

        [Test]
        public void HazardFor_PastTheList_RepeatsTheLast()
        {
            RulesDefinition rules = StandardRules.Default;

            Assert.That(rules.HazardFor(0), Is.EqualTo(StandardHazards.Bath));
            Assert.That(rules.HazardFor(4), Is.EqualTo(StandardHazards.ConeOfShame));
            Assert.That(rules.HazardFor(9), Is.EqualTo(StandardHazards.ConeOfShame));
        }

        [Test]
        public void Ids_CompareByValue()
        {
            Assert.That(new DeedId("charge"), Is.EqualTo(StandardDeeds.Charge));
            Assert.That(new ArtId("zoomies"), Is.EqualTo(StandardArts.Zoomies));
            Assert.That(() => new DeedId(" "), Throws.ArgumentException);
        }
    }
}
