using System;
using System.Collections.Generic;
using System.Linq;
using CatsDice.Core.Rules;

namespace CatsDice.Core.State
{
    /// <summary>
    /// Everything the engine knows about the run in progress. Read by the presentation and the simulator; written only
    /// by the engine's handlers, which is why every setter is internal.
    /// </summary>
    /// <remarks>
    /// Invariant during <see cref="QuestPhase.Pledging"/>: <see cref="PledgedTotal"/> + <see cref="SpentOnArts"/> ==
    /// <see cref="Treats"/>. The default Deed holds the remainder, so every Treat is always placed.
    /// </remarks>
    public sealed class RunState
    {
        #region Fields

        private readonly Dictionary<DeedId, int> _pledges = new Dictionary<DeedId, int>();
        private readonly HashSet<ArtId> _ownedArts = new HashSet<ArtId>();
        private readonly HashSet<ArtId> _artsBoughtThisQuest = new HashSet<ArtId>();
        private readonly Dictionary<Pad, PadState> _pads = new Dictionary<Pad, PadState>();
        private readonly Queue<LifeLossReason> _pendingLifeLosses = new Queue<LifeLossReason>();
        private readonly List<RoomId> _roomsConquered = new List<RoomId>();
        private int _pledgedTotal;
        private int _intactPads;

        #endregion

        #region Constructors

        /// <summary>Creates the state of a run that has not started its first quest.</summary>
        /// <param name="bonusLives">Lives beyond the pads, granted by the cat's traits.</param>
        /// <param name="rank">The rank every run starts with.</param>
        /// <param name="room">The room every run starts in.</param>
        internal RunState(int bonusLives, RankId rank, RoomId room)
        {
            if (bonusLives < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(bonusLives), bonusLives, "Bonus lives cannot be negative.");
            }

            BonusLives = bonusLives;
            Rank = rank ?? throw new ArgumentNullException(nameof(rank));
            Room = room ?? throw new ArgumentNullException(nameof(room));
            foreach (Pad pad in Enum.GetValues(typeof(Pad)).Cast<Pad>())
            {
                _pads[pad] = new PadState(pad);
            }

            _intactPads = _pads.Count;
        }

        #endregion

        #region Properties

        /// <summary>Where the run stands.</summary>
        public QuestPhase Phase { get; internal set; } = QuestPhase.Pledging;

        /// <summary>The current quest number, starting at 1. Also the score.</summary>
        public int Quest { get; internal set; }

        /// <summary>The Baron's terms for this quest: the loan and the factor the tribute carries.</summary>
        public QuestTerms Terms { get; internal set; } = QuestTerms.None;

        /// <summary>Treats borrowed this quest.</summary>
        public int Loan => Terms.Loan;

        /// <summary>Treats carried over from the previous quest.</summary>
        public int CarriedTreats { get; internal set; }

        /// <summary>Treats at hand this quest: carried plus loan.</summary>
        public int Treats => CarriedTreats + Loan;

        /// <summary>Treats spent on Arts this quest.</summary>
        public int SpentOnArts { get; internal set; }

        /// <summary>Treats pledged per Deed. Deeds without a pledge are absent.</summary>
        public IReadOnlyDictionary<DeedId, int> Pledges => _pledges;

        /// <summary>The sum of all pledges.</summary>
        public int PledgedTotal => _pledgedTotal;

        /// <summary>Arts owned right now, from this or earlier quests.</summary>
        public IReadOnlyCollection<ArtId> OwnedArts => _ownedArts;

        /// <summary>Arts bought this quest, which can still be refunded before the roll.</summary>
        public IReadOnlyCollection<ArtId> ArtsBoughtThisQuest => _artsBoughtThisQuest;

        /// <summary>The Mark to hit, or null before it is set.</summary>
        public int? Mark { get; internal set; }

        /// <summary>The accepted opening roll of this quest, or null before it.</summary>
        public DiceRoll? OpeningRoll { get; internal set; }

        /// <summary>The most recent roll, accepted or pending, or null before the first roll of the quest.</summary>
        public DiceRoll? LastRoll { get; internal set; }

        /// <summary>Notches of Whisker Sense filled this quest, one per dice landing; a full meter lets a pending die be nudged.</summary>
        public int WhiskerNotches { get; internal set; }

        /// <summary>The pads of the paw print.</summary>
        public IReadOnlyDictionary<Pad, PadState> Pads => _pads;

        /// <summary>Pads still intact.</summary>
        public int IntactPads => _intactPads;

        /// <summary>The pads still intact, in pad order.</summary>
        public IEnumerable<Pad> RemainingPads => _pads.Values.Where(pad => pad.IsIntact).OrderBy(pad => pad.Pad).Select(pad => pad.Pad);

        /// <summary>Lives beyond the pads, lost before any pad.</summary>
        public int BonusLives { get; internal set; }

        /// <summary>Lives left: intact pads plus bonus lives.</summary>
        public int LivesRemaining => IntactPads + BonusLives;

