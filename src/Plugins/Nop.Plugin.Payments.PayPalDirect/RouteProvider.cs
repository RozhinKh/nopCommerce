using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Nop.Web.Framework.Mvc.Routes;

namespace Nop.Plugin.Payments.PayPalDirect
{
    public partial class RouteProvider : IRouteProvider
    {
        public void RegisterRoutes(IEndpointRouteBuilder endpointRouteBuilder)
        {
            endpointRouteBuilder.MapControllerRoute(
                name: "Plugin.Payments.PayPalDirect.ConfirmOrder",
                pattern: "Plugins/PaymentPayPalDirect/ConfirmOrder",
                defaults: new { controller = "PaymentPayPalDirect", action = "ConfirmOrder" }
            );
        }

        public int Priority
        {
            get { return 0; }
        }
    }
}
