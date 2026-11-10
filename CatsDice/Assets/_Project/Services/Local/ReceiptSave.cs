using System;

namespace CatsDice.Services.Local
{
    /// <summary>One local receipt as saved. Pure data for the serializer.</summary>
    [Serializable]
    public sealed class ReceiptSave
    {
        /// <summary>The product key.</summary>
        public string Product = string.Empty;

        /// <summary>The receipt id the local store issued.</summary>
        public string ReceiptId = string.Empty;
    }
}
