using System;
using System.Collections.Generic;
using System.Linq;
using CatsDice.Core.Rules;
using CatsDice.Core.State;
using CatsDice.Core.Time;
using CatsDice.Meta;
using CatsDice.Meta.Profile;
using CatsDice.Meta.Runs;
using CatsDice.Presentation.App;
using CatsDice.Services.Abstractions;

namespace CatsDice.Presentation.Run
{
    /// <summary>Keeps the run on disk after every accepted action and books it into the profile when it ends.</summary>
    public sealed class RunBookkeeper
    {
        #region Fields

        private readonly IRunRepository _runs;
        private readonly ProfileSession _profile;
        private readonly RunContent _content;
        private readonly IClock _clock;

        #endregion

        #region Constructors

        /// <summary>Creates the bookkeeper.</summary>
        /// <param name="runs">Where the run in progress is kept.</param>
        /// <param name="profile">The session's profile.</param>
        /// <param name="content">The content the run is saved against.</param>
        /// <param name="clock">The moment saves are stamped with.</param>
        public RunBookkeeper(IRunRepository runs, ProfileSession profile, RunContent content, IClock clock)
        {
            _runs = runs ?? throw new ArgumentNullException(nameof(runs));
            _profile = profile ?? throw new ArgumentNullException(nameof(profile));
            _content = content ?? throw new ArgumentNullException(nameof(content));
            _clock = clock ?? throw new ArgumentNullException(nameof(clock));
        }

        #endregion

        #region Public Methods

        /// <summary>Saves the run as it stands, so a killed app resumes here.</summary>
        /// <param name="run">The run.</param>
        public void SaveProgress(ActiveRun run) => _runs.Save(run ?? throw new ArgumentNullException(nameof(run)), _content, _clock.UtcNow);

        /// <summary>Books a finished run into the profile, saves the profile and clears the run slot.</summary>
        /// <param name="run">The run; its state must be <see cref="QuestPhase.RunEnded"/>.</param>
        /// <param name="hazardsSeen">Hazards met during this session of the run; the pads add the ones met before a resume.</param>
        /// <returns>What the run earned.</returns>
        public RunCompletion Close(ActiveRun run, IReadOnlyCollection<HazardId> hazardsSeen)
        {
            if (run is null)
            {
                throw new ArgumentNullException(nameof(run));
            }

            if (hazardsSeen is null)
            {
                throw new ArgumentNullException(nameof(hazardsSeen));
            }

            RunSummary summary = run.Engine.State.Summary ?? throw new InvalidOperationException("The run has not ended; there is nothing to book.");
            List<HazardId> hazards = run.Engine.State.Pads.Values
                .Select(pad => pad.LostTo)
                .Where(hazard => hazard != null)
                .Select(hazard => hazard!)
                .Concat(hazardsSeen)
                .Distinct()
                .ToList();
            RunCompletion completion = _profile.Profile.CompleteRun(summary, hazards, run.Ticket, _clock.UtcNow);
            _profile.Save();
            _runs.Clear();
            return completion;
        }

        #endregion
    }
}
