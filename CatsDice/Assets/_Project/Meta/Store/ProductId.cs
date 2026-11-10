using System;

namespace CatsDice.Meta.Store
{
    /// <summary>Identifies a store product. The same id is configured in the store console, so it is stable and snake_case.</summary>
    public sealed record ProductId
    {
        /// <summary>No ads, ever, plus the free daily Lucky Charm.</summary>
        public static readonly ProductId RemoveAds = new ProductId("remove_ads");

        /// <summary>A cat and a ball of Yarn to start the Court.</summary>
        public static readonly ProductId StarterPack = new ProductId("starter_pack");

        /// <summary>A ball of Yarn.</summary>
        public static readonly ProductId YarnPack = new ProductId("yarn_pack");

        /// <summary>Creates an identifier from a non-empty key.</summary>
        /// <param name="value">The stable key.</param>
        /// <exception cref="ArgumentException">The key is null, empty or whitespace.</exception>
        public ProductId(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("A ProductId needs a non-empty key.", nameof(value));
            }

            Value = value;
        }

        /// <summary>The stable key.</summary>
        public string Value { get; }

        /// <inheritdoc />
        public override string ToString() => Value;
    }
}
