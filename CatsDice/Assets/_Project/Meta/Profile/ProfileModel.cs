using System;
using System.Collections.Generic;
using CatsDice.Core.Rules;
using CatsDice.Core.State;
using CatsDice.Meta.Codex;
using CatsDice.Meta.Court;
using CatsDice.Meta.Daily;
using CatsDice.Meta.Store;
using CatsDice.Meta.Yarn;

namespace CatsDice.Meta.Profile
{
    /// <summary>
    /// The one mutable object outside a run: Yarn, the Court, the codex, the daily standing, purchases, settings and
    /// counters. Anything that touches more than one part goes through a method here, so the parts never reach into
    /// each other. Time arrives as an argument; the caller reads the clock.
    /// </summary>
    public sealed class ProfileModel
    {
        #region Constants

        /// <summary>The save format version this build writes. Bump it with a migration step when the shape changes.</summary>
        public const int CurrentVersion = 1;

        #endregion

        #region Constructors

        /// <summary>Creates a brand-new profile: no Yarn, the starter cat, nothing met, nothing bought.</summary>
        /// <param name="content">The content the profile lives on.</param>
        public ProfileModel(MetaContent content)
            : this(content, ProfileParts.Fresh(content ?? throw new ArgumentNullException(nameof(content))))
        {
        }

        /// <summary>Assembles a profile from its parts. Used when restoring a save.</summary>
        /// <param name="content">The content the profile lives on.</param>
        /// <param name="parts">The sub-models.</param>
        internal ProfileModel(MetaContent content, ProfileParts parts)
        {
            Content = content ?? throw new ArgumentNullException(nameof(content));
            if (parts is null)
            {
                throw new ArgumentNullException(nameof(parts));
            }

            Yarn = parts.Yarn;
            Court = parts.Court;
            Codex = parts.Codex;
            Daily = parts.Daily;
            Store = parts.Store;
            Settings = parts.Settings;
            Stats = parts.Stats;
            Tutorial = parts.Tutorial;
        }

        #endregion

        #region Properties

        /// <summary>The content the profile lives on.</summary>
        public MetaContent Content { get; }

        /// <summary>Every grant and spend of Yarn.</summary>
        public YarnLedger Yarn { get; }

        /// <summary>The cats owned and the one played.</summary>
        public CourtModel Court { get; }

        /// <summary>The hazards met.</summary>
        public CodexProgress Codex { get; }

        /// <summary>The Quest of the Day standing.</summary>
        public DailyProgress Daily { get; }

        /// <summary>Rights held and receipts applied.</summary>
        public StoreModel Store { get; }

        /// <summary>The player's switches.</summary>
        public ProfileSettings Settings { get; private set; }

        /// <summary>Lifetime counters.</summary>
        public LifetimeStats Stats { get; }

        /// <summary>One-time explanations seen.</summary>
        public TutorialProgress Tutorial { get; }

        /// <summary>True when the profile holds the Remove Ads right.</summary>
        public bool HasRemoveAds => Store.Has(EntitlementId.RemoveAds);

        #endregion

        #region Public Methods

        /// <summary>The Quest of the Day for a moment, drawn from this content's roster.</summary>
        /// <param name="utcNow">The moment, in UTC.</param>
        /// <returns>The quest.</returns>
        public DailyQuest DailyQuestFor(DateTime utcNow) => DailyCalendar.For(utcNow, Content.Run.Roster);

        /// <summary>Uses the ranked attempt of a daily quest's day.</summary>
        /// <param name="quest">The quest about to be played.</param>
        /// <returns>Accepted with the new streak, or refused when that day's attempt was already used.</returns>
        public DailyAttemptResult BeginDailyAttempt(DailyQuest quest) =>
            Daily.BeginAttempt((quest ?? throw new ArgumentNullException(nameof(quest))).Day);

        /// <summary>
        /// Books a finished run: grants the Yarn the policy awards, unlocks codex tales for hazards met, updates the
        /// counters and, for a ranked daily run, the daily best.
        /// </summary>
        /// <param name="summary">The run as the engine summarised it.</param>
        /// <param name="hazardsMet">The hazards lives were lost to, in order; repeats are fine.</param>
        /// <param name="rankedDaily">True when the run was the day's ranked attempt.</param>
        /// <param name="utcNow">When.</param>
        /// <returns>What changed, for the end-of-run screen.</returns>
        public RunCompletion CompleteRun(RunSummary summary, IReadOnlyList<HazardId> hazardsMet, bool rankedDaily, DateTime utcNow)
        {
            if (summary is null)
            {
                throw new ArgumentNullException(nameof(summary));
            }

            if (hazardsMet is null)
            {
                throw new ArgumentNullException(nameof(hazardsMet));
            }

            int yarn = Content.Rewards.YarnFor(summary);
            if (yarn > 0)
            {
                Yarn.Grant(yarn, YarnReason.RunReward, utcNow);
            }

            var newEntries = new List<HazardId>();
            foreach (HazardId hazard in hazardsMet)
            {
                if (Codex.Record(hazard))
                {
                    newEntries.Add(hazard);
                }
            }

            bool newBest = Stats.Record(summary);
            bool newDailyBest = rankedDaily && Daily.RecordScore(summary.QuestReached);
            return new RunCompletion(yarn, newEntries, newBest, newDailyBest);
        }

        /// <summary>Buys a cat with Yarn from the ledger.</summary>
        /// <param name="cat">The cat.</param>
        /// <param name="utcNow">When.</param>
        /// <returns>What happened.</returns>
        public UnlockOutcome UnlockCat(CatId cat, DateTime utcNow) => Court.Unlock(cat, Yarn, utcNow);

        /// <summary>Applies a verified purchase once per receipt.</summary>
        /// <param name="product">The product bought.</param>
        /// <param name="receiptId">The store's receipt or order id.</param>
        /// <param name="utcNow">When.</param>
        /// <returns>The status and exactly what was granted.</returns>
        public PurchaseResult ApplyPurchase(ProductId product, string receiptId, DateTime utcNow)
        {
            StoreProduct? definition = Content.Store.Find(product ?? throw new ArgumentNullException(nameof(product)));
            if (definition is null)
            {
                return PurchaseResult.UnknownProduct;
            }

            if (!Store.TryRecordReceipt(receiptId))
            {
                return PurchaseResult.DuplicateReceipt;
            }

            if (definition.Yarn > 0)
            {
                Yarn.Grant(definition.Yarn, YarnReason.Purchase, utcNow);
            }

            return new PurchaseResult(PurchaseStatus.Applied, definition.Yarn, Grant(definition.Cats, Court.Grant), Grant(definition.Entitlements, Store.AddEntitlement));
        }

        /// <summary>Replaces the switches.</summary>
        /// <param name="settings">The new settings.</param>
        public void UpdateSettings(ProfileSettings settings) => Settings = settings ?? throw new ArgumentNullException(nameof(settings));

        #endregion

        #region Private Methods

        /// <summary>Applies a grant to each item and returns the ones that were new.</summary>
        private static IReadOnlyList<TItem> Grant<TItem>(IReadOnlyList<TItem> items, Func<TItem, bool> grant)
        {
            var granted = new List<TItem>();
            foreach (TItem item in items)
            {
                if (grant(item))
                {
                    granted.Add(item);
                }
            }

            return granted;
        }

        #endregion
    }
}
