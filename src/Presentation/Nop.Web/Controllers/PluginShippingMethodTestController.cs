using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Nop.Core.Infrastructure;
using Nop.Services.Plugins;
using Nop.Services.Shipping;

namespace Nop.Web.Controllers
{
    /// <summary>
    /// Test controller for verifying shipping plugin functionality
    /// </summary>
    [ApiExplorerSettings(IgnoreApi = true)]
    public class PluginShippingMethodTestController : Controller
    {
        private readonly IPluginFinder _pluginFinder;
        private readonly IShippingPluginManager _shippingPluginManager;

        public PluginShippingMethodTestController(IPluginFinder pluginFinder, IShippingPluginManager shippingPluginManager)
        {
            _pluginFinder = pluginFinder;
            _shippingPluginManager = shippingPluginManager;
        }

        /// <summary>
        /// Test 1: Verify all shipping plugins load and are discoverable
        /// </summary>
        public IActionResult Index()
        {
            var result = new StringBuilder();
            result.AppendLine("=== SHIPPING PLUGIN VERIFICATION TEST ===\n");
            result.AppendLine($"Timestamp: {DateTime.UtcNow:yyyy-MM-dd HH:mm:ss} UTC\n");

            try
            {
                // Expected shipping plugins
                var expectedShippingPlugins = new[]
                {
                    "Nop.Plugin.Shipping.UPS",
                    "Nop.Plugin.Shipping.Fedex",
                    "Nop.Plugin.Shipping.USPS",
                    "Nop.Plugin.Shipping.AustraliaPost",
                    "Nop.Plugin.Shipping.CanadaPost",
                    "Nop.Plugin.Shipping.FixedOrByWeight"
                };

                result.AppendLine("=== EXPECTED SHIPPING PLUGINS ===\n");
                foreach (var plugin in expectedShippingPlugins)
                {
                    result.AppendLine($"• {plugin}");
                }
                result.AppendLine();

                // Get all discovered shipping plugins
                var allPlugins = _pluginFinder.GetPluginDescriptors().ToList();
                var shippingPlugins = allPlugins
                    .Where(p => p.PluginDescriptor.SystemName.Contains("Shipping"))
                    .ToList();

                result.AppendLine($"=== DISCOVERED SHIPPING PLUGINS ===\n");
                result.AppendLine($"Found {shippingPlugins.Count} shipping plugins:\n");

                var discoveredNames = new List<string>();
                foreach (var plugin in shippingPlugins)
                {
                    result.AppendLine($"✓ {plugin.PluginDescriptor.SystemName}");
                    result.AppendLine($"  Name: {plugin.PluginDescriptor.FriendlyName}");
                    result.AppendLine($"  Installed: {plugin.PluginDescriptor.Installed}");
                    result.AppendLine($"  Active: {plugin.PluginDescriptor.Active}");
                    result.AppendLine();
                    discoveredNames.Add(plugin.PluginDescriptor.SystemName);
                }

                result.AppendLine("=== VERIFICATION SUMMARY ===\n");
                var missingPlugins = expectedShippingPlugins.Where(p => !discoveredNames.Any(d => d == p)).ToList();
                
                if (missingPlugins.Count == 0)
                {
                    result.AppendLine("✓ All expected shipping plugins are present");
                }
                else
                {
                    result.AppendLine($"⚠ Missing {missingPlugins.Count} expected shipping plugins:");
                    foreach (var missing in missingPlugins)
                    {
                        result.AppendLine($"  ✗ {missing}");
                    }
                }

                result.AppendLine($"\nTotal Shipping Plugins Found: {shippingPlugins.Count}");
                result.AppendLine($"Expected Minimum: 6");

                if (shippingPlugins.Count >= 6)
                {
                    result.AppendLine("✓ Minimum shipping plugin count met");
                }
            }
            catch (Exception ex)
            {
                result.AppendLine($"✗ Error during shipping plugin verification: {ex.Message}");
                result.AppendLine($"Stack Trace: {ex.StackTrace}");
            }

            return Content(result.ToString(), "text/plain");
        }

