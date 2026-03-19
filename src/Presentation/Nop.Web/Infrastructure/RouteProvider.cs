using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Nop.Web.Framework.Mvc.Routes;

namespace Nop.Web.Infrastructure
{
    /// <summary>
    /// Represents the route provider for the public store
    /// Converted to ASP.NET Core endpoint routing
    /// </summary>
    public partial class RouteProvider : IRouteProvider
    {
        public void RegisterRoutes(IEndpointRouteBuilder endpointRouteBuilder)
        {
            // Register default public store routes
            // Note: Localized routes are handled separately via MapLocalizedRoutes extensions
            // and are registered here using basic MapControllerRoute calls
            
            // Home page
            endpointRouteBuilder.MapControllerRoute(
                name: "HomePage",
                pattern: "",
                defaults: new { controller = "Home", action = "Index" }
            );

            // Login
            endpointRouteBuilder.MapControllerRoute(
                name: "Login",
                pattern: "login/",
                defaults: new { controller = "Customer", action = "Login" }
            );

            // Register
            endpointRouteBuilder.MapControllerRoute(
                name: "Register",
                pattern: "register/",
                defaults: new { controller = "Customer", action = "Register" }
            );

            // Logout
            endpointRouteBuilder.MapControllerRoute(
                name: "Logout",
                pattern: "logout/",
                defaults: new { controller = "Customer", action = "Logout" }
            );

            // Shopping Cart
            endpointRouteBuilder.MapControllerRoute(
                name: "ShoppingCart",
                pattern: "cart/",
                defaults: new { controller = "ShoppingCart", action = "Cart" }
            );

            // Contact Us
            endpointRouteBuilder.MapControllerRoute(
                name: "ContactUs",
                pattern: "contactus",
                defaults: new { controller = "Common", action = "ContactUs" }
            );

            // Sitemap
            endpointRouteBuilder.MapControllerRoute(
                name: "Sitemap",
                pattern: "sitemap",
                defaults: new { controller = "Common", action = "Sitemap" }
            );

            // Product Search
            endpointRouteBuilder.MapControllerRoute(
                name: "ProductSearch",
                pattern: "search/",
                defaults: new { controller = "Catalog", action = "Search" }
            );

            // Blog
            endpointRouteBuilder.MapControllerRoute(
                name: "Blog",
                pattern: "blog",
                defaults: new { controller = "Blog", action = "List" }
            );

            // News
            endpointRouteBuilder.MapControllerRoute(
                name: "NewsArchive",
                pattern: "news",
                defaults: new { controller = "News", action = "List" }
            );

            // Forums
            endpointRouteBuilder.MapControllerRoute(
                name: "Boards",
                pattern: "boards",
                defaults: new { controller = "Boards", action = "Index" }
            );

            // Manufacturers
            endpointRouteBuilder.MapControllerRoute(
                name: "ManufacturerList",
                pattern: "manufacturer/all/",
                defaults: new { controller = "Catalog", action = "ManufacturerAll" }
            );

            // Vendors
            endpointRouteBuilder.MapControllerRoute(
                name: "VendorList",
                pattern: "vendor/all/",
                defaults: new { controller = "Catalog", action = "VendorAll" }
            );

            // Checkout
            endpointRouteBuilder.MapControllerRoute(
                name: "Checkout",
                pattern: "checkout/",
                defaults: new { controller = "Checkout", action = "Index" }
            );

            // Generic product URL with SE name
            endpointRouteBuilder.MapControllerRoute(
                name: "Product",
                pattern: "p/{productid}/{SeName?}",
                defaults: new { controller = "Product", action = "ProductDetails", SeName = (string)null }
            );

            // Generic category URL with SE name
            endpointRouteBuilder.MapControllerRoute(
                name: "Category",
                pattern: "c/{categoryid}/{SeName?}",
                defaults: new { controller = "Catalog", action = "Category", SeName = (string)null }
            );

            // Generic manufacturer URL with SE name
            endpointRouteBuilder.MapControllerRoute(
                name: "Manufacturer",
                pattern: "m/{manufacturerid}/{SeName?}",
                defaults: new { controller = "Catalog", action = "Manufacturer", SeName = (string)null }
            );
        }

        public int Priority
        {
            get { return 0; }
        }
    }
}
