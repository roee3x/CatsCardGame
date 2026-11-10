using System;

namespace CatsDice.Meta.Save
{
    /// <summary>One ledger entry as saved. Pure data for the serializer.</summary>
    [Serializable]
    public sealed class YarnEntrySave
    {
        /// <summary>Position in the ledger, from 1.</summary>
        public int Sequence;

        /// <summary>When, as a round-trip ("o") UTC timestamp.</summary>
        public string Utc = string.Empty;

        /// <summary>Yarn added (positive) or spent (negative).</summary>
        public int Delta;

        /// <summary>The reason id.</summary>
        public string Reason = string.Empty;

        /// <summary>The balance once applied.</summary>
        public int BalanceAfter;
    }
}
