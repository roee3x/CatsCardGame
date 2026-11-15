using System;
using System.Collections.Generic;
using CatsDice.Core.Rules;
using CatsDice.Core.Traits;

namespace CatsDice.Core.Engine
{
    /// <summary>
    /// The effective rules of one run, per room: the cat's traits and the House upgrades alone, and the same plus each
    /// room's twist. Built once when the run starts, so a twist or an upgrade that does not fit the rules fails there and
    /// never mid-run.
    /// </summary>
    public sealed class RoomRulesTable
    {
        private readonly IReadOnlyDictionary<RoomId, EffectiveRules> _byRoom;

        /// <summary>Builds the table for a run without House upgrades.</summary>
        /// <param name="rules">The validated base rules, rooms included.</param>
        /// <param name="cat">The cat.</param>
        /// <exception cref="RulesValidationException">A trait or a twist is inconsistent with the rules.</exception>
        public RoomRulesTable(RulesDefinition rules, CatDefinition cat)
            : this(rules, cat, Array.Empty<TraitDefinition>())
        {
        }

        /// <summary>Builds the table.</summary>
        /// <param name="rules">The validated base rules, rooms included.</param>
        /// <param name="cat">The cat.</param>
        /// <param name="upgrades">The upgrades of the rooms conquered before the run, as traits; they apply in every room.</param>
        /// <exception cref="RulesValidationException">A trait, an upgrade or a twist is inconsistent with the rules.</exception>
        public RoomRulesTable(RulesDefinition rules, CatDefinition cat, IReadOnlyList<TraitDefinition> upgrades)
        {
            if (rules is null)
            {
                throw new ArgumentNullException(nameof(rules));
            }

            if (cat is null)
            {
                throw new ArgumentNullException(nameof(cat));
            }

            if (upgrades is null)
            {
                throw new ArgumentNullException(nameof(upgrades));
            }

            Base = TraitPipeline.Default.Build(rules, cat, upgrades);
            var byRoom = new Dictionary<RoomId, EffectiveRules>();
            foreach (RoomDefinition room in rules.Rooms)
            {
                byRoom[room.Id] = TraitPipeline.Default.Build(rules, cat, upgrades, room);
            }

            _byRoom = byRoom;
        }

        /// <summary>The rules with the cat's traits and the House upgrades and no room twist; the run's lives come from here.</summary>
        public EffectiveRules Base { get; }

        /// <summary>The rules in a room: the cat's traits and the House upgrades plus the room's twist.</summary>
        /// <param name="room">The room.</param>
        /// <returns>The effective rules.</returns>
        /// <exception cref="KeyNotFoundException">The room is not in the rules.</exception>
        public EffectiveRules For(RoomId room) =>
            _byRoom.TryGetValue(room ?? throw new ArgumentNullException(nameof(room)), out EffectiveRules rules)
                ? rules
                : throw new KeyNotFoundException($"Unknown room '{room}'.");
    }
}
