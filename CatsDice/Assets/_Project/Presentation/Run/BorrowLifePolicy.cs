using System;
using CatsDice.Meta.Profile;
using CatsDice.Meta.Runs;

namespace CatsDice.Presentation.Run
{
    /// <summary>
    /// Decides what the Baron offers when the last life is at stake. The engine already refuses a second borrow and
    /// a borrow in a ranked run; this adds the business side: Remove Ads owners borrow for free, everyone else watches
    /// a rewarded ad when one is loaded.
    /// </summary>
    public sealed class BorrowLifePolicy
    {
        /// <summary>The offer for this run and profile.</summary>
        /// <param name="run">The run at stake.</param>
        /// <param name="profile">The player's profile.</param>
        /// <param name="adReady">Whether a rewarded ad is loaded.</param>
        /// <returns>What to offer.</returns>
        public BorrowOffer Decide(ActiveRun run, ProfileModel profile, bool adReady)
        {
            if (run is null)
            {
                throw new ArgumentNullException(nameof(run));
            }

            if (profile is null)
            {
                throw new ArgumentNullException(nameof(profile));
            }

            if (!run.Engine.Setup.Options.AllowBorrowLife || run.Engine.State.BorrowedLife)
            {
                return BorrowOffer.NotAllowed;
            }

            if (profile.HasRemoveAds)
            {
                return BorrowOffer.Free;
            }

            return adReady ? BorrowOffer.WatchAd : BorrowOffer.AdNotReady;
        }
    }
}
