using System;
using System.Collections.Generic;
using CatsDice.Core.Rules;

namespace CatsDice.Core.Plans
{
    /// <summary>
    /// Fits a Quick Plan to the Treats at hand. Steps run in order against a shrinking remainder, and whatever is left
    /// lands on the default Deed, so the result always spends every Treat and never over-commits.
    /// </summary>
    public sealed class PlanCompiler
    {
        #region Fields

        private readonly IReadOnlyDictionary<PlanStepKind, Action<PlanStep, Cursor>> _steps;

        #endregion

        #region Constructors

        /// <summary>Creates a compiler for the three built-in step kinds.</summary>
        public PlanCompiler()
        {
            _steps = new Dictionary<PlanStepKind, Action<PlanStep, Cursor>>
            {
                [PlanStepKind.BuyArtIfAffordable] = BuyArtIfAffordable,
                [PlanStepKind.PledgeFixed] = PledgeFixed,
                [PlanStepKind.PledgePercent] = PledgePercent,
            };
        }

        #endregion

        #region Public Methods

        /// <summary>Fits a plan to a quest.</summary>
        /// <param name="plan">The plan.</param>
        /// <param name="rules">The effective rules, for Deed keys and Art costs.</param>
        /// <param name="treats">Treats at hand before any purchase.</param>
        /// <param name="purchasable">Arts the player may buy right now: known, pad intact, not owned.</param>
        /// <returns>An allocation whose purchases plus pledges equal <paramref name="treats"/>.</returns>
        public Allocation Compile(QuickPlanDefinition plan, RulesDefinition rules, int treats, IReadOnlyCollection<ArtId> purchasable)
        {
            if (plan is null)
            {
                throw new ArgumentNullException(nameof(plan));
            }

            if (treats < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(treats), treats, "Treats cannot be negative.");
            }

            var cursor = new Cursor(rules, treats, purchasable);
            foreach (PlanStep step in plan.Steps)
            {
                if (!_steps.TryGetValue(step.Kind, out var apply))
                {
                    throw new InvalidOperationException($"No step applier handles {step.Kind}.");
                }

                apply(step, cursor);
            }

            cursor.Pledge(rules.DefaultDeed, cursor.Remaining);
            return cursor.ToAllocation();
        }

        #endregion

        #region Private Methods

        private static void BuyArtIfAffordable(PlanStep step, Cursor cursor)
        {
            var art = new ArtId(step.Target);
            ArtDefinition definition = cursor.Rules.FindArt(art)
                ?? throw new InvalidOperationException($"Plan step buys '{step.Target}', which validation should have refused.");
            if (!cursor.CanBuy(art) || definition.Cost > cursor.Remaining)
            {
                return;
            }

            cursor.Buy(art, definition.Cost);
        }

        private static void PledgeFixed(PlanStep step, Cursor cursor)
        {
            cursor.Pledge(cursor.PledgeTarget(step), Math.Min(step.Value, cursor.Remaining));
        }

        private static void PledgePercent(PlanStep step, Cursor cursor)
        {
            cursor.Pledge(cursor.PledgeTarget(step), cursor.Remaining * step.Value / 100);
        }

        #endregion

        #region Nested Types

        /// <summary>The allocation under construction and the Treats not yet placed.</summary>
        private sealed class Cursor
        {
            private readonly List<ArtId> _arts = new List<ArtId>();
            private readonly Dictionary<DeedId, int> _pledges = new Dictionary<DeedId, int>();
            private readonly HashSet<ArtId> _purchasable;

            public Cursor(RulesDefinition rules, int treats, IReadOnlyCollection<ArtId> purchasable)
            {
                Rules = rules;
                Remaining = treats;
                _purchasable = new HashSet<ArtId>(purchasable);
            }

            public RulesDefinition Rules { get; }

            public int Remaining { get; private set; }

            public bool CanBuy(ArtId art) => _purchasable.Contains(art);

            /// <summary>The Deed a pledge step targets. <c>RunSetup.Validate</c> already refused unknown and default targets, so either is a programmer error here.</summary>
            public DeedId PledgeTarget(PlanStep step)
            {
                var deed = new DeedId(step.Target);
                if (deed == Rules.DefaultDeed || Rules.FindDeed(deed) is null)
                {
                    throw new InvalidOperationException($"Plan step targets '{step.Target}', which validation should have refused.");
                }

                return deed;
            }

            public void Buy(ArtId art, int cost)
            {
                _arts.Add(art);
                _purchasable.Remove(art);
                Remaining -= cost;
            }

            public void Pledge(DeedId deed, int amount)
            {
                if (amount <= 0)
                {
                    return;
                }

                _pledges[deed] = (_pledges.TryGetValue(deed, out int current) ? current : 0) + amount;
                Remaining -= amount;
            }

            public Allocation ToAllocation() => new Allocation(_arts.ToArray(), new Dictionary<DeedId, int>(_pledges));
        }

        #endregion
    }
}
