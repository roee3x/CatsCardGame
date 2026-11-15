using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using CatsDice.Core.Rules;

namespace CatsDice.Core.State
{
    /// <summary>What a finished run amounts to: the score, the rank, and how it ended. Feeds leaderboards and the Codex.</summary>
    public sealed record RunSummary
    {
        /// <summary>Creates a summary.</summary>
        /// <param name="cat">The cat that ran.</param>
        /// <param name="seed">The seed the run was played on.</param>
        /// <param name="questReached">The highest quest number started. This is the score.</param>
        /// <param name="rank">The rank earned for that quest.</param>
        /// <param name="reason">Why the run ended.</param>
        public RunSummary(CatId cat, ulong seed, int questReached, RankId rank, RunEndReason reason)
        {
            Cat = cat ?? throw new ArgumentNullException(nameof(cat));
            Seed = seed;
            QuestReached = questReached;
            Rank = rank ?? throw new ArgumentNullException(nameof(rank));
            Reason = reason;
        }

        /// <summary>The cat that ran.</summary>
        public CatId Cat { get; }

        /// <summary>The seed the run was played on.</summary>
        public ulong Seed { get; }

        /// <summary>The highest quest number started. This is the score.</summary>
        public int QuestReached { get; }

        /// <summary>The rank earned.</summary>
        public RankId Rank { get; }

        /// <summary>Why the run ended.</summary>
        public RunEndReason Reason { get; }

        /// <summary>Lives lost over the run, including the last.</summary>
        public int LivesLost { get; init; }

        /// <summary>Treats left when the run ended.</summary>
        public int TreatsCarried { get; init; }

        /// <summary>Whether a life was borrowed during the run.</summary>
        public bool BorrowedLife { get; init; }

        /// <summary>The rooms conquered, one entry per boss quest won; the last room can appear more than once.</summary>
        public IReadOnlyList<RoomId> RoomsConquered { get; init; } = Array.Empty<RoomId>();

        /// <summary>The room the run ended in, or null when the summary predates the House.</summary>
        public RoomId? RoomReached { get; init; }

        /// <summary>Value equality, with the conquered rooms compared in order rather than by list reference.</summary>
        /// <param name="other">The other summary.</param>
        /// <returns>True when every fact matches.</returns>
        public bool Equals(RunSummary? other) =>
            other is not null
            && Cat == other.Cat
            && Seed == other.Seed
            && QuestReached == other.QuestReached
            && Rank == other.Rank
            && Reason == other.Reason
            && LivesLost == other.LivesLost
            && TreatsCarried == other.TreatsCarried
            && BorrowedLife == other.BorrowedLife
            && RoomReached == other.RoomReached
            && RoomsConquered.SequenceEqual(other.RoomsConquered);

        /// <summary>Prints the rooms conquered as their keys, so traces and logs read well.</summary>
        /// <param name="builder">The record's text so far.</param>
        /// <returns>True: members were printed.</returns>
        private bool PrintMembers(StringBuilder builder)
        {
            builder.Append($"Cat = {Cat}, Seed = {Seed}, QuestReached = {QuestReached}, Rank = {Rank}, Reason = {Reason}, ");
            builder.Append($"LivesLost = {LivesLost}, TreatsCarried = {TreatsCarried}, BorrowedLife = {BorrowedLife}, ");
            builder.Append($"RoomsConquered = [{string.Join(",", RoomsConquered)}], RoomReached = {RoomReached?.Value ?? "-"}");
            return true;
        }

        /// <inheritdoc />
        public override int GetHashCode()
        {
            unchecked
            {
                int hash = Cat.GetHashCode();
                hash = (hash * 397) ^ Seed.GetHashCode();
                hash = (hash * 397) ^ QuestReached;
                hash = (hash * 397) ^ Rank.GetHashCode();
                hash = (hash * 397) ^ (int)Reason;
                hash = (hash * 397) ^ RoomsConquered.Count;
                return hash;
            }
        }
    }
}
