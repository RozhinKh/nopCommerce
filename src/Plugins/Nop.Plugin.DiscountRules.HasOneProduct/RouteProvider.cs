using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Nop.Web.Framework.Mvc.Routes;

namespace Nop.Plugin.DiscountRules.HasOneProduct
{
    public partial class RouteProvider : IRouteProvider
    {
        public void RegisterRoutes(IEndpointRouteBuilder endpointRouteBuilder)
        {
            endpointRouteBuilder.MapControllerRoute(
                name: "Plugin.DiscountRules.HasOneProduct.Configure",
                pattern: "Plugins/DiscountRulesHasOneProduct/Configure",
                defaults: new { controller = "DiscountRulesHasOneProduct", action = "Configure" }
            );
        }

        public int Priority
        {
            get { return 0; }
        }
    }
}
