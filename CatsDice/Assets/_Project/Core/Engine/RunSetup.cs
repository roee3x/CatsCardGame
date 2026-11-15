using System;
using System.Collections.Generic;
using System.Linq;
using CatsDice.Core.Rules;
using CatsDice.Core.State;

namespace CatsDice.Core.Engine
{
    /// <summary>
    /// Everything needed to start, or replay, a run: the rules, the cat, the seed, the options (the mode and the House
    /// brought to the run) and the Quick Plans. Two engines built from equal setups and fed equal actions reach equal states.
    /// </summary>
    public sealed record RunSetup
    {
        #region Constructors

        /// <summary>Creates a setup. Call <see cref="Validate"/> before building an engine.</summary>
        /// <param name="rules">The base rules.</param>
        /// <param name="cat">The cat.</param>
        /// <param name="seed">The seed every die is drawn from.</param>
        public RunSetup(RulesDefinition rules, CatDefinition cat, ulong seed)
        {
            Rules = rules ?? throw new ArgumentNullException(nameof(rules));
            Cat = cat ?? throw new ArgumentNullException(nameof(cat));
            Seed = seed;
        }

        #endregion

        #region Properties

        /// <summary>The base rules.</summary>
        public RulesDefinition Rules { get; }

        /// <summary>The cat.</summary>
        public CatDefinition Cat { get; }

        /// <summary>The seed every die is drawn from.</summary>
        public ulong Seed { get; init; }

        /// <summary>Per-run switches.</summary>
        public RunOptions Options { get; init; } = RunOptions.Default;

        /// <summary>The Quick Plans available this run.</summary>
        public IReadOnlyList<QuickPlanDefinition> Plans { get; init; } = Array.Empty<QuickPlanDefinition>();

        #endregion

        #region Public Methods

        /// <summary>Checks the rules, that the cat's traits, the House upgrades and every room's twist fit them, that every conquered room exists, and that every plan step targets content that exists.</summary>
        /// <returns>This setup, for chaining.</returns>
        /// <exception cref="RulesValidationException">Something is inconsistent; the message says what.</exception>
        public RunSetup Validate()
        {
            BuildRoomRules();
            return this;
        }

        /// <summary>Finds a plan by key.</summary>
        /// <param name="id">The key.</param>
        /// <returns>The plan, or null when the key is unknown.</returns>
        public QuickPlanDefinition? FindPlan(PlanId id) => Plans.FirstOrDefault(plan => plan.Id == id);

        #endregion

        #region Internal Methods

        /// <summary>Validates the setup and builds the rules of every room; the engine starts from the table this returns.</summary>
        /// <returns>The effective rules per room.</returns>
        /// <exception cref="RulesValidationException">Something is inconsistent; the message says what.</exception>
        internal RoomRulesTable BuildRoomRules()
        {
            Rules.Validate();
            var rooms = new RoomRulesTable(Rules, Cat, HouseUpgrades());
            ValidatePlans();
            return rooms;
        }

        #endregion

        #region Private Methods

        /// <summary>The upgrades of the conquered rooms, in House order, each room once.</summary>
        private IReadOnlyList<TraitDefinition> HouseUpgrades()
        {
            var conquered = new HashSet<RoomId>();
            foreach (RoomId id in Options.ConqueredRooms)
            {
                if (Rules.FindRoom(id) is null)
                {
                    throw new RulesValidationException($"The run carries the unknown conquered room '{id}'.");
                }

                conquered.Add(id);
            }

            return Rules.Rooms.Where(room => conquered.Contains(room.Id)).SelectMany(room => room.Upgrade).ToArray();
        }

        private void ValidatePlans()
        {
            var seen = new HashSet<string>();
            foreach (QuickPlanDefinition plan in Plans)
            {
                if (!seen.Add(plan.Id.Value))
                {
                    throw new RulesValidationException($"Duplicate plan key '{plan.Id}'.");
                }

                foreach (PlanStep step in plan.Steps)
                {
                    ValidateStep(plan, step);
                }
            }
        }

        private void ValidateStep(QuickPlanDefinition plan, PlanStep step)
        {
            if (step.Kind == PlanStepKind.BuyArtIfAffordable)
            {
                if (Rules.FindArt(new ArtId(step.Target)) is null)
                {
                    throw new RulesValidationException($"Plan '{plan.Id}' buys the unknown Art '{step.Target}'.");
                }

                return;
            }

            var deed = new DeedId(step.Target);
            if (Rules.FindDeed(deed) is null)
            {
                throw new RulesValidationException($"Plan '{plan.Id}' pledges to the unknown Deed '{step.Target}'.");
            }

            if (deed == Rules.DefaultDeed)
            {
                throw new RulesValidationException($"Plan '{plan.Id}' pledges to the default Deed '{step.Target}', which always takes the remainder.");
            }
        }

        #endregion
    }
}
