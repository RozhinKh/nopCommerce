using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Logging;
using Nop.Core.Infrastructure;
using Nop.Core.Plugins;

namespace Nop.Web.Framework.Mvc.Routes
{
    /// <summary>
    /// Route publisher for ASP.NET Core endpoint routing
    /// </summary>
    public class RoutePublisher : IRoutePublisher
    {
        protected readonly ITypeFinder _typeFinder;
        protected readonly ILogger<RoutePublisher> _logger;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="typeFinder">Type finder service</param>
        /// <param name="logger">Logger service</param>
        public RoutePublisher(ITypeFinder typeFinder, ILogger<RoutePublisher> logger)
        {
            this._typeFinder = typeFinder ?? throw new ArgumentNullException(nameof(typeFinder));
            this._logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        /// <summary>
        /// Find a plugin descriptor by some type which is located in its assembly
        /// </summary>
        /// <param name="providerType">Provider type</param>
        /// <returns>Plugin descriptor</returns>
        protected virtual PluginDescriptor FindPlugin(Type providerType)
        {
            if (providerType == null)
                throw new ArgumentNullException("providerType");

            foreach (var plugin in PluginManager.ReferencedPlugins)
            {
                if (plugin.ReferencedAssembly == null)
                    continue;

                if (plugin.ReferencedAssembly.FullName == providerType.Assembly.FullName)
                    return plugin;
            }

            return null;
        }

        /// <summary>
        /// Register routes using ASP.NET Core endpoint routing
        /// </summary>
        /// <param name="endpointRouteBuilder">The endpoint route builder</param>
        public virtual void RegisterRoutes(IEndpointRouteBuilder endpointRouteBuilder)
        {
            var routeProviderTypes = _typeFinder.FindClassesOfType<IRouteProvider>();
            var routeProviders = new List<IRouteProvider>();

            foreach (var providerType in routeProviderTypes)
            {
                // Ignore not installed plugins
                var plugin = FindPlugin(providerType);
                if (plugin != null && !plugin.Installed)
                {
                    _logger.LogDebug($"Skipping route provider {providerType.Name} from uninstalled plugin {plugin.FriendlyName}");
                    continue;
                }

                try
                {
                    var provider = Activator.CreateInstance(providerType) as IRouteProvider;
                    if (provider != null)
                    {
                        routeProviders.Add(provider);
                        _logger.LogDebug($"Registered route provider: {providerType.Name}");
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, $"Failed to instantiate route provider {providerType.Name}");
                }
            }

            // Register routes in priority order (descending)
            routeProviders = routeProviders.OrderByDescending(rp => rp.Priority).ToList();

            foreach (var routeProvider in routeProviders)
            {
                try
                {
                    _logger.LogInformation($"Registering routes from {routeProvider.GetType().Name} (Priority: {routeProvider.Priority})");
                    routeProvider.RegisterRoutes(endpointRouteBuilder);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, $"Error registering routes from {routeProvider.GetType().Name}");
                }
            }
        }
    }
}
