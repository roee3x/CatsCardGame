using CatsDice.Services.Save;
using NUnit.Framework;

namespace CatsDice.Tests.EditMode.Services
{
    /// <summary>The checksummed header catches a half-written file and names what is wrong.</summary>
    public sealed class SaveFileTests
    {
        private const string Json = "{\"Id\":\"abc\"}";

        [Test]
        public void Encode_ThenDecode_ReturnsTheJson()
        {
            string content = SaveFile.Encode(Json);

            bool ok = SaveFile.TryDecode(content, out string json, out string detail);

            Assert.That(ok, Is.True);
            Assert.That(json, Is.EqualTo(Json));
            Assert.That(detail, Is.Empty);
            Assert.That(content, Does.StartWith(SaveFile.Magic + " 1 "));
        }

        [Test]
        public void TryDecode_BodyChanged_ChecksumMismatch()
        {
            string content = SaveFile.Encode(Json).Replace("abc", "abd");

            bool ok = SaveFile.TryDecode(content, out string json, out string detail);

            Assert.That(ok, Is.False);
            Assert.That(json, Is.Empty);
            Assert.That(detail, Does.Contain("checksum"));
        }

        [Test]
        public void TryDecode_Truncated_ChecksumMismatch()
        {
            string content = SaveFile.Encode(Json);
            content = content.Substring(0, content.Length - 2);

            Assert.That(SaveFile.TryDecode(content, out _, out string detail), Is.False);
            Assert.That(detail, Does.Contain("checksum"));
        }

        [Test]
        public void TryDecode_NoHeaderLine_Refused()
        {
            Assert.That(SaveFile.TryDecode(Json, out _, out string detail), Is.False);
            Assert.That(detail, Does.Contain("header"));
        }

        [Test]
        public void TryDecode_WrongMagic_Refused()
        {
            string content = SaveFile.Encode(Json).Replace(SaveFile.Magic, "other-save");

            Assert.That(SaveFile.TryDecode(content, out _, out string detail), Is.False);
            Assert.That(detail, Does.Contain("not a save header"));
        }

        [Test]
        public void TryDecode_NewerFormat_NamesBothVersions()
        {
            string content = SaveFile.Encode(Json).Replace(SaveFile.Magic + " 1 ", SaveFile.Magic + " 2 ");

            Assert.That(SaveFile.TryDecode(content, out _, out string detail), Is.False);
            Assert.That(detail, Does.Contain("format 2").And.Contain("reads 1"));
        }

        [Test]
        public void TryDecode_WindowsLineEnding_Accepted()
        {
            string content = SaveFile.Encode(Json).Replace("\n", "\r\n");

            Assert.That(SaveFile.TryDecode(content, out string json, out _), Is.True);
            Assert.That(json, Is.EqualTo(Json));
        }

        [TestCase("", "cbf29ce484222325")]
        [TestCase("a", "af63dc4c8601ec8c")]
        public void Checksum_KnownVectors_MatchFnv1a64(string text, string expected)
        {
            Assert.That(SaveFile.Checksum(text), Is.EqualTo(expected));
        }
    }
}
