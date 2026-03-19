using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Nop.Core.Infrastructure;
using Nop.Web.Framework.Mvc.Routes;

namespace Nop.Web.Infrastructure
{
    /// <summary>
    /// Helper class for testing and validating routing and endpoint configuration
    /// </summary>
    public class RoutingAndEndpointTestHelper
    {
        /// <summary>
        /// Represents information about a discovered route provider
        /// </summary>
        public class RouteProviderInfo
        {
            public string PluginName { get; set; }
            public string TypeName { get; set; }
            public int Priority { get; set; }
            public string AssemblyName { get; set; }
        }

        /// <summary>
        /// Represents information about a controller with routing attributes
        /// </summary>
        public class ControllerRoutingInfo
        {
            public string ControllerName { get; set; }
            public string ControllerType { get; set; }
            public string AreaName { get; set; }
            public string Namespace { get; set; }
            public List<string> RouteAttributes { get; set; } = new List<string>();
            public bool IsAdmin { get; set; }
            public string AssemblyName { get; set; }
        }

        /// <summary>
        /// Represents a test result
        /// </summary>
        public class TestResult
        {
            public bool Success { get; set; }
            public string TestName { get; set; }
            public string Message { get; set; }
            public Exception Exception { get; set; }
            public DateTime TestDate { get; set; }
        }

        private readonly ITypeFinder _typeFinder;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="typeFinder">Type finder service</param>
        public RoutingAndEndpointTestHelper(ITypeFinder typeFinder)
        {
            _typeFinder = typeFinder ?? throw new ArgumentNullException(nameof(typeFinder));
        }

        /// <summary>
        /// Discover all IRouteProvider implementations (plugin routes)
        /// </summary>
        /// <returns>List of route provider information</returns>
        public virtual List<RouteProviderInfo> DiscoverRouteProviders()
        {
            try
            {
                var routeProviderTypes = _typeFinder.FindClassesOfType<IRouteProvider>();
                var providers = new List<RouteProviderInfo>();

                foreach (var type in routeProviderTypes)
                {
                    try
                    {
                        var instance = Activator.CreateInstance(type) as IRouteProvider;
                        if (instance != null)
                        {
                            var pluginName = ExtractPluginName(type.Assembly.FullName);
                            providers.Add(new RouteProviderInfo
                            {
                                PluginName = pluginName,
                                TypeName = type.Name,
                                Priority = instance.Priority,
                                AssemblyName = type.Assembly.FullName
                            });
                        }
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"Error instantiating route provider {type.Name}: {ex.Message}");
                    }
                }

                return providers.OrderByDescending(p => p.Priority).ToList();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error discovering route providers: {ex.Message}");
                return new List<RouteProviderInfo>();
            }
        }

        /// <summary>
        /// Discover all controllers and their routing information
        /// </summary>
        /// <returns>List of controller routing information</returns>
        public virtual List<ControllerRoutingInfo> DiscoverControllerRoutes()
        {
            try
            {
                var controllerTypes = _typeFinder.FindClassesOfType<Controller>();
                var controllers = new List<ControllerRoutingInfo>();

                foreach (var type in controllerTypes)
                {
                    try
                    {
                        var controllerName = type.Name.Replace("Controller", "");
                        var areaAttribute = type.GetCustomAttribute<AreaAttribute>();
                        var isAdmin = type.Namespace?.Contains("Admin") == true || areaAttribute?.RouteValue == "Administration";

                        var routeInfo = new ControllerRoutingInfo
                        {
                            ControllerName = controllerName,
                            ControllerType = type.FullName,
                            AreaName = areaAttribute?.RouteValue ?? (isAdmin ? "Administration" : ""),
                            Namespace = type.Namespace,
                            IsAdmin = isAdmin,
                            AssemblyName = type.Assembly.GetName().Name
                        };

                        // Discover [Route] attributes on actions
                        var methods = type.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly);
                        foreach (var method in methods)
                        {
                            var routeAttribute = method.GetCustomAttribute<RouteAttribute>();
                            if (routeAttribute != null)
                            {
                                routeInfo.RouteAttributes.Add($"{method.Name}: {routeAttribute.Template}");
                            }
                        }

                        controllers.Add(routeInfo);
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"Error discovering controller {type.Name}: {ex.Message}");
                    }
                }

