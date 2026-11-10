using System;

namespace CatsDice.Services.Local
{
    /// <summary>The local anonymous identity as saved. Pure data for the serializer.</summary>
    [Serializable]
    public sealed class IdentitySave
    {
        /// <summary>The stable player id.</summary>
        public string Id = string.Empty;
    }
}
