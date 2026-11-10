using System;
using System.Globalization;
using System.Text;

namespace CatsDice.Services.Save
{
    /// <summary>
    /// The on-disk shape of a slot file: one header line (<c>catsdice-save 1 &lt;checksum&gt;</c>) and then the JSON the
    /// Unity serializer wrote. The checksum is FNV-1a 64 over the JSON text; it catches a truncated or half-written
    /// file, which is what a killed app leaves behind. It is not tamper resistance.
    /// </summary>
    internal static class SaveFile
    {
        #region Constants

        /// <summary>The first word of the header.</summary>
        public const string Magic = "catsdice-save";

        /// <summary>The file format this build writes and reads.</summary>
        public const int FormatVersion = 1;

        private const int HeaderParts = 3;
        private const ulong FnvOffset = 14695981039346656037UL;
        private const ulong FnvPrime = 1099511628211UL;

        #endregion

        #region Public Methods

        /// <summary>Wraps JSON in the header.</summary>
        /// <param name="json">The JSON text.</param>
        /// <returns>The file content.</returns>
        public static string Encode(string json) =>
            string.Format(CultureInfo.InvariantCulture, "{0} {1} {2}\n{3}", Magic, FormatVersion, Checksum(json), json);

        /// <summary>Checks the header and returns the JSON it guards.</summary>
        /// <param name="content">The file content.</param>
        /// <param name="json">The JSON when the header checks out.</param>
        /// <param name="detail">What is wrong when it does not; empty otherwise.</param>
        /// <returns>True when the JSON can be trusted.</returns>
        public static bool TryDecode(string content, out string json, out string detail)
        {
            json = string.Empty;
            int newline = content.IndexOf('\n');
            if (newline < 0)
            {
                detail = "no header line";
                return false;
            }

            string[] header = content.Substring(0, newline).TrimEnd('\r').Split(' ');
            if (header.Length != HeaderParts || header[0] != Magic)
            {
                detail = "not a save header";
                return false;
            }

            if (!int.TryParse(header[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out int version) || version != FormatVersion)
            {
                detail = string.Format(CultureInfo.InvariantCulture, "save file format {0}; this build reads {1}", header[1], FormatVersion);
                return false;
            }

            string body = content.Substring(newline + 1);
            if (!string.Equals(header[2], Checksum(body), StringComparison.Ordinal))
            {
                detail = "checksum mismatch";
                return false;
            }

            json = body;
            detail = string.Empty;
            return true;
        }

        /// <summary>FNV-1a 64 over the UTF-8 bytes, as 16 hex digits.</summary>
        /// <param name="text">The text.</param>
        /// <returns>The checksum.</returns>
        public static string Checksum(string text)
        {
            ulong hash = FnvOffset;
            foreach (byte value in Encoding.UTF8.GetBytes(text))
            {
                hash ^= value;
                hash *= FnvPrime;
            }

            return hash.ToString("x16", CultureInfo.InvariantCulture);
        }

        #endregion
    }
}
