using System.Runtime.CompilerServices;

// The Editor tooling fills the assets' private fields through internal setters; the tests read them back.
[assembly: InternalsVisibleTo("CatsDice.Tools")]
[assembly: InternalsVisibleTo("CatsDice.Tests.EditMode")]
[assembly: InternalsVisibleTo("CatsDice.Tests.PlayMode")]
