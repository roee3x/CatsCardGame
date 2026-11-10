namespace CatsDice.Core.Events
{
    /// <summary>
    /// Something that happened inside the engine while an action was applied. Events are immutable values emitted in
    /// order; the presentation plays them back, the simulator ignores them.
    /// </summary>
    public interface IRunEvent
    {
        /// <summary>Hands this event to the visitor's method for its type.</summary>
        /// <typeparam name="TResult">What the visit produces.</typeparam>
        /// <param name="visitor">The visitor.</param>
        /// <returns>The visit's result.</returns>
        TResult Accept<TResult>(IRunEventVisitor<TResult> visitor);
    }
}
