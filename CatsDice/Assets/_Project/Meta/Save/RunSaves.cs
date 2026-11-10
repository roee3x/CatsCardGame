using System;
using System.Linq;
using CatsDice.Core.Actions;
using CatsDice.Core.Engine;
using CatsDice.Core.Replay;
using CatsDice.Core.Rules;
using CatsDice.Core.State;

namespace CatsDice.Meta.Save
{
    /// <summary>Saves a run in progress as its setup and action log, and restores it by replaying the log through the engine.</summary>
    public static class RunSaves
    {
        #region Public Methods

        /// <summary>Captures a run.</summary>
        /// <param name="engine">The engine mid-run.</param>
        /// <param name="content">The content the run plays on; its rules version is stamped in.</param>
        /// <param name="utcNow">When.</param>
        /// <returns>The save.</returns>
        public static RunSave Capture(RunEngine engine, RunContent content, DateTime utcNow)
        {
            if (engine is null)
            {
                throw new ArgumentNullException(nameof(engine));
            }

            if (content is null)
            {
                throw new ArgumentNullException(nameof(content));
            }

            return new RunSave
            {
                RulesVersion = content.RulesVersion,
                Cat = engine.Setup.Cat.Id.Value,
                Seed = engine.Setup.Seed,
                AllowBorrowLife = engine.Setup.Options.AllowBorrowLife,
                Actions = engine.Log.Actions.Select(RunActionCodec.Encode).ToArray(),
                SavedUtc = SaveTime.Write(utcNow),
            };
        }

        /// <summary>Restores a run by replaying its log on a fresh engine.</summary>
        /// <param name="save">The save as read.</param>
        /// <param name="content">The content the run plays on; must carry the same rules version.</param>
        /// <returns>An engine in the state the run reached.</returns>
        /// <exception cref="SaveFormatException">The rules version differs, the cat is unknown, or an action line cannot be read.</exception>
        /// <exception cref="ReplayException">The engine refused an action; the log does not belong to these rules.</exception>
        public static RunEngine Restore(RunSave save, RunContent content)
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

            CatDefinition cat = FindCat(save, content);
            var setup = new RunSetup(content.Rules, cat, save.Seed)
            {
                Options = new RunOptions { AllowBorrowLife = save.AllowBorrowLife },
                Plans = content.Plans,
            };
            return RunReplayer.Replay(setup, DecodeActions(save));
        }

        #endregion

        #region Private Methods

        private static CatDefinition FindCat(RunSave save, RunContent content)
        {
            try
            {
                return content.FindCat(new CatId(save.Cat)) ?? throw new SaveFormatException($"The run's cat '{save.Cat}' is not on the roster.");
            }
            catch (ArgumentException ex)
            {
                throw new SaveFormatException("The run save names no cat.", ex);
            }
        }

        private static IRunAction[] DecodeActions(RunSave save)
        {
            try
            {
                return save.Actions.Select(RunActionCodec.Decode).ToArray();
            }
            catch (FormatException ex)
            {
                throw new SaveFormatException("An action line in the run save cannot be read: " + ex.Message, ex);
            }
            catch (ArgumentException ex)
            {
                throw new SaveFormatException("An action line in the run save cannot be read: " + ex.Message, ex);
            }
        }

        #endregion
    }
}
