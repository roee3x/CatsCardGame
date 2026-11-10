using System;
using System.Collections.Generic;
using CatsDice.Core.Rules;

namespace CatsDice.Meta.Store
{
    /// <summary>What a product grants once its receipt is verified. Prices live in the store console, not here.</summary>
    public sealed record StoreProduct
    {
        /// <summary>Creates a product.</summary>
        /// <param name="id">The product id.</param>
        /// <param name="yarn">Yarn granted, zero or more.</param>
        /// <param name="entitlements">Rights granted.</param>
        /// <param name="cats">Cats unlocked.</param>
        public StoreProduct(ProductId id, int yarn, IReadOnlyList<EntitlementId> entitlements, IReadOnlyList<CatId> cats)
        {
            if (yarn < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(yarn), yarn, "A product cannot take Yarn away.");
            }

            Id = id ?? throw new ArgumentNullException(nameof(id));
            Yarn = yarn;
            Entitlements = entitlements ?? throw new ArgumentNullException(nameof(entitlements));
            Cats = cats ?? throw new ArgumentNullException(nameof(cats));
        }

        /// <summary>The product id.</summary>
        public ProductId Id { get; }

        /// <summary>Yarn granted.</summary>
        public int Yarn { get; }

        /// <summary>Rights granted.</summary>
        public IReadOnlyList<EntitlementId> Entitlements { get; }

        /// <summary>Cats unlocked.</summary>
        public IReadOnlyList<CatId> Cats { get; }
    }
}
