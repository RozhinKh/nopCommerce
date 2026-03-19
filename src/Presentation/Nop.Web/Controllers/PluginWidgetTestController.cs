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
    /// Test controller for verifying widget, discount, exchange rate, and auth plugins
    /// </summary>
    [ApiExplorerSettings(IgnoreApi = true)]
    public class PluginWidgetTestController : Controller
    {
        private readonly IPluginFinder _pluginFinder;

        public PluginWidgetTestController(IPluginFinder pluginFinder)
        {
            _pluginFinder = pluginFinder;
        }

        /// <summary>
        /// Test 1: Verify widget plugins load
        /// </summary>
        public IActionResult TestWidgetPlugins()
        {
            var result = new StringBuilder();
            result.AppendLine("=== WIDGET PLUGIN VERIFICATION TEST ===\n");
            result.AppendLine($"Timestamp: {DateTime.UtcNow:yyyy-MM-dd HH:mm:ss} UTC\n");

            try
            {
                var expectedWidgetPlugins = new[]
                {
                    "Nop.Plugin.Widgets.GoogleAnalytics",
                    "Nop.Plugin.Widgets.NivoSlider"
                };

                result.AppendLine("=== EXPECTED WIDGET PLUGINS ===\n");
                foreach (var plugin in expectedWidgetPlugins)
                {
                    result.AppendLine($"• {plugin}");
                }
                result.AppendLine();

                var allPlugins = _pluginFinder.GetPluginDescriptors().ToList();
                var widgetPlugins = allPlugins
                    .Where(p => p.PluginDescriptor.SystemName.Contains("Widget"))
                    .ToList();

                result.AppendLine($"=== DISCOVERED WIDGET PLUGINS ===\n");
                result.AppendLine($"Found {widgetPlugins.Count} widget plugins:\n");

                var discoveredNames = new List<string>();
                foreach (var plugin in widgetPlugins)
                {
                    result.AppendLine($"✓ {plugin.PluginDescriptor.SystemName}");
                    result.AppendLine($"  Name: {plugin.PluginDescriptor.FriendlyName}");
                    result.AppendLine($"  Installed: {plugin.PluginDescriptor.Installed}");
                    result.AppendLine($"  Active: {plugin.PluginDescriptor.Active}");
                    result.AppendLine();
                    discoveredNames.Add(plugin.PluginDescriptor.SystemName);
                }

                result.AppendLine("=== VERIFICATION SUMMARY ===\n");
                var missingPlugins = expectedWidgetPlugins.Where(p => !discoveredNames.Any(d => d == p)).ToList();
                
                if (missingPlugins.Count == 0)
                {
                    result.AppendLine("✓ All expected widget plugins are present");
                }
                else
                {
                    result.AppendLine($"⚠ Missing {missingPlugins.Count} expected widget plugins:");
                    foreach (var missing in missingPlugins)
                    {
                        result.AppendLine($"  ✗ {missing}");
                    }
                }

                result.AppendLine($"\nTotal Widget Plugins Found: {widgetPlugins.Count}");
                result.AppendLine($"Expected: 2");
            }
            catch (Exception ex)
            {
                result.AppendLine($"✗ Error during widget plugin verification: {ex.Message}");
                result.AppendLine($"Stack Trace: {ex.StackTrace}");
            }

            return Content(result.ToString(), "text/plain");
        }

        /// <summary>
        /// Test 2: Verify discount rule plugins load
        /// </summary>
        public IActionResult TestDiscountRulePlugins()
        {
            var result = new StringBuilder();
            result.AppendLine("=== DISCOUNT RULE PLUGIN VERIFICATION TEST ===\n");

            try
            {
                var expectedDiscountPlugins = new[]
                {
                    "Nop.Plugin.DiscountRules.CustomerRoles",
                    "Nop.Plugin.DiscountRules.HasOneProduct"
                };

                result.AppendLine("=== EXPECTED DISCOUNT RULE PLUGINS ===\n");
                foreach (var plugin in expectedDiscountPlugins)
                {
                    result.AppendLine($"• {plugin}");
                }
                result.AppendLine();

                var allPlugins = _pluginFinder.GetPluginDescriptors().ToList();
                var discountPlugins = allPlugins
                    .Where(p => p.PluginDescriptor.SystemName.Contains("DiscountRule") || p.PluginDescriptor.SystemName.Contains("Discount."))
                    .ToList();

                result.AppendLine($"=== DISCOVERED DISCOUNT RULE PLUGINS ===\n");
                result.AppendLine($"Found {discountPlugins.Count} discount rule plugins:\n");

                var discoveredNames = new List<string>();
                foreach (var plugin in discountPlugins)
                {
                    result.AppendLine($"✓ {plugin.PluginDescriptor.SystemName}");
                    result.AppendLine($"  Name: {plugin.PluginDescriptor.FriendlyName}");
                    result.AppendLine($"  Installed: {plugin.PluginDescriptor.Installed}");
                    result.AppendLine($"  Active: {plugin.PluginDescriptor.Active}");
                    result.AppendLine();
                    discoveredNames.Add(plugin.PluginDescriptor.SystemName);
                }

                result.AppendLine("=== VERIFICATION SUMMARY ===\n");
                var missingPlugins = expectedDiscountPlugins.Where(p => !discoveredNames.Any(d => d == p)).ToList();
                
                if (missingPlugins.Count == 0)
                {
                    result.AppendLine("✓ All expected discount rule plugins are present");
                }
                else
                {
                    result.AppendLine($"⚠ Missing {missingPlugins.Count} expected discount rule plugins:");
                    foreach (var missing in missingPlugins)
                    {
                        result.AppendLine($"  ✗ {missing}");
                    }
                }

                result.AppendLine($"\nTotal Discount Rule Plugins Found: {discountPlugins.Count}");
                result.AppendLine($"Expected: 2");
            }
            catch (Exception ex)
            {
                result.AppendLine($"✗ Error during discount rule plugin verification: {ex.Message}");
                result.AppendLine($"Stack Trace: {ex.StackTrace}");
            }

            return Content(result.ToString(), "text/plain");
        }

        /// <summary>
        /// Test 3: Verify exchange rate plugin loads
        /// </summary>
        public IActionResult TestExchangeRatePlugin()
        {
            var result = new StringBuilder();
            result.AppendLine("=== EXCHANGE RATE PLUGIN VERIFICATION TEST ===\n");

            try
            {
                var expectedExchangePlugins = new[]
                {
                    "Nop.Plugin.ExchangeRate.EcbExchange"
                };

                result.AppendLine("=== EXPECTED EXCHANGE RATE PLUGINS ===\n");
                foreach (var plugin in expectedExchangePlugins)
                {
                    result.AppendLine($"• {plugin}");
                }
                result.AppendLine();

                var allPlugins = _pluginFinder.GetPluginDescriptors().ToList();
                var exchangePlugins = allPlugins
                    .Where(p => p.PluginDescriptor.SystemName.Contains("ExchangeRate"))
                    .ToList();

                result.AppendLine($"=== DISCOVERED EXCHANGE RATE PLUGINS ===\n");
                result.AppendLine($"Found {exchangePlugins.Count} exchange rate plugins:\n");

                var discoveredNames = new List<string>();
                foreach (var plugin in exchangePlugins)
                {
                    result.AppendLine($"✓ {plugin.PluginDescriptor.SystemName}");
                    result.AppendLine($"  Name: {plugin.PluginDescriptor.FriendlyName}");
                    result.AppendLine($"  Installed: {plugin.PluginDescriptor.Installed}");
                    result.AppendLine($"  Active: {plugin.PluginDescriptor.Active}");
                    result.AppendLine();
                    discoveredNames.Add(plugin.PluginDescriptor.SystemName);
                }

                result.AppendLine("=== VERIFICATION SUMMARY ===\n");
                var missingPlugins = expectedExchangePlugins.Where(p => !discoveredNames.Any(d => d == p)).ToList();
                
                if (missingPlugins.Count == 0)
                {
                    result.AppendLine("✓ Exchange rate plugin is present");
                }
                else
                {
                    result.AppendLine($"⚠ Missing exchange rate plugin");
                }

                result.AppendLine($"\nTotal Exchange Rate Plugins Found: {exchangePlugins.Count}");
            }
            catch (Exception ex)
            {
                result.AppendLine($"✗ Error during exchange rate plugin verification: {ex.Message}");
                result.AppendLine($"Stack Trace: {ex.StackTrace}");
            }

            return Content(result.ToString(), "text/plain");
        }

        /// <summary>
        /// Test 4: Verify external authentication plugins load
        /// </summary>
        public IActionResult TestExternalAuthPlugins()
        {
            var result = new StringBuilder();
            result.AppendLine("=== EXTERNAL AUTHENTICATION PLUGIN VERIFICATION TEST ===\n");

            try
            {
                var expectedAuthPlugins = new[]
                {
                    "Nop.Plugin.ExternalAuth.Facebook"
                };

                result.AppendLine("=== EXPECTED EXTERNAL AUTH PLUGINS ===\n");
                foreach (var plugin in expectedAuthPlugins)
                {
                    result.AppendLine($"• {plugin}");
                }
                result.AppendLine();

                var allPlugins = _pluginFinder.GetPluginDescriptors().ToList();
                var authPlugins = allPlugins
                    .Where(p => p.PluginDescriptor.SystemName.Contains("ExternalAuth"))
                    .ToList();

                result.AppendLine($"=== DISCOVERED EXTERNAL AUTH PLUGINS ===\n");
                result.AppendLine($"Found {authPlugins.Count} external authentication plugins:\n");

                var discoveredNames = new List<string>();
                foreach (var plugin in authPlugins)
                {
                    result.AppendLine($"✓ {plugin.PluginDescriptor.SystemName}");
                    result.AppendLine($"  Name: {plugin.PluginDescriptor.FriendlyName}");
                    result.AppendLine($"  Installed: {plugin.PluginDescriptor.Installed}");
                    result.AppendLine($"  Active: {plugin.PluginDescriptor.Active}");
                    result.AppendLine();
                    discoveredNames.Add(plugin.PluginDescriptor.SystemName);
                }

                result.AppendLine("=== VERIFICATION SUMMARY ===\n");
                var missingPlugins = expectedAuthPlugins.Where(p => !discoveredNames.Any(d => d == p)).ToList();
                
                if (missingPlugins.Count == 0)
                {
                    result.AppendLine("✓ All expected external auth plugins are present");
                }
                else
                {
                    result.AppendLine($"⚠ Missing external auth plugin");
                }

                result.AppendLine($"\nTotal External Auth Plugins Found: {authPlugins.Count}");
            }
            catch (Exception ex)
            {
                result.AppendLine($"✗ Error during external auth plugin verification: {ex.Message}");
                result.AppendLine($"Stack Trace: {ex.StackTrace}");
            }

            return Content(result.ToString(), "text/plain");
        }

        /// <summary>
        /// Test 5: Verify pickup plugin loads
        /// </summary>
        public IActionResult TestPickupPlugin()
        {
            var result = new StringBuilder();
            result.AppendLine("=== PICKUP PLUGIN VERIFICATION TEST ===\n");

            try
            {
                var expectedPickupPlugins = new[]
                {
                    "Nop.Plugin.Pickup.PickupInStore"
                };

                result.AppendLine("=== EXPECTED PICKUP PLUGINS ===\n");
                foreach (var plugin in expectedPickupPlugins)
                {
                    result.AppendLine($"• {plugin}");
                }
                result.AppendLine();

                var allPlugins = _pluginFinder.GetPluginDescriptors().ToList();
                var pickupPlugins = allPlugins
                    .Where(p => p.PluginDescriptor.SystemName.Contains("Pickup"))
                    .ToList();

                result.AppendLine($"=== DISCOVERED PICKUP PLUGINS ===\n");
                result.AppendLine($"Found {pickupPlugins.Count} pickup plugins:\n");

                var discoveredNames = new List<string>();
                foreach (var plugin in pickupPlugins)
                {
                    result.AppendLine($"✓ {plugin.PluginDescriptor.SystemName}");
                    result.AppendLine($"  Name: {plugin.PluginDescriptor.FriendlyName}");
                    result.AppendLine($"  Installed: {plugin.PluginDescriptor.Installed}");
                    result.AppendLine($"  Active: {plugin.PluginDescriptor.Active}");
                    result.AppendLine();
                    discoveredNames.Add(plugin.PluginDescriptor.SystemName);
                }

                result.AppendLine("=== VERIFICATION SUMMARY ===\n");
                var missingPlugins = expectedPickupPlugins.Where(p => !discoveredNames.Any(d => d == p)).ToList();
                
                if (missingPlugins.Count == 0)
                {
                    result.AppendLine("✓ Pickup plugin is present");
                }
                else
                {
                    result.AppendLine($"⚠ Missing pickup plugin");
                }

                result.AppendLine($"\nTotal Pickup Plugins Found: {pickupPlugins.Count}");
            }
            catch (Exception ex)
            {
                result.AppendLine($"✗ Error during pickup plugin verification: {ex.Message}");
                result.AppendLine($"Stack Trace: {ex.StackTrace}");
            }

            return Content(result.ToString(), "text/plain");
        }

        /// <summary>
        /// Test 6: Verify feed plugin loads
        /// </summary>
        public IActionResult TestFeedPlugin()
        {
            var result = new StringBuilder();
            result.AppendLine("=== FEED PLUGIN VERIFICATION TEST ===\n");

            try
            {
                var expectedFeedPlugins = new[]
                {
                    "Nop.Plugin.Feed.GoogleShopping"
                };

                result.AppendLine("=== EXPECTED FEED PLUGINS ===\n");
                foreach (var plugin in expectedFeedPlugins)
                {
                    result.AppendLine($"• {plugin}");
                }
                result.AppendLine();

                var allPlugins = _pluginFinder.GetPluginDescriptors().ToList();
                var feedPlugins = allPlugins
                    .Where(p => p.PluginDescriptor.SystemName.Contains("Feed"))
                    .ToList();

                result.AppendLine($"=== DISCOVERED FEED PLUGINS ===\n");
                result.AppendLine($"Found {feedPlugins.Count} feed plugins:\n");

                var discoveredNames = new List<string>();
                foreach (var plugin in feedPlugins)
                {
                    result.AppendLine($"✓ {plugin.PluginDescriptor.SystemName}");
                    result.AppendLine($"  Name: {plugin.PluginDescriptor.FriendlyName}");
                    result.AppendLine($"  Installed: {plugin.PluginDescriptor.Installed}");
                    result.AppendLine($"  Active: {plugin.PluginDescriptor.Active}");
                    result.AppendLine();
                    discoveredNames.Add(plugin.PluginDescriptor.SystemName);
                }

                result.AppendLine("=== VERIFICATION SUMMARY ===\n");
                var missingPlugins = expectedFeedPlugins.Where(p => !discoveredNames.Any(d => d == p)).ToList();
                
                if (missingPlugins.Count == 0)
                {
                    result.AppendLine("✓ Feed plugin is present");
                }
                else
                {
                    result.AppendLine($"⚠ Missing feed plugin");
                }

                result.AppendLine($"\nTotal Feed Plugins Found: {feedPlugins.Count}");
            }
            catch (Exception ex)
            {
                result.AppendLine($"✗ Error during feed plugin verification: {ex.Message}");
                result.AppendLine($"Stack Trace: {ex.StackTrace}");
            }

            return Content(result.ToString(), "text/plain");
        }
    }
}
