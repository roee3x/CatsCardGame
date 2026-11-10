using System;
using System.Collections.Generic;
using System.Linq;
using CatsDice.Core.Rules;
using CatsDice.Meta.Court;
using CatsDice.Meta.Store;
using CatsDice.Meta.Yarn;

namespace CatsDice.Meta
{
    /// <summary>
    /// Everything the meta layer is handed: the run content plus the reward policy, the Court prices and the Store
    /// products. One object so the profile takes one dependency and the composition root builds one thing.
    /// </summary>
    public sealed class MetaContent
    {
        #region Properties

        /// <summary>The code-defined standard content with the placeholder economy.</summary>
        public static MetaContent Standard { get; } = new MetaContent(RunContent.Standard, RewardPolicy.Standard, CourtCatalog.Standard, StoreCatalog.Standard);

        /// <summary>The run content.</summary>
        public RunContent Run { get; }

        /// <summary>Yarn per finished run.</summary>
        public RewardPolicy Rewards { get; }

        /// <summary>The starter cat and the prices.</summary>
        public CourtCatalog Court { get; }

        /// <summary>The products.</summary>
        public StoreCatalog Store { get; }

        #endregion

        #region Constructors

        /// <summary>Creates meta content and checks that every cat the Court or the Store names is on the roster.</summary>
        /// <param name="run">The run content.</param>
        /// <param name="rewards">Yarn per finished run.</param>
        /// <param name="court">The starter cat and the prices.</param>
        /// <param name="store">The products.</param>
        /// <exception cref="ArgumentException">A Court or Store cat is not on the roster; the parameter name says which catalog.</exception>
        public MetaContent(RunContent run, RewardPolicy rewards, CourtCatalog court, StoreCatalog store)
        {
            Run = run ?? throw new ArgumentNullException(nameof(run));
            Rewards = rewards ?? throw new ArgumentNullException(nameof(rewards));
            Court = court ?? throw new ArgumentNullException(nameof(court));
            Store = store ?? throw new ArgumentNullException(nameof(store));

            string? pricedStray = FirstStray(run, court.Prices.Keys.Prepend(court.Starter));
            if (pricedStray != null)
            {
                throw new ArgumentException($"Cat '{pricedStray}' is the starter or priced but is not on the roster.", nameof(court));
            }

            string? soldStray = FirstStray(run, store.Products.SelectMany(product => product.Cats));
            if (soldStray != null)
            {
                throw new ArgumentException($"Cat '{soldStray}' is sold but is not on the roster.", nameof(store));
            }
        }

        #endregion

        #region Private Methods

        /// <summary>The first cat of a list that the roster does not have, or null.</summary>
        private static string? FirstStray(RunContent run, IEnumerable<CatId> cats) =>
            cats.FirstOrDefault(cat => run.FindCat(cat) is null)?.Value;

        #endregion
    }
}
