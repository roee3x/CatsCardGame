using System;

namespace CatsDice.Meta.Save
{
    /// <summary>The daily standing as saved. Pure data for the serializer.</summary>
    [Serializable]
    public sealed class DailySave
    {
        /// <summary>The UTC day of the last ranked attempt as a round-trip ("o") timestamp; empty before the first.</summary>
        public string LastAttemptDay = string.Empty;

        /// <summary>Consecutive days as of the last attempt.</summary>
        public int Streak;

        /// <summary>The best quest reached in a ranked run.</summary>
        public int BestQuest;

        /// <summary>Ranked attempts ever started.</summary>
        public int Attempts;
    }
}
