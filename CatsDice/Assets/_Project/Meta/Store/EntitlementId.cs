using System;

namespace CatsDice.Meta.Store
{
    /// <summary>A permanent right a profile holds, granted by a purchase. Cosmetic ids join this list later without a schema change.</summary>
    public sealed record EntitlementId
    {
        /// <summary>No interstitial ads, and the daily Lucky Charm is free.</summary>
        public static readonly EntitlementId RemoveAds = new EntitlementId("remove_ads");

        /// <summary>Creates an identifier from a non-empty key.</summary>
        /// <param name="value">The stable key.</param>
        /// <exception cref="ArgumentException">The key is null, empty or whitespace.</exception>
        public EntitlementId(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("An EntitlementId needs a non-empty key.", nameof(value));
            }

            Value = value;
        }

        /// <summary>The stable key.</summary>
        public string Value { get; }

        /// <inheritdoc />
        public override string ToString() => Value;
    }
}
