using System.Collections.Generic;

namespace CatsDice.Core.Rules
{
    /// <summary>
    /// The five Knightly Arts of the standard rules, each bound to one pad of the paw print.
    /// Costs mirror the source game; see vault Context "Game Identity - Spoiled Home Cat".
    /// </summary>
    public static class StandardArts
    {
        /// <summary>Costs 2. Reroll both dice once.</summary>
        public static readonly ArtId PawSwat = new ArtId("paw_swat");

        /// <summary>Costs 3. Reroll one die once.</summary>
        public static readonly ArtId WhiskerTwitch = new ArtId("whisker_twitch");

        /// <summary>Costs 1. A losing opening roll becomes the Mark.</summary>
        public static readonly ArtId LandOnYourFeet = new ArtId("land_on_your_feet");

        /// <summary>Costs 4. The best winning Deed pays double.</summary>
        public static readonly ArtId Zoomies = new ArtId("zoomies");

        /// <summary>Costs 1. Tribute is x1 on a won quest; a lost quest costs a life.</summary>
        public static readonly ArtId Curiosity = new ArtId("curiosity");

        /// <summary>All standard Arts, in pad order.</summary>
        public static IReadOnlyList<ArtDefinition> All { get; } = new[]
        {
            new ArtDefinition(PawSwat, 2, ArtEffect.RerollBothDice, Pad.Toe1),
            new ArtDefinition(WhiskerTwitch, 3, ArtEffect.RerollOneDie, Pad.Toe2),
            new ArtDefinition(LandOnYourFeet, 1, ArtEffect.LosingOpeningSetsMark, Pad.Toe3),
            new ArtDefinition(Zoomies, 4, ArtEffect.DoubleBestBounty, Pad.Toe4),
            new ArtDefinition(Curiosity, 1, ArtEffect.CuriosityTribute, Pad.BigPad),
        };
    }
}
