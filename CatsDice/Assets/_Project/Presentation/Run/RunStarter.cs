using System;
using CatsDice.Core.Engine;
using CatsDice.Core.Random;
using CatsDice.Core.Rules;
using CatsDice.Core.State;
using CatsDice.Meta;
using CatsDice.Meta.Runs;
using CatsDice.Presentation.App;

namespace CatsDice.Presentation.Run
{
    /// <summary>Starts runs: the selected cat, the content's rules and plans, and a ticket that says what the run counts for.</summary>
    public sealed class RunStarter
    {
        #region Fields

        private readonly RunContent _content;
        private readonly ProfileSession _profile;

        #endregion

        #region Constructors

        /// <summary>Creates the starter.</summary>
        /// <param name="content">Rules, roster and plans.</param>
        /// <param name="profile">The session's profile, for the selected cat.</param>
        public RunStarter(RunContent content, ProfileSession profile)
        {
            _content = content ?? throw new ArgumentNullException(nameof(content));
            _profile = profile ?? throw new ArgumentNullException(nameof(profile));
        }

        #endregion

        #region Public Methods

        /// <summary>A practice run on a fresh seed with the selected cat.</summary>
        /// <returns>The run, before its first action.</returns>
        public ActiveRun StartPractice() => Start(NewSeed(), RunOptions.Default, RunTicket.Practice);

        /// <summary>A run on a given seed, options and ticket.</summary>
        /// <param name="seed">The dice seed.</param>
        /// <param name="options">The run options.</param>
        /// <param name="ticket">What the run counts for.</param>
        /// <returns>The run, before its first action.</returns>
        public ActiveRun Start(ulong seed, RunOptions options, RunTicket ticket)
        {
            if (options is null)
            {
                throw new ArgumentNullException(nameof(options));
            }

            if (ticket is null)
            {
                throw new ArgumentNullException(nameof(ticket));
            }

            CatId selected = _profile.Profile.Court.Selected;
            CatDefinition cat = _content.FindCat(selected) ?? throw new InvalidOperationException($"The selected cat '{selected}' is not on the roster.");
            var setup = new RunSetup(_content.Rules, cat, seed) { Options = options, Plans = _content.Plans };
            return new ActiveRun(new RunEngine(setup), ticket);
        }

        /// <summary>A seed nobody can predict, for practice runs.</summary>
        /// <returns>The seed.</returns>
        public static ulong NewSeed() => SeedFactory.FromText(Guid.NewGuid().ToString("N"));

        #endregion
    }
}
