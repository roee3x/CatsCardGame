using System;
using CatsDice.Meta;
using CatsDice.Meta.Runs;

namespace CatsDice.Services.Abstractions
{
    /// <summary>Keeps the one run in progress so the app can be killed mid-run and resume. Cleared when the run is booked.</summary>
    public interface IRunRepository
    {
        /// <summary>Restores the saved run by replaying it, if there is one and it still plays under this content.</summary>
        /// <param name="content">The content the run plays on.</param>
        /// <returns>The run, or why there is none; a run that will not replay is discarded and the slot cleared.</returns>
        RunResumeResult TryResume(RunContent content);

        /// <summary>Saves the run as it stands.</summary>
        /// <param name="run">The run.</param>
        /// <param name="content">The content the run plays on.</param>
        /// <param name="utcNow">When.</param>
        void Save(ActiveRun run, RunContent content, DateTime utcNow);

        /// <summary>Forgets the saved run.</summary>
        void Clear();
    }
}
