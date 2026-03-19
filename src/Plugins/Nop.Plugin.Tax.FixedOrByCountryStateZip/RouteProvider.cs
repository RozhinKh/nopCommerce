using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Nop.Web.Framework.Mvc.Routes;

namespace Nop.Plugin.Tax.FixedOrByCountryStateZip
{
    public partial class RouteProvider : IRouteProvider
    {
        public void RegisterRoutes(IEndpointRouteBuilder endpointRouteBuilder)
        {
            endpointRouteBuilder.MapControllerRoute(
                name: "Plugin.Tax.FixedOrByCountryStateZip.Configure",
                pattern: "Plugins/TaxFixedOrByCountryStateZip/Configure",
                defaults: new { controller = "TaxFixedOrByCountryStateZip", action = "Configure" }
            );
        }

        public int Priority
        {
            get { return 0; }
        }
    }
}
