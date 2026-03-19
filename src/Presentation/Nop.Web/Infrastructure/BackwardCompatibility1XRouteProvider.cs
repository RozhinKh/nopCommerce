using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Nop.Core.Configuration;
using Nop.Core.Infrastructure;
using Nop.Web.Framework.Mvc.Routes;

namespace Nop.Web.Infrastructure
{
    /// <summary>
    /// Routes used for backward compatibility with 1.x versions of nopCommerce
    /// Converted to ASP.NET Core endpoint routing
    /// </summary>
    public partial class BackwardCompatibility1XRouteProvider : IRouteProvider
    {
        public void RegisterRoutes(IEndpointRouteBuilder endpointRouteBuilder)
        {
            var config = EngineContext.Current.Resolve<NopConfig>();
            if (!config.SupportPreviousNopcommerceVersions)
                return;

            // All old .aspx URLs
            endpointRouteBuilder.MapControllerRoute(
                name: "BackwardCompatibility1X_GeneralRedirect",
                pattern: "{oldfilename}.aspx",
                defaults: new { controller = "BackwardCompatibility1X", action = "GeneralRedirect" }
            );
            
            // Products
            endpointRouteBuilder.MapControllerRoute(
                name: "BackwardCompatibility1X_RedirectProduct",
                pattern: "products/{id}.aspx",
                defaults: new { controller = "BackwardCompatibility1X", action = "RedirectProduct" }
            );
            
            // Categories
            endpointRouteBuilder.MapControllerRoute(
                name: "BackwardCompatibility1X_RedirectCategory",
                pattern: "category/{id}.aspx",
                defaults: new { controller = "BackwardCompatibility1X", action = "RedirectCategory" }
            );

            // Manufacturers
            endpointRouteBuilder.MapControllerRoute(
                name: "BackwardCompatibility1X_RedirectManufacturer",
                pattern: "manufacturer/{id}.aspx",
                defaults: new { controller = "BackwardCompatibility1X", action = "RedirectManufacturer" }
            );

            // Product tags
            endpointRouteBuilder.MapControllerRoute(
                name: "BackwardCompatibility1X_RedirectProductTag",
                pattern: "producttag/{id}.aspx",
                defaults: new { controller = "BackwardCompatibility1X", action = "RedirectProductTag" }
            );

            // News
            endpointRouteBuilder.MapControllerRoute(
                name: "BackwardCompatibility1X_RedirectNewsItem",
                pattern: "news/{id}.aspx",
                defaults: new { controller = "BackwardCompatibility1X", action = "RedirectNewsItem" }
            );

            // Blog posts
            endpointRouteBuilder.MapControllerRoute(
                name: "BackwardCompatibility1X_RedirectBlogPost",
                pattern: "blog/{id}.aspx",
                defaults: new { controller = "BackwardCompatibility1X", action = "RedirectBlogPost" }
            );

            // Topics
            endpointRouteBuilder.MapControllerRoute(
                name: "BackwardCompatibility1X_RedirectTopic",
                pattern: "topic/{id}.aspx",
                defaults: new { controller = "BackwardCompatibility1X", action = "RedirectTopic" }
            );

            // Forums - forum group
            endpointRouteBuilder.MapControllerRoute(
                name: "BackwardCompatibility1X_RedirectForumGroup",
                pattern: "boards/fg/{id}.aspx",
                defaults: new { controller = "BackwardCompatibility1X", action = "RedirectForumGroup" }
            );

            // Forums - forum
            endpointRouteBuilder.MapControllerRoute(
                name: "BackwardCompatibility1X_RedirectForum",
                pattern: "boards/f/{id}.aspx",
                defaults: new { controller = "BackwardCompatibility1X", action = "RedirectForum" }
            );

            // Forums - forum topic
            endpointRouteBuilder.MapControllerRoute(
                name: "BackwardCompatibility1X_RedirectForumTopic",
                pattern: "boards/t/{id}.aspx",
                defaults: new { controller = "BackwardCompatibility1X", action = "RedirectForumTopic" }
            );
        }

        public int Priority
        {
            get
            {
                // Register it after all other IRouteProvider are processed
                return -1000;
            }
        }
    }
}
