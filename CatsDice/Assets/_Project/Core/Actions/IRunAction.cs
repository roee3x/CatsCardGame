namespace CatsDice.Core.Actions
{
    /// <summary>
    /// Something the player asks the engine to do. Actions are immutable values: the engine validates them against the
    /// current phase, applies them, and records the accepted ones so the run can be replayed.
    /// </summary>
    public interface IRunAction
    {
    }
}
