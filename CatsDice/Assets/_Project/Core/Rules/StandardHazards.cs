using System.Collections.Generic;

namespace CatsDice.Core.Rules
{
    /// <summary>The household hazards that take a life, in the order lives are lost. Family-friendly by design.</summary>
    public static class StandardHazards
    {
        /// <summary>The bath. First life.</summary>
        public static readonly HazardId Bath = new HazardId("bath");

        /// <summary>The vet carrier. Second life.</summary>
        public static readonly HazardId VetCarrier = new HazardId("vet_carrier");

        /// <summary>The vacuum cleaner, known to the cat as the dragon. Third life.</summary>
        public static readonly HazardId TheDragon = new HazardId("the_dragon");

        /// <summary>A cucumber placed behind the cat. Fourth life.</summary>
        public static readonly HazardId Cucumber = new HazardId("cucumber");

        /// <summary>The cone of shame. Fifth life.</summary>
        public static readonly HazardId ConeOfShame = new HazardId("cone_of_shame");

        /// <summary>The hazards in the order lives are lost.</summary>
        public static IReadOnlyList<HazardId> LifeLossOrder { get; } = new[]
        {
            Bath,
            VetCarrier,
            TheDragon,
            Cucumber,
            ConeOfShame,
        };
    }
}
