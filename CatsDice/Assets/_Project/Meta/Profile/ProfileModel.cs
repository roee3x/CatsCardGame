using System;
using System.Collections.Generic;
using CatsDice.Core.Rules;
using CatsDice.Core.State;
using CatsDice.Meta.Codex;
using CatsDice.Meta.Court;
using CatsDice.Meta.Daily;
using CatsDice.Meta.House;
using CatsDice.Meta.Runs;
using CatsDice.Meta.Store;
using CatsDice.Meta.Yarn;

namespace CatsDice.Meta.Profile
{
    /// <summary>
    /// The one mutable object outside a run: Yarn, the Court, the codex, the House, the daily standing, purchases,
    /// settings and counters. The parts expose their state and only this class changes them (their mutators are internal), so every
    /// rule about what a run, a purchase or a tap may change has one owner. Time arrives as an argument; the caller
    /// reads the clock.
    /// </summary>
    public sealed class ProfileModel
    {
        #region Constants

        /// <summary>The save format version this build writes. Bump it with a migration step when the shape changes.</summary>
        public const int CurrentVersion = 2;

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

        /// <summary>The rooms conquered across runs; their upgrades apply to every run.</summary>
        public HouseProgress House { get; }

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
            House = parts.House;
            Store = parts.Store;
            Settings = parts.Settings;
            Stats = parts.Stats;
            Tutorial = parts.Tutorial;
        }

        #endregion

        #region Public Methods

        /// <summary>The Quest of the Day for a moment, drawn from this content's roster.</summary>
        /// <param name="utcNow">The moment, in UTC.</param>
        /// <returns>The quest.</returns>
        public DailyQuest DailyQuestFor(DateTime utcNow) => DailyCalendar.For(utcNow, Content.Run.Roster);

        /// <summary>
        /// Uses today's ranked attempt. The quest is drawn from the same moment, so a screen that showed yesterday's
        /// quest before midnight gets today's quest back and can refresh; the day is never taken from the caller.
        /// </summary>
        /// <param name="utcNow">The moment, in UTC.</param>
        /// <returns>The quest to play and whether the attempt was granted, with the streak after the call.</returns>
        public DailyAttempt BeginDailyAttempt(DateTime utcNow)
        {
            DailyAttemptResult result = Daily.BeginAttempt(utcNow);
            return new DailyAttempt(DailyQuestFor(utcNow), result.Accepted, result.Streak);
        }

        /// <summary>
        /// Books a finished run: grants the Yarn the policy awards, unlocks codex tales for hazards met, adds the rooms
        /// conquered to the House (any ticket; the daily carries the player's progression), updates the counters and, for a
        /// ranked daily run, the daily best.
        /// </summary>
        /// <param name="summary">The run as the engine summarised it.</param>
        /// <param name="hazardsMet">The hazards lives were lost to, in order; repeats are fine.</param>
        /// <param name="ticket">What the run counted for; the ranked daily attempt also updates the daily best.</param>
        /// <param name="utcNow">When.</param>
        /// <returns>What changed, for the end-of-run screen.</returns>
        public RunCompletion CompleteRun(RunSummary summary, IReadOnlyList<HazardId> hazardsMet, RunTicket ticket, DateTime utcNow)
        {
            if (summary is null)
            {
                throw new ArgumentNullException(nameof(summary));
            }

            if (hazardsMet is null)
            {
                throw new ArgumentNullException(nameof(hazardsMet));
            }

            if (ticket is null)
            {
                throw new ArgumentNullException(nameof(ticket));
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

            var newRooms = new List<RoomId>();
            foreach (RoomId room in summary.RoomsConquered)
            {
                if (House.Record(room))
                {
                    newRooms.Add(room);
                }
            }

            bool newBest = Stats.Record(summary);
            bool newDailyBest = ticket.IsRankedDaily && Daily.RecordScore(summary.QuestReached);
            return new RunCompletion(yarn, newEntries, newBest, newDailyBest, newRooms);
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

        /// <summary>Picks the cat for the next run.</summary>
        /// <param name="cat">The cat; must be owned.</param>
        /// <returns>True when selected; false when the cat is not owned and the selection stays.</returns>
        public bool SelectCat(CatId cat) => Court.Select(cat);

        /// <summary>Remembers that a one-time explanation was shown.</summary>
        /// <param name="step">The step id, non-empty.</param>
        /// <returns>True the first time.</returns>
        public bool MarkTutorialSeen(string step) => Tutorial.MarkSeen(step);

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
