using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Loader;
using System.Threading;
using Nop.Core.ComponentModel;
using Nop.Core.Plugins;

namespace Nop.Core.Plugins
{
    /// <summary>
    /// Sets the application up for the plugin referencing
    /// </summary>
    public class PluginManager
    {
        #region Const

        private const string InstalledPluginsFilePath = "~/App_Data/InstalledPlugins.txt";
        private const string PluginsPath = "~/Plugins";
        private const string ShadowCopyPath = "~/Plugins/bin";

        #endregion

        #region Fields

        private static readonly ReaderWriterLockSlim Locker = new ReaderWriterLockSlim();
        private static DirectoryInfo _shadowCopyFolder;
        private static bool _clearShadowDirectoryOnStartup;

        #endregion

        #region Methods

        /// <summary>
        /// Returns a collection of all referenced plugin assemblies that have been shadow copied
        /// </summary>
        public static IEnumerable<PluginDescriptor> ReferencedPlugins { get; set; }

        /// <summary>
        /// Returns a collection of all plugin which are not compatible with the current version
        /// </summary>
        public static IEnumerable<string> IncompatiblePlugins { get; set; }

        /// <summary>
        /// Initialize - loads plugins from the Plugins/bin directory with .NET 8 compatibility
        /// </summary>
        public static void Initialize()
        {
            using (new WriteLockDisposable(Locker))
            {
                // TODO: Add verbose exception handling / raising here since this is happening on app startup and could
                // prevent app from starting altogether
                var pluginFolder = new DirectoryInfo(CommonHelper.MapPath(PluginsPath));
                _shadowCopyFolder = new DirectoryInfo(CommonHelper.MapPath(ShadowCopyPath));

                var referencedPlugins = new List<PluginDescriptor>();
                var incompatiblePlugins = new List<string>();

                // Try to read from environment variables (set by IConfiguration)
                // In ASP.NET Core, environment variables are automatically set from appsettings.json
                var clearPluginsConfig = Environment.GetEnvironmentVariable("AppSettings__ClearPluginsShadowDirectoryOnStartup");
                _clearShadowDirectoryOnStartup = !String.IsNullOrEmpty(clearPluginsConfig) && Convert.ToBoolean(clearPluginsConfig);

                try
                {
                    var installedPluginSystemNames = PluginFileParser.ParseInstalledPluginsFile(GetInstalledPluginsFilePath());

                    Debug.WriteLine("Creating shadow copy folder and querying for dlls");
                    //ensure folders are created
                    Directory.CreateDirectory(pluginFolder.FullName);
                    Directory.CreateDirectory(_shadowCopyFolder.FullName);

                    //get list of all files in bin
                    var binFiles = _shadowCopyFolder.GetFiles("*", SearchOption.AllDirectories);
                    if (_clearShadowDirectoryOnStartup)
                    {
                        //clear out shadow copied plugins
                        foreach (var f in binFiles)
                        {
                            Debug.WriteLine("Deleting " + f.Name);
                            try
                            {
                                File.Delete(f.FullName);
                            }
                            catch (Exception exc)
                            {
                                Debug.WriteLine("Error deleting file " + f.Name + ". Exception: " + exc);
                            }
                        }
                    }

                    //load description files
                    foreach (var dfd in GetDescriptionFilesAndDescriptors(pluginFolder))
                    {
                        var descriptionFile = dfd.Key;
                        var pluginDescriptor = dfd.Value;

                        //ensure that version of plugin is valid
                        if (!pluginDescriptor.SupportedVersions.Contains(NopVersion.CurrentVersion, StringComparer.InvariantCultureIgnoreCase))
                        {
                            Debug.WriteLine($"Plugin '{pluginDescriptor.SystemName}' version '{pluginDescriptor.Version}' is not compatible with nopCommerce version '{NopVersion.CurrentVersion}'. Supported versions: {string.Join(", ", pluginDescriptor.SupportedVersions)}");
                            incompatiblePlugins.Add(pluginDescriptor.SystemName);
                            continue;
                        }
                        else
                        {
                            Debug.WriteLine($"Plugin '{pluginDescriptor.SystemName}' version '{pluginDescriptor.Version}' is compatible with nopCommerce version '{NopVersion.CurrentVersion}'");
                        }

                        //some validation
                        if (String.IsNullOrWhiteSpace(pluginDescriptor.SystemName))
                            throw new Exception(string.Format("A plugin '{0}' has no system name. Try assigning the plugin a unique name and recompiling.", descriptionFile.FullName));
                        if (referencedPlugins.Contains(pluginDescriptor))
                            throw new Exception(string.Format("A plugin with '{0}' system name is already defined", pluginDescriptor.SystemName));

                        //set 'Installed' property
                        pluginDescriptor.Installed = installedPluginSystemNames
                            .FirstOrDefault(x => x.Equals(pluginDescriptor.SystemName, StringComparison.InvariantCultureIgnoreCase)) != null;

                        try
                        {
                            if (descriptionFile.Directory == null)
                                throw new Exception(string.Format("Directory cannot be resolved for '{0}' description file", descriptionFile.Name));
                            
                            //get list of all DLLs in plugins (not in bin!)
                            var pluginFiles = descriptionFile.Directory.GetFiles("*.dll", SearchOption.AllDirectories)
                                //just make sure we're not registering shadow copied plugins
                                .Where(x => !binFiles.Select(q => q.FullName).Contains(x.FullName))
                                .Where(x => IsPackagePluginFolder(x.Directory))
                                .ToList();

                            //other plugin description info
                            var mainPluginFile = pluginFiles
                                .FirstOrDefault(x => x.Name.Equals(pluginDescriptor.PluginFileName, StringComparison.InvariantCultureIgnoreCase));
                            
                            if (mainPluginFile == null)
                                throw new Exception(string.Format("Main plugin file '{0}' not found for plugin '{1}'", pluginDescriptor.PluginFileName, pluginDescriptor.SystemName));

                            pluginDescriptor.OriginalAssemblyFile = mainPluginFile;

                            //shadow copy main plugin file
                            pluginDescriptor.ReferencedAssembly = PerformFileDeploy(mainPluginFile);

                            //load all other referenced assemblies now
                            foreach (var plugin in pluginFiles
                                .Where(x => !x.Name.Equals(mainPluginFile.Name, StringComparison.InvariantCultureIgnoreCase))
                                .Where(x => !IsAlreadyLoaded(x)))
                                PerformFileDeploy(plugin);
                            
                            //init plugin type (only one plugin per assembly is allowed)
                            foreach (var t in pluginDescriptor.ReferencedAssembly.GetTypes())
                                if (typeof(IPlugin).IsAssignableFrom(t))
                                    if (!t.IsInterface)
                                        if (t.IsClass && !t.IsAbstract)
                                        {
                                            pluginDescriptor.PluginType = t;
                                            break;
                                        }

                            referencedPlugins.Add(pluginDescriptor);
                        }
                        catch (ReflectionTypeLoadException ex)
                        {
                            //add a plugin name. this way we can easily identify a problematic plugin
                            var msg = string.Format("Plugin '{0}'. ", pluginDescriptor.FriendlyName);
                            foreach (var e in ex.LoaderExceptions)
                                msg += e.Message + Environment.NewLine;

                            var fail = new Exception(msg, ex);
                            throw fail;
                        }
                        catch (Exception ex)
                        {
                            //add a plugin name. this way we can easily identify a problematic plugin
                            var msg = string.Format("Plugin '{0}'. {1}", pluginDescriptor.FriendlyName, ex.Message);

                            var fail = new Exception(msg, ex);
                            throw fail;
                        }
                    }
                }
                catch (Exception ex)
                {
                    var msg = string.Empty;
                    for (var e = ex; e != null; e = e.InnerException)
                        msg += e.Message + Environment.NewLine;

                    var fail = new Exception(msg, ex);
                    throw fail;
                }


                ReferencedPlugins = referencedPlugins;
                IncompatiblePlugins = incompatiblePlugins;

                // Log plugin loading summary
                Debug.WriteLine($"Plugin loading completed. Loaded {referencedPlugins.Count} plugins, {incompatiblePlugins.Count} incompatible.");
                if (incompatiblePlugins.Count > 0)
                {
                    Debug.WriteLine($"Incompatible plugins: {string.Join(", ", incompatiblePlugins)}");
                }
            }
        }

