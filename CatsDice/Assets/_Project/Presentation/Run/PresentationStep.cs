using System.Threading;
using UnityEngine;

namespace CatsDice.Presentation.Run
{
    /// <summary>One thing the view plays for one event; the token is cancelled when the player skips.</summary>
    /// <param name="cancellationToken">Cancelled on skip.</param>
    /// <returns>Completes when the step has played.</returns>
    public delegate Awaitable PresentationStep(CancellationToken cancellationToken);
}
