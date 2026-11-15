using System;
using System.Linq;
using CatsDice.Core.Rules;
using UnityEngine;

namespace CatsDice.Data
{
    /// <summary>
    /// The whole ruleset as data: which Deeds, Arts, ranks, hazards and rooms exist, which Deed is the default, and the
    /// dice and loan knobs. <see cref="ToDefinition"/> builds the validated <see cref="RulesDefinition"/> the engine runs on.
    /// </summary>
    [CreateAssetMenu(menuName = "CatsDice/Rules", fileName = "NewRules.rules")]
    public sealed class RulesAsset : ScriptableObject
    {
        #region Serialized Fields

        [SerializeField] private int _version = 1;
        [SerializeField] private DeedAsset[] _deeds = Array.Empty<DeedAsset>();
        [SerializeField] private ArtAsset[] _arts = Array.Empty<ArtAsset>();
        [SerializeField] private RankAsset[] _ranks = Array.Empty<RankAsset>();
        [SerializeField] private HazardAsset[] _lifeLossHazards = Array.Empty<HazardAsset>();
        [SerializeField] private DeedAsset? _defaultDeed;
        [SerializeField] private RoomAsset[] _rooms = Array.Empty<RoomAsset>();
        [SerializeField] private int[] _winningOpenings = { 7, 11 };
        [SerializeField] private int[] _losingOpenings = { 2, 3, 12 };
        [SerializeField] private int _sevenOutTotal = 7;
        [SerializeField] private int _tributeMultiplier = 2;
        [SerializeField] private int _curiosityTributeMultiplier = 1;
        [SerializeField] private bool _curiosityLossCostsExtraLife = true;
        [SerializeField] private int _firstLoan = 1;
        [SerializeField] private int _loanStep = 2;
        [SerializeField] private int _bossLoanAndTributeFactor = 2;
        [SerializeField] private bool _markHitOnDoubles;
        [SerializeField] private int _carryCap = 10_000_000;
        [SerializeField] private int _whiskerSenseNotches = 3;

        #endregion

        #region Properties

        /// <summary>The rules version, stored in every save. A change that alters any run bumps it.</summary>
        public int Version => _version;

        /// <summary>The Deeds, in display order.</summary>
        public DeedAsset[] Deeds => _deeds;

        /// <summary>The Arts, in display order.</summary>
        public ArtAsset[] Arts => _arts;

        /// <summary>The ranks, lowest first.</summary>
        public RankAsset[] Ranks => _ranks;

        /// <summary>The hazards in the order lives are lost to them.</summary>
        public HazardAsset[] LifeLossHazards => _lifeLossHazards;

        /// <summary>The Deed that holds every unpledged Treat, or null while the asset is incomplete.</summary>
        public DeedAsset? DefaultDeed => _defaultDeed;

        /// <summary>The rooms of the House, first quest first.</summary>
        public RoomAsset[] Rooms => _rooms;

        #endregion

        #region Public Methods

        /// <summary>Builds the validated rules the engine runs on.</summary>
        /// <returns>The rules.</returns>
        /// <exception cref="InvalidOperationException">The default Deed is missing.</exception>
        /// <exception cref="RulesValidationException">The data does not form a playable ruleset.</exception>
        public RulesDefinition ToDefinition()
        {
            if (_defaultDeed is null)
            {
                throw new InvalidOperationException($"Rules asset '{name}' has no default Deed.");
            }

            var rules = new RulesDefinition(
                _deeds.Select(deed => deed.ToDefinition()).ToArray(),
                _arts.Select(art => art.ToDefinition()).ToArray(),
                _ranks.Select(rank => rank.ToDefinition()).ToArray(),
                _lifeLossHazards.Select(hazard => hazard.ToId()).ToArray(),
                new DeedId(_defaultDeed.Id))
            {
                Rooms = _rooms.Select(room => room.ToDefinition()).ToArray(),
                WinningOpenings = _winningOpenings.ToArray(),
                LosingOpenings = _losingOpenings.ToArray(),
                SevenOutTotal = _sevenOutTotal,
                TributeMultiplier = _tributeMultiplier,
                CuriosityTributeMultiplier = _curiosityTributeMultiplier,
                CuriosityLossCostsExtraLife = _curiosityLossCostsExtraLife,
                FirstLoan = _firstLoan,
                LoanStep = _loanStep,
                BossLoanAndTributeFactor = _bossLoanAndTributeFactor,
                MarkHitOnDoubles = _markHitOnDoubles,
                CarryCap = _carryCap,
                WhiskerSenseNotches = _whiskerSenseNotches,
            };

            return rules.Validate();
        }

        #endregion

        #region Internal Methods

        /// <summary>Sets the content references. Used by the content bootstrap.</summary>
        /// <param name="version">The rules version.</param>
        /// <param name="deeds">The Deeds, in display order.</param>
        /// <param name="arts">The Arts, in display order.</param>
        /// <param name="ranks">The ranks, lowest first.</param>
        /// <param name="lifeLossHazards">The hazards in life-loss order.</param>
        /// <param name="defaultDeed">The Deed that holds the remainder.</param>
        internal void Define(int version, DeedAsset[] deeds, ArtAsset[] arts, RankAsset[] ranks, HazardAsset[] lifeLossHazards, DeedAsset defaultDeed)
        {
            _version = version;
            _deeds = deeds ?? throw new ArgumentNullException(nameof(deeds));
            _arts = arts ?? throw new ArgumentNullException(nameof(arts));
            _ranks = ranks ?? throw new ArgumentNullException(nameof(ranks));
            _lifeLossHazards = lifeLossHazards ?? throw new ArgumentNullException(nameof(lifeLossHazards));
            _defaultDeed = defaultDeed ?? throw new ArgumentNullException(nameof(defaultDeed));
        }

        /// <summary>Sets the rooms. Used by the content bootstrap, after the hazards exist.</summary>
        /// <param name="rooms">The rooms, first quest first.</param>
        internal void DefineRooms(RoomAsset[] rooms) => _rooms = rooms ?? throw new ArgumentNullException(nameof(rooms));

        /// <summary>Sets the dice and loan knobs from a definition. Used by the content bootstrap.</summary>
        /// <param name="rules">The definition to copy the knobs from.</param>
        internal void CopyKnobs(RulesDefinition rules)
        {
            if (rules is null)
            {
                throw new ArgumentNullException(nameof(rules));
            }

            _winningOpenings = rules.WinningOpenings.ToArray();
            _losingOpenings = rules.LosingOpenings.ToArray();
            _sevenOutTotal = rules.SevenOutTotal;
            _tributeMultiplier = rules.TributeMultiplier;
            _curiosityTributeMultiplier = rules.CuriosityTributeMultiplier;
            _curiosityLossCostsExtraLife = rules.CuriosityLossCostsExtraLife;
            _firstLoan = rules.FirstLoan;
            _loanStep = rules.LoanStep;
            _bossLoanAndTributeFactor = rules.BossLoanAndTributeFactor;
            _markHitOnDoubles = rules.MarkHitOnDoubles;
            _carryCap = rules.CarryCap;
            _whiskerSenseNotches = rules.WhiskerSenseNotches;
        }

        #endregion
    }
}
