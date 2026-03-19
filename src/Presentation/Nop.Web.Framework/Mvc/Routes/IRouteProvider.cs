using Microsoft.AspNetCore.Builder;

namespace Nop.Web.Framework.Mvc.Routes
{
    /// <summary>
    /// Interface for route providers that register routes with the ASP.NET Core endpoint system
    /// </summary>
    public interface IRouteProvider
    {
        /// <summary>
        /// Register routes using ASP.NET Core endpoint routing
        /// </summary>
        /// <param name="endpointRouteBuilder">The endpoint route builder</param>
        void RegisterRoutes(IEndpointRouteBuilder endpointRouteBuilder);

        /// <summary>
        /// Gets the priority for route registration (higher priority routes are registered first)
        /// </summary>
        int Priority { get; }
    }
}
