using System;
using System.Collections.Generic;
using CatsDice.Core.Rules;

namespace CatsDice.Meta.Store
{
    /// <summary>The outcome of applying a purchase: the status and exactly what was granted.</summary>
    public sealed record PurchaseResult
    {
        /// <summary>Creates a result.</summary>
        /// <param name="status">What happened.</param>
        /// <param name="yarnGranted">Yarn added.</param>
        /// <param name="catsUnlocked">Cats that were not owned before.</param>
        /// <param name="entitlementsAdded">Rights that were not held before.</param>
        public PurchaseResult(PurchaseStatus status, int yarnGranted, IReadOnlyList<CatId> catsUnlocked, IReadOnlyList<EntitlementId> entitlementsAdded)
        {
            Status = status;
            YarnGranted = yarnGranted;
            CatsUnlocked = catsUnlocked ?? throw new ArgumentNullException(nameof(catsUnlocked));
            EntitlementsAdded = entitlementsAdded ?? throw new ArgumentNullException(nameof(entitlementsAdded));
        }

        /// <summary>Nothing changed because the receipt was applied before.</summary>
        public static PurchaseResult DuplicateReceipt { get; } = Empty(PurchaseStatus.DuplicateReceipt);

        /// <summary>Nothing changed because the product is unknown.</summary>
        public static PurchaseResult UnknownProduct { get; } = Empty(PurchaseStatus.UnknownProduct);

        /// <summary>What happened.</summary>
        public PurchaseStatus Status { get; }

        /// <summary>Yarn added.</summary>
        public int YarnGranted { get; }

        /// <summary>Cats that were not owned before.</summary>
        public IReadOnlyList<CatId> CatsUnlocked { get; }

        /// <summary>Rights that were not held before.</summary>
        public IReadOnlyList<EntitlementId> EntitlementsAdded { get; }

        /// <summary>True when the grants were applied.</summary>
        public bool Applied => Status == PurchaseStatus.Applied;

        private static PurchaseResult Empty(PurchaseStatus status) =>
            new PurchaseResult(status, 0, Array.Empty<CatId>(), Array.Empty<EntitlementId>());
    }
}