        /// <summary>Lives lost so far.</summary>
        public int LivesLost { get; internal set; }

        /// <summary>Whether the one borrowed life has been used.</summary>
        public bool BorrowedLife { get; internal set; }

        /// <summary>Life losses still to be settled, oldest first.</summary>
        public IReadOnlyCollection<LifeLossReason> PendingLifeLosses => _pendingLifeLosses;

        /// <summary>How the current or last quest ended, or null while it is open.</summary>
        public QuestOutcome? LastOutcome { get; internal set; }

        /// <summary>Treats collected when the current or last quest was settled.</summary>
        public int LastWinnings { get; internal set; }

        /// <summary>The rank earned so far.</summary>
        public RankId Rank { get; internal set; }

        /// <summary>The room of the House this quest is played in.</summary>
        public RoomId Room { get; internal set; }

        /// <summary>Whether this quest is the room's boss quest, with the room's hazard as the opponent.</summary>
        public bool IsBossQuest { get; internal set; }

        /// <summary>The rooms conquered, one entry per boss quest won; the last room can appear more than once.</summary>
        public IReadOnlyList<RoomId> RoomsConquered => _roomsConquered;

        /// <summary>The summary, once the run has ended.</summary>
        public RunSummary? Summary { get; internal set; }

        #endregion

        #region Public Methods

        /// <summary>Treats pledged to a Deed.</summary>
        /// <param name="deed">The Deed.</param>
        /// <returns>The pledge, 0 when none.</returns>
        public int PledgeOn(DeedId deed) => _pledges.TryGetValue(deed, out int pledge) ? pledge : 0;

        /// <summary>Whether an Art is owned.</summary>
        /// <param name="art">The Art.</param>
        /// <returns>True when owned.</returns>
        public bool Owns(ArtId art) => _ownedArts.Contains(art);

        /// <summary>Whether a pad is intact.</summary>
        /// <param name="pad">The pad.</param>
        /// <returns>True when intact.</returns>
        public bool IsIntact(Pad pad) => _pads[pad].IsIntact;

        #endregion

        #region Internal Methods

        /// <summary>Replaces every pledge with a single pledge on one Deed.</summary>
        internal void ResetPledges(DeedId deed, int amount)
        {
            _pledges.Clear();
            _pledgedTotal = 0;
            SetPledge(deed, amount);
        }

        /// <summary>Sets the pledge on a Deed, removing the entry when it drops to zero.</summary>
        internal void SetPledge(DeedId deed, int amount)
        {
            if (amount < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(amount), amount, "A pledge cannot be negative.");
            }

            _pledgedTotal += amount - PledgeOn(deed);
            if (amount == 0)
            {
                _pledges.Remove(deed);
            }
            else
            {
                _pledges[deed] = amount;
            }
        }

        /// <summary>Moves Treats from one Deed to another.</summary>
        internal void MovePledge(DeedId from, DeedId to, int amount)
        {
            SetPledge(from, PledgeOn(from) - amount);
            SetPledge(to, PledgeOn(to) + amount);
        }

        /// <summary>Records a purchase made this quest.</summary>
        internal void AddArt(ArtId art, int cost)
        {
            _ownedArts.Add(art);
            _artsBoughtThisQuest.Add(art);
            SpentOnArts += cost;
        }

        /// <summary>Undoes a purchase made this quest.</summary>
        internal void RefundArt(ArtId art, int cost)
        {
            _ownedArts.Remove(art);
            _artsBoughtThisQuest.Remove(art);
            SpentOnArts -= cost;
        }

        /// <summary>Removes an Art that was consumed or lost with its pad.</summary>
        internal void RemoveArt(ArtId art) => _ownedArts.Remove(art);

        /// <summary>Clears the per-quest purchase record once the dice roll.</summary>
        internal void LockPurchases() => _artsBoughtThisQuest.Clear();

        /// <summary>Records a boss quest won.</summary>
        internal void ConquerRoom(RoomId room) => _roomsConquered.Add(room ?? throw new ArgumentNullException(nameof(room)));

        /// <summary>Marks a pad as lost.</summary>
        internal void LosePad(Pad pad, HazardId hazard)
        {
            if (!_pads[pad].IsIntact)
            {
                throw new InvalidOperationException($"Pad {pad} is already lost.");
            }

            _pads[pad] = _pads[pad] with { LostTo = hazard };
            _intactPads -= 1;
        }

        /// <summary>Queues a life loss to settle.</summary>
        internal void EnqueueLifeLoss(LifeLossReason reason) => _pendingLifeLosses.Enqueue(reason);

        /// <summary>Takes the next life loss to settle.</summary>
        internal LifeLossReason DequeueLifeLoss() => _pendingLifeLosses.Dequeue();

        /// <summary>Looks at the next life loss to settle, if any.</summary>
        internal LifeLossReason? PeekLifeLoss() => _pendingLifeLosses.Count > 0 ? _pendingLifeLosses.Peek() : (LifeLossReason?)null;

        #endregion
    }
}
