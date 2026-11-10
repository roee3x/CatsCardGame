using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using CatsDice.Core.Events;
using CatsDice.Core.Rules;
using CatsDice.Core.State;
using CatsDice.Data.Localization;
using CatsDice.Presentation.UI;
using CatsDice.Tools.Localization;
using NUnit.Framework;

namespace CatsDice.Tests.EditMode.Presentation
{
    [TestFixture]
    public sealed class UiKeysTests
    {
        private static HashSet<string> UiSourceKeys() => StandardText.Tables[TextTables.Ui].Select(entry => entry.Key).ToHashSet();

        [Test]
        public void SnakeCase_PascalNames_SplitOnCapitals()
        {
            Assert.That(UiKeys.SnakeCase("DieIndexOutOfRange"), Is.EqualTo("die_index_out_of_range"));
            Assert.That(UiKeys.SnakeCase("BigPad"), Is.EqualTo("big_pad"));
            Assert.That(UiKeys.SnakeCase("Toe1"), Is.EqualTo("toe1"));
        }

        [Test]
        public void Rejection_EveryReason_HasSourceText()
        {
            HashSet<string> known = UiSourceKeys();

            foreach (RejectionReason reason in Enum.GetValues(typeof(RejectionReason)))
            {
                Assert.That(known, Does.Contain(UiKeys.Rejection(reason)), $"{reason} has no rejection text.");
            }
        }

        [Test]
        public void Pad_EveryPad_HasSourceText()
        {
            HashSet<string> known = UiSourceKeys();

            foreach (Pad pad in Enum.GetValues(typeof(Pad)))
            {
                Assert.That(known, Does.Contain(UiKeys.Pad(pad)), $"{pad} has no name text.");
            }
        }

        [Test]
        public void Constants_EveryUiKey_HasSourceText()
        {
            HashSet<string> known = UiSourceKeys();
            List<string> keys = typeof(UiKeys)
                .GetFields(BindingFlags.Public | BindingFlags.Static)
                .Where(field => field.IsLiteral && field.FieldType == typeof(string))
                .Select(field => (string)field.GetRawConstantValue())
                .Where(value => value.StartsWith(TextTables.Ui + TextTables.Separator, StringComparison.Ordinal) && !value.EndsWith(TextTables.Separator.ToString(), StringComparison.Ordinal))
                .ToList();

            Assert.That(keys.Count(), Is.GreaterThan(40));
            Assert.That(keys.Where(key => !known.Contains(key)), Is.Empty);
        }
    }
}
