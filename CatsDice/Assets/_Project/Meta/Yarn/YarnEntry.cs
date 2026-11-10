using System;

namespace CatsDice.Meta.Yarn
{
    /// <summary>One movement of Yarn.</summary>
    public sealed record YarnEntry
    {
        /// <summary>Creates an entry.</summary>
        /// <param name="sequence">Position in the ledger, from 1.</param>
        /// <param name="utcTime">When it happened.</param>
        /// <param name="delta">Yarn added (positive) or spent (negative).</param>
        /// <param name="reason">Why.</param>
        /// <param name="balanceAfter">The balance once applied.</param>
        public YarnEntry(int sequence, DateTime utcTime, int delta, YarnReason reason, int balanceAfter)
        {
            if (sequence < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(sequence), sequence, "Ledger sequences start at 1.");
            }

            if (delta == 0)
            {
                throw new ArgumentOutOfRangeException(nameof(delta), delta, "A ledger entry moves Yarn.");
            }

            if (balanceAfter < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(balanceAfter), balanceAfter, "Yarn never goes negative.");
            }

            Sequence = sequence;
            UtcTime = utcTime;
            Delta = delta;
            Reason = reason ?? throw new ArgumentNullException(nameof(reason));
            BalanceAfter = balanceAfter;
        }

        /// <summary>Position in the ledger, from 1.</summary>
        public int Sequence { get; }

        /// <summary>When it happened.</summary>
        public DateTime UtcTime { get; }

        /// <summary>Yarn added (positive) or spent (negative).</summary>
        public int Delta { get; }

        /// <summary>Why.</summary>
        public YarnReason Reason { get; }

        /// <summary>The balance once applied.</summary>
        public int BalanceAfter { get; }
    }
}
