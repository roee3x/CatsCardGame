using System;

namespace CatsDice.Meta.Save
{
    /// <summary>The Court as saved. Pure data for the serializer.</summary>
    [Serializable]
    public sealed class CourtSave
    {
        /// <summary>Cat ids owned, in unlock order.</summary>
        public string[] Unlocked = Array.Empty<string>();

        /// <summary>The cat id played; empty means the starter.</summary>
        public string Selected = string.Empty;
    }
}