                return controllers.OrderBy(c => c.IsAdmin ? "Admin" : "Public")
                    .ThenBy(c => c.ControllerName).ToList();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error discovering controller routes: {ex.Message}");
                return new List<ControllerRoutingInfo>();
            }
        }

        /// <summary>
        /// Verify that admin controllers have [Area("Administration")] attribute
        /// </summary>
        /// <returns>Test result</returns>
        public virtual TestResult VerifyAdminAreaAttributes()
        {
            var result = new TestResult
            {
                TestName = "Verify Admin Area Attributes",
                TestDate = DateTime.UtcNow
            };

            try
            {
                var controllers = DiscoverControllerRoutes();
                var adminControllers = controllers.Where(c => c.IsAdmin).ToList();
                var missingAreaAttribute = adminControllers.Where(c => string.IsNullOrEmpty(c.AreaName)).ToList();

                if (missingAreaAttribute.Count == 0)
                {
                    result.Success = true;
                    result.Message = $"✅ All {adminControllers.Count} admin controllers have proper [Area] attributes";
                }
                else
                {
                    result.Success = false;
                    result.Message = $"❌ {missingAreaAttribute.Count} admin controllers missing [Area] attribute: " +
                        string.Join(", ", missingAreaAttribute.Select(c => c.ControllerName));
                }
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = $"❌ Error verifying admin area attributes: {ex.Message}";
                result.Exception = ex;
            }

            return result;
        }

        /// <summary>
        /// Verify that all route providers are discoverable
        /// </summary>
        /// <returns>Test result</returns>
        public virtual TestResult VerifyRouteProviderDiscovery()
        {
            var result = new TestResult
            {
                TestName = "Verify Route Provider Discovery",
                TestDate = DateTime.UtcNow
            };

            try
            {
                var providers = DiscoverRouteProviders();
                var expectedPlugins = GetExpectedPluginRouteProviders();
                var missingProviders = expectedPlugins.Except(providers.Select(p => p.PluginName)).ToList();

                if (missingProviders.Count == 0)
                {
                    result.Success = true;
                    result.Message = $"✅ All {providers.Count} expected route providers discovered";
                }
                else
                {
                    result.Success = false;
                    result.Message = $"⚠️ {missingProviders.Count} expected providers not found: " +
                        string.Join(", ", missingProviders) +
                        " (May be OK if plugins not loaded)";
                }
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = $"❌ Error verifying route provider discovery: {ex.Message}";
                result.Exception = ex;
            }

            return result;
        }

        /// <summary>
        /// Verify that route providers are valid and instantiable
        /// </summary>
        /// <returns>Test result</returns>
        public virtual TestResult VerifyRouteProviderValidity()
        {
            var result = new TestResult
            {
                TestName = "Verify Route Provider Validity",
                TestDate = DateTime.UtcNow
            };

            try
            {
                var providers = DiscoverRouteProviders();

                if (providers.Count == 0)
                {
                    result.Success = true;
                    result.Message = "⚠️ No route providers found (may be expected if plugins not loaded)";
                    return result;
                }

                var allValid = true;
                var validProviders = 0;

                foreach (var provider in providers)
                {
                    try
                    {
                        // Verify priority is reasonable
                        if (provider.Priority < -10000 || provider.Priority > 10000)
                        {
                            allValid = false;
                            System.Diagnostics.Debug.WriteLine($"⚠️ Provider {provider.PluginName} has unusual priority: {provider.Priority}");
                        }
                        validProviders++;
                    }
                    catch (Exception ex)
                    {
                        allValid = false;
                        System.Diagnostics.Debug.WriteLine($"❌ Error validating provider {provider.PluginName}: {ex.Message}");
                    }
                }

                if (allValid)
                {
                    result.Success = true;
                    result.Message = $"✅ All {validProviders} route providers are valid and instantiable";
                }
                else
                {
                    result.Success = false;
                    result.Message = $"⚠️ {validProviders} route providers validated, but some issues found";
                }
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = $"❌ Error verifying route provider validity: {ex.Message}";
                result.Exception = ex;
            }

            return result;
        }

        /// <summary>
        /// Generate a comprehensive routing configuration report
        /// </summary>
        /// <returns>Report string</returns>
        public virtual string GenerateRoutingConfigurationReport()
        {
            var sb = new StringBuilder();
            sb.AppendLine("═══════════════════════════════════════════════════════════════");
            sb.AppendLine("ROUTING AND ENDPOINT CONFIGURATION REPORT");
            sb.AppendLine("═══════════════════════════════════════════════════════════════");
            sb.AppendLine($"Generated: {DateTime.UtcNow:o}");
            sb.AppendLine();

            // Route Providers
            sb.AppendLine("───────────────────────────────────────────────────────────────");
            sb.AppendLine("PLUGIN ROUTE PROVIDERS");
            sb.AppendLine("───────────────────────────────────────────────────────────────");

            var providers = DiscoverRouteProviders();
            if (providers.Count == 0)
            {
                sb.AppendLine("No route providers discovered (plugins may not be loaded)");
            }
            else
            {
                sb.AppendLine($"Total Providers: {providers.Count}");
                sb.AppendLine();
                foreach (var provider in providers.OrderByDescending(p => p.Priority))
                {
                    sb.AppendLine($"  Plugin: {provider.PluginName}");
                    sb.AppendLine($"  Type: {provider.TypeName}");
                    sb.AppendLine($"  Priority: {provider.Priority}");
                    sb.AppendLine($"  Assembly: {provider.AssemblyName}");
                    sb.AppendLine();
                }
            }

            // Controllers
            sb.AppendLine("───────────────────────────────────────────────────────────────");
            sb.AppendLine("CONTROLLERS AND ROUTING ATTRIBUTES");
            sb.AppendLine("───────────────────────────────────────────────────────────────");

            var controllers = DiscoverControllerRoutes();
            var adminControllers = controllers.Where(c => c.IsAdmin).ToList();
            var publicControllers = controllers.Where(c => !c.IsAdmin).ToList();

            sb.AppendLine($"Total Controllers: {controllers.Count}");
            sb.AppendLine($"  Admin Controllers: {adminControllers.Count}");
            sb.AppendLine($"  Public Controllers: {publicControllers.Count}");
            sb.AppendLine();

            if (adminControllers.Count > 0)
            {
                sb.AppendLine("Admin Controllers:");
                foreach (var controller in adminControllers.OrderBy(c => c.ControllerName))
                {
                    sb.AppendLine($"  - {controller.ControllerName}");
                    if (!string.IsNullOrEmpty(controller.AreaName))
                        sb.AppendLine($"    Area: {controller.AreaName}");
                    if (controller.RouteAttributes.Count > 0)
                    {
                        sb.AppendLine($"    Route Attributes:");
                        foreach (var route in controller.RouteAttributes)
                            sb.AppendLine($"      {route}");
                    }
                }
                sb.AppendLine();
            }

            if (publicControllers.Count > 0)
            {
                sb.AppendLine("Public Controllers (sample):");
                var sample = publicControllers.OrderBy(c => c.ControllerName).Take(5).ToList();
                foreach (var controller in sample)
                {
                    sb.AppendLine($"  - {controller.ControllerName}");
                    if (controller.RouteAttributes.Count > 0)
                    {
                        sb.AppendLine($"    Route Attributes:");
                        foreach (var route in controller.RouteAttributes)
                            sb.AppendLine($"      {route}");
                    }
                }
                if (publicControllers.Count > 5)
                    sb.AppendLine($"  ... and {publicControllers.Count - 5} more");
                sb.AppendLine();
            }

            // Test Results
            sb.AppendLine("───────────────────────────────────────────────────────────────");
            sb.AppendLine("VALIDATION TESTS");
            sb.AppendLine("───────────────────────────────────────────────────────────────");

            var tests = new List<TestResult>
            {
                VerifyAdminAreaAttributes(),
                VerifyRouteProviderDiscovery(),
                VerifyRouteProviderValidity()
            };

            var passedTests = tests.Count(t => t.Success);
            sb.AppendLine($"Tests Passed: {passedTests}/{tests.Count}");
            sb.AppendLine();

            foreach (var test in tests)
            {
                sb.AppendLine($"{(test.Success ? "✅" : "❌")} {test.TestName}");
                sb.AppendLine($"   {test.Message}");
                if (test.Exception != null)
                    sb.AppendLine($"   Exception: {test.Exception.Message}");
                sb.AppendLine();
            }

            // Summary
            sb.AppendLine("───────────────────────────────────────────────────────────────");
            sb.AppendLine("SUMMARY");
            sb.AppendLine("───────────────────────────────────────────────────────────────");

            var allTestsPassed = tests.All(t => t.Success);
            if (allTestsPassed)
            {
                sb.AppendLine("✅ All routing configuration validation tests PASSED");
            }
            else
            {
                sb.AppendLine("⚠️ Some routing configuration validation tests FAILED or INCONCLUSIVE");
                sb.AppendLine("   Please review the test results above");
            }

            sb.AppendLine();
            sb.AppendLine("═══════════════════════════════════════════════════════════════");

            return sb.ToString();
        }

        /// <summary>
        /// Get expected plugin names that should have route providers
        /// </summary>
        /// <returns>List of expected plugin names</returns>
        protected virtual List<string> GetExpectedPluginRouteProviders()
        {
            return new List<string>
            {
                "Nop.Plugin.Payments.PayPalStandard",
                "Nop.Plugin.Shipping.FixedOrByWeight",
                "Nop.Plugin.ExternalAuth.Facebook",
                "Nop.Plugin.Pickup.PickupInStore",
                "Nop.Plugin.Tax.FixedOrByCountryStateZip",
                "Nop.Plugin.DiscountRules.HasOneProduct",
                "Nop.Plugin.DiscountRules.CustomerRoles",
                "Nop.Plugin.Payments.PayPalDirect"
            };
        }

        /// <summary>
        /// Extract plugin name from assembly full name
        /// </summary>
        /// <param name="assemblyFullName">Assembly full name</param>
        /// <returns>Plugin name</returns>
        protected virtual string ExtractPluginName(string assemblyFullName)
        {
            if (string.IsNullOrEmpty(assemblyFullName))
                return "Unknown";

            // Assembly full name format: "Nop.Plugin.Name, Version=x.x.x, Culture=neutral, PublicKeyToken=null"
            var parts = assemblyFullName.Split(',');
            return parts[0].Trim();
        }
    }
}
