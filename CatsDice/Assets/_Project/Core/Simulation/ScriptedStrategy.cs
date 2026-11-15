using System;
using System.Collections.Generic;
using System.Linq;
using CatsDice.Core.Actions;
using CatsDice.Core.Engine;
using CatsDice.Core.Rules;
using CatsDice.Core.State;

namespace CatsDice.Core.Simulation
{
    /// <summary>
    /// A scripted player driven by a <see cref="StrategyScript"/>: plans and pledges before the opening roll, nudges a
    /// pending die or rerolls a losing roll when told to, gives up the cheapest pad, never borrows, and keeps going until the run ends.
    /// </summary>
    public sealed class ScriptedStrategy : IRunStrategy
    {
        #region Fields

        private readonly StrategyScript _script;
        private readonly IReadOnlyDictionary<QuestPhase, Func<RunEngine, IRunAction>> _choices;
        private RunEngine? _engine;
        private int _plannedQuest;

        #endregion

        #region Constructors

        /// <summary>Creates the strategy.</summary>
        /// <param name="script">What to do each quest.</param>
        public ScriptedStrategy(StrategyScript script)
        {
            _script = script ?? throw new ArgumentNullException(nameof(script));
            _choices = new Dictionary<QuestPhase, Func<RunEngine, IRunAction>>
            {
                [QuestPhase.Pledging] = Pledge,
                [QuestPhase.MarkHunt] = engine => RollDice.Instance,
                [QuestPhase.RollPending] = Decide,
                [QuestPhase.LifeLoss] = engine => new ForfeitPad(PadChoice.Cheapest(engine.State, engine.Rules.Rules)),
                [QuestPhase.LastLifeAtStake] = engine => EndRun.Instance,
                [QuestPhase.QuestEnd] = engine => ContinueToNextQuest.Instance,
            };
        }

        #endregion

        #region Public Methods

        /// <inheritdoc />
        public IRunAction Next(RunEngine engine)
        {
            if (engine is null)
            {
                throw new ArgumentNullException(nameof(engine));
            }

            if (!ReferenceEquals(engine, _engine))
            {
                _engine = engine;
                _plannedQuest = 0;
            }

            if (!_choices.TryGetValue(engine.State.Phase, out var choose))
            {
                throw new InvalidOperationException($"The strategy has no move in phase {engine.State.Phase}.");
            }

            return choose(engine);
        }

        #endregion

        #region Private Methods

        private IRunAction Pledge(RunEngine engine)
        {
            RunState state = engine.State;
            RulesDefinition rules = engine.Rules.Rules;
            if (_script.Plan != null && _plannedQuest != state.Quest)
            {
                _plannedQuest = state.Quest;
                return new ApplyQuickPlan(_script.Plan);
            }

            SidePledge? side = _script.SidePledges.FirstOrDefault(pledge =>
                state.Treats >= pledge.MinTreats && state.PledgeOn(pledge.Deed) < pledge.Treats && state.PledgeOn(rules.DefaultDeed) > 0);
            if (side != null)
            {
                return new PledgeTreat(side.Deed);
            }

            ArtId? art = _script.ArtsFromSurplus.FirstOrDefault(id => CanBuyFromSurplus(rules.GetArt(id), engine));
            return art != null ? new BuyArt(art) : RollDice.Instance;
        }

        private IRunAction Decide(RunEngine engine)
        {
            RunState state = engine.State;
            DiceRoll roll = state.LastRoll ?? throw new InvalidOperationException("A roll is pending but there is no roll.");
            if (_script.UseWhiskerSense && WhiskerSense.IsFull(engine) && WhiskerSense.BestNudge(engine, roll) is NudgeDie nudge)
            {
                return nudge;
            }

            if (!_script.UseRerolls || !WouldLose(engine, roll))
            {
                return AcceptRoll.Instance;
            }

            ArtDefinition? both = OwnedArt(engine, ArtEffect.RerollBothDice);
            if (both != null)
            {
                return new UseReroll(both.Id, null);
            }

            ArtDefinition? one = OwnedArt(engine, ArtEffect.RerollOneDie);
            return one != null ? new UseReroll(one.Id, 0) : AcceptRoll.Instance;
        }

        /// <summary>
        /// An Art is bought from surplus when the default Deed alone, less the Art's cost, would still cover the tribute
        /// on a won quest, as the ledger computes it. Side pledges are the script's own risk and do not count.
        /// </summary>
        private static bool CanBuyFromSurplus(ArtDefinition art, RunEngine engine)
        {
            RunState state = engine.State;
            DeedId charge = engine.Rules.Rules.DefaultDeed;
            int onCharge = state.PledgeOn(charge);
            if (state.Owns(art.Id) || !state.IsIntact(art.Pad) || onCharge < art.Cost)
            {
                return false;
            }

            var pledges = new Dictionary<DeedId, int> { [charge] = onCharge - art.Cost };
            return QuestLedger.For(state.Terms, pledges, id => id.Equals(art.Id) || state.Owns(id), engine.Rules).WinCoversTribute;
        }

        private static bool WouldLose(RunEngine engine, DiceRoll roll)
        {
            RulesDefinition rules = engine.Rules.Rules;
            if (engine.State.Mark.HasValue)
            {
                return roll.Total == rules.SevenOutTotal;
            }

            return rules.LosingOpenings.Contains(roll.Total) && OwnedArt(engine, ArtEffect.LosingOpeningSetsMark) is null;
        }

        private static ArtDefinition? OwnedArt(RunEngine engine, ArtEffect effect)
        {
            ArtDefinition? art = engine.Rules.Rules.FindArtWithEffect(effect);
            return art != null && engine.State.Owns(art.Id) ? art : null;
        }

        #endregion
    }
}
