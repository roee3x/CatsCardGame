using System;
using System.Collections.Generic;
using System.Linq;
using CatsDice.Core.Rules;

namespace CatsDice.Meta.Court
{
    /// <summary>Which cat every profile starts with and what the others cost in Yarn. Placeholder prices; Remote Config later.</summary>
    public sealed class CourtCatalog
    {
        /// <summary>Creates a catalog.</summary>
        /// <param name="starter">The cat every profile owns and selects from the start.</param>
        /// <param name="prices">Yarn per cat for sale; the starter is not among them and every price is positive.</param>
        public CourtCatalog(CatId starter, IReadOnlyDictionary<CatId, int> prices)
        {
            Starter = starter ?? throw new ArgumentNullException(nameof(starter));
            Prices = prices ?? throw new ArgumentNullException(nameof(prices));
            if (prices.ContainsKey(starter))
            {
                throw new ArgumentException($"The starter '{starter}' cannot also be for sale.", nameof(prices));
            }

            KeyValuePair<CatId, int> free = prices.FirstOrDefault(pair => pair.Value <= 0);
            if (free.Key != null)
            {
                throw new ArgumentException($"Cat '{free.Key}' has a price of {free.Value}; prices are positive.", nameof(prices));
            }
        }

        /// <summary>The placeholder economy: Sir Pounce free, Dame Biscuit 30, Sir Chonk 45, Midnight 60 Yarn. See vault "Meta Models - MVP Scope".</summary>
        public static CourtCatalog Standard { get; } = new CourtCatalog(StandardCats.SirPounce, new Dictionary<CatId, int>
        {
            [StandardCats.DameBiscuit] = 30,
            [StandardCats.SirChonk] = 45,
            [StandardCats.Midnight] = 60,
        });

        /// <summary>The cat every profile owns from the start.</summary>
        public CatId Starter { get; }

        /// <summary>Yarn per cat for sale.</summary>
        public IReadOnlyDictionary<CatId, int> Prices { get; }

        /// <summary>The price of a cat.</summary>
        /// <param name="cat">The cat.</param>
        /// <param name="price">Its price in Yarn when it is for sale.</param>
        /// <returns>True when the cat is for sale.</returns>
        public bool TryGetPrice(CatId cat, out int price) => Prices.TryGetValue(cat, out price);
    }
}
