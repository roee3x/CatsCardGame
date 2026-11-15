using System;
using System.Collections.Generic;
using System.Linq;

namespace CatsDice.Core.Rules
{
    /// <summary>
    /// The complete rule set of a run: Deeds, Arts, ranks, hazards, the rooms of the House and the numeric knobs.
    /// Immutable; cat traits and room twists produce a modified copy through <c>with</c>. <see cref="Validate"/> is the single consistency check and runs
    /// once when a run is set up, so the engine can trust every lookup afterwards.
    /// </summary>
    /// <remarks>
    /// Lives are not a knob: a run starts with one life per <see cref="Pad"/>, and cat traits may add bonus lives.
    /// The numeric defaults mirror the source rules; see the vault note "Source Game - Rules Summary".
    /// </remarks>
    public sealed record RulesDefinition
    {
        #region Constants

        /// <summary>Lowest total two dice can show.</summary>
        public const int MinTotal = 2;

        /// <summary>Highest total two dice can show.</summary>
        public const int MaxTotal = 12;

        #endregion

        #region Constructors

        /// <summary>Creates a rule set from its content. Call <see cref="Validate"/> before use.</summary>
        /// <param name="deeds">The Deeds the player can pledge to.</param>
        /// <param name="arts">The Arts the player can buy.</param>
        /// <param name="ranks">The ranks, lowest first.</param>
        /// <param name="lifeLossHazards">The hazards, indexed by lives lost so far; the last one repeats.</param>
        /// <param name="defaultDeed">The Deed that holds every Treat not pledged elsewhere.</param>
        public RulesDefinition(
            IReadOnlyList<DeedDefinition> deeds,
            IReadOnlyList<ArtDefinition> arts,
            IReadOnlyList<RankDefinition> ranks,
            IReadOnlyList<HazardId> lifeLossHazards,
            DeedId defaultDeed)
        {
            Deeds = deeds ?? throw new ArgumentNullException(nameof(deeds));
            Arts = arts ?? throw new ArgumentNullException(nameof(arts));
            Ranks = ranks ?? throw new ArgumentNullException(nameof(ranks));
            LifeLossHazards = lifeLossHazards ?? throw new ArgumentNullException(nameof(lifeLossHazards));
            DefaultDeed = defaultDeed ?? throw new ArgumentNullException(nameof(defaultDeed));
        }

        #endregion

        #region Properties

        /// <summary>The Deeds the player can pledge to.</summary>
        public IReadOnlyList<DeedDefinition> Deeds { get; init; }

        /// <summary>The Arts the player can buy.</summary>
        public IReadOnlyList<ArtDefinition> Arts { get; init; }

        /// <summary>The ranks, lowest first.</summary>
        public IReadOnlyList<RankDefinition> Ranks { get; init; }

        /// <summary>The hazards, indexed by lives lost so far; the last one repeats when more lives are lost.</summary>
        public IReadOnlyList<HazardId> LifeLossHazards { get; init; }

        /// <summary>The Deed that holds every Treat not pledged elsewhere. Must trigger on <see cref="DeedTrigger.QuestWon"/>.</summary>
        public DeedId DefaultDeed { get; init; }

        /// <summary>The rooms of the House, first quest first; contiguous from quest 1, the last one repeating.</summary>
        public IReadOnlyList<RoomDefinition> Rooms { get; init; } = Array.Empty<RoomDefinition>();

        /// <summary>Opening totals that win the quest outright.</summary>
        public IReadOnlyCollection<int> WinningOpenings { get; init; } = new[] { 7, 11 };

        /// <summary>Opening totals that lose the quest outright (unless an Art lands the cat on its feet).</summary>
        public IReadOnlyCollection<int> LosingOpenings { get; init; } = new[] { 2, 3, 12 };

        /// <summary>The total that loses the quest during the Mark hunt.</summary>
        public int SevenOutTotal { get; init; } = 7;

        /// <summary>How many times the quest number is owed as tribute after every quest.</summary>
        public int TributeMultiplier { get; init; } = 2;

        /// <summary>How many times the quest number is owed when <see cref="ArtEffect.CuriosityTribute"/> is held and the quest is won.</summary>
        public int CuriosityTributeMultiplier { get; init; } = 1;

        /// <summary>Treats the Baron lends for the first quest.</summary>
        public int FirstLoan { get; init; } = 1;

        /// <summary>Treats more the Baron lends with every quest.</summary>
        public int LoanStep { get; init; } = 2;

