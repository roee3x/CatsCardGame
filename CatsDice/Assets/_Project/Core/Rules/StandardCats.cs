using System.Collections.Generic;

namespace CatsDice.Core.Rules
{
    /// <summary>
    /// The four cats of the MVP roster and their traits. Sir Pounce is the baseline; the other three each bend one rule.
    /// See vault Context "Features - Daily, Collection, Nine Lives".
    /// </summary>
    public static class StandardCats
    {
        /// <summary>The hero. No traits: the standard rules as written.</summary>
        public static readonly CatId SirPounce = new CatId("sir_pounce");

        /// <summary>Whisker Twitch costs 2 instead of 3.</summary>
        public static readonly CatId DameBiscuit = new CatId("dame_biscuit");

        /// <summary>One bonus life, but the Baron asks one extra Treat of tribute every quest.</summary>
        public static readonly CatId SirChonk = new CatId("sir_chonk");

        /// <summary>Cat's Eyes pays x40 instead of x30.</summary>
        public static readonly CatId Midnight = new CatId("midnight");

        /// <summary>All roster cats, in unlock order.</summary>
        public static IReadOnlyList<CatDefinition> All { get; } = new[]
        {
            CatDefinition.Plain(SirPounce),
            new CatDefinition(DameBiscuit, new[]
            {
                new TraitDefinition(TraitKind.ArtCostOverride, StandardArts.WhiskerTwitch.Value, 2),
            }),
            new CatDefinition(SirChonk, new[]
            {
                new TraitDefinition(TraitKind.ExtraLives, null, 1),
                new TraitDefinition(TraitKind.ExtraTributePerQuest, null, 1),
            }),
            new CatDefinition(Midnight, new[]
            {
                new TraitDefinition(TraitKind.DeedBountyOverride, StandardDeeds.CatsEyes.Value, 40),
            }),
        };

        /// <summary>Finds a roster cat by key.</summary>
        /// <param name="id">The key.</param>
        /// <returns>The cat, or null when the key is not on the roster.</returns>
        public static CatDefinition? Find(CatId id)
        {
            foreach (CatDefinition cat in All)
            {
                if (cat.Id == id)
                {
                    return cat;
                }
            }

            return null;
        }
    }
}
