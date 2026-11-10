using System;

namespace CatsDice.Services.Local
{
    /// <summary>The local store's receipts as saved, so a restore after a relaunch finds them. Pure data for the serializer.</summary>
    [Serializable]
    public sealed class ReceiptsSave
    {
        /// <summary>The number the next receipt gets.</summary>
        public int NextReceipt = 1;

        /// <summary>Every receipt issued, oldest first.</summary>
        public ReceiptSave[] Receipts = Array.Empty<ReceiptSave>();
    }
}
