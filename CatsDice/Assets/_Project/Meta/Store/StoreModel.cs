using System;
using System.Collections.Generic;

namespace CatsDice.Meta.Store
{
    /// <summary>
    /// What the profile has bought: the rights it holds and the receipts already applied, so a receipt replayed by the
    /// store (restore purchases, a retried callback) grants nothing twice. The profile applies the grants themselves.
    /// </summary>
    public sealed class StoreModel
    {
        #region Fields

        private readonly List<EntitlementId> _entitlements = new List<EntitlementId>();
        private readonly List<string> _receipts = new List<string>();

        #endregion

        #region Properties

        /// <summary>The rights held, in the order granted.</summary>
        public IReadOnlyList<EntitlementId> Entitlements => _entitlements;

        /// <summary>The receipt ids already applied, oldest first.</summary>
        public IReadOnlyList<string> Receipts => _receipts;

        #endregion

        #region Constructors

        /// <summary>Creates an empty record.</summary>
        public StoreModel()
        {
        }

        /// <summary>Restores from saved state; repeats are dropped.</summary>
        /// <param name="entitlements">The rights held.</param>
        /// <param name="receipts">The receipt ids already applied.</param>
        internal StoreModel(IEnumerable<EntitlementId> entitlements, IEnumerable<string> receipts)
        {
            foreach (EntitlementId entitlement in entitlements ?? throw new ArgumentNullException(nameof(entitlements)))
            {
                AddEntitlement(entitlement);
            }

            foreach (string receipt in receipts ?? throw new ArgumentNullException(nameof(receipts)))
            {
                TryRecordReceipt(receipt);
            }
        }

        #endregion

        #region Public Methods

        /// <summary>Whether a right is held.</summary>
        /// <param name="entitlement">The right.</param>
        /// <returns>True when held.</returns>
        public bool Has(EntitlementId entitlement) => _entitlements.Contains(entitlement);

        #endregion

        #region Internal Methods

        /// <summary>Marks a receipt as applied.</summary>
        /// <param name="receiptId">The store's receipt or order id.</param>
        /// <returns>True the first time; false when the receipt was applied before.</returns>
        internal bool TryRecordReceipt(string receiptId)
        {
            if (string.IsNullOrWhiteSpace(receiptId))
            {
                throw new ArgumentException("A receipt needs an id.", nameof(receiptId));
            }

            if (_receipts.Contains(receiptId))
            {
                return false;
            }

            _receipts.Add(receiptId);
            return true;
        }

        /// <summary>Grants a right.</summary>
        /// <param name="entitlement">The right.</param>
        /// <returns>True when it was not held before.</returns>
        internal bool AddEntitlement(EntitlementId entitlement)
        {
            if (Has(entitlement ?? throw new ArgumentNullException(nameof(entitlement))))
            {
                return false;
            }

            _entitlements.Add(entitlement);
            return true;
        }

        #endregion
    }
}