        /// <summary>What a room's boss quest scales the loan and the tribute by.</summary>
        public int BossLoanAndTributeFactor { get; init; } = 2;

        /// <summary>Whether any doubles hit the Mark during the hunt. Off in the base rules; a room twist turns it on.</summary>
        public bool MarkHitOnDoubles { get; init; }

        /// <summary>
        /// The most Treats a quest can carry into the next. Everything on Charge! doubles the hoard on every won quest,
        /// so a long streak would overflow the arithmetic; the cap keeps every payout, with the biggest bounty doubled,
        /// inside an <see cref="int"/>.
        /// </summary>
        public int CarryCap { get; init; } = 10_000_000;

        /// <summary>
        /// Dice landings that fill Whisker Sense within a quest; the meter empties when a quest opens. A full meter holds
        /// a roll that one face could improve so the player may turn one die up or down, then empties; a roll that already
        /// wins or a hunt seven is read at once. 0 turns the sense off. House upgrades (<see cref="RoomDefinition.Upgrade"/>)
        /// change the count and add starting, after-nudge and reroll notches. Prototype value; see vault Coin Toss Register, toss 21.
        /// </summary>
        public int WhiskerSenseNotches { get; init; } = 3;

        /// <summary>
        /// Whether holding <see cref="ArtEffect.CuriosityTribute"/> on a lost quest costs a life on top of any shortfall loss.
        /// Literal reading of the source rule; see vault Debates "Rule Interpretation - Curiosity on a Lost Quest".
        /// </summary>
        public bool CuriosityLossCostsExtraLife { get; init; } = true;

        #endregion

        #region Public Methods

        /// <summary>Checks the rule set for internal consistency.</summary>
        /// <returns>This rule set, for chaining.</returns>
        /// <exception cref="RulesValidationException">Something is inconsistent; the message says what.</exception>
        public RulesDefinition Validate()
        {
            ValidateDeeds();
            ValidateArts();
            ValidateRanks();
            ValidateTotals();

            if (LifeLossHazards.Count == 0)
            {
                throw new RulesValidationException("At least one life-loss hazard is needed.");
            }

            RoomsValidation.Validate(Rooms, LifeLossHazards);
            ValidateLoans();
            ValidateWhiskerSense();

            if (TributeMultiplier < 1)
            {
                throw new RulesValidationException("The tribute multiplier is at least 1.");
            }

            if (CuriosityTributeMultiplier < 0 || CuriosityTributeMultiplier > TributeMultiplier)
            {
                throw new RulesValidationException("The Curiosity tribute multiplier runs from 0 to the tribute multiplier.");
            }

            return this;
        }

        /// <summary>Finds a Deed by key.</summary>
        /// <param name="id">The key.</param>
        /// <returns>The Deed, or null when the key is unknown.</returns>
        public DeedDefinition? FindDeed(DeedId id) => Deeds.FirstOrDefault(deed => deed.Id == id);

        /// <summary>Finds an Art by key.</summary>
        /// <param name="id">The key.</param>
        /// <returns>The Art, or null when the key is unknown.</returns>
        public ArtDefinition? FindArt(ArtId id) => Arts.FirstOrDefault(art => art.Id == id);

        /// <summary>Finds the Art that carries an effect.</summary>
        /// <param name="effect">The effect.</param>
        /// <returns>The Art, or null when no Art has that effect.</returns>
        public ArtDefinition? FindArtWithEffect(ArtEffect effect) => Arts.FirstOrDefault(art => art.Effect == effect);

        /// <summary>Finds the Art bound to a pad.</summary>
        /// <param name="pad">The pad.</param>
        /// <returns>The Art, or null when the pad binds none.</returns>
        public ArtDefinition? FindArtOnPad(Pad pad) => Arts.FirstOrDefault(art => art.Pad == pad);

        /// <summary>Gets a Deed by key.</summary>
        /// <param name="id">The key.</param>
        /// <returns>The Deed.</returns>
        /// <exception cref="KeyNotFoundException">The key is unknown.</exception>
        public DeedDefinition GetDeed(DeedId id) => FindDeed(id) ?? throw new KeyNotFoundException($"Unknown Deed '{id}'.");

        /// <summary>Gets an Art by key.</summary>
        /// <param name="id">The key.</param>
        /// <returns>The Art.</returns>
        /// <exception cref="KeyNotFoundException">The key is unknown.</exception>
        public ArtDefinition GetArt(ArtId id) => FindArt(id) ?? throw new KeyNotFoundException($"Unknown Art '{id}'.");

