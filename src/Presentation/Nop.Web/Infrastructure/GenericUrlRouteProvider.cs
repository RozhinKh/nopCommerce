using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Nop.Web.Framework.Mvc.Routes;

namespace Nop.Web.Infrastructure
{
    /// <summary>
    /// Represents generic URL route provider for SEO-friendly URLs
    /// Converted to ASP.NET Core endpoint routing
    /// </summary>
    public partial class GenericUrlRouteProvider : IRouteProvider
    {
        public void RegisterRoutes(IEndpointRouteBuilder endpointRouteBuilder)
        {
            // Generic SEO-friendly routes
            // These routes are registered with lower priority so they are matched last
            
            // Generic URL handler for SEO-friendly URLs
            // This handles product, category, manufacturer, vendor, news, blog, topic, etc.
            // Routes by semantic name (SeName)
            
            // Generic catch-all for SEO-friendly URLs
            // This must be one of the last routes as it's very permissive
            endpointRouteBuilder.MapControllerRoute(
                name: "GenericUrl",
                pattern: "{generic_se_name}",
                defaults: new { controller = "Common", action = "GenericUrl" }
            );
        }

        public int Priority
        {
            get
            {
                // Register this route last - it has the lowest priority
                // We do not set it to -int.MaxValue so it could be overridden (if required)
                return -1000000;
            }
        }
    }
}
