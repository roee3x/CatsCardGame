using System;
using System.IO;
using CatsDice.Core.Engine;
using CatsDice.Core.Simulation;
using CatsDice.Core.State;
using CatsDice.Meta.Runs;
using UnityEngine;

namespace CatsDice.Tests.EditMode.Support
{
    /// <summary>Scratch directories, synchronous awaiting and ready-made runs for the Services tests.</summary>
    internal static class ServicesTestKit
    {
        /// <summary>A fresh empty directory under the Editor's temporary cache. Delete it with <see cref="DeleteDirectory"/> in TearDown.</summary>
        public static string ScratchDirectory()
        {
            string directory = Path.Combine(Application.temporaryCachePath, "CatsDiceTests", Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(directory);
            return directory;
        }

        /// <summary>Removes a scratch directory and everything in it.</summary>
        public static void DeleteDirectory(string directory)
        {
            if (Directory.Exists(directory))
            {
                Directory.Delete(directory, true);
            }
        }

        /// <summary>Waits for an awaitable the fakes have already completed.</summary>
        public static T Sync<T>(Awaitable<T> awaitable) => awaitable.GetAwaiter().GetResult();

        /// <summary>Waits for an awaitable the fakes have already completed.</summary>
        public static void Sync(Awaitable awaitable) => awaitable.GetAwaiter().GetResult();

        /// <summary>A practice run on a seed after a number of all-on-Charge! actions, stopping early if the run ends.</summary>
        public static ActiveRun PlayedRun(ulong seed, int actions)
        {
            var engine = new RunEngine(EngineTestKit.Setup(seed));
            var strategy = new AllOnDefaultStrategy();
            for (int i = 0; i < actions && engine.State.Phase != QuestPhase.RunEnded; i++)
            {
                engine.Accept(strategy.Next(engine));
            }

            return new ActiveRun(engine, RunTicket.Practice);
        }
    }
}
