using System;

namespace CatsDice.Services.Abstractions
{
    /// <summary>What a purchase attempt came back with.</summary>
    public sealed record PurchaseOutcome
    {
        private PurchaseOutcome(StorePurchaseStatus status, PurchaseReceipt? receipt)
        {
            Status = status;
            Receipt = receipt;
        }

        /// <summary>The player backed out.</summary>
        public static PurchaseOutcome Cancelled { get; } = new PurchaseOutcome(StorePurchaseStatus.Cancelled, null);

        /// <summary>The store refused or the connection failed.</summary>
        public static PurchaseOutcome Failed { get; } = new PurchaseOutcome(StorePurchaseStatus.Failed, null);

        /// <summary>The store does not sell this product.</summary>
        public static PurchaseOutcome UnknownProduct { get; } = new PurchaseOutcome(StorePurchaseStatus.UnknownProduct, null);

        /// <summary>How it went.</summary>
        public StorePurchaseStatus Status { get; }

        /// <summary>The receipt, when the purchase went through.</summary>
        public PurchaseReceipt? Receipt { get; }

        /// <summary>Paid.</summary>
        /// <param name="receipt">The receipt.</param>
        /// <returns>The outcome.</returns>
        public static PurchaseOutcome Purchased(PurchaseReceipt receipt) =>
            new PurchaseOutcome(StorePurchaseStatus.Purchased, receipt ?? throw new ArgumentNullException(nameof(receipt)));
    }
}
