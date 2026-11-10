using System;
using CatsDice.Meta.Store;

namespace CatsDice.Services.Abstractions
{
    /// <summary>Proof of one purchase: the product and the store's order id, which the profile uses to grant once.</summary>
    public sealed record PurchaseReceipt
    {
        /// <summary>Creates a receipt.</summary>
        /// <param name="product">The product bought.</param>
        /// <param name="receiptId">The store's order or transaction id, non-empty.</param>
        public PurchaseReceipt(ProductId product, string receiptId)
        {
            Product = product ?? throw new ArgumentNullException(nameof(product));
            if (string.IsNullOrWhiteSpace(receiptId))
            {
                throw new ArgumentException("A receipt needs an id.", nameof(receiptId));
            }

            ReceiptId = receiptId;
        }

        /// <summary>The product bought.</summary>
        public ProductId Product { get; }

        /// <summary>The store's order or transaction id.</summary>
        public string ReceiptId { get; }
    }
}
