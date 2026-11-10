using System.Collections.Generic;
using System.Threading;
using CatsDice.Meta.Store;
using UnityEngine;

namespace CatsDice.Services.Abstractions
{
    /// <summary>
    /// Talks to the store. It sells and restores; granting is the profile's job (<c>ProfileModel.ApplyPurchase</c>),
    /// keyed by receipt id so a receipt delivered twice grants once.
    /// </summary>
    public interface IPurchaseService
    {
        /// <summary>The products on sale with their price text, as the store shows them.</summary>
        IReadOnlyList<StoreListing> Listings { get; }

        /// <summary>Buys a product.</summary>
        /// <param name="product">The product.</param>
        /// <param name="cancellationToken">Cancels the wait.</param>
        /// <returns>What happened, with the receipt when it went through.</returns>
        Awaitable<PurchaseOutcome> PurchaseAsync(ProductId product, CancellationToken cancellationToken);

        /// <summary>Fetches every receipt the store holds for this player, for the Restore Purchases button and for a reinstall.</summary>
        /// <param name="cancellationToken">Cancels the wait.</param>
        /// <returns>The receipts.</returns>
        Awaitable<IReadOnlyList<PurchaseReceipt>> RestoreAsync(CancellationToken cancellationToken);
    }
}