        /// <summary>
        /// Mark plugin as installed
        /// </summary>
        /// <param name="systemName">Plugin system name</param>
        public static void MarkPluginAsInstalled(string systemName)
        {
            if (String.IsNullOrEmpty(systemName))
                throw new ArgumentNullException("systemName");

            var filePath = CommonHelper.MapPath(InstalledPluginsFilePath);
            if (!File.Exists(filePath))
                using (File.Create(filePath))
                {
                    //we use 'using' to close the file after it's created
                }


            var installedPluginSystemNames = PluginFileParser.ParseInstalledPluginsFile(GetInstalledPluginsFilePath());
            bool alreadyMarkedAsInstalled = installedPluginSystemNames
                                .FirstOrDefault(x => x.Equals(systemName, StringComparison.InvariantCultureIgnoreCase)) != null;
            if (!alreadyMarkedAsInstalled)
                installedPluginSystemNames.Add(systemName);
            PluginFileParser.SaveInstalledPluginsFile(installedPluginSystemNames, filePath);
        }

        /// <summary>
        /// Mark plugin as uninstalled
        /// </summary>
        /// <param name="systemName">Plugin system name</param>
        public static void MarkPluginAsUninstalled(string systemName)
        {
            if (String.IsNullOrEmpty(systemName))
                throw new ArgumentNullException("systemName");

            var filePath = CommonHelper.MapPath(InstalledPluginsFilePath);
            if (!File.Exists(filePath))
                using (File.Create(filePath))
                {
                    //we use 'using' to close the file after it's created
                }


            var installedPluginSystemNames = PluginFileParser.ParseInstalledPluginsFile(GetInstalledPluginsFilePath());
            bool alreadyMarkedAsInstalled = installedPluginSystemNames
                                .FirstOrDefault(x => x.Equals(systemName, StringComparison.InvariantCultureIgnoreCase)) != null;
            if (alreadyMarkedAsInstalled)
                installedPluginSystemNames.Remove(systemName);
            PluginFileParser.SaveInstalledPluginsFile(installedPluginSystemNames, filePath);
        }

