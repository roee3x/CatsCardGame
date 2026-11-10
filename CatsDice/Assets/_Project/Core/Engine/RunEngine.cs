using System;
using System.Collections.Generic;
using CatsDice.Core.Actions;
using CatsDice.Core.Events;
using CatsDice.Core.Random;
using CatsDice.Core.Replay;
using CatsDice.Core.State;
using CatsDice.Core.Traits;

namespace CatsDice.Core.Engine
{
    /// <summary>
    /// The rules engine of one run. Feed it actions; it validates them against the phase, mutates the state, records
    /// the accepted ones and returns the events they caused. Deterministic: the same setup and actions give the same run.
    /// </summary>
    public sealed class RunEngine
    {
        #region Fields

        private readonly RunContext _context;
        private readonly IReadOnlyDictionary<Type, IActionHandler> _handlers;
        private readonly ActionLog _log = new ActionLog();

        #endregion

        #region Constructors

        /// <summary>Starts a run; the first quest opens at once and its events are in <see cref="StartEvents"/>.</summary>
        /// <param name="setup">The validated setup.</param>
        public RunEngine(RunSetup setup)
            : this(setup, new Pcg32((setup ?? throw new ArgumentNullException(nameof(setup))).Seed))
        {
        }

        /// <summary>Starts a run on an explicit dice source, so tests can script the rolls.</summary>
        /// <param name="setup">The validated setup.</param>
        /// <param name="random">The dice.</param>
        internal RunEngine(RunSetup setup, IRandomSource random)
        {
            Setup = (setup ?? throw new ArgumentNullException(nameof(setup))).Validate();
            Rules = TraitPipeline.Default.Build(Setup.Rules, Setup.Cat);
            var ranks = new RankTable(Rules.Rules.Ranks);
            State = new RunState(Rules.BonusLives, ranks.RankFor(1));
            _context = new RunContext(Setup, Rules, State, random);

            var lifecycle = new QuestLifecycle(ranks);
            _handlers = HandlerRegistry.Create(lifecycle);
            lifecycle.StartQuest(_context);
            StartEvents = _context.DrainEvents();
        }

        #endregion

        #region Properties

        /// <summary>The setup the run was started from.</summary>
        public RunSetup Setup { get; }

        /// <summary>The rules with the cat's traits applied.</summary>
        public EffectiveRules Rules { get; }

        /// <summary>The live state. Read-only from outside the engine.</summary>
        public RunState State { get; }

        /// <summary>The events of the first quest opening.</summary>
        public IReadOnlyList<IRunEvent> StartEvents { get; }

        /// <summary>Every accepted action, in order. Replaying it on the same setup rebuilds this run.</summary>
        public ActionLog Log => _log;

        #endregion

        #region Public Methods

        /// <summary>Checks whether an action would be accepted right now. Changes nothing.</summary>
        /// <param name="action">The action.</param>
        /// <returns>Ok, or why it would be refused.</returns>
        public ActionResult Validate(IRunAction action) => HandlerFor(action).Validate(action, _context);

        /// <summary>Applies an action.</summary>
        /// <param name="action">The action.</param>
        /// <returns>The events it caused, or a single <see cref="ActionRejected"/> when it was refused.</returns>
        public IReadOnlyList<IRunEvent> Apply(IRunAction action)
        {
            IActionHandler handler = HandlerFor(action);
            ActionResult result = handler.Validate(action, _context);
            if (result.Reason is RejectionReason reason)
            {
                return new IRunEvent[] { new ActionRejected(action, reason) };
            }

            handler.Apply(action, _context);
            _log.Add(action);
            return _context.DrainEvents();
        }

        #endregion

        #region Private Methods

        private IActionHandler HandlerFor(IRunAction action)
        {
            if (action is null)
            {
                throw new ArgumentNullException(nameof(action));
            }

            if (!_handlers.TryGetValue(action.GetType(), out var handler))
            {
                throw new ArgumentException($"No handler for action type {action.GetType().Name}.", nameof(action));
            }

            return handler;
        }

        #endregion
    }
}
