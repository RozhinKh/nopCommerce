namespace Nop.Core.Configuration
{
    /// <summary>
    /// Represents error pages configuration for ASP.NET Core Options pattern
    /// </summary>
    public partial class ErrorPagesConfig
    {
        /// <summary>
        /// Gets or sets the default error page path.
        /// This page is shown for unhandled exceptions.
        /// Path is relative to the web root (e.g., "errorpage.htm").
        /// </summary>
        public string DefaultErrorPage { get; set; } = "errorpage.htm";

        /// <summary>
        /// Gets or sets the 404 not found error page path.
        /// This page is shown when a requested resource is not found.
        /// Path is relative to the web root (e.g., "filenotfound.htm").
        /// </summary>
        public string NotFoundPage { get; set; } = "filenotfound.htm";

        /// <summary>
        /// Gets or sets a value indicating whether to show detailed error information locally.
        /// When true, detailed error information is shown when accessing from localhost.
        /// When false, the custom error page is always shown.
        /// Equivalent to web.config customErrors mode="RemoteOnly".
        /// </summary>
        public bool ShowDetailedErrorsLocally { get; set; } = true;
    }
}