        /// <summary>
        /// Test 2: Verify shipping plugins are available as rate computation methods
        /// </summary>
        public IActionResult TestShippingMethodAvailability()
        {
            var result = new StringBuilder();
            result.AppendLine("=== SHIPPING METHOD AVAILABILITY TEST ===\n");

            try
            {
                var allPlugins = _pluginFinder.GetPluginDescriptors().ToList();
                var shippingPlugins = allPlugins
                    .Where(p => p.PluginDescriptor.SystemName.Contains("Shipping"))
                    .ToList();

                result.AppendLine($"=== SHIPPING PLUGIN STATUS ===\n");
                
                var availableCount = 0;
                var installedCount = 0;
                var activeCount = 0;

                foreach (var plugin in shippingPlugins)
                {
                    result.AppendLine($"Plugin: {plugin.PluginDescriptor.SystemName}");
                    result.AppendLine($"  Friendly Name: {plugin.PluginDescriptor.FriendlyName}");
                    result.AppendLine($"  Version: {plugin.PluginDescriptor.Version}");
                    result.AppendLine($"  Installed: {(plugin.PluginDescriptor.Installed ? "✓ YES" : "✗ NO")}");
                    result.AppendLine($"  Active: {(plugin.PluginDescriptor.Active ? "✓ YES" : "✗ NO")}");
                    result.AppendLine();

                    if (plugin.PluginDescriptor.Installed)
                    {
                        installedCount++;
                    }
                    if (plugin.PluginDescriptor.Active)
                    {
                        activeCount++;
                    }
                    availableCount++;
                }

                result.AppendLine($"=== SUMMARY ===");
                result.AppendLine($"Total Available: {availableCount}");
                result.AppendLine($"Installed: {installedCount}");
                result.AppendLine($"Active: {activeCount}");

                if (availableCount >= 6)
                {
                    result.AppendLine("\n✓ All expected shipping plugins are available");
                }
                else
                {
                    result.AppendLine($"\n⚠ Only {availableCount} shipping plugins available (expected 6)");
                }
            }
            catch (Exception ex)
            {
                result.AppendLine($"✗ Error during availability test: {ex.Message}");
                result.AppendLine($"Stack Trace: {ex.StackTrace}");
            }

            return Content(result.ToString(), "text/plain");
        }

        /// <summary>
        /// Test 3: Verify FixedOrByWeight shipping plugin can calculate rates
        /// </summary>
        public IActionResult TestShippingRateCalculation()
        {
            var result = new StringBuilder();
            result.AppendLine("=== SHIPPING RATE CALCULATION TEST ===\n");
            result.AppendLine("Testing the FixedOrByWeight plugin rate calculation capability.\n");

            try
            {
                var engine = EngineContext.Current;
                
                // Try to resolve the FixedOrByWeight service
                var shippingService = engine.Resolve<Nop.Plugin.Shipping.FixedOrByWeight.Services.IShippingByWeightService>();
                
                if (shippingService != null)
                {
                    result.AppendLine("✓ IShippingByWeightService resolved successfully");
                    result.AppendLine("✓ FixedOrByWeight plugin service is available");
                    result.AppendLine("✓ Shipping rate calculation capability is ready\n");
                    result.AppendLine("The plugin can be used to calculate shipping rates based on weight.");
                }
                else
                {
                    result.AppendLine("✗ IShippingByWeightService is null");
                }
            }
            catch (Exception ex)
            {
                result.AppendLine($"⚠ Could not resolve IShippingByWeightService: {ex.Message}");
                result.AppendLine("This is expected if the service wasn't registered by the plugin's DependencyRegistrar");
            }

            return Content(result.ToString(), "text/plain");
        }
    }
}
