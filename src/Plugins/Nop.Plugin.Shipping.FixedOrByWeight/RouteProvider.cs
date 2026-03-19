using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Nop.Web.Framework.Mvc.Routes;

namespace Nop.Plugin.Shipping.FixedOrByWeight
{
    public partial class RouteProvider : IRouteProvider
    {
        public void RegisterRoutes(IEndpointRouteBuilder endpointRouteBuilder)
        {
            endpointRouteBuilder.MapControllerRoute(
                name: "Plugin.Shipping.FixedOrByWeight.Configure",
                pattern: "Plugins/ShippingFixedOrByWeight/Configure",
                defaults: new { controller = "ShippingFixedOrByWeight", action = "Configure" }
            );
        }

        public int Priority
        {
            get { return 0; }
        }
    }
}
