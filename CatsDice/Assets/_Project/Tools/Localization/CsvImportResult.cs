using System;
using System.Collections.Generic;

namespace CatsDice.Tools.Localization
{
    /// <summary>What an import did: which files it read, and which of them differed from the tables and were written in.</summary>
    public sealed class CsvImportResult
    {
        /// <summary>Creates a result.</summary>
        /// <param name="files">Every CSV read, in path order.</param>
        /// <param name="changed">The subset whose content differed from the tables.</param>
        public CsvImportResult(IReadOnlyList<string> files, IReadOnlyList<string> changed)
        {
            Files = files ?? throw new ArgumentNullException(nameof(files));
            Changed = changed ?? throw new ArgumentNullException(nameof(changed));
        }

        /// <summary>Every CSV read, in path order.</summary>
        public IReadOnlyList<string> Files { get; }

        /// <summary>The files whose content differed from the tables and were imported. Empty means nothing was written.</summary>
        public IReadOnlyList<string> Changed { get; }
    }
}
