using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using CatsDice.Meta.Store;
using CatsDice.Services.Abstractions;
using CatsDice.Services.Async;
using UnityEngine;

namespace CatsDice.Services.Local
{
    /// <summary>
    /// A store without a store: every purchase of a catalog product succeeds at once with a receipt <c>local-&lt;n&gt;</c>,
    /// and restore returns everything bought this session. The profile still grants by receipt, so the flow is the real one.
    /// </summary>
    public sealed class LocalPurchaseService : IPurchaseService
    {
        #region Constants

        private const string ReceiptPrefix = "local-";
        private const string DefaultPriceText = "$0.99";

        #endregion

        #region Fields

        private readonly StoreCatalog _catalog;
        private readonly List<PurchaseReceipt> _receipts = new List<PurchaseReceipt>();
        private int _nextReceipt = 1;

        #endregion

        #region Properties

        /// <summary>Placeholder price texts for the standard products, until the store supplies real ones.</summary>
        public static IReadOnlyDictionary<ProductId, string> PlaceholderPrices { get; } = new Dictionary<ProductId, string>
        {
            [ProductId.RemoveAds] = "$2.99",
            [ProductId.StarterPack] = "$1.99",
            [ProductId.YarnPack] = "$0.99",
        };

        /// <inheritdoc />
        public IReadOnlyList<StoreListing> Listings { get; }

        /// <summary>Every receipt issued this session, in order.</summary>
        public IReadOnlyList<PurchaseReceipt> Receipts => _receipts;

        #endregion

        #region Constructors

        /// <summary>Creates the service over a catalog.</summary>
        /// <param name="catalog">The products on sale.</param>
        /// <param name="priceTexts">Price text per product; a product without one shows a default.</param>
        public LocalPurchaseService(StoreCatalog catalog, IReadOnlyDictionary<ProductId, string> priceTexts)
        {
            _catalog = catalog ?? throw new ArgumentNullException(nameof(catalog));
            if (priceTexts is null)
            {
                throw new ArgumentNullException(nameof(priceTexts));
            }

            Listings = catalog.Products
                .Select(product => new StoreListing(product.Id, priceTexts.TryGetValue(product.Id, out string text) ? text : DefaultPriceText))
                .ToList();
        }

        #endregion

        #region Public Methods

        /// <inheritdoc />
        public Awaitable<PurchaseOutcome> PurchaseAsync(ProductId product, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (_catalog.Find(product ?? throw new ArgumentNullException(nameof(product))) is null)
            {
                return Awaitables.FromResult(PurchaseOutcome.UnknownProduct);
            }

            var receipt = new PurchaseReceipt(product, ReceiptPrefix + _nextReceipt.ToString(CultureInfo.InvariantCulture));
            _nextReceipt++;
            _receipts.Add(receipt);
            return Awaitables.FromResult(PurchaseOutcome.Purchased(receipt));
        }

        /// <inheritdoc />
        public Awaitable<IReadOnlyList<PurchaseReceipt>> RestoreAsync(CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            return Awaitables.FromResult<IReadOnlyList<PurchaseReceipt>>(_receipts.ToArray());
        }

        #endregion
    }
}
