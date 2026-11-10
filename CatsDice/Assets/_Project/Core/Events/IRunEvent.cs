namespace CatsDice.Core.Events
{
    /// <summary>
    /// Something that happened inside the engine while an action was applied. Events are immutable values emitted in
    /// order; the presentation plays them back, the simulator ignores them.
    /// </summary>
    public interface IRunEvent
    {
    }
}
