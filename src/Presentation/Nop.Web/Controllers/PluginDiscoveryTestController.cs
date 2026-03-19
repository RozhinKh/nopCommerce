using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Nop.Core.Infrastructure;
using Nop.Core.Infrastructure.DependencyManagement;
using Nop.Services.Plugins;

namespace Nop.Web.Controllers
{
    /// <summary>
    /// Test controller for verifying plugin discovery and loading
    /// </summary>
    [ApiExplorerSettings(IgnoreApi = true)]
    public class PluginDiscoveryTestController : Controller
    {
        private readonly IPluginFinder _pluginFinder;

        public PluginDiscoveryTestController(IPluginFinder pluginFinder)
        {
            _pluginFinder = pluginFinder;
        }

        /// <summary>
        /// Test 1: Verify all plugins are discovered and loaded
        /// </summary>
        public IActionResult Index()
        {
            var result = new StringBuilder();
            result.AppendLine("=== PLUGIN DISCOVERY TEST ===\n");
            result.AppendLine($"Timestamp: {DateTime.UtcNow:yyyy-MM-dd HH:mm:ss} UTC\n");

            try
            {
                var engine = EngineContext.Current;
                if (engine == null)
                {
                    result.AppendLine("✗ EngineContext.Current is null");
                    return Content(result.ToString(), "text/plain");
                }

                result.AppendLine("✓ EngineContext.Current available\n");

                // Get all loaded plugins
                var allPlugins = _pluginFinder.GetPluginDescriptors().ToList();
                
                result.AppendLine($"Total Plugins Discovered: {allPlugins.Count}");
                result.AppendLine($"Expected Minimum: 20\n");

                if (allPlugins.Count < 20)
                {
                    result.AppendLine($"⚠ WARNING: Only {allPlugins.Count} plugins found, expected at least 20\n");
                }
                else
                {
                    result.AppendLine("✓ All expected plugins discovered\n");
                }

                // List all plugins by category
                var paymentPlugins = allPlugins.Where(p => p.PluginDescriptor.SystemName.Contains("Payment")).ToList();
                var shippingPlugins = allPlugins.Where(p => p.PluginDescriptor.SystemName.Contains("Shipping")).ToList();
                var taxPlugins = allPlugins.Where(p => p.PluginDescriptor.SystemName.Contains("Tax")).ToList();
                var widgetPlugins = allPlugins.Where(p => p.PluginDescriptor.SystemName.Contains("Widget")).ToList();
                var discountPlugins = allPlugins.Where(p => p.PluginDescriptor.SystemName.Contains("Discount")).ToList();
                var exchangeRatePlugins = allPlugins.Where(p => p.PluginDescriptor.SystemName.Contains("Exchange")).ToList();
                var authPlugins = allPlugins.Where(p => p.PluginDescriptor.SystemName.Contains("Auth")).ToList();
                var pickupPlugins = allPlugins.Where(p => p.PluginDescriptor.SystemName.Contains("Pickup")).ToList();
                var feedPlugins = allPlugins.Where(p => p.PluginDescriptor.SystemName.Contains("Feed")).ToList();

                result.AppendLine("=== PLUGINS BY CATEGORY ===\n");

                result.AppendLine($"Payment Plugins ({paymentPlugins.Count}):");
                foreach (var plugin in paymentPlugins)
                {
                    result.AppendLine($"  ✓ {plugin.PluginDescriptor.SystemName} - {plugin.PluginDescriptor.FriendlyName}");
                }
                result.AppendLine();

                result.AppendLine($"Shipping Plugins ({shippingPlugins.Count}):");
                foreach (var plugin in shippingPlugins)
                {
                    result.AppendLine($"  ✓ {plugin.PluginDescriptor.SystemName} - {plugin.PluginDescriptor.FriendlyName}");
                }
                result.AppendLine();

                result.AppendLine($"Tax Plugins ({taxPlugins.Count}):");
                foreach (var plugin in taxPlugins)
                {
                    result.AppendLine($"  ✓ {plugin.PluginDescriptor.SystemName} - {plugin.PluginDescriptor.FriendlyName}");
                }
                result.AppendLine();

                result.AppendLine($"Widget Plugins ({widgetPlugins.Count}):");
                foreach (var plugin in widgetPlugins)
                {
                    result.AppendLine($"  ✓ {plugin.PluginDescriptor.SystemName} - {plugin.PluginDescriptor.FriendlyName}");
                }
                result.AppendLine();

                result.AppendLine($"Discount Rule Plugins ({discountPlugins.Count}):");
                foreach (var plugin in discountPlugins)
                {
                    result.AppendLine($"  ✓ {plugin.PluginDescriptor.SystemName} - {plugin.PluginDescriptor.FriendlyName}");
                }
                result.AppendLine();

                result.AppendLine($"Exchange Rate Plugins ({exchangeRatePlugins.Count}):");
                foreach (var plugin in exchangeRatePlugins)
                {
                    result.AppendLine($"  ✓ {plugin.PluginDescriptor.SystemName} - {plugin.PluginDescriptor.FriendlyName}");
                }
                result.AppendLine();

                result.AppendLine($"External Auth Plugins ({authPlugins.Count}):");
                foreach (var plugin in authPlugins)
                {
                    result.AppendLine($"  ✓ {plugin.PluginDescriptor.SystemName} - {plugin.PluginDescriptor.FriendlyName}");
                }
                result.AppendLine();

                result.AppendLine($"Pickup Plugins ({pickupPlugins.Count}):");
                foreach (var plugin in pickupPlugins)
                {
                    result.AppendLine($"  ✓ {plugin.PluginDescriptor.SystemName} - {plugin.PluginDescriptor.FriendlyName}");
                }
                result.AppendLine();

                result.AppendLine($"Feed Plugins ({feedPlugins.Count}):");
                foreach (var plugin in feedPlugins)
                {
                    result.AppendLine($"  ✓ {plugin.PluginDescriptor.SystemName} - {plugin.PluginDescriptor.FriendlyName}");
                }
                result.AppendLine();

                result.AppendLine("=== ALL PLUGINS LIST ===\n");
                foreach (var plugin in allPlugins.OrderBy(p => p.PluginDescriptor.SystemName))
                {
                    result.AppendLine($"✓ {plugin.PluginDescriptor.SystemName}");
                }
            }
            catch (Exception ex)
            {
                result.AppendLine($"✗ Error during plugin discovery: {ex.Message}");
                result.AppendLine($"Stack Trace: {ex.StackTrace}");
            }

            return Content(result.ToString(), "text/plain");
        }

