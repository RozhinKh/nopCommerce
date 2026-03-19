using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Nop.Core.Configuration;
using Nop.Core.Infrastructure;
using Nop.Web.Framework.Mvc.Routes;

namespace Nop.Web.Infrastructure
{
    /// <summary>
    /// Routes used for backward compatibility with 2.x versions of nopCommerce
    /// Converted to ASP.NET Core endpoint routing
    /// </summary>
    public partial class BackwardCompatibility2XRouteProvider : IRouteProvider
    {
        public void RegisterRoutes(IEndpointRouteBuilder endpointRouteBuilder)
        {
            var config = EngineContext.Current.Resolve<NopConfig>();
            if (!config.SupportPreviousNopcommerceVersions)
                return;

            // Products
            endpointRouteBuilder.MapControllerRoute(
                name: "BackwardCompatibility2X_RedirectProductById",
                pattern: "p/{productId}/{SeName?}",
                defaults: new { controller = "BackwardCompatibility2X", action = "RedirectProductById", SeName = (string)null }
            );

            // Categories
            endpointRouteBuilder.MapControllerRoute(
                name: "BackwardCompatibility2X_RedirectCategoryById",
                pattern: "c/{categoryId}/{SeName?}",
                defaults: new { controller = "BackwardCompatibility2X", action = "RedirectCategoryById", SeName = (string)null }
            );

            // Manufacturers
            endpointRouteBuilder.MapControllerRoute(
                name: "BackwardCompatibility2X_RedirectManufacturerById",
                pattern: "m/{manufacturerId}/{SeName?}",
                defaults: new { controller = "BackwardCompatibility2X", action = "RedirectManufacturerById", SeName = (string)null }
            );

            // News
            endpointRouteBuilder.MapControllerRoute(
                name: "BackwardCompatibility2X_RedirectNewsItemById",
                pattern: "news/{newsItemId}/{SeName?}",
                defaults: new { controller = "BackwardCompatibility2X", action = "RedirectNewsItemById", SeName = (string)null }
            );

            // Blog
            endpointRouteBuilder.MapControllerRoute(
                name: "BackwardCompatibility2X_RedirectBlogPostById",
                pattern: "blog/{blogPostId}/{SeName?}",
                defaults: new { controller = "BackwardCompatibility2X", action = "RedirectBlogPostById", SeName = (string)null }
            );

            // Topic
            endpointRouteBuilder.MapControllerRoute(
                name: "BackwardCompatibility2X_RedirectTopicBySystemName",
                pattern: "t/{SystemName}",
                defaults: new { controller = "BackwardCompatibility2X", action = "RedirectTopicBySystemName" }
            );

            // Vendors
            endpointRouteBuilder.MapControllerRoute(
                name: "BackwardCompatibility2X_RedirectVendorById",
                pattern: "vendor/{vendorId}/{SeName?}",
                defaults: new { controller = "BackwardCompatibility2X", action = "RedirectVendorById", SeName = (string)null }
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
