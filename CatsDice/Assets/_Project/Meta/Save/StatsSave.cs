using System;

namespace CatsDice.Meta.Save
{
    /// <summary>Lifetime counters as saved. Pure data for the serializer.</summary>
    [Serializable]
    public sealed class StatsSave
    {
        /// <summary>Runs finished.</summary>
        public int Runs;

        /// <summary>The highest quest reached.</summary>
        public int BestQuest;

        /// <summary>Quests reached over all runs.</summary>
        public int QuestsPlayed;

        /// <summary>Lives lost over all runs.</summary>
        public int LivesLost;
    }
}
