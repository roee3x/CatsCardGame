using System.Collections.Generic;
using System.Linq;
using System.Text;
using CatsDice.Core.Rules;

namespace CatsDice.Tests.EditMode.Support
{
    /// <summary>
    /// Writes rules, cats and plans as one canonical text, so two sources (code and assets) can be compared with a
    /// single string assertion whose failure message shows exactly what differs.
    /// </summary>
    internal static class RulesDump
    {
        public static string Dump(RulesDefinition rules)
        {
            var text = new StringBuilder();
            text.AppendLine($"default={rules.DefaultDeed.Value} winning={Join(rules.WinningOpenings)} losing={Join(rules.LosingOpenings)} seven_out={rules.SevenOutTotal}");
            text.AppendLine($"tribute=x{rules.TributeMultiplier} curiosity_tribute=x{rules.CuriosityTributeMultiplier} curiosity_extra_life={rules.CuriosityLossCostsExtraLife}");
            text.AppendLine($"first_loan={rules.FirstLoan} loan_step={rules.LoanStep} boss_factor=x{rules.BossLoanAndTributeFactor} doubles_hit={rules.MarkHitOnDoubles} carry_cap={rules.CarryCap} whisker_notches={rules.WhiskerSenseNotches}");
            foreach (DeedDefinition deed in rules.Deeds)
            {
                text.AppendLine($"deed {deed.Id.Value} x{deed.BountyMultiplier} {deed.Trigger}");
            }

            foreach (ArtDefinition art in rules.Arts)
            {
                text.AppendLine($"art {art.Id.Value} cost={art.Cost} {art.Effect} {art.Pad}");
            }

            foreach (RankDefinition rank in rules.Ranks)
            {
                text.AppendLine($"rank {rank.Id.Value} min={rank.MinQuests}");
            }

            text.AppendLine($"hazards {string.Join(",", rules.LifeLossHazards.Select(hazard => hazard.Value))}");
            foreach (RoomDefinition room in rules.Rooms)
            {
                text.AppendLine($"room {room.Id.Value} first={room.FirstQuest} length={room.Length} boss={room.Boss.Value}: {Dump(room.Twist)}");
            }

            return text.ToString();
        }

        public static string Dump(IEnumerable<CatDefinition> cats)
        {
            var text = new StringBuilder();
            foreach (CatDefinition cat in cats)
            {
                text.AppendLine($"cat {cat.Id.Value}: {Dump(cat.Traits)}");
            }

            return text.ToString();
        }

        public static string Dump(IReadOnlyList<TraitDefinition> traits) =>
            traits.Count == 0
                ? "(none)"
                : string.Join("; ", traits.Select(trait => $"{trait.Kind} {trait.Target ?? "-"} {trait.Value}"));

        public static string Dump(IEnumerable<QuickPlanDefinition> plans)
        {
            var text = new StringBuilder();
            foreach (QuickPlanDefinition plan in plans)
            {
                text.AppendLine($"plan {plan.Id.Value}: {string.Join("; ", plan.Steps.Select(step => $"{step.Kind} {step.Target} {step.Value}"))}");
            }

            return text.ToString();
        }

        private static string Join(IEnumerable<int> values) => string.Join(",", values);
    }
}
