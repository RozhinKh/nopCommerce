using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Loader;
using Nop.Core.Infrastructure;
using Nop.Core.Infrastructure.DependencyManagement;

namespace Nop.Tests
{
    /// <summary>
    /// Helper class for testing plugin discovery and loading mechanisms
    /// </summary>
    public class PluginDiscoveryTestHelper
    {
        /// <summary>
        /// Verify that all plugin DLLs exist in the Plugins/Bin directory
        /// </summary>
        /// <param name="pluginsBinPath">Path to Plugins/Bin directory</param>
        /// <returns>List of discovered plugin assembly files</returns>
        public static List<string> GetDiscoveredPlugins(string pluginsBinPath)
        {
            if (!Directory.Exists(pluginsBinPath))
                throw new DirectoryNotFoundException($"Plugins/Bin directory not found at: {pluginsBinPath}");

            var pluginFiles = Directory.GetFiles(pluginsBinPath, "*.dll", SearchOption.AllDirectories)
                .OrderBy(x => x)
                .ToList();

            return pluginFiles;
        }

        /// <summary>
        /// Verify that all expected plugins are present
        /// </summary>
        /// <param name="discoveredPlugins">List of discovered plugin files</param>
        /// <param name="expectedPluginNames">List of expected plugin names (without .dll extension)</param>
        /// <returns>List of missing plugins</returns>
        public static List<string> FindMissingPlugins(List<string> discoveredPlugins, List<string> expectedPluginNames)
        {
            var loadedNames = discoveredPlugins
                .Select(Path.GetFileNameWithoutExtension)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            var missing = expectedPluginNames
                .Where(name => !loadedNames.Contains(name))
                .ToList();

            return missing;
        }

        /// <summary>
        /// Load all plugin assemblies from the specified directory
        /// </summary>
        /// <param name="pluginsBinPath">Path to Plugins/Bin directory</param>
        /// <returns>Dictionary of loaded assemblies by name</returns>
        public static Dictionary<string, Assembly> LoadPluginAssemblies(string pluginsBinPath)
        {
            var loadedAssemblies = new Dictionary<string, Assembly>(StringComparer.OrdinalIgnoreCase);

            try
            {
                if (!Directory.Exists(pluginsBinPath))
                    return loadedAssemblies;

                var pluginFiles = Directory.GetFiles(pluginsBinPath, "*.dll", SearchOption.AllDirectories)
                    .OrderBy(x => x)
                    .ToList();

                var loadContext = AssemblyLoadContext.GetLoadContext(typeof(PluginDiscoveryTestHelper).Assembly)
                    ?? AssemblyLoadContext.Default;

                // Pre-populate with already loaded assemblies
                foreach (var assembly in loadContext.Assemblies)
                {
                    var name = assembly.GetName().Name;
                    if (name != null && !loadedAssemblies.ContainsKey(name))
                    {
                        loadedAssemblies[name] = assembly;
                    }
                }

                // Load each plugin assembly
                foreach (var assemblyFile in pluginFiles)
                {
                    try
                    {
                        var assemblyName = AssemblyName.GetAssemblyName(assemblyFile);
                        var name = assemblyName.Name;

                        if (loadedAssemblies.ContainsKey(name))
                            continue;

                        var resolver = new AssemblyDependencyResolver(assemblyFile);
                        
                        Assembly ResolveAssembly(AssemblyLoadContext context, AssemblyName depName)
                        {
                            string depPath = resolver.ResolveAssemblyToPath(depName);
                            if (depPath != null)
                            {
                                try
                                {
                                    var dep = context.LoadFromAssemblyPath(depPath);
                                    var depNameOnly = dep.GetName().Name;
                                    if (depNameOnly != null && !loadedAssemblies.ContainsKey(depNameOnly))
                                    {
                                        loadedAssemblies[depNameOnly] = dep;
                                    }
                                    return dep;
                                }
                                catch
                                {
                                    return null;
                                }
                            }
                            return null;
                        }

                        loadContext.Resolving += ResolveAssembly;
                        try
                        {
                            var assembly = loadContext.LoadFromAssemblyPath(assemblyFile);
                            loadedAssemblies[name] = assembly;
                        }
                        finally
                        {
                            loadContext.Resolving -= ResolveAssembly;
                        }
                    }
                    catch
                    {
                        // Ignore individual assembly loading failures
                    }
                }
            }
            catch
            {
                // Return whatever assemblies were loaded
            }

            return loadedAssemblies;
        }

        /// <summary>
        /// Discover all IDependencyRegistrar implementations from loaded assemblies
        /// </summary>
        /// <param name="typeFinder">Type finder instance</param>
        /// <returns>List of discovered IDependencyRegistrar types</returns>
        public static List<Type> DiscoverDependencyRegistrars(ITypeFinder typeFinder)
        {
            var registrarTypes = typeFinder.FindClassesOfType<IDependencyRegistrar>()
                .ToList();

            return registrarTypes;
        }

