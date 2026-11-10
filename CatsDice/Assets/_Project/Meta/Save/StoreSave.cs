using System;

namespace CatsDice.Meta.Save
{
    /// <summary>Purchases as saved. Pure data for the serializer.</summary>
    [Serializable]
    public sealed class StoreSave
    {
        /// <summary>Entitlement ids held, in the order granted.</summary>
        public string[] Entitlements = Array.Empty<string>();

        /// <summary>Receipt ids already applied, oldest first.</summary>
        public string[] Receipts = Array.Empty<string>();
    }
}