        /// <summary>
        /// Mark all plugins as uninstalled
        /// </summary>
        public static void MarkAllPluginsAsUninstalled()
        {
            var filePath = CommonHelper.MapPath(InstalledPluginsFilePath);
            if (!File.Exists(filePath))
                using (File.Create(filePath))
                {
                    //we use 'using' to close the file after it's created
                }

            PluginFileParser.SaveInstalledPluginsFile(new List<string>(), filePath);
        }

        /// <summary>
        /// Find a plugin by some type which is located into that assembly. Used when we do not know the plugin name\directory
        /// </summary>
        /// <param name="typeInAssembly">Type located into plugin assembly</param>
        /// <returns>Plugin descriptor</returns>
        public static PluginDescriptor FindPluginByType(Type typeInAssembly)
        {
            if (typeInAssembly == null)
                throw new ArgumentNullException("typeInAssembly");

            if (ReferencedPlugins == null)
                return null;

            foreach (var plugin in ReferencedPlugins)
                if (plugin.ReferencedAssembly == typeInAssembly.Assembly)
                    return plugin;

            return null;
        }

        /// <summary>
        /// Get all description files
        /// </summary>
        /// <returns>Description file infos</returns>
        public static IEnumerable<KeyValuePair<FileInfo, PluginDescriptor>> GetDescriptionFilesAndDescriptors(DirectoryInfo rootPluginsFolder)
        {
            var result = new List<KeyValuePair<FileInfo, PluginDescriptor>>();

            if (rootPluginsFolder == null)
                throw new ArgumentNullException("rootPluginsFolder");

            if (!rootPluginsFolder.Exists)
                throw new DirectoryNotFoundException(rootPluginsFolder.FullName);

            foreach (var descriptionFile in GetDescriptionFiles(rootPluginsFolder))
            {
                PluginDescriptor descriptor;
                try
                {
                    descriptor = PluginFileParser.ParsePluginDescriptionFile(descriptionFile.FullName);
                }
                catch
                {
                    continue;
                }

                result.Add(new KeyValuePair<FileInfo, PluginDescriptor>(descriptionFile, descriptor));
            }

            return result;
        }

