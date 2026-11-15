using System;
using CatsDice.Meta.Codex;
using CatsDice.Meta.Court;
using CatsDice.Meta.Daily;
using CatsDice.Meta.House;
using CatsDice.Meta.Store;
using CatsDice.Meta.Yarn;

namespace CatsDice.Meta.Profile
{
    /// <summary>The sub-models a profile is assembled from. A parameter object so restoring a save and starting fresh share one constructor.</summary>
    internal sealed class ProfileParts
    {
        /// <summary>Creates the parts.</summary>
        /// <param name="yarn">The ledger.</param>
        /// <param name="court">The Court.</param>
        /// <param name="codex">The codex.</param>
        /// <param name="daily">The daily standing.</param>
        public ProfileParts(YarnLedger yarn, CourtModel court, CodexProgress codex, DailyProgress daily)
        {
            Yarn = yarn ?? throw new ArgumentNullException(nameof(yarn));
            Court = court ?? throw new ArgumentNullException(nameof(court));
            Codex = codex ?? throw new ArgumentNullException(nameof(codex));
            Daily = daily ?? throw new ArgumentNullException(nameof(daily));
        }

        /// <summary>The ledger.</summary>
        public YarnLedger Yarn { get; }

        /// <summary>The Court.</summary>
        public CourtModel Court { get; }

        /// <summary>The codex.</summary>
        public CodexProgress Codex { get; }

        /// <summary>The daily standing.</summary>
        public DailyProgress Daily { get; }

        /// <summary>The House; no room conquered unless set.</summary>
        public HouseProgress House { get; init; } = new HouseProgress();

        /// <summary>The purchases; empty unless set.</summary>
        public StoreModel Store { get; init; } = new StoreModel();

        /// <summary>The switches; defaults unless set.</summary>
        public ProfileSettings Settings { get; init; } = ProfileSettings.Default;

        /// <summary>The lifetime counters; zero unless set.</summary>
        public LifetimeStats Stats { get; init; } = new LifetimeStats();

        /// <summary>The tutorial record; nothing seen unless set.</summary>
        public TutorialProgress Tutorial { get; init; } = new TutorialProgress();

        /// <summary>The parts of a brand-new profile on given content.</summary>
        /// <param name="content">The content.</param>
        /// <returns>Fresh parts.</returns>
        public static ProfileParts Fresh(MetaContent content) =>
            new ProfileParts(new YarnLedger(), new CourtModel(content.Court), new CodexProgress(), new DailyProgress());
    }
}
