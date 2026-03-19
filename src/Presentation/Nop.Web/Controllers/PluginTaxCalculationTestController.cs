using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Nop.Core.Infrastructure;
using Nop.Services.Plugins;

namespace Nop.Web.Controllers
{
    /// <summary>
    /// Test controller for verifying tax plugin functionality
    /// </summary>
    [ApiExplorerSettings(IgnoreApi = true)]
    public class PluginTaxCalculationTestController : Controller
    {
        private readonly IPluginFinder _pluginFinder;

        public PluginTaxCalculationTestController(IPluginFinder pluginFinder)
        {
            _pluginFinder = pluginFinder;
        }

        /// <summary>
        /// Test 1: Verify tax plugin loads and is discoverable
        /// </summary>
        public IActionResult Index()
        {
            var result = new StringBuilder();
            result.AppendLine("=== TAX PLUGIN VERIFICATION TEST ===\n");
            result.AppendLine($"Timestamp: {DateTime.UtcNow:yyyy-MM-dd HH:mm:ss} UTC\n");

            try
            {
                // Expected tax plugins
                var expectedTaxPlugins = new[] { "Nop.Plugin.Tax.FixedOrByCountryStateZip" };

                result.AppendLine("=== EXPECTED TAX PLUGINS ===\n");
                foreach (var plugin in expectedTaxPlugins)
                {
                    result.AppendLine($"• {plugin}");
                }
                result.AppendLine();

                // Get all discovered tax plugins
                var allPlugins = _pluginFinder.GetPluginDescriptors().ToList();
                var taxPlugins = allPlugins
                    .Where(p => p.PluginDescriptor.SystemName.Contains("Tax"))
                    .ToList();

                result.AppendLine($"=== DISCOVERED TAX PLUGINS ===\n");
                result.AppendLine($"Found {taxPlugins.Count} tax plugins:\n");

                var discoveredNames = new List<string>();
                foreach (var plugin in taxPlugins)
                {
                    result.AppendLine($"✓ {plugin.PluginDescriptor.SystemName}");
                    result.AppendLine($"  Name: {plugin.PluginDescriptor.FriendlyName}");
                    result.AppendLine($"  Installed: {plugin.PluginDescriptor.Installed}");
                    result.AppendLine($"  Active: {plugin.PluginDescriptor.Active}");
                    result.AppendLine();
                    discoveredNames.Add(plugin.PluginDescriptor.SystemName);
                }

                result.AppendLine("=== VERIFICATION SUMMARY ===\n");
                var missingPlugins = expectedTaxPlugins.Where(p => !discoveredNames.Any(d => d == p)).ToList();
                
                if (missingPlugins.Count == 0)
                {
                    result.AppendLine("✓ All expected tax plugins are present");
                }
                else
                {
                    result.AppendLine($"⚠ Missing {missingPlugins.Count} expected tax plugins:");
                    foreach (var missing in missingPlugins)
                    {
                        result.AppendLine($"  ✗ {missing}");
                    }
                }

                result.AppendLine($"\nTotal Tax Plugins Found: {taxPlugins.Count}");
                result.AppendLine($"Expected Minimum: 1");

                if (taxPlugins.Count >= 1)
                {
                    result.AppendLine("✓ Tax plugin count met");
                }
            }
            catch (Exception ex)
            {
                result.AppendLine($"✗ Error during tax plugin verification: {ex.Message}");
                result.AppendLine($"Stack Trace: {ex.StackTrace}");
            }

            return Content(result.ToString(), "text/plain");
        }

        /// <summary>
        /// Test 2: Verify tax plugin service is available
        /// </summary>
        public IActionResult TestTaxServiceResolution()
        {
            var result = new StringBuilder();
            result.AppendLine("=== TAX PLUGIN SERVICE RESOLUTION TEST ===\n");

            try
            {
                var engine = EngineContext.Current;
                
                // Try to resolve the tax service
                var taxService = engine.Resolve<Nop.Plugin.Tax.FixedOrByCountryStateZip.Services.ICountryStateZipService>();
                
                if (taxService != null)
                {
                    result.AppendLine("✓ ICountryStateZipService resolved successfully");
                    result.AppendLine("✓ Tax plugin service is available");
                    result.AppendLine("✓ Tax calculation capability is ready\n");
                    result.AppendLine("The plugin can be used to calculate tax rates based on country/state/zip.");
                }
                else
                {
                    result.AppendLine("✗ ICountryStateZipService is null");
                }
            }
            catch (Exception ex)
            {
                result.AppendLine($"✗ Failed to resolve ICountryStateZipService: {ex.Message}");
            }

            return Content(result.ToString(), "text/plain");
        }

        /// <summary>
        /// Test 3: Verify tax plugin availability and configuration
        /// </summary>
        public IActionResult TestTaxPluginAvailability()
        {
            var result = new StringBuilder();
            result.AppendLine("=== TAX PLUGIN AVAILABILITY TEST ===\n");

            try
            {
                var allPlugins = _pluginFinder.GetPluginDescriptors().ToList();
                var taxPlugins = allPlugins
                    .Where(p => p.PluginDescriptor.SystemName.Contains("Tax"))
                    .ToList();

                result.AppendLine($"=== TAX PLUGIN STATUS ===\n");
                
                var availableCount = 0;
                var installedCount = 0;
                var activeCount = 0;

                foreach (var plugin in taxPlugins)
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

                if (availableCount >= 1)
                {
                    result.AppendLine("\n✓ Tax plugin is available");
                }
                else
                {
                    result.AppendLine("\n✗ Tax plugin not found");
                }
            }
            catch (Exception ex)
            {
                result.AppendLine($"✗ Error during availability test: {ex.Message}");
                result.AppendLine($"Stack Trace: {ex.StackTrace}");
            }

            return Content(result.ToString(), "text/plain");
        }
    }
}
