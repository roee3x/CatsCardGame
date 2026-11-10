using System;
using System.Collections.Generic;

namespace CatsDice.Meta.Yarn
{
    /// <summary>
    /// Every grant and spend of Yarn, in order, with the balance after each. The balance is never negative: a spend
    /// the balance cannot cover is refused, not clamped. Yarn is never spent inside a run, so the ledger only moves
    /// between runs, and only through the profile.
    /// </summary>
    public sealed class YarnLedger
    {
        #region Fields

        private readonly List<YarnEntry> _entries = new List<YarnEntry>();

        #endregion

        #region Properties

        /// <summary>The Yarn at hand.</summary>
        public int Balance => _entries.Count == 0 ? 0 : _entries[_entries.Count - 1].BalanceAfter;

        /// <summary>Every movement, oldest first.</summary>
        public IReadOnlyList<YarnEntry> Entries => _entries;

        #endregion

        #region Constructors

        /// <summary>Creates an empty ledger.</summary>
        public YarnLedger()
        {
        }

        /// <summary>Restores a ledger from saved entries, checking that sequences and balances chain.</summary>
        /// <param name="entries">The saved entries, in order.</param>
        /// <exception cref="ArgumentException">The entries do not form a consistent ledger.</exception>
        public YarnLedger(IEnumerable<YarnEntry> entries)
        {
            if (entries is null)
            {
                throw new ArgumentNullException(nameof(entries));
            }

            foreach (YarnEntry entry in entries)
            {
                if (entry.Sequence != _entries.Count + 1)
                {
                    throw new ArgumentException($"Ledger entry {entry.Sequence} is out of sequence; expected {_entries.Count + 1}.", nameof(entries));
                }

                if (entry.BalanceAfter != Balance + entry.Delta)
                {
                    throw new ArgumentException($"Ledger entry {entry.Sequence} balance {entry.BalanceAfter} does not follow from {Balance} {entry.Delta:+#;-#}.", nameof(entries));
                }

                _entries.Add(entry);
            }
        }

        #endregion

        #region Internal Methods

        /// <summary>Adds Yarn. Only the profile calls this, for a run reward or a purchase.</summary>
        /// <param name="amount">How much, positive.</param>
        /// <param name="reason">Why.</param>
        /// <param name="utcNow">When.</param>
        /// <returns>The entry written.</returns>
        internal YarnEntry Grant(int amount, YarnReason reason, DateTime utcNow)
        {
            if (amount <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(amount), amount, "A grant adds Yarn.");
            }

            return Append(amount, reason, utcNow);
        }

        /// <summary>Takes Yarn when the balance covers it. Only the profile calls this, for a Court unlock.</summary>
        /// <param name="amount">How much, positive.</param>
        /// <param name="reason">Why.</param>
        /// <param name="utcNow">When.</param>
        /// <returns>True when the Yarn was taken; false when the balance was too low and nothing changed.</returns>
        internal bool TrySpend(int amount, YarnReason reason, DateTime utcNow)
        {
            if (amount <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(amount), amount, "A spend takes Yarn.");
            }

            if (Balance < amount)
            {
                return false;
            }

            Append(-amount, reason, utcNow);
            return true;
        }

        #endregion

        #region Private Methods

        private YarnEntry Append(int delta, YarnReason reason, DateTime utcNow)
        {
            var entry = new YarnEntry(_entries.Count + 1, utcNow, delta, reason, Balance + delta);
            _entries.Add(entry);
            return entry;
        }

        #endregion
    }
}