        /// <summary>
        /// Get all description files
        /// </summary>
        /// <returns>Description file infos</returns>
        public static IEnumerable<FileInfo> GetDescriptionFiles(DirectoryInfo rootPluginsFolder)
        {
            if (rootPluginsFolder == null)
                throw new ArgumentNullException("rootPluginsFolder");

            if (!rootPluginsFolder.Exists)
                throw new DirectoryNotFoundException(rootPluginsFolder.FullName);

            var result = new List<FileInfo>();
            foreach (var directoryInfo in rootPluginsFolder.GetDirectories())
            {
                var files = directoryInfo.GetFiles("Description.txt", SearchOption.TopDirectoryOnly);
                result.AddRange(files);
            }

            return result;
        }

        #endregion

        #region Utility methods

        /// <summary>
        /// Get the installed plugins file path
        /// </summary>
        /// <returns>Path</returns>
        private static string GetInstalledPluginsFilePath()
        {
            var filePath = CommonHelper.MapPath(InstalledPluginsFilePath);
            return filePath;
        }

        /// <summary>
        /// Perform file deploy - shadow copies a plugin assembly using AssemblyLoadContext for .NET 8
        /// </summary>
        /// <param name="plug">Plugin file info</param>
        /// <returns>Assembly</returns>
        private static Assembly PerformFileDeploy(FileInfo plug)
        {
            if (plug == null)
                throw new ArgumentNullException("plug");

            var shadowCopyPluginFolder = new DirectoryInfo(Path.Combine(_shadowCopyFolder.FullName, plug.Directory.Name));
            var shadowCopyPluginFilePath = Path.Combine(shadowCopyPluginFolder.FullName, plug.Name);

            var skipShadowCopy = false;
            if (shadowCopyPluginFolder.Exists && File.Exists(shadowCopyPluginFilePath))
            {
                //Compare file write times as an optimization
                var areFilesIdentical = shadowCopyPluginFolder.CreationTimeUtc.AddSeconds(1) >= plug.CreationTimeUtc &&
                                        File.GetLastWriteTimeUtc(shadowCopyPluginFilePath).AddSeconds(1) >= plug.LastWriteTimeUtc;

                if (areFilesIdentical)
                {
                    skipShadowCopy = true;
                }
            }

            if (!skipShadowCopy)
            {
                //shadow copy
                shadowCopyPluginFolder.Create();
                File.Copy(plug.FullName, shadowCopyPluginFilePath, true);
            }

            // Load using the default AssemblyLoadContext with dependency resolver for .NET 8
            try
            {
                var shadowLoadContext = AssemblyLoadContext.GetLoadContext(typeof(PluginManager).Assembly) ?? AssemblyLoadContext.Default;
                
                // Create an AssemblyDependencyResolver for the shadow copied assembly
                var resolver = new AssemblyDependencyResolver(shadowCopyPluginFilePath);
                shadowLoadContext.Resolving += (context, assemblyName) =>
                {
                    string assemblyPath = resolver.ResolveAssemblyToPath(assemblyName);
                    if (assemblyPath != null)
                    {
                        try
                        {
                            return context.LoadFromAssemblyPath(assemblyPath);
                        }
                        catch
                        {
                            return null;
                        }
                    }
                    return null;
                };

                return shadowLoadContext.LoadFromAssemblyPath(shadowCopyPluginFilePath);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error loading plugin assembly '{plug.Name}': {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Used to check if a plugin assembly is already loaded in the current load context
        /// .NET 8 compatible version using AssemblyLoadContext instead of AppDomain
        /// </summary>
        private static bool IsAlreadyLoaded(FileInfo plug)
        {
            if (plug == null)
                throw new ArgumentNullException("plug");

            try
            {
                var assemblyName = AssemblyName.GetAssemblyName(plug.FullName);
                var fileName = assemblyName.Name;
                
                // Check in the current load context
                var loadContext = AssemblyLoadContext.GetLoadContext(typeof(PluginManager).Assembly) ?? AssemblyLoadContext.Default;
                foreach (var loadedAssembly in loadContext.Assemblies)
                {
                    if (loadedAssembly.GetName().Name == fileName)
                    {
                        return true;
                    }
                }
                return false;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Indicates whether the folder is a bin folder for a package
        /// </summary>
        private static bool IsPackagePluginFolder(DirectoryInfo folder)
        {
            if (folder == null)
                throw new ArgumentNullException("folder");
            if (folder.Parent == null)
                return false;

            if (folder.Name != "bin")
                return false;

            var parent = folder.Parent.Name;
            return !parent.Equals("plugins", StringComparison.InvariantCultureIgnoreCase);
        }

        #endregion
    }
}
