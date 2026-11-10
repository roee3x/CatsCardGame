namespace CatsDice.Meta.Store
{
    /// <summary>What happened to a verified purchase.</summary>
    public enum PurchaseStatus
    {
        /// <summary>The grants were applied.</summary>
        Applied = 0,

        /// <summary>The receipt was applied before; nothing changed.</summary>
        DuplicateReceipt = 1,

        /// <summary>The product is not in the catalog; nothing changed.</summary>
        UnknownProduct = 2,
    }
}
