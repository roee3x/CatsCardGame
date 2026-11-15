using System;
using System.Linq;
using CatsDice.Core.Actions;
using CatsDice.Core.Engine;
using CatsDice.Core.Replay;
using CatsDice.Core.Rules;
using CatsDice.Core.State;
using CatsDice.Meta.Runs;

namespace CatsDice.Meta.Save
{
    /// <summary>Saves a run in progress as its setup, its ticket and its action log, and restores it by replaying the log through the engine.</summary>
    public static class RunSaves
    {
        #region Public Methods

        /// <summary>Captures a run.</summary>
        /// <param name="run">The run in play.</param>
        /// <param name="content">The content the run plays on; its rules version is stamped in.</param>
        /// <param name="utcNow">When.</param>
        /// <returns>The save.</returns>
        public static RunSave Capture(ActiveRun run, RunContent content, DateTime utcNow)
        {
            if (run is null)
            {
                throw new ArgumentNullException(nameof(run));
            }

            if (content is null)
            {
                throw new ArgumentNullException(nameof(content));
            }

            RunSetup setup = run.Engine.Setup;
            return new RunSave
            {
                RulesVersion = content.RulesVersion,
                Cat = setup.Cat.Id.Value,
                Seed = setup.Seed,
                Options = new RunOptionsSave
                {
                    AllowBorrowLife = setup.Options.AllowBorrowLife,
                    ConqueredRooms = setup.Options.ConqueredRooms.Select(room => room.Value).ToArray(),
                },
                DailyDay = run.Ticket.DailyDay is DateTime day ? SaveTime.Write(day) : string.Empty,
                Actions = run.Engine.Log.Actions.Select(RunActionCodec.Encode).ToArray(),
                SavedUtc = SaveTime.Write(utcNow),
            };
        }

        /// <summary>Restores a run by replaying its log on a fresh engine.</summary>
        /// <param name="save">The save as read.</param>
        /// <param name="content">The content the run plays on; must carry the same rules version.</param>
        /// <returns>The run in the state it reached, with its ticket.</returns>
        /// <exception cref="SaveFormatException">The rules version differs, the cat or a conquered room is unknown, or a field cannot be read.</exception>
        /// <exception cref="ReplayException">The engine refused an action; the log does not belong to these rules.</exception>
        public static ActiveRun Restore(RunSave save, RunContent content)
        {
            if (save is null)
            {
                throw new ArgumentNullException(nameof(save));
            }

            if (content is null)
            {
                throw new ArgumentNullException(nameof(content));
            }

            if (save.RulesVersion != content.RulesVersion)
            {
                throw new SaveFormatException($"The run was saved under rules version {save.RulesVersion}; this build plays version {content.RulesVersion}.");
            }

            var setup = new RunSetup(content.Rules, FindCat(save, content), save.Seed)
            {
                Options = new RunOptions
                {
                    AllowBorrowLife = save.Options.AllowBorrowLife,
                    ConqueredRooms = save.Options.ConqueredRooms.Select(value => new RoomId(value)).ToArray(),
                },
                Plans = content.Plans,
            };
            RunTicket ticket = ReadTicket(save);
            IRunAction[] actions = SaveReads.Guarded(() => save.Actions.Select(RunActionCodec.Decode).ToArray(), "An action line in the run save cannot be read");
            try
            {
                return new ActiveRun(RunReplayer.Replay(setup, actions), ticket);
            }
            catch (RulesValidationException ex)
            {
                // A conquered room the content no longer has is refused, not dropped: the log was recorded with its upgrade
                // on and would replay differently without it. A new run drops such a room instead (RunStarter); nothing is
                // replayed there.
                throw new SaveFormatException("The run save does not fit this build's rules: " + ex.Message, ex);
            }
        }

        #endregion

        #region Private Methods

        private static CatDefinition FindCat(RunSave save, RunContent content)
        {
            CatId id = SaveReads.Guarded(() => new CatId(save.Cat), "The run save names no usable cat");
            return content.FindCat(id) ?? throw new SaveFormatException($"The run's cat '{save.Cat}' is not on the roster.");
        }

        private static RunTicket ReadTicket(RunSave save) =>
            SaveReads.Guarded(() => SaveTime.ReadOptional(save.DailyDay), "The run save's daily day cannot be read") is DateTime day
                ? RunTicket.RankedDailyOn(day)
                : RunTicket.Practice;

        #endregion
    }
}