        /// <summary>
        /// Instantiate all discovered dependency registrars
        /// </summary>
        /// <param name="registrarTypes">List of registrar types</param>
        /// <returns>List of instantiated registrars</returns>
        public static List<IDependencyRegistrar> InstantiateRegistrars(List<Type> registrarTypes)
        {
            var registrars = new List<IDependencyRegistrar>();

            foreach (var registrarType in registrarTypes)
            {
                try
                {
                    var instance = (IDependencyRegistrar)Activator.CreateInstance(registrarType);
                    registrars.Add(instance);
                }
                catch
                {
                    // Ignore instantiation failures
                }
            }

            return registrars;
        }

        /// <summary>
        /// Verify that registrars are in correct order
        /// </summary>
        /// <param name="registrars">List of instantiated registrars</param>
        /// <returns>True if order is correct (ascending), false otherwise</returns>
        public static bool VerifyRegistrarOrder(List<IDependencyRegistrar> registrars)
        {
            for (int i = 1; i < registrars.Count; i++)
            {
                if (registrars[i].Order < registrars[i - 1].Order)
                    return false;
            }
            return true;
        }

        /// <summary>
        /// Get expected plugin names based on the nopCommerce standard plugin set
        /// </summary>
        /// <returns>List of expected plugin assembly names</returns>
        public static List<string> GetExpectedPluginNames()
        {
            return new List<string>
            {
                "Nop.Plugin.DiscountRules.CustomerRoles",
                "Nop.Plugin.DiscountRules.HasOneProduct",
                "Nop.Plugin.ExchangeRate.EcbExchange",
                "Nop.Plugin.ExternalAuth.Facebook",
                "Nop.Plugin.Feed.GoogleShopping",
                "Nop.Plugin.Payments.CheckMoneyOrder",
                "Nop.Plugin.Payments.Manual",
                "Nop.Plugin.Payments.PayPalDirect",
                "Nop.Plugin.Payments.PayPalStandard",
                "Nop.Plugin.Payments.PurchaseOrder",
                "Nop.Plugin.Pickup.PickupInStore",
                "Nop.Plugin.Shipping.AustraliaPost",
                "Nop.Plugin.Shipping.CanadaPost",
                "Nop.Plugin.Shipping.Fedex",
                "Nop.Plugin.Shipping.FixedOrByWeight",
                "Nop.Plugin.Shipping.UPS",
                "Nop.Plugin.Shipping.USPS",
                "Nop.Plugin.Tax.FixedOrByCountryStateZip",
                "Nop.Plugin.Widgets.GoogleAnalytics",
                "Nop.Plugin.Widgets.NivoSlider"
            };
        }

        /// <summary>
        /// Get expected dependency registrars
        /// </summary>
        /// <returns>List of expected registrar type full names</returns>
        public static List<string> GetExpectedRegistrars()
        {
            return new List<string>
            {
                "Nop.Plugin.Widgets.NivoSlider.Infrastructure.DependencyRegistrar",
                "Nop.Plugin.Tax.FixedOrByCountryStateZip.Infrastructure.DependencyRegistrar",
                "Nop.Plugin.ExternalAuth.Facebook.DependencyRegistrar",
                "Nop.Plugin.Shipping.FixedOrByWeight.DependencyRegistrar",
                "Nop.Plugin.Pickup.PickupInStore.Infrastructure.DependencyRegistrar",
                "Nop.Plugin.Feed.GoogleShopping.DependencyRegistrar"
            };
        }

        /// <summary>
        /// Verify that all expected registrars were found
        /// </summary>
        /// <param name="discoveredRegistrars">List of discovered registrar types</param>
        /// <param name="expectedRegistrars">List of expected registrar full names</param>
        /// <returns>List of missing registrars</returns>
        public static List<string> FindMissingRegistrars(List<Type> discoveredRegistrars, List<string> expectedRegistrars)
        {
            var discoveredNames = discoveredRegistrars
                .Select(t => t.FullName)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            var missing = expectedRegistrars
                .Where(name => !discoveredNames.Contains(name))
                .ToList();

            return missing;
        }

