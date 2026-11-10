using System;
using CatsDice.Meta.Store;

namespace CatsDice.Services.Abstractions
{
    /// <summary>A product as the store lists it: the id and the localized price text the store provides.</summary>
    public sealed record StoreListing
    {
        /// <summary>Creates a listing.</summary>
        /// <param name="product">The product.</param>
        /// <param name="priceText">The price as the store formats it for the player's region.</param>
        public StoreListing(ProductId product, string priceText)
        {
            Product = product ?? throw new ArgumentNullException(nameof(product));
            PriceText = priceText ?? throw new ArgumentNullException(nameof(priceText));
        }

        /// <summary>The product.</summary>
        public ProductId Product { get; }

        /// <summary>The price as the store formats it for the player's region.</summary>
        public string PriceText { get; }
    }
}
