using Microsoft.AspNetCore.Builder;

namespace Nop.Web.Framework.Mvc.Routes
{
    /// <summary>
    /// Route publisher for ASP.NET Core endpoint routing
    /// </summary>
    public interface IRoutePublisher
    {
        /// <summary>
        /// Register routes using ASP.NET Core endpoint routing
        /// </summary>
        /// <param name="endpointRouteBuilder">The endpoint route builder</param>
        void RegisterRoutes(IEndpointRouteBuilder endpointRouteBuilder);
    }
}
