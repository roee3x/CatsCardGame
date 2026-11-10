namespace CatsDice.Services.Abstractions
{
    /// <summary>Which of a slot's two copies a call refers to.</summary>
    public enum SlotCopy
    {
        /// <summary>The file the last write produced.</summary>
        Current,

        /// <summary>The last good file before it.</summary>
        Backup,
    }
}
