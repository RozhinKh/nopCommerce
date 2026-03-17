using System.Collections.Generic;

namespace Nop.Core.Configuration
{
    /// <summary>
    /// Represents ImageResizer library configuration for ASP.NET Core Options pattern
    /// </summary>
    public partial class ImageResizerConfig
    {
        /// <summary>
        /// Gets or sets the list of ImageResizer plugins to enable.
        /// Plugin names correspond to ImageResizer plugin names (e.g., "PrettyGifs", "DiskCache", etc.).
        /// See ImageResizer documentation for available plugins.
        /// </summary>
        public List<string> Plugins { get; set; } = new List<string>
        {
            "PrettyGifs"
        };
    }
}
