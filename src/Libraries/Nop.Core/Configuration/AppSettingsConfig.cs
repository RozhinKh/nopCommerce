namespace Nop.Core.Configuration
{
    /// <summary>
    /// Represents application settings configuration for ASP.NET Core Options pattern
    /// </summary>
    public partial class AppSettingsConfig
    {
        /// <summary>
        /// Gets or sets a value indicating whether OWIN automatic app startup is enabled.
        /// Legacy ASP.NET setting, typically set to false in ASP.NET Core.
        /// </summary>
        public bool OwinAutomaticAppStartup { get; set; } = false;

        /// <summary>
        /// Gets or sets the ASP.NET Web Pages version.
        /// Legacy setting from ASP.NET MVC/Web Pages.
        /// </summary>
        public string WebPagesVersion { get; set; } = "3.0.0.0";

        /// <summary>
        /// Gets or sets a value indicating whether ASP.NET Web Pages is enabled.
        /// Legacy setting from ASP.NET MVC/Web Pages.
        /// </summary>
        public bool WebPagesEnabled { get; set; } = false;

        /// <summary>
        /// Gets or sets a value indicating whether to preserve login URL.
        /// Legacy authentication setting.
        /// </summary>
        public bool PreserveLoginUrl { get; set; } = true;

        /// <summary>
        /// Gets or sets a value indicating whether client-side validation is enabled.
        /// Legacy setting from ASP.NET MVC.
        /// </summary>
        public bool ClientValidationEnabled { get; set; } = true;

        /// <summary>
        /// Gets or sets a value indicating whether unobtrusive JavaScript is enabled.
        /// Legacy setting from ASP.NET MVC.
        /// </summary>
        public bool UnobtrusiveJavaScriptEnabled { get; set; } = true;

        /// <summary>
        /// Gets or sets a value indicating whether to use HTTP_CLUSTER_HTTPS header to determine if the request is HTTPS.
        /// Enable this if your hosting uses a load balancer and this header to indicate HTTPS.
        /// </summary>
        public bool UseHttpClusterHttps { get; set; } = false;

        /// <summary>
        /// Gets or sets a value indicating whether to use HTTP_X_FORWARDED_PROTO header to determine if the request is HTTPS.
        /// Enable this if your hosting uses a load balancer and this header to indicate HTTPS.
        /// </summary>
        public bool UseHttpXForwardedProto { get; set; } = false;

        /// <summary>
        /// Gets or sets the custom HTTP header name to use for determining the client IP address.
        /// Some hosting providers use custom headers instead of the standard X-FORWARDED-FOR.
        /// Examples: "CF-Connecting-IP" for CloudFlare, "X-Real-IP" for nginx, etc.
        /// Leave empty to use the default X-FORWARDED-FOR header.
        /// </summary>
        public string ForwardedHttpHeader { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets a value indicating whether to clear the plugins shadow copy directory on application startup.
        /// Set to true to force clearing of shadow copied plugin assemblies on each startup.
        /// This can help resolve plugin loading issues but may slow down startup.
        /// </summary>
        public bool ClearPluginsShadowDirectoryOnStartup { get; set; } = false;
    }
}
