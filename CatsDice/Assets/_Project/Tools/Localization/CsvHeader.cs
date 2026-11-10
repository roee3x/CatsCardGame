using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEditor.Localization.Plugins.CSV.Columns;
using UnityEngine.Localization;

namespace CatsDice.Tools.Localization
{
    /// <summary>
    /// The header row of a translation CSV: the three fixed columns (matched ignoring case, so a spreadsheet that re-cases
    /// them still imports) and one column per locale. A locale column must be a code the runtime knows as a culture, so a
    /// stray header never becomes a locale asset.
    /// </summary>
    public sealed class CsvHeader
    {
        #region Constants

        /// <summary>The key column as the export writes it.</summary>
        public const string DefaultKeyField = "Key";

        /// <summary>The id column as the export writes it.</summary>
        public const string DefaultIdField = "Id";

        /// <summary>The translator-notes column as the export writes it.</summary>
        public const string DefaultCommentsField = "Shared Comments";

        #endregion

        #region Fields

        private static readonly Regex s_localeCode = new Regex("^[A-Za-z]{2,3}(-[A-Za-z0-9]{2,8})*$", RegexOptions.Compiled);

        #endregion

        #region Constructors

        private CsvHeader(string keyField, string idField, string commentsField, IReadOnlyList<string> localeCodes)
        {
            KeyField = keyField;
            IdField = idField;
            CommentsField = commentsField;
            LocaleCodes = localeCodes;
        }

        #endregion

        #region Properties

        /// <summary>The key column's spelling in this file.</summary>
        public string KeyField { get; }

        /// <summary>The id column's spelling in this file.</summary>
        public string IdField { get; }

        /// <summary>The notes column's spelling in this file.</summary>
        public string CommentsField { get; }

        /// <summary>The locale columns, in file order.</summary>
        public IReadOnlyList<string> LocaleCodes { get; }

        #endregion

        #region Public Methods

        /// <summary>The header the export writes: the fixed columns in their standard spelling, then the given locales.</summary>
        /// <param name="localeCodes">The locale columns, in order.</param>
        /// <returns>The header.</returns>
        public static CsvHeader Standard(IEnumerable<string> localeCodes) =>
            new CsvHeader(DefaultKeyField, DefaultIdField, DefaultCommentsField, (localeCodes ?? throw new ArgumentNullException(nameof(localeCodes))).ToList());

        /// <summary>Reads a header row.</summary>
        /// <param name="headerLine">The first line of the file.</param>
        /// <returns>The header.</returns>
        /// <exception cref="FormatException">A column is neither a fixed column nor a known locale code, or a locale repeats.</exception>
        public static CsvHeader Parse(string headerLine)
        {
            if (string.IsNullOrWhiteSpace(headerLine))
            {
                throw new FormatException("the header row is empty.");
            }

            string key = DefaultKeyField;
            string id = DefaultIdField;
            string comments = DefaultCommentsField;
            var codes = new List<string>();
            foreach (string raw in headerLine.Split(','))
            {
                string column = raw.Trim().Trim('"');
                if (Is(column, DefaultKeyField))
                {
                    key = column;
                }
                else if (Is(column, DefaultIdField))
                {
                    id = column;
                }
                else if (Is(column, DefaultCommentsField))
                {
                    comments = column;
                }
                else if (IsLocaleCode(column))
                {
                    codes.Add(column);
                }
                else
                {
                    throw new FormatException($"column '{column}' is neither {DefaultKeyField}, {DefaultIdField}, {DefaultCommentsField} nor a locale code the runtime knows, such as fr or pt-BR.");
                }
            }

            string? repeated = codes.GroupBy(code => code, StringComparer.OrdinalIgnoreCase).FirstOrDefault(group => group.Count() > 1)?.Key;
            if (repeated != null)
            {
                throw new FormatException($"locale column '{repeated}' appears more than once.");
            }

            return new CsvHeader(key, id, comments, codes);
        }

        /// <summary>Whether a column name is a locale code: well formed and known to the runtime as a culture.</summary>
        /// <param name="column">The column name.</param>
        /// <returns>True for codes such as <c>fr</c> or <c>pt-BR</c>; false for words that merely look like one.</returns>
        public static bool IsLocaleCode(string column) =>
            !string.IsNullOrEmpty(column) && s_localeCode.IsMatch(column) && new LocaleIdentifier(column).CultureInfo != null;

        /// <summary>The column mappings the package reads and writes this header with.</summary>
        /// <returns>The key and id columns, then one column per locale.</returns>
        public IList<CsvColumns> Columns()
        {
            var columns = new List<CsvColumns>
            {
                new KeyIdColumns
                {
                    IncludeId = true,
                    IncludeSharedComments = true,
                    KeyFieldName = KeyField,
                    IdFieldName = IdField,
                    SharedCommentFieldName = CommentsField,
                },
            };
            foreach (string code in LocaleCodes)
            {
                columns.Add(new LocaleColumns { LocaleIdentifier = new LocaleIdentifier(code), FieldName = code, IncludeComments = false });
            }

            return columns;
        }

        #endregion

        #region Private Methods

        private static bool Is(string column, string field) => string.Equals(column, field, StringComparison.OrdinalIgnoreCase);

        #endregion
    }
}
