using System.Collections.Generic;
using CatsDice.Core.Rules;

namespace CatsDice.Data
{
    /// <summary>
    /// Everything the game can show or play: the rules, the cats and the Quick Plans, with lookups from a rules id to
    /// the asset that carries its display text. The presentation depends on this, never on asset paths.
    /// </summary>
    public interface IContentCatalog
    {
        /// <summary>The rules asset.</summary>
        RulesAsset RulesAsset { get; }

        /// <summary>The validated rules built from the data, cached after the first call.</summary>
        RulesDefinition Rules { get; }

        /// <summary>The playable cats, in roster order.</summary>
        IReadOnlyList<CatAsset> Cats { get; }

        /// <summary>The Quick Plans, in bar order.</summary>
        IReadOnlyList<QuickPlanAsset> Plans { get; }

        /// <summary>The Deed asset behind an id, or null.</summary>
        /// <param name="id">The Deed id.</param>
        /// <returns>The asset, or null when unknown.</returns>
        DeedAsset? FindDeed(DeedId id);

        /// <summary>The Art asset behind an id, or null.</summary>
        /// <param name="id">The Art id.</param>
        /// <returns>The asset, or null when unknown.</returns>
        ArtAsset? FindArt(ArtId id);

        /// <summary>The rank asset behind an id, or null.</summary>
        /// <param name="id">The rank id.</param>
        /// <returns>The asset, or null when unknown.</returns>
        RankAsset? FindRank(RankId id);

        /// <summary>The hazard asset behind an id, or null.</summary>
        /// <param name="id">The hazard id.</param>
        /// <returns>The asset, or null when unknown.</returns>
        HazardAsset? FindHazard(HazardId id);

        /// <summary>The room asset behind an id, or null.</summary>
        /// <param name="id">The room id.</param>
        /// <returns>The asset, or null when unknown.</returns>
        RoomAsset? FindRoom(RoomId id);

        /// <summary>The cat asset behind an id, or null.</summary>
        /// <param name="id">The cat id.</param>
        /// <returns>The asset, or null when unknown.</returns>
        CatAsset? FindCat(CatId id);

        /// <summary>The Quick Plan asset behind an id, or null.</summary>
        /// <param name="id">The plan id.</param>
        /// <returns>The asset, or null when unknown.</returns>
        QuickPlanAsset? FindPlan(PlanId id);
    }
}
