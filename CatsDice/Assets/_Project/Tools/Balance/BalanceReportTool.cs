using System;
using System.Globalization;
using System.Linq;
using System.Text;
using CatsDice.Core.Engine;
using CatsDice.Core.Rules;
using CatsDice.Core.Simulation;
using CatsDice.Core.State;

namespace CatsDice.Tools.Balance
{
    /// <summary>
    /// Runs every standard strategy through the real engine and formats the comparison as Markdown for the vault.
    /// Editor-only: it is reached from the CatsDice menu or <c>script eval</c>, never from the game.
    /// </summary>
    public static class BalanceReportTool
    {
        #region Constants

        /// <summary>Runs per strategy when none is given.</summary>
        public const int DefaultRuns = 10_000;

        /// <summary>The first seed when none is given; the runs use consecutive seeds from it.</summary>
        public const ulong DefaultSeed = 1_000UL;

        /// <summary>The last quest of the survival curve.</summary>
        private const int CurveQuests = 15;

        #endregion

        #region Public Methods

        /// <summary>The report with the default size and seed, fresh House only.</summary>
        /// <returns>Markdown.</returns>
        public static string Markdown() => Markdown(DefaultRuns, DefaultSeed);

        /// <summary>The report with a fresh House.</summary>
        /// <param name="runs">Runs per strategy.</param>
        /// <param name="seed">The first seed.</param>
        /// <returns>Markdown: one table across strategies, then the survival curve of the steady player.</returns>
        public static string Markdown(int runs, ulong seed) => Markdown(runs, seed, false);

        /// <summary>The report.</summary>
        /// <param name="runs">Runs per strategy.</param>
        /// <param name="seed">The first seed.</param>
        /// <param name="wholeHouse">Whether to add a second table with the whole House conquered, doubling the work.</param>
        /// <returns>Markdown: one table across strategies with a fresh House, the conquered-House table when asked, then the survival curve of the steady player with a fresh House.</returns>
        public static string Markdown(int runs, ulong seed, bool wholeHouse)
        {
            var fresh = new RunSetup(StandardRules.Default, StandardCats.All[0], seed) { Options = RunOptions.Ranked, Plans = StandardPlans.All };
            RunSetup conquered = fresh with { Options = RunOptions.Ranked with { ConqueredRooms = StandardRooms.All.Select(room => room.Id).ToArray() } };
            var simulator = new BalanceSimulator();
            var text = new StringBuilder();
            text.AppendLine(Invariant($"Standard rules, {StandardCats.All[0].Id}, ranked options (no borrowed life), {runs} runs per strategy, seeds from {seed}."));
            text.AppendLine();
            text.AppendLine("Fresh House (no room conquered, no upgrade):");
            text.AppendLine();
            SimulationResult steady = AppendTable(text, simulator, fresh, runs);
            if (wholeHouse)
            {
                text.AppendLine();
                text.AppendLine("Whole House conquered (every upgrade on):");
                text.AppendLine();
                AppendTable(text, simulator, conquered, runs);
            }

            text.AppendLine();
            text.AppendLine("Strategies:");
            foreach (NamedStrategy named in StandardStrategies.All)
            {
                text.AppendLine(Invariant($"- `{named.Name}`: {named.Description}"));
            }

            text.AppendLine();
            text.AppendLine(Invariant($"Share of `{StandardStrategies.All[0].Name}` runs with a fresh House reaching each quest:"));
            text.AppendLine();
            text.AppendLine("| Quest | " + string.Join(" | ", Enumerable.Range(1, CurveQuests)) + " |");
            text.AppendLine("|---|" + string.Concat(Enumerable.Repeat("---|", CurveQuests)));
            text.AppendLine("| Runs | " + string.Join(" | ", Enumerable.Range(1, CurveQuests).Select(quest => Percent(steady.ShareReaching(quest)))) + " |");
            return text.ToString();
        }

        #endregion

        #region Private Methods

        /// <summary>Runs every standard strategy on one template and appends the comparison table.</summary>
        /// <returns>The result of the first strategy, the steady player.</returns>
        private static SimulationResult AppendTable(StringBuilder text, BalanceSimulator simulator, RunSetup template, int runs)
        {
            text.AppendLine("| Strategy | Mean | Median | P90 | Max | Reach 15 | Quests lost | Lives lost on won quests / run | Arts bought / run | Peak carried | Rooms conquered / run | Nudges / run |");
            text.AppendLine("|---|---|---|---|---|---|---|---|---|---|---|---|");
            SimulationResult? steady = null;
            foreach (NamedStrategy named in StandardStrategies.All)
            {
                SimulationResult result = simulator.Simulate(template, named.Create(), runs);
                steady ??= result;
                text.Append(Invariant($"| {named.Name} | {result.Mean:F1} | {result.Median} | {result.Percentile(90)} | {result.Max} | {Percent(result.ShareReaching(CurveQuests))} | "));
                text.AppendLine(Invariant($"{Percent(result.QuestLossShare)} | {result.MeanLivesLostOnWonQuests:F2} | {result.MeanArtsBought:F2} | {result.MeanPeakCarried:F1} | {result.MeanRoomsConquered:F2} | {result.MeanNudges:F2} |"));
            }

            return steady!;
        }

        private static string Percent(double share) => Math.Round(share * 100).ToString(CultureInfo.InvariantCulture) + "%";

        private static string Invariant(FormattableString text) => text.ToString(CultureInfo.InvariantCulture);

        #endregion
    }
}