        /// <summary>
        /// Test 2: Verify IDependencyRegistrar implementations are discovered
        /// </summary>
        public IActionResult TestDependencyRegistrars()
        {
            var result = new StringBuilder();
            result.AppendLine("=== DEPENDENCY REGISTRAR DISCOVERY TEST ===\n");

            try
            {
                var typeFinder = EngineContext.Current.Resolve<ITypeFinder>();
                
                // Find all IDependencyRegistrar implementations
                var registrarTypes = typeFinder.FindClassesOfType<IDependencyRegistrar>();
                var registrars = new List<IDependencyRegistrar>();

                foreach (var registrarType in registrarTypes)
                {
                    try
                    {
                        registrars.Add((IDependencyRegistrar)Activator.CreateInstance(registrarType));
                    }
                    catch (Exception ex)
                    {
                        result.AppendLine($"✗ Failed to instantiate {registrarType.Name}: {ex.Message}");
                    }
                }

                // Sort by order
                registrars = registrars.OrderBy(r => r.Order).ToList();

                result.AppendLine($"Found {registrars.Count} IDependencyRegistrar implementations\n");

                if (registrars.Count < 6)
                {
                    result.AppendLine($"⚠ WARNING: Expected at least 6 registrars, found {registrars.Count}\n");
                }

                foreach (var registrar in registrars)
                {
                    result.AppendLine($"✓ {registrar.GetType().FullName}");
                    result.AppendLine($"  Order: {registrar.Order}");
                    result.AppendLine();
                }

                result.AppendLine("=== Expected Registrars ===");
                result.AppendLine("✓ Nop.Plugin.Tax.FixedOrByCountryStateZip.Infrastructure.DependencyRegistrar (Order 1)");
                result.AppendLine("✓ Nop.Plugin.ExternalAuth.Facebook.DependencyRegistrar (Order 1)");
                result.AppendLine("✓ Nop.Plugin.Shipping.FixedOrByWeight.DependencyRegistrar (Order 1)");
                result.AppendLine("✓ Nop.Plugin.Pickup.PickupInStore.Infrastructure.DependencyRegistrar (Order 1)");
                result.AppendLine("✓ Nop.Plugin.Feed.GoogleShopping.DependencyRegistrar (Order 1)");
                result.AppendLine("✓ Nop.Plugin.Widgets.NivoSlider.Infrastructure.DependencyRegistrar (Order 2)");
            }
            catch (Exception ex)
            {
                result.AppendLine($"✗ Error discovering registrars: {ex.Message}");
                result.AppendLine($"Stack Trace: {ex.StackTrace}");
            }

            return Content(result.ToString(), "text/plain");
        }

