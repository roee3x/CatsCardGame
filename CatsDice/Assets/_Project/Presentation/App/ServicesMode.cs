namespace CatsDice.Presentation.App
{
    /// <summary>Which implementations the composition root binds behind the service interfaces.</summary>
    public enum ServicesMode
    {
        /// <summary>The local fakes: the whole game offline, in the Editor and in tests.</summary>
        Local = 0,
    }
}
