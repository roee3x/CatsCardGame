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
    /// receipts are kept in a save slot, and restore returns every receipt ever issued on the device. The profile still
    /// grants by receipt, so the purchase and the restore flows are the real ones.
    /// </summary>
    public sealed class LocalPurchaseService : IPurchaseService
    {
        #region Constants

        private const string ReceiptPrefix = "local-";
        private const string DefaultPriceText = "$0.99";

        #endregion

        #region Fields

        private readonly StoreCatalog _catalog;
        private readonly ISaveSlot<ReceiptsSave> _slot;
        private readonly List<PurchaseReceipt> _receipts = new List<PurchaseReceipt>();
        private int _nextReceipt = 1;

        #endregion

        #region Properties

        /// <summary>Placeholder price texts for the standard products, until the store supplies real ones.</summary>
        public static IReadOnlyDictionary<ProductId, string> PlaceholderPrices { get; } = new Dictionary<ProductId, string>
        {
            [ProductId.RemoveAds] = "$2.99",
            [ProductId.StarterPack] = "$1.99",
            [ProductId.YarnPack] = DefaultPriceText,
        };

        /// <inheritdoc />
        public IReadOnlyList<StoreListing> Listings { get; }

        /// <summary>Every receipt issued on this device, oldest first.</summary>
        public IReadOnlyList<PurchaseReceipt> Receipts => _receipts;

        #endregion

        #region Constructors

        /// <summary>Creates the service over a catalog and the slot its receipts live in.</summary>
        /// <param name="catalog">The products on sale.</param>
        /// <param name="priceTexts">Price text per product; a product without one shows a default.</param>
        /// <param name="slot">Where the receipts are kept between launches.</param>
        public LocalPurchaseService(StoreCatalog catalog, IReadOnlyDictionary<ProductId, string> priceTexts, ISaveSlot<ReceiptsSave> slot)
        {
            _catalog = catalog ?? throw new ArgumentNullException(nameof(catalog));
            if (priceTexts is null)
            {
                throw new ArgumentNullException(nameof(priceTexts));
            }

            _slot = slot ?? throw new ArgumentNullException(nameof(slot));
            Listings = catalog.Products
                .Select(product => new StoreListing(product.Id, priceTexts.TryGetValue(product.Id, out string text) ? text : DefaultPriceText))
                .ToList();
            LoadReceipts();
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
            SaveReceipts();
            return Awaitables.FromResult(PurchaseOutcome.Purchased(receipt));
        }

        /// <inheritdoc />
        public Awaitable<IReadOnlyList<PurchaseReceipt>> RestoreAsync(CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            return Awaitables.FromResult<IReadOnlyList<PurchaseReceipt>>(_receipts.ToArray());
        }

        #endregion

        #region Private Methods

        private void LoadReceipts()
        {
            SlotReadResult<ReceiptsSave> read = _slot.Read();
            if (!read.HasValue)
            {
                return;
            }

            foreach (ReceiptSave entry in read.Value!.Receipts)
            {
                if (!string.IsNullOrWhiteSpace(entry.Product) && !string.IsNullOrWhiteSpace(entry.ReceiptId))
                {
                    _receipts.Add(new PurchaseReceipt(new ProductId(entry.Product), entry.ReceiptId));
                }
            }

            _nextReceipt = Math.Max(_nextReceipt, read.Value.NextReceipt);
        }

        private void SaveReceipts()
        {
            var save = new ReceiptsSave
            {
                NextReceipt = _nextReceipt,
                Receipts = _receipts.Select(receipt => new ReceiptSave { Product = receipt.Product.Value, ReceiptId = receipt.ReceiptId }).ToArray(),
            };
            _slot.Write(save);
        }

        #endregion
    }
}
