using System.Collections.Generic;
using CatsDice.Data;
using CatsDice.Tools.Content;
using CatsDice.Tests.EditMode.Support;
using NUnit.Framework;

namespace CatsDice.Tests.EditMode.Content
{
    /// <summary>The validator that the menu runs must pass on the committed content.</summary>
    public sealed class ContentValidationTests
    {
        [Test]
        public void StandardContent_HasNoValidationProblems()
        {
            ContentCatalog catalog = ContentFixture.LoadCatalog();

            IReadOnlyList<string> problems = ContentValidator.Validate(catalog);

            Assert.That(problems, Is.Empty, string.Join("\n", problems));
        }

        [Test]
        public void ValidateProject_FindsTheCatalogAtItsStandardPath()
        {
            ContentFixture.LoadCatalog();

            IReadOnlyList<string> problems = ContentValidator.ValidateProject();

            Assert.That(problems, Is.Empty, string.Join("\n", problems));
        }
    }
}
