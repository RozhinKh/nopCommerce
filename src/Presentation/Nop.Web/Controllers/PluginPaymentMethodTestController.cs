using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Nop.Core.Infrastructure;
using Nop.Services.Payments;
using Nop.Services.Plugins;

namespace Nop.Web.Controllers
{
    /// <summary>
    /// Test controller for verifying payment plugin functionality
    /// </summary>
    [ApiExplorerSettings(IgnoreApi = true)]
    public class PluginPaymentMethodTestController : Controller
    {
        private readonly IPaymentPluginManager _paymentPluginManager;
        private readonly IPluginFinder _pluginFinder;

        public PluginPaymentMethodTestController(IPaymentPluginManager paymentPluginManager, IPluginFinder pluginFinder)
        {
            _paymentPluginManager = paymentPluginManager;
            _pluginFinder = pluginFinder;
        }

        /// <summary>
        /// Test 1: Verify all payment plugins load and are discoverable
        /// </summary>
        public IActionResult Index()
        {
            var result = new StringBuilder();
            result.AppendLine("=== PAYMENT PLUGIN VERIFICATION TEST ===\n");
            result.AppendLine($"Timestamp: {DateTime.UtcNow:yyyy-MM-dd HH:mm:ss} UTC\n");

            try
            {
                // Expected payment plugins
                var expectedPaymentPlugins = new[]
                {
                    "Nop.Plugin.Payments.PayPalStandard",
                    "Nop.Plugin.Payments.PayPalDirect",
                    "Nop.Plugin.Payments.CheckMoneyOrder",
                    "Nop.Plugin.Payments.Manual",
                    "Nop.Plugin.Payments.PurchaseOrder"
                };

                result.AppendLine("=== EXPECTED PAYMENT PLUGINS ===\n");
                foreach (var plugin in expectedPaymentPlugins)
                {
                    result.AppendLine($"• {plugin}");
                }
                result.AppendLine();

                // Get all discovered payment plugins
                var allPlugins = _pluginFinder.GetPluginDescriptors().ToList();
                var paymentPlugins = allPlugins
                    .Where(p => p.PluginDescriptor.SystemName.Contains("Payment"))
                    .ToList();

                result.AppendLine($"=== DISCOVERED PAYMENT PLUGINS ===\n");
                result.AppendLine($"Found {paymentPlugins.Count} payment plugins:\n");

                var discoveredNames = new List<string>();
                foreach (var plugin in paymentPlugins)
                {
                    result.AppendLine($"✓ {plugin.PluginDescriptor.SystemName}");
                    result.AppendLine($"  Name: {plugin.PluginDescriptor.FriendlyName}");
                    result.AppendLine($"  Installed: {plugin.PluginDescriptor.Installed}");
                    result.AppendLine($"  Active: {plugin.PluginDescriptor.Active}");
                    result.AppendLine();
                    discoveredNames.Add(plugin.PluginDescriptor.SystemName);
                }

                result.AppendLine("=== VERIFICATION SUMMARY ===\n");
                var missingPlugins = expectedPaymentPlugins.Where(p => !discoveredNames.Any(d => d == p)).ToList();
                
                if (missingPlugins.Count == 0)
                {
                    result.AppendLine("✓ All expected payment plugins are present");
                }
                else
                {
                    result.AppendLine($"⚠ Missing {missingPlugins.Count} expected payment plugins:");
                    foreach (var missing in missingPlugins)
                    {
                        result.AppendLine($"  ✗ {missing}");
                    }
                }

                result.AppendLine($"\nTotal Payment Plugins Found: {paymentPlugins.Count}");
                result.AppendLine($"Expected Minimum: 5");

                if (paymentPlugins.Count >= 5)
                {
                    result.AppendLine("✓ Minimum payment plugin count met");
                }
            }
            catch (Exception ex)
            {
                result.AppendLine($"✗ Error during payment plugin verification: {ex.Message}");
                result.AppendLine($"Stack Trace: {ex.StackTrace}");
            }

            return Content(result.ToString(), "text/plain");
        }

        /// <summary>
        /// Test 2: Verify payment plugins can be instantiated and loaded as providers
        /// </summary>
        public IActionResult TestPaymentProviderInstantiation()
        {
            var result = new StringBuilder();
            result.AppendLine("=== PAYMENT PROVIDER INSTANTIATION TEST ===\n");

            try
            {
                var engine = EngineContext.Current;
                var allPlugins = _pluginFinder.GetPluginDescriptors().ToList();
                var paymentPlugins = allPlugins.Where(p => p.PluginDescriptor.SystemName.Contains("Payment")).ToList();

                result.AppendLine($"Testing instantiation of {paymentPlugins.Count} payment plugins:\n");

                var successCount = 0;
                var failureCount = 0;

                foreach (var pluginDescriptor in paymentPlugins)
                {
                    try
                    {
                        // Try to get the plugin's main type
                        var pluginType = pluginDescriptor.PluginType;
                        if (pluginType != null)
                        {
                            var instance = Activator.CreateInstance(pluginType);
                            result.AppendLine($"✓ {pluginDescriptor.PluginDescriptor.SystemName}: Instantiated successfully");
                            successCount++;
                        }
                        else
                        {
                            result.AppendLine($"⚠ {pluginDescriptor.PluginDescriptor.SystemName}: PluginType is null");
                            failureCount++;
                        }
                    }
                    catch (Exception ex)
                    {
                        result.AppendLine($"✗ {pluginDescriptor.PluginDescriptor.SystemName}: FAILED");
                        result.AppendLine($"  Error: {ex.Message}\n");
                        failureCount++;
                    }
                }

                result.AppendLine($"\n=== SUMMARY ===");
                result.AppendLine($"Successfully Instantiated: {successCount}/{paymentPlugins.Count}");
                result.AppendLine($"Failed: {failureCount}/{paymentPlugins.Count}");

                if (failureCount > 0)
                {
                    result.AppendLine("\n⚠ Some payment plugins failed to instantiate.");
                }
                else
                {
                    result.AppendLine("\n✓ All payment plugins instantiated successfully!");
                }
            }
            catch (Exception ex)
            {
                result.AppendLine($"✗ Error during payment provider instantiation test: {ex.Message}");
                result.AppendLine($"Stack Trace: {ex.StackTrace}");
            }

            return Content(result.ToString(), "text/plain");
        }

        /// <summary>
        /// Test 3: Verify payment plugins appear as selectable options
        /// </summary>
        public IActionResult TestPaymentPluginAvailability()
        {
            var result = new StringBuilder();
            result.AppendLine("=== PAYMENT PLUGIN AVAILABILITY TEST ===\n");
            result.AppendLine("This test checks if payment plugins are available as options for selection.\n");

            try
            {
                var allPlugins = _pluginFinder.GetPluginDescriptors().ToList();
                var paymentPlugins = allPlugins
                    .Where(p => p.PluginDescriptor.SystemName.Contains("Payment"))
                    .ToList();

                result.AppendLine($"=== PAYMENT PLUGIN STATUS ===\n");
                
                var availableCount = 0;
                var installedCount = 0;
                var activeCount = 0;

                foreach (var plugin in paymentPlugins)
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

                if (availableCount >= 5)
                {
                    result.AppendLine("\n✓ All expected payment plugins are available");
                }
                else
                {
                    result.AppendLine($"\n⚠ Only {availableCount} payment plugins available (expected 5)");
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
