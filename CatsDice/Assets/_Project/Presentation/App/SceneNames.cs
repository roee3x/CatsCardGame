namespace CatsDice.Presentation.App
{
    /// <summary>The scenes in the build, by the names the loader uses.</summary>
    public static class SceneNames
    {
        /// <summary>The composition root; the first and only scene in slot 0.</summary>
        public const string Boot = "Boot";

        /// <summary>Title and the meta screens; loaded additively at boot and kept.</summary>
        public const string Meta = "Meta";

        /// <summary>One run; loaded additively for the run and unloaded after it.</summary>
        public const string Run = "Run";
    }
}
