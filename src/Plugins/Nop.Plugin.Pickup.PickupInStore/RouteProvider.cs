using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Nop.Web.Framework.Mvc.Routes;

namespace Nop.Plugin.Pickup.PickupInStore
{
    public partial class RouteProvider : IRouteProvider
    {
        public void RegisterRoutes(IEndpointRouteBuilder endpointRouteBuilder)
        {
            endpointRouteBuilder.MapControllerRoute(
                name: "Plugin.Pickup.PickupInStore.Configure",
                pattern: "Plugins/PickupPickupInStore/Configure",
                defaults: new { controller = "PickupPickupInStore", action = "Configure" }
            );

            endpointRouteBuilder.MapControllerRoute(
                name: "Plugin.Pickup.PickupInStore.StoreList",
                pattern: "Plugins/PickupPickupInStore/StoreList",
                defaults: new { controller = "PickupPickupInStore", action = "StoreList" }
            );
        }

        public int Priority
        {
            get { return 0; }
        }
    }
}