        /// <summary>
        /// Generate a test report of plugin discovery and loading
        /// </summary>
        /// <param name="pluginsBinPath">Path to Plugins/Bin directory</param>
        /// <param name="typeFinder">Type finder instance</param>
        /// <returns>Detailed test report</returns>
        public static string GenerateTestReport(string pluginsBinPath, ITypeFinder typeFinder)
        {
            var report = new System.Text.StringBuilder();
            report.AppendLine("=== PLUGIN DISCOVERY AND LOADING TEST REPORT ===");
            report.AppendLine();

            // Check plugin directory
            report.AppendLine("1. PLUGIN DIRECTORY");
            if (Directory.Exists(pluginsBinPath))
            {
                report.AppendLine($"   ✓ Plugins/Bin directory exists: {pluginsBinPath}");
            }
            else
            {
                report.AppendLine($"   ✗ Plugins/Bin directory NOT FOUND: {pluginsBinPath}");
                return report.ToString();
            }
            report.AppendLine();

            // Check discovered plugins
            report.AppendLine("2. DISCOVERED PLUGINS");
            var discoveredPlugins = GetDiscoveredPlugins(pluginsBinPath);
            var expectedPlugins = GetExpectedPluginNames();
            var missingPlugins = FindMissingPlugins(discoveredPlugins, expectedPlugins);

            report.AppendLine($"   Expected plugins: {expectedPlugins.Count}");
            report.AppendLine($"   Discovered plugins: {discoveredPlugins.Count}");
            
            if (missingPlugins.Count == 0)
            {
                report.AppendLine("   ✓ All expected plugins found");
            }
            else
            {
                report.AppendLine($"   ✗ Missing plugins: {missingPlugins.Count}");
                foreach (var missing in missingPlugins)
                {
                    report.AppendLine($"      - {missing}");
                }
            }
            report.AppendLine();

            // Check loaded assemblies
            report.AppendLine("3. ASSEMBLY LOADING");
            var loadedAssemblies = LoadPluginAssemblies(pluginsBinPath);
            var loadedPlugins = loadedAssemblies
                .Where(a => a.Key.StartsWith("Nop.Plugin.", StringComparison.OrdinalIgnoreCase))
                .Count();

            report.AppendLine($"   Total assemblies loaded: {loadedAssemblies.Count}");
            report.AppendLine($"   Plugin assemblies loaded: {loadedPlugins}");
            report.AppendLine("   ✓ Assembly loading completed");
            report.AppendLine();

            // Check registrars
            report.AppendLine("4. DEPENDENCY REGISTRARS");
            var discoveredRegistrars = DiscoverDependencyRegistrars(typeFinder);
            var expectedRegistrars = GetExpectedRegistrars();
            var missingRegistrars = FindMissingRegistrars(discoveredRegistrars, expectedRegistrars);

            report.AppendLine($"   Expected registrars: {expectedRegistrars.Count}");
            report.AppendLine($"   Discovered registrars: {discoveredRegistrars.Count}");

            if (missingRegistrars.Count == 0)
            {
                report.AppendLine("   ✓ All expected registrars found");
            }
            else
            {
                report.AppendLine($"   ✗ Missing registrars: {missingRegistrars.Count}");
                foreach (var missing in missingRegistrars)
                {
                    report.AppendLine($"      - {missing}");
                }
            }
            report.AppendLine();

            // Check registrar instantiation
            report.AppendLine("5. REGISTRAR INSTANTIATION");
            var instantiatedRegistrars = InstantiateRegistrars(discoveredRegistrars);
            report.AppendLine($"   Successfully instantiated: {instantiatedRegistrars.Count}/{discoveredRegistrars.Count}");
            report.AppendLine();

            // Check registrar order
            report.AppendLine("6. REGISTRAR ORDER");
            var orderCorrect = VerifyRegistrarOrder(instantiatedRegistrars);
            if (orderCorrect)
            {
                report.AppendLine("   ✓ Registrars are in correct order");
            }
            else
            {
                report.AppendLine("   ✗ Registrars are NOT in correct order");
            }

            foreach (var registrar in instantiatedRegistrars)
            {
                report.AppendLine($"      - {registrar.GetType().Name} (Order: {registrar.Order})");
            }
            report.AppendLine();

            // Overall summary
            report.AppendLine("=== SUMMARY ===");
            bool allPassed = missingPlugins.Count == 0 && 
                            missingRegistrars.Count == 0 && 
                            instantiatedRegistrars.Count == expectedRegistrars.Count && 
                            orderCorrect;

            if (allPassed)
            {
                report.AppendLine("✓ ALL TESTS PASSED");
            }
            else
            {
                report.AppendLine("✗ SOME TESTS FAILED");
                if (missingPlugins.Count > 0)
                    report.AppendLine($"  - {missingPlugins.Count} plugins missing");
                if (missingRegistrars.Count > 0)
                    report.AppendLine($"  - {missingRegistrars.Count} registrars missing");
                if (instantiatedRegistrars.Count != discoveredRegistrars.Count)
                    report.AppendLine($"  - {discoveredRegistrars.Count - instantiatedRegistrars.Count} registrars not instantiated");
                if (!orderCorrect)
                    report.AppendLine("  - Registrar order incorrect");
            }

            return report.ToString();
        }
    }
}