        /// <summary>
        /// Test 3: Verify plugin services can be resolved from the DI container
        /// </summary>
        public IActionResult TestServiceResolution()
        {
            var result = new StringBuilder();
            result.AppendLine("=== PLUGIN SERVICE RESOLUTION TEST ===\n");
            result.AppendLine($"Timestamp: {DateTime.UtcNow:yyyy-MM-dd HH:mm:ss} UTC\n");

            var engine = EngineContext.Current;
            var successCount = 0;
            var failureCount = 0;

            // Test each plugin's key service
            var testServices = new Dictionary<string, Type>
            {
                { "IShippingByWeightService (Shipping.FixedOrByWeight)", typeof(Nop.Plugin.Shipping.FixedOrByWeight.Services.IShippingByWeightService) },
                { "ICountryStateZipService (Tax.FixedOrByCountryStateZip)", typeof(Nop.Plugin.Tax.FixedOrByCountryStateZip.Services.ICountryStateZipService) },
                { "IGoogleService (Feed.GoogleShopping)", typeof(Nop.Plugin.Feed.GoogleShopping.Services.IGoogleService) },
                { "IStorePickupPointService (Pickup.PickupInStore)", typeof(Nop.Plugin.Pickup.PickupInStore.Services.IStorePickupPointService) },
                { "IOAuthProviderFacebookAuthorizer (ExternalAuth.Facebook)", typeof(Nop.Plugin.ExternalAuth.Facebook.Core.IOAuthProviderFacebookAuthorizer) },
            };

            foreach (var service in testServices)
            {
                try
                {
                    var resolved = engine.Resolve(service.Value);
                    result.AppendLine($"✓ {service.Key}: Resolved successfully");
                    successCount++;
                }
                catch (Exception ex)
                {
                    result.AppendLine($"✗ {service.Key}: FAILED");
                    result.AppendLine($"  Error: {ex.Message}\n");
                    failureCount++;
                }
            }

            result.AppendLine($"\n=== SUMMARY ===");
            result.AppendLine($"Successfully Resolved: {successCount}/{testServices.Count}");
            result.AppendLine($"Failed: {failureCount}/{testServices.Count}");

            if (failureCount > 0)
            {
                result.AppendLine("\n⚠ Some services failed to resolve. Check plugin dependency registrars.");
            }
            else
            {
                result.AppendLine("\n✓ All plugin services resolved successfully!");
            }

            return Content(result.ToString(), "text/plain");
        }

        /// <summary>
        /// Test 4: Verify plugin DbContexts are registered
        /// </summary>
        public IActionResult TestPluginDbContexts()
        {
            var result = new StringBuilder();
            result.AppendLine("=== PLUGIN DBCONTEXT RESOLUTION TEST ===\n");

            var engine = EngineContext.Current;
            var successCount = 0;
            var failureCount = 0;

            var dbContexts = new Dictionary<string, Type>
            {
                { "ShippingByWeightObjectContext", typeof(Nop.Plugin.Shipping.FixedOrByWeight.Data.ShippingByWeightObjectContext) },
                { "CountryStateZipObjectContext", typeof(Nop.Plugin.Tax.FixedOrByCountryStateZip.Data.CountryStateZipObjectContext) },
                { "GoogleProductObjectContext", typeof(Nop.Plugin.Feed.GoogleShopping.Data.GoogleProductObjectContext) },
                { "StorePickupPointObjectContext", typeof(Nop.Plugin.Pickup.PickupInStore.Data.StorePickupPointObjectContext) },
            };

            foreach (var context in dbContexts)
            {
                try
                {
                    var resolved = engine.Resolve(context.Value);
                    result.AppendLine($"✓ {context.Key}: Resolved successfully");
                    successCount++;
                }
                catch (Exception ex)
                {
                    result.AppendLine($"✗ {context.Key}: FAILED - {ex.Message}");
                    failureCount++;
                }
            }

            result.AppendLine($"\n=== SUMMARY ===");
            result.AppendLine($"Successfully Resolved: {successCount}/{dbContexts.Count}");
            result.AppendLine($"Failed: {failureCount}/{dbContexts.Count}");

            if (failureCount > 0)
            {
                result.AppendLine("\n⚠ Some DbContexts failed to resolve.");
            }
            else
            {
                result.AppendLine("\n✓ All plugin DbContexts resolved successfully!");
            }

            return Content(result.ToString(), "text/plain");
        }

