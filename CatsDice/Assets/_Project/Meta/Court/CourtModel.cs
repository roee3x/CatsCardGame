using System;
using System.Collections.Generic;
using CatsDice.Core.Rules;
using CatsDice.Meta.Yarn;

namespace CatsDice.Meta.Court
{
    /// <summary>The cats a profile owns and the one it plays. The starter is always owned; unlocking spends through the ledger.</summary>
    public sealed class CourtModel
    {
        #region Fields

        private readonly CourtCatalog _catalog;
        private readonly List<CatId> _unlocked = new List<CatId>();

        #endregion

        #region Properties

        /// <summary>The cat played in the next run.</summary>
        public CatId Selected { get; private set; }

        /// <summary>The cats owned, in unlock order; the starter first.</summary>
        public IReadOnlyList<CatId> Unlocked => _unlocked;

        #endregion

        #region Constructors

        /// <summary>Creates a Court with only the starter, selected.</summary>
        /// <param name="catalog">The starter and the prices.</param>
        public CourtModel(CourtCatalog catalog)
        {
            _catalog = catalog ?? throw new ArgumentNullException(nameof(catalog));
            _unlocked.Add(catalog.Starter);
            Selected = catalog.Starter;
        }

        /// <summary>Restores a Court from saved state. The starter is always added; the selection must be owned.</summary>
        /// <param name="catalog">The starter and the prices.</param>
        /// <param name="unlocked">The cats owned, in unlock order.</param>
        /// <param name="selected">The cat played.</param>
        /// <exception cref="ArgumentException">The selected cat is not owned.</exception>
        internal CourtModel(CourtCatalog catalog, IEnumerable<CatId> unlocked, CatId selected)
            : this(catalog)
        {
            foreach (CatId cat in unlocked ?? throw new ArgumentNullException(nameof(unlocked)))
            {
                Grant(cat);
            }

            if (!Select(selected ?? throw new ArgumentNullException(nameof(selected))))
            {
                throw new ArgumentException($"The selected cat '{selected}' is not owned.", nameof(selected));
            }
        }

        #endregion

        #region Public Methods

        /// <summary>Whether a cat is owned.</summary>
        /// <param name="cat">The cat.</param>
        /// <returns>True when owned.</returns>
        public bool IsUnlocked(CatId cat) => _unlocked.Contains(cat);

        #endregion

        #region Internal Methods

        /// <summary>Buys a cat with Yarn. Only the profile calls this, so the ledger it spends from is the profile's.</summary>
        /// <param name="cat">The cat.</param>
        /// <param name="yarn">The ledger the price is taken from.</param>
        /// <param name="utcNow">When.</param>
        /// <returns>What happened; only <see cref="UnlockOutcome.Unlocked"/> changes anything.</returns>
        internal UnlockOutcome Unlock(CatId cat, YarnLedger yarn, DateTime utcNow)
        {
            if (yarn is null)
            {
                throw new ArgumentNullException(nameof(yarn));
            }

            if (IsUnlocked(cat))
            {
                return UnlockOutcome.AlreadyUnlocked;
            }

            if (!_catalog.TryGetPrice(cat, out int price))
            {
                return UnlockOutcome.NotForSale;
            }

            if (!yarn.TrySpend(price, YarnReason.CatUnlock, utcNow))
            {
                return UnlockOutcome.NotEnoughYarn;
            }

            _unlocked.Add(cat);
            return UnlockOutcome.Unlocked;
        }

        /// <summary>Picks the cat for the next run.</summary>
        /// <param name="cat">The cat; must be owned.</param>
        /// <returns>True when selected; false when the cat is not owned and the selection stays.</returns>
        internal bool Select(CatId cat)
        {
            if (!IsUnlocked(cat))
            {
                return false;
            }

            Selected = cat;
            return true;
        }

        /// <summary>Adds a cat without payment: a store pack or a restored save.</summary>
        /// <param name="cat">The cat.</param>
        /// <returns>True when the cat was not owned before.</returns>
        internal bool Grant(CatId cat)
        {
            if (IsUnlocked(cat ?? throw new ArgumentNullException(nameof(cat))))
            {
                return false;
            }

            _unlocked.Add(cat);
            return true;
        }

        #endregion
    }
}
