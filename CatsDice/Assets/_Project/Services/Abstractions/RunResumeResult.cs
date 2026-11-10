using System;
using CatsDice.Meta.Runs;

namespace CatsDice.Services.Abstractions
{
    /// <summary>What a resume found.</summary>
    public sealed record RunResumeResult
    {
        private RunResumeResult(RunResumeStatus status, ActiveRun? run, string detail)
        {
            Status = status;
            Run = run;
            Detail = detail ?? throw new ArgumentNullException(nameof(detail));
        }

        /// <summary>No run was saved.</summary>
        public static RunResumeResult NothingSaved { get; } = new RunResumeResult(RunResumeStatus.NothingSaved, null, string.Empty);

        /// <summary>How the resume went.</summary>
        public RunResumeStatus Status { get; }

        /// <summary>The run, when one was resumed.</summary>
        public ActiveRun? Run { get; }

        /// <summary>Why the saved run was discarded, when it was; empty otherwise.</summary>
        public string Detail { get; }

        /// <summary>The saved run was replayed.</summary>
        /// <param name="run">The run.</param>
        /// <returns>The result.</returns>
        public static RunResumeResult Resumed(ActiveRun run) =>
            new RunResumeResult(RunResumeStatus.Resumed, run ?? throw new ArgumentNullException(nameof(run)), string.Empty);

        /// <summary>A saved run was discarded.</summary>
        /// <param name="detail">Why, for the log and a one-time notice.</param>
        /// <returns>The result.</returns>
        public static RunResumeResult Discarded(string detail) => new RunResumeResult(RunResumeStatus.Discarded, null, detail);
    }
}
