using System;
using CatsDice.Core.Replay;
using CatsDice.Meta;
using CatsDice.Meta.Runs;
using CatsDice.Meta.Save;
using CatsDice.Services.Abstractions;

namespace CatsDice.Services.Save
{
    /// <summary>
    /// The run in progress over a save slot. A saved run that will not replay under this content is discarded with its
    /// reason and kept aside for support: the engine is the truth, and resuming a wrong state is worse than losing a run.
    /// </summary>
    public sealed class RunRepository : IRunRepository
    {
        #region Fields

        private readonly ISaveSlot<RunSave> _slot;

        #endregion

        #region Constructors

        /// <summary>Creates the repository.</summary>
        /// <param name="slot">Where the run is kept.</param>
        public RunRepository(ISaveSlot<RunSave> slot)
        {
            _slot = slot ?? throw new ArgumentNullException(nameof(slot));
        }

        #endregion

        #region Public Methods

        /// <inheritdoc />
        public RunResumeResult TryResume(RunContent content)
        {
            if (content is null)
            {
                throw new ArgumentNullException(nameof(content));
            }

            SlotReadResult<RunSave> read = _slot.Read();
            if (read.Status == SlotReadStatus.Missing)
            {
                return RunResumeResult.NothingSaved;
            }

            if (!read.HasValue)
            {
                return Discard(read.Detail);
            }

            try
            {
                return RunResumeResult.Resumed(RunSaves.Restore(read.Value!, content));
            }
            catch (SaveFormatException ex)
            {
                return QuarantineAndDiscard(read.Status, ex.Message);
            }
            catch (ReplayException ex)
            {
                return QuarantineAndDiscard(read.Status, ex.Message);
            }
        }

        /// <inheritdoc />
        public void Save(ActiveRun run, RunContent content, DateTime utcNow) => _slot.Write(RunSaves.Capture(run, content, utcNow));

        /// <inheritdoc />
        public void Clear() => _slot.Clear();

        #endregion

        #region Private Methods

        /// <summary>Keeps the copy that was read aside, then drops the run.</summary>
        private RunResumeResult QuarantineAndDiscard(SlotReadStatus readFrom, string detail)
        {
            _slot.Quarantine(readFrom == SlotReadStatus.Loaded ? SlotCopy.Current : SlotCopy.Backup);
            return Discard(detail);
        }

        private RunResumeResult Discard(string detail)
        {
            _slot.Clear();
            return RunResumeResult.Discarded(detail);
        }

        #endregion
    }
}
