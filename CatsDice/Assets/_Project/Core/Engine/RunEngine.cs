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
    /// <remarks>
    /// A handler that throws is a programmer error (or a dice source that ran dry). The engine then drops the buffered
    /// events, leaves the action out of the log and refuses every further call (<see cref="IsFaulted"/>), because the
    /// state may be half-mutated. Replaying the log on a fresh engine rebuilds the last consistent state.
    /// </remarks>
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
            var roomRules = new RoomRulesTable(Setup.Rules, Setup.Cat);
            var ranks = new RankTable(Setup.Rules.Ranks);
            var rooms = new RoomTable(Setup.Rules.Rooms);
            State = new RunState(roomRules.Base.BonusLives, ranks.RankFor(1), rooms.StageFor(1).Room.Id);
            _context = new RunContext(Setup, roomRules.Base, State, random);

            var lifecycle = new QuestLifecycle(ranks, rooms, roomRules);
            _handlers = HandlerRegistry.Create(lifecycle);
            lifecycle.StartQuest(_context);
            StartEvents = _context.DrainEvents();
        }

        #endregion

        #region Properties

        /// <summary>The setup the run was started from.</summary>
        public RunSetup Setup { get; }

        /// <summary>The rules of the current quest: the cat's traits and the room's twist applied.</summary>
        public EffectiveRules Rules => _context.Effective;

        /// <summary>The live state. Read-only from outside the engine.</summary>
        public RunState State { get; }

        /// <summary>The events of the first quest opening.</summary>
        public IReadOnlyList<IRunEvent> StartEvents { get; }

        /// <summary>Every accepted action, in order. Replaying it on the same setup rebuilds this run.</summary>
        public ActionLog Log => _log;

        /// <summary>True once a handler threw. The engine then refuses every call; replay the log on a fresh one.</summary>
        public bool IsFaulted { get; private set; }

        #endregion

        #region Public Methods

        /// <summary>Checks whether an action would be accepted right now. Changes nothing.</summary>
        /// <param name="action">The action.</param>
        /// <returns>Ok, or why it would be refused.</returns>
        /// <exception cref="InvalidOperationException">The engine is faulted.</exception>
        public ActionResult Validate(IRunAction action)
        {
            EnsureNotFaulted();
            return HandlerFor(action).Validate(action, _context);
        }

        /// <summary>Applies an action.</summary>
        /// <param name="action">The action.</param>
        /// <returns>The events it caused, or the rejection and a single <see cref="ActionRejected"/> event when refused.</returns>
        /// <exception cref="InvalidOperationException">The engine is faulted.</exception>
        public ApplyResult Apply(IRunAction action)
        {
            EnsureNotFaulted();
            IActionHandler handler = HandlerFor(action);
            ActionResult result = handler.Validate(action, _context);
            if (result.Reason is RejectionReason reason)
            {
                return new ApplyResult(new IRunEvent[] { new ActionRejected(action, reason) }, reason);
            }

            try
            {
                handler.Apply(action, _context);
            }
            catch
            {
                IsFaulted = true;
                _context.DrainEvents();
                throw;
            }

            _log.Add(action);
            return new ApplyResult(_context.DrainEvents(), null);
        }

        #endregion

        #region Private Methods

        private void EnsureNotFaulted()
        {
            if (IsFaulted)
            {
                throw new InvalidOperationException("The engine is faulted after a handler threw; replay the log on a fresh engine.");
            }
        }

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