        /// <summary>
        /// Test 5: Verify plugin repositories are registered
        /// </summary>
        public IActionResult TestPluginRepositories()
        {
            var result = new StringBuilder();
            result.AppendLine("=== PLUGIN REPOSITORY RESOLUTION TEST ===\n");

            var engine = EngineContext.Current;
            var successCount = 0;
            var failureCount = 0;

            result.AppendLine("Testing IRepository<T> registrations for plugin entities:\n");

            var repositoryTests = new List<(string name, Type entityType)>
            {
                ("IRepository<ShippingByWeightRecord>", typeof(Nop.Core.Data.IRepository<Nop.Plugin.Shipping.FixedOrByWeight.Domain.ShippingByWeightRecord>)),
                ("IRepository<TaxRate>", typeof(Nop.Core.Data.IRepository<Nop.Plugin.Tax.FixedOrByCountryStateZip.Domain.TaxRate>)),
                ("IRepository<GoogleProductRecord>", typeof(Nop.Core.Data.IRepository<Nop.Plugin.Feed.GoogleShopping.Domain.GoogleProductRecord>)),
                ("IRepository<StorePickupPoint>", typeof(Nop.Core.Data.IRepository<Nop.Plugin.Pickup.PickupInStore.Domain.StorePickupPoint>)),
            };

            foreach (var test in repositoryTests)
            {
                try
                {
                    var resolved = engine.Resolve(test.entityType);
                    result.AppendLine($"✓ {test.name}: Resolved successfully");
                    successCount++;
                }
                catch (Exception ex)
                {
                    result.AppendLine($"✗ {test.name}: FAILED - {ex.Message}");
                    failureCount++;
                }
            }

            result.AppendLine($"\n=== SUMMARY ===");
            result.AppendLine($"Successfully Resolved: {successCount}/{repositoryTests.Count}");
            result.AppendLine($"Failed: {failureCount}/{repositoryTests.Count}");

            if (failureCount > 0)
            {
                result.AppendLine("\n⚠ Some repositories failed to resolve.");
            }
            else
            {
                result.AppendLine("\n✓ All plugin repositories resolved successfully!");
            }

            return Content(result.ToString(), "text/plain");
        }

        /// <summary>
        /// Test 6: Verify plugin controllers are registered
        /// </summary>
        public IActionResult TestPluginControllers()
        {
            var result = new StringBuilder();
            result.AppendLine("=== PLUGIN CONTROLLER RESOLUTION TEST ===\n");

            var engine = EngineContext.Current;
            var successCount = 0;
            var failureCount = 0;

            var controllerTests = new Dictionary<string, Type>
            {
                { "WidgetsNivoSliderController", typeof(Nop.Plugin.Widgets.NivoSlider.Controllers.WidgetsNivoSliderController) },
            };

            foreach (var controller in controllerTests)
            {
                try
                {
                    var resolved = engine.Resolve(controller.Value);
                    result.AppendLine($"✓ {controller.Key}: Resolved successfully");
                    successCount++;
                }
                catch (Exception ex)
                {
                    result.AppendLine($"✗ {controller.Key}: FAILED - {ex.Message}");
                    failureCount++;
                }
            }

            result.AppendLine($"\n=== SUMMARY ===");
            result.AppendLine($"Successfully Resolved: {successCount}/{controllerTests.Count}");
            result.AppendLine($"Failed: {failureCount}/{controllerTests.Count}");

            if (failureCount > 0)
            {
                result.AppendLine("\n⚠ Some controllers failed to resolve.");
            }
            else
            {
                result.AppendLine("\n✓ All plugin controllers resolved successfully!");
            }

            return Content(result.ToString(), "text/plain");
        }
    }
}
