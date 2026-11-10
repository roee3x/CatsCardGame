namespace CatsDice.Services.Abstractions
{
    /// <summary>How a purchase went at the store. The profile's own status (applied, duplicate) comes after.</summary>
    public enum StorePurchaseStatus
    {
        /// <summary>Paid; the receipt is attached.</summary>
        Purchased,

        /// <summary>The player backed out.</summary>
        Cancelled,

        /// <summary>The store refused or the connection failed.</summary>
        Failed,

        /// <summary>The store does not sell this product.</summary>
        UnknownProduct,
    }
}
