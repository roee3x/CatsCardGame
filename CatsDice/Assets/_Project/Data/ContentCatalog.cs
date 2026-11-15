using System;
using System.Collections.Generic;
using System.Linq;
using CatsDice.Core.Rules;
using UnityEngine;

namespace CatsDice.Data
{
    /// <summary>
    /// The one asset the game loads: the rules plus the cat roster and the Quick Plans. The composition root hands it
    /// to everything as <see cref="IContentCatalog"/>.
    /// </summary>
    [CreateAssetMenu(menuName = "CatsDice/Content Catalog", fileName = "ContentCatalog")]
    public sealed class ContentCatalog : ScriptableObject, IContentCatalog
    {
        #region Serialized Fields

        [SerializeField] private RulesAsset? _rules;
        [SerializeField] private CatAsset[] _cats = Array.Empty<CatAsset>();
        [SerializeField] private QuickPlanAsset[] _plans = Array.Empty<QuickPlanAsset>();

        #endregion

        #region Fields

        [NonSerialized] private RulesDefinition? _rulesCache;

        #endregion

        #region Properties

        /// <inheritdoc />
        public RulesAsset RulesAsset => _rules ?? throw new InvalidOperationException($"Content catalog '{name}' has no rules asset.");

        /// <inheritdoc />
        public RulesDefinition Rules => _rulesCache ??= RulesAsset.ToDefinition();

        /// <inheritdoc />
        public IReadOnlyList<CatAsset> Cats => _cats;

        /// <inheritdoc />
        public IReadOnlyList<QuickPlanAsset> Plans => _plans;

        #endregion

        #region Public Methods

        /// <inheritdoc />
        public DeedAsset? FindDeed(DeedId id) => Find(RulesAsset.Deeds, id.Value);

        /// <inheritdoc />
        public ArtAsset? FindArt(ArtId id) => Find(RulesAsset.Arts, id.Value);

        /// <inheritdoc />
        public RankAsset? FindRank(RankId id) => Find(RulesAsset.Ranks, id.Value);

        /// <inheritdoc />
        public HazardAsset? FindHazard(HazardId id) => Find(RulesAsset.LifeLossHazards, id.Value);

        /// <inheritdoc />
        public RoomAsset? FindRoom(RoomId id) => Find(RulesAsset.Rooms, id.Value);

        /// <inheritdoc />
        public CatAsset? FindCat(CatId id) => Find(_cats, id.Value);

        /// <inheritdoc />
        public QuickPlanAsset? FindPlan(PlanId id) => Find(_plans, id.Value);

        #endregion

        #region Internal Methods

        /// <summary>Sets the references. Used by the content bootstrap.</summary>
        /// <param name="rules">The rules asset.</param>
        /// <param name="cats">The roster, in order.</param>
        /// <param name="plans">The Quick Plans, in bar order.</param>
        internal void Define(RulesAsset rules, CatAsset[] cats, QuickPlanAsset[] plans)
        {
            _rules = rules ?? throw new ArgumentNullException(nameof(rules));
            _cats = cats ?? throw new ArgumentNullException(nameof(cats));
            _plans = plans ?? throw new ArgumentNullException(nameof(plans));
            _rulesCache = null;
        }

        /// <summary>
        /// Drops the cached rules so the next <see cref="Rules"/> read rebuilds them from the assets. Editor tools call
        /// it before checking content, because Inspector edits to a Deed, Art or rank asset do not reach this instance.
        /// </summary>
        internal void ResetRulesCache() => _rulesCache = null;

        #endregion

        #region Private Methods

        private static TAsset? Find<TAsset>(IEnumerable<TAsset> assets, string id) where TAsset : ContentAsset =>
            assets.FirstOrDefault(asset => asset.Id == id);

        #endregion
    }
}
