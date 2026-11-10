using UnityEngine;

namespace CatsDice.Presentation.App
{
    /// <summary>What the composition root needs to decide: which services to bind and where saves live. One asset per build flavour.</summary>
    [CreateAssetMenu(fileName = "ServicesProfile", menuName = "CatsDice/Services Profile")]
    public sealed class ServicesProfile : ScriptableObject
    {
        #region Serialized Fields

        [SerializeField]
        private ServicesMode _mode = ServicesMode.Local;

        [SerializeField]
        private string _saveFolder = "saves";

        [SerializeField]
        private int _leaderboardBots = 199;

        #endregion

        #region Properties

        /// <summary>Which implementations to bind.</summary>
        public ServicesMode Mode => _mode;

        /// <summary>The folder under the persistent data path that holds the save slots.</summary>
        public string SaveFolder => _saveFolder;

        /// <summary>How many bot cats the local leaderboard shows per day.</summary>
        public int LeaderboardBots => _leaderboardBots;

        #endregion
    }
}
