using System.Collections.Generic;

namespace Nop.Core.Configuration
{
    /// <summary>
    /// Represents static files configuration for ASP.NET Core Options pattern
    /// </summary>
    public partial class StaticFilesConfig
    {
        /// <summary>
        /// Gets or sets the cache control max age for static files.
        /// Format: "days.hours:minutes:seconds" (e.g., "7.00:00:00" for 7 days).
        /// This value is used to set the Cache-Control: max-age HTTP header.
        /// </summary>
        public string CacheControlMaxAge { get; set; } = "7.00:00:00";

        /// <summary>
        /// Gets or sets custom MIME type mappings for static files.
        /// Key is the file extension (including the dot), value is the MIME type.
        /// These mappings are used when serving static files to ensure correct Content-Type headers.
        /// </summary>
        public Dictionary<string, string> CustomMimeTypes { get; set; } = new Dictionary<string, string>
        {
            { ".json", "application/json" },
            { ".bak", "application/octet-stream" },
            { ".otf", "application/x-font-opentype" },
            { ".woff", "application/font-woff" },
            { ".woff2", "application/font-woff2" }
        };
    }
}
