using System;
using System.Collections.Generic;
using System.Linq;
using CatsDice.Core.Rules;

namespace CatsDice.Meta.Store
{
    /// <summary>The products on sale and what each grants. Placeholder grants; the live list comes from Remote Config later.</summary>
    public sealed class StoreCatalog
    {
        /// <summary>Creates a catalog.</summary>
        /// <param name="products">The products, in display order, with unique ids.</param>
        /// <exception cref="ArgumentException">Two products share an id.</exception>
        public StoreCatalog(IReadOnlyList<StoreProduct> products)
        {
            Products = products ?? throw new ArgumentNullException(nameof(products));
            ProductId? repeated = products.GroupBy(product => product.Id).FirstOrDefault(group => group.Count() > 1)?.Key;
            if (repeated != null)
            {
                throw new ArgumentException($"Product '{repeated}' is listed more than once.", nameof(products));
            }
        }

        /// <summary>The placeholder store: Remove Ads, a starter pack (Dame Biscuit and 50 Yarn) and a 100 Yarn pack. See vault "Meta Models - MVP Scope".</summary>
        public static StoreCatalog Standard { get; } = new StoreCatalog(new[]
        {
            new StoreProduct(ProductId.RemoveAds, 0, new[] { EntitlementId.RemoveAds }, Array.Empty<CatId>()),
            new StoreProduct(ProductId.StarterPack, 50, Array.Empty<EntitlementId>(), new[] { StandardCats.DameBiscuit }),
            new StoreProduct(ProductId.YarnPack, 100, Array.Empty<EntitlementId>(), Array.Empty<CatId>()),
        });

        /// <summary>The products, in display order.</summary>
        public IReadOnlyList<StoreProduct> Products { get; }

        /// <summary>Finds a product.</summary>
        /// <param name="id">The product id.</param>
        /// <returns>The product, or null when it is not on sale.</returns>
        public StoreProduct? Find(ProductId id) => Products.FirstOrDefault(product => product.Id == id);
    }
}