        /// <summary>The hazard for the next life lost.</summary>
        /// <param name="livesLostSoFar">Lives already lost in the run.</param>
        /// <returns>The hazard; the last one repeats past the end of the list.</returns>
        public HazardId HazardFor(int livesLostSoFar) => LifeLossHazards[Math.Min(Math.Max(livesLostSoFar, 0), LifeLossHazards.Count - 1)];

        /// <summary>Finds a room by key.</summary>
        /// <param name="id">The key.</param>
        /// <returns>The room, or null when the key is unknown.</returns>
        public RoomDefinition? FindRoom(RoomId id) => Rooms.FirstOrDefault(room => room.Id == id);

        /// <summary>Gets a room by key.</summary>
        /// <param name="id">The key.</param>
        /// <returns>The room.</returns>
        /// <exception cref="KeyNotFoundException">The key is unknown.</exception>
        public RoomDefinition GetRoom(RoomId id) => FindRoom(id) ?? throw new KeyNotFoundException($"Unknown room '{id}'.");

        #endregion

        #region Internal Methods

        /// <summary>Throws when a key appears twice.</summary>
        /// <param name="values">The keys.</param>
        /// <param name="what">What the keys name, for the message.</param>
        /// <exception cref="RulesValidationException">A key repeats.</exception>
        internal static void RequireUnique(IEnumerable<string> values, string what)
        {
            var seen = new HashSet<string>();
            foreach (string value in values)
            {
                if (!seen.Add(value))
                {
                    throw new RulesValidationException($"Duplicate {what}: '{value}'.");
                }
            }
        }

        #endregion

        #region Private Methods

        private void ValidateDeeds()
        {
            if (Deeds.Count == 0)
            {
                throw new RulesValidationException("At least one Deed is needed.");
            }

            RequireUnique(Deeds.Select(deed => deed.Id.Value), "Deed keys");
            DeedDefinition defaultDeed = FindDeed(DefaultDeed)
                ?? throw new RulesValidationException($"The default Deed '{DefaultDeed}' is not among the Deeds.");

            if (defaultDeed.Trigger != DeedTrigger.QuestWon)
            {
                throw new RulesValidationException("The default Deed must pay when the quest is won.");
            }
        }

        private void ValidateArts()
        {
            RequireUnique(Arts.Select(art => art.Id.Value), "Art keys");
            RequireUnique(Arts.Select(art => art.Pad.ToString()), "Art pads");
            RequireUnique(Arts.Select(art => art.Effect.ToString()), "Art effects");
        }

        private void ValidateRanks()
        {
            if (Ranks.Count == 0)
            {
                throw new RulesValidationException("At least one rank is needed.");
            }

            RequireUnique(Ranks.Select(rank => rank.Id.Value), "rank keys");

            if (Ranks[0].MinQuests != 1)
            {
                throw new RulesValidationException("The first rank starts at quest 1 so every run has a rank.");
            }

            for (int i = 1; i < Ranks.Count; i++)
            {
                if (Ranks[i].MinQuests <= Ranks[i - 1].MinQuests)
                {
                    throw new RulesValidationException("Rank thresholds must strictly increase.");
                }
            }
        }

        private void ValidateWhiskerSense()
        {
            if (WhiskerSenseNotches < 0)
            {
                throw new RulesValidationException("Whisker Sense needs zero or more notches.");
            }
        }

        private void ValidateLoans()
        {
            if (FirstLoan < 1)
            {
                throw new RulesValidationException("The first loan is at least 1 Treat.");
            }

            if (LoanStep < 0)
            {
                throw new RulesValidationException("The loan step cannot be negative.");
            }

            if (BossLoanAndTributeFactor < 1)
            {
                throw new RulesValidationException("The boss quest factor is at least 1.");
            }

            if (CarryCap < 1)
            {
                throw new RulesValidationException("The carry cap is at least 1 Treat.");
            }
        }

        private void ValidateTotals()
        {
            foreach (int total in WinningOpenings.Concat(LosingOpenings).Append(SevenOutTotal))
            {
                if (total < MinTotal || total > MaxTotal)
                {
                    throw new RulesValidationException($"The total {total} cannot be rolled with two dice.");
                }
            }

            if (WinningOpenings.Intersect(LosingOpenings).Any())
            {
                throw new RulesValidationException("An opening total cannot both win and lose.");
            }
        }

        #endregion
    }
}
