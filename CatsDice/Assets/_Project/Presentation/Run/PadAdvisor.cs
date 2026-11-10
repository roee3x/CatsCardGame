using System;
using System.Collections.Generic;
using System.Linq;
using CatsDice.Core.Rules;

namespace CatsDice.Presentation.Run
{
    /// <summary>Recommends which pad to give up: one whose Art is not owned costs nothing; otherwise the cheapest owned Art goes.</summary>
    public static class PadAdvisor
    {
        /// <summary>The pad to pre-highlight in the chooser.</summary>
        /// <param name="model">The run as it stands.</param>
        /// <returns>The recommended pad.</returns>
        public static Pad Recommend(RunViewModel model)
        {
            if (model is null)
            {
                throw new ArgumentNullException(nameof(model));
            }

            IReadOnlyDictionary<ArtId, RunViewModel.ArtRow> arts = model.Arts.ToDictionary(art => art.Id);
            IReadOnlyList<RunViewModel.PadRow> intact = model.Pads.Where(pad => pad.IsIntact).ToList();
            if (intact.Count == 0)
            {
                throw new InvalidOperationException("No pad is intact; there is nothing to recommend.");
            }

            return intact
                .OrderBy(pad => CostOfLosing(pad, arts))
                .ThenBy(pad => pad.Pad)
                .First()
                .Pad;
        }

        /// <summary>Zero when no owned Art sits on the pad, else that Art's cost.</summary>
        private static int CostOfLosing(RunViewModel.PadRow pad, IReadOnlyDictionary<ArtId, RunViewModel.ArtRow> arts) =>
            pad.Art != null && arts.TryGetValue(pad.Art, out RunViewModel.ArtRow art) && art.Owned ? art.Cost : 0;
    }
}
