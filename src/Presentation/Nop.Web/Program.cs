using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Loader;
using System.Threading;
using Autofac;
using Autofac.Extensions.DependencyInjection;
using AutoMapper;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Nop.Core;
using Nop.Core.Configuration;
using Nop.Core.Data;
using Nop.Data;
using Nop.Core.Infrastructure;
using Nop.Core.Infrastructure.DependencyManagement;
using Nop.Core.Infrastructure.Mapper;
using Nop.Services.Logging;
using Nop.Web.Framework.Mvc.Routes;

namespace Nop.Web
{
    /// <summary>
    /// Program class for ASP.NET Core application startup
    /// </summary>
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Configure logging
            ConfigureLogging(builder);

            // Configure services
            ConfigureServices(builder);

            // Build the application
            var app = builder.Build();

            // Configure the HTTP request pipeline
            ConfigurePipeline(app);

            // Initialize the Nop engine and context
            InitializeNopEngine(app.Services);

            // Initialize Application_Start equivalent logic
            InitializeApplication(app.Services);

            app.Run();
        }

        /// <summary>
        /// Configure logging for the application
        /// </summary>
        private static void ConfigureLogging(WebApplicationBuilder builder)
        {
            builder.Logging.ClearProviders();
            builder.Logging.AddConsole();
            builder.Logging.AddDebug();

            var logger = builder.Services.BuildServiceProvider().GetRequiredService<ILogger<Program>>();
            logger.LogInformation("Nop.Web application starting up...");
        }

        /// <summary>
        /// Configure services and dependency injection
        /// </summary>
        private static void ConfigureServices(WebApplicationBuilder builder)
        {
            // Load Nop configuration
            NopConfig nopConfig = LoadNopConfig();

            // Register IConfiguration as singleton in the service collection
            // This ensures all services can access configuration via dependency injection
            builder.Services.AddSingleton<IConfiguration>(builder.Configuration);

            // Add HTTP context accessor for accessing HttpContext in services
            builder.Services.AddHttpContextAccessor();

            // Add session middleware configuration
            builder.Services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromMinutes(20);
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
            });

            // Add authentication middleware (cookie-based)
            // Configure cookie authentication with proper settings
            builder.Services.AddAuthentication("Cookies")
                .AddCookie("Cookies", options =>
                {
                    // Cookie configuration matching nopCommerce requirements
                    options.Cookie.Name = "NOPCOMMERCE.AUTH";
                    options.Cookie.HttpOnly = true;
                    options.Cookie.SecurePolicy = Microsoft.AspNetCore.Http.CookieSecurePolicy.SameAsRequest;
                    options.Cookie.SameSite = Microsoft.AspNetCore.Http.SameSiteMode.Lax;
                    
                    // Authentication paths
                    options.LoginPath = "/login";
                    options.LogoutPath = "/logout";
                    options.AccessDeniedPath = "/access-denied";
                    
                    // Timeout settings (30 days for persistent cookies)
                    options.ExpireTimeSpan = TimeSpan.FromDays(30);
                    options.SlidingExpiration = true;
                });

            // Add authorization
            builder.Services.AddAuthorization();

            // Add controllers with Razor view options for theme support
            var controllerBuilder = builder.Services.AddControllers(options =>
                {
                    // Add FluentValidation filter for model validation
                    options.Filters.Add(typeof(Nop.Web.Framework.Mvc.FluentValidationFilter));
                    
                    // Add custom model binder providers
                    // CommaSeparatedModelBinder should be checked first
                    options.ModelBinderProviders.Insert(0, new Nop.Web.Framework.Mvc.CommaSeparatedModelBinderProvider());
                    // NopModelBinder for BaseNopModel types
                    options.ModelBinderProviders.Insert(1, new Nop.Web.Framework.Mvc.NopModelBinderProvider());
                })
                .AddRazorOptions(options =>
                {
                    // Register the theme-aware view location expander
                    options.ViewLocationExpanders.Add(new Nop.Web.Framework.Themes.ThemeViewLocationExpander());
                });
            
            // Add Newtonsoft.Json support for controllers
            controllerBuilder.AddNewtonsoftJson(options =>
            {
                // Configure Newtonsoft.Json settings for serialization
                options.SerializerSettings.DateFormatString = "yyyy-MM-ddTHH:mm:ss";
                options.SerializerSettings.DateTimeZoneHandling = Newtonsoft.Json.DateTimeZoneHandling.Unspecified;
                options.SerializerSettings.NullValueHandling = Newtonsoft.Json.NullValueHandling.Ignore;
            });

            // Register Autofac as the service provider factory
            builder.Host.UseServiceProviderFactory(new AutofacServiceProviderFactory(containerBuilder =>
            {
                // Register core services and configuration
                RegisterCoreServices(containerBuilder, nopConfig, builder.Configuration);

                // Discover and register dependencies from plugins and core assemblies
                RegisterDependencies(containerBuilder, nopConfig, builder.Configuration);

                // Discover and configure AutoMapper profiles
                ConfigureAutoMapper(containerBuilder, nopConfig);
            }));

            // Add core services to the ASP.NET Core service collection
            builder.Services.AddSingleton(nopConfig);
        }

        /// <summary>
        /// Load Nop configuration from appsettings.json
        /// </summary>
        private static NopConfig LoadNopConfig()
        {
            try
            {
                // Build a configuration from appsettings.json
                var configBuilder = new ConfigurationBuilder()
                    .SetBasePath(AppContext.BaseDirectory)
                    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                    .AddJsonFile($"appsettings.{GetEnvironmentName()}.json", optional: true, reloadOnChange: true)
                    .AddEnvironmentVariables();

                var configuration = configBuilder.Build();

                // Bind the NopConfig section to the NopConfig object
                var nopConfig = new NopConfig();
                var nopConfigSection = configuration.GetSection("NopConfig");
                
                if (nopConfigSection.Exists())
                {
                    // Manually bind configuration values
                    var startup = nopConfigSection.GetSection("Startup");
                    if (startup.Exists())
                    {
                        nopConfig.IgnoreStartupTasks = startup.GetValue<bool>("IgnoreStartupTasks", false);
                    }

                    var redisCaching = nopConfigSection.GetSection("RedisCaching");
                    if (redisCaching.Exists())
                    {
                        nopConfig.RedisCachingEnabled = redisCaching.GetValue<bool>("Enabled", false);
                        nopConfig.RedisCachingConnectionString = redisCaching.GetValue<string>("ConnectionString", "localhost");
                    }

                    var userAgentStrings = nopConfigSection.GetSection("UserAgentStrings");
                    if (userAgentStrings.Exists())
                    {
                        nopConfig.UserAgentStringsPath = userAgentStrings.GetValue<string>("databasePath", "~/App_Data/browscap.xml");
                        nopConfig.CrawlerOnlyUserAgentStringsPath = userAgentStrings.GetValue<string>("crawlersOnlyDatabasePath", "~/App_Data/browscap.crawlersonly.xml");
                    }

                    var supportPreviousVersions = nopConfigSection.GetSection("SupportPreviousNopcommerceVersions");
                    if (supportPreviousVersions.Exists())
                    {
                        nopConfig.SupportPreviousNopcommerceVersions = supportPreviousVersions.GetValue<bool>("Enabled", true);
                    }

                    var webFarms = nopConfigSection.GetSection("WebFarms");
                    if (webFarms.Exists())
                    {
                        nopConfig.MultipleInstancesEnabled = webFarms.GetValue<bool>("MultipleInstancesEnabled", false);
                        nopConfig.RunOnAzureWebApps = webFarms.GetValue<bool>("RunOnAzureWebApps", false);
                    }

                    var azureStorage = nopConfigSection.GetSection("AzureBlobStorage");
                    if (azureStorage.Exists())
                    {
                        nopConfig.AzureBlobStorageConnectionString = azureStorage.GetValue<string>("ConnectionString", "");
                        nopConfig.AzureBlobStorageContainerName = azureStorage.GetValue<string>("ContainerName", "");
                        nopConfig.AzureBlobStorageEndPoint = azureStorage.GetValue<string>("EndPoint", "");
                    }

                    var installation = nopConfigSection.GetSection("Installation");
                    if (installation.Exists())
                    {
                        nopConfig.DisableSampleDataDuringInstallation = installation.GetValue<bool>("DisableSampleDataDuringInstallation", false);
                        nopConfig.UseFastInstallationService = installation.GetValue<bool>("UseFastInstallationService", false);
                        nopConfig.PluginsIgnoredDuringInstallation = installation.GetValue<string>("PluginsIgnoredDuringInstallation", "");
                    }
                }

                return nopConfig;
            }
            catch (Exception ex)
            {
                // Log error and return default configuration
                System.Diagnostics.Debug.WriteLine($"Error loading NopConfig from appsettings.json: {ex.Message}");
                return new NopConfig();
            }
        }

        /// <summary>
        /// Get the current environment name (Development, Production, etc.)
        /// </summary>
        private static string GetEnvironmentName()
        {
            return Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Production";
        }

        /// <summary>
        /// Register core services in the Autofac container
        /// </summary>
        private static void RegisterCoreServices(ContainerBuilder builder, NopConfig config, IConfiguration configuration)
        {
            // Register configuration
            builder.RegisterInstance(config).As<NopConfig>().SingleInstance();
            
            // Register IConfiguration from ASP.NET Core for access to appsettings.json
            builder.RegisterInstance(configuration).As<IConfiguration>().SingleInstance();

            // Register type finder
            var typeFinder = new WebAppTypeFinder();
            builder.RegisterInstance(typeFinder).As<ITypeFinder>().SingleInstance();
            
            // Register DataSettingsManager with IConfiguration
            builder.Register<DataSettings>(c =>
            {
                var config_inst = c.Resolve<IConfiguration>();
                var dataSettingsManager = new DataSettingsManager(config_inst);
                return dataSettingsManager.LoadSettings();
            }).InstancePerLifetimeScope();
        }

        /// <summary>
        /// Discover and register all IDependencyRegistrar implementations
        /// </summary>
        private static void RegisterDependencies(ContainerBuilder builder, NopConfig config, IConfiguration configuration)
        {
            var typeFinder = new WebAppTypeFinder();

            // Load plugin assemblies from Plugins/Bin directory
            LoadPluginAssemblies(typeFinder);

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
                    // Log but don't fail if a registrar cannot be instantiated
                    System.Diagnostics.Debug.WriteLine($"Failed to instantiate dependency registrar {registrarType.Name}: {ex.Message}");
                }
            }

            // Sort by order (ascending)
            registrars = registrars.OrderBy(r => r.Order).ToList();

            // Invoke Register method on each registrar
            foreach (var registrar in registrars)
            {
                try
                {
                    registrar.Register(builder, typeFinder, config);
                }
                catch (Exception ex)
                {
                    // Log but don't fail if registration fails
                    System.Diagnostics.Debug.WriteLine($"Failed to register dependencies from {registrar.GetType().Name}: {ex.Message}");
                }
            }
        }

        /// <summary>
        /// Load plugin assemblies from the Plugins/Bin directory for .NET 8 with proper dependency resolution
        /// </summary>
        private static void LoadPluginAssemblies(ITypeFinder typeFinder)
        {
            try
            {
                // Construct the path to the Plugins/Bin directory
                var pluginsPath = Path.Combine(AppContext.BaseDirectory, "Plugins", "Bin");

                if (!Directory.Exists(pluginsPath))
                {
                    System.Diagnostics.Debug.WriteLine("No Plugins/Bin directory found. Skipping plugin assembly loading.");
                    return; // No plugins directory, which is fine
                }

                System.Diagnostics.Debug.WriteLine($"Loading plugin assemblies from: {pluginsPath}");

                // Get all DLL files in the Plugins/Bin directory
                var pluginAssemblyFiles = Directory.GetFiles(pluginsPath, "*.dll", SearchOption.AllDirectories)
                    .OrderBy(x => x) // Process in predictable order
                    .ToList();

                if (pluginAssemblyFiles.Count == 0)
                {
                    System.Diagnostics.Debug.WriteLine("No plugin assemblies found in Plugins/Bin directory.");
                    return;
                }

                System.Diagnostics.Debug.WriteLine($"Found {pluginAssemblyFiles.Count} plugin assemblies to load");

                // Get the current assembly load context for loading plugins
                var loadContext = System.Runtime.Loader.AssemblyLoadContext.GetLoadContext(typeof(Program).Assembly) 
                    ?? System.Runtime.Loader.AssemblyLoadContext.Default;

                // Dictionary to track loaded assemblies for dependency resolution
                var loadedAssemblies = new Dictionary<string, Assembly>(StringComparer.OrdinalIgnoreCase);
                
                // Pre-populate with already loaded assemblies
                foreach (var assembly in loadContext.Assemblies)
                {
                    var name = assembly.GetName().Name;
                    if (name != null && !loadedAssemblies.ContainsKey(name))
                    {
                        loadedAssemblies[name] = assembly;
                    }
                }

                // Load each assembly with dependency resolution
                foreach (var assemblyFile in pluginAssemblyFiles)
                {
                    try
                    {
                        var assemblyName = AssemblyName.GetAssemblyName(assemblyFile);
                        var name = assemblyName.Name;

                        // Skip if already loaded
                        if (loadedAssemblies.ContainsKey(name))
                        {
                            System.Diagnostics.Debug.WriteLine($"Assembly '{name}' already loaded, skipping.");
                            continue;
                        }

                        System.Diagnostics.Debug.WriteLine($"Loading plugin assembly: {name} from {assemblyFile}");

                        // Create an AssemblyDependencyResolver for this assembly to handle its dependencies
                        var resolver = new System.Runtime.Loader.AssemblyDependencyResolver(assemblyFile);

                        // Register a handler for resolving dependencies
                        System.Reflection.Assembly ResolveAssembly(System.Runtime.Loader.AssemblyLoadContext context, AssemblyName depName)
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
                                catch (Exception ex)
                                {
                                    System.Diagnostics.Debug.WriteLine($"Failed to load dependency '{depName.Name}' from '{depPath}': {ex.Message}");
                                }
                            }
                            return null;
                        }

                        // Temporarily register the resolver for this assembly load
                        loadContext.Resolving += ResolveAssembly;
                        try
                        {
                            var assembly = loadContext.LoadFromAssemblyPath(assemblyFile);
                            loadedAssemblies[name] = assembly;
                            System.Diagnostics.Debug.WriteLine($"Successfully loaded plugin assembly: {name}");
                        }
                        finally
                        {
                            // Unregister the resolver to avoid memory leaks
                            loadContext.Resolving -= ResolveAssembly;
                        }
                    }
                    catch (Exception ex)
                    {
                        // Log but don't fail if a plugin assembly cannot be loaded
                        System.Diagnostics.Debug.WriteLine($"Failed to load plugin assembly {Path.GetFileName(assemblyFile)}: {ex.Message}");
                    }
                }

                System.Diagnostics.Debug.WriteLine($"Plugin assembly loading completed. Loaded {loadedAssemblies.Count} assemblies total.");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading plugin assemblies: {ex.Message}");
            }
        }

        /// <summary>
        /// Discover and configure AutoMapper profiles
        /// </summary>
        private static void ConfigureAutoMapper(ContainerBuilder builder, NopConfig config)
        {
            var typeFinder = new WebAppTypeFinder();

            System.Diagnostics.Debug.WriteLine("Discovering AutoMapper configurations...");

            try
            {
                // Find all IMapperConfiguration implementations
                var mapperConfigTypes = typeFinder.FindClassesOfType<IMapperConfiguration>();
                var mapperConfigs = new List<IMapperConfiguration>();

                System.Diagnostics.Debug.WriteLine($"Found {mapperConfigTypes.Count()} IMapperConfiguration implementations");

                foreach (var configType in mapperConfigTypes)
                {
                    try
                    {
                        var instance = (IMapperConfiguration)Activator.CreateInstance(configType);
                        mapperConfigs.Add(instance);
                        System.Diagnostics.Debug.WriteLine($"Registered mapper configuration: {configType.Name}");
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"Failed to instantiate mapper configuration {configType.Name}: {ex.Message}");
                    }
                }

                // Sort by order (ascending)
                mapperConfigs = mapperConfigs.OrderBy(mc => mc.Order).ToList();

                // Collect all configuration actions
                var configurationActions = new List<Action<IMapperConfigurationExpression>>();
                foreach (var mapperConfig in mapperConfigs)
                {
                    try
                    {
                        configurationActions.Add(mapperConfig.GetConfiguration());
                        System.Diagnostics.Debug.WriteLine($"Added configuration from: {mapperConfig.GetType().Name} (Order: {mapperConfig.Order})");
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"Failed to get configuration from {mapperConfig.GetType().Name}: {ex.Message}");
                    }
                }

                // Also initialize the static AutoMapperConfiguration for backward compatibility
                // with code that uses AutoMapperConfiguration.Mapper directly
                AutoMapperConfiguration.Init(configurationActions);
                System.Diagnostics.Debug.WriteLine("Static AutoMapperConfiguration initialized");

                // Register AutoMapper with configuration actions in DI container
                builder.Register(context =>
                {
                    var configuration = new MapperConfiguration(cfg =>
                    {
                        foreach (var action in configurationActions)
                        {
                            action(cfg);
                        }
                    });
                    return configuration;
                }).SingleInstance();

                builder.Register(context =>
                    context.Resolve<MapperConfiguration>().CreateMapper()
                ).As<IMapper>().SingleInstance();

                System.Diagnostics.Debug.WriteLine("AutoMapper configured successfully");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Failed to configure AutoMapper: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Configure the HTTP request pipeline
        /// </summary>
        private static void ConfigurePipeline(WebApplication app)
        {
            var logger = app.Services.GetRequiredService<ILogger<Program>>();
            logger.LogInformation("Configuring middleware pipeline...");

            // 0. Custom exception handling middleware (for 404 error routing to PageNotFound action)
            app.UseMiddleware<ExceptionHandlingMiddleware>();
            logger.LogInformation("Custom exception handling middleware configured");

            // 1. Exception handling middleware
            if (app.Environment.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
                logger.LogInformation("Using developer exception page");
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
                logger.LogInformation("Using exception handler middleware");
            }

            // 2. HTTPS redirection
            app.UseHttpsRedirection();

            // 3. Static files middleware (CSS, JavaScript, images, fonts)
            app.UseStaticFiles();
            logger.LogInformation("Static files middleware configured");

            // 4. Custom install detection middleware (Application_BeginRequest replacement)
            app.UseMiddleware<InstallDetectionMiddleware>();
            logger.LogInformation("Install detection middleware configured");

            // 5. Routing
            app.UseRouting();

            // 6. Authentication middleware (cookie-based)
            app.UseAuthentication();
            logger.LogInformation("Authentication middleware configured");

            // 7. Authorization middleware
            app.UseAuthorization();
            logger.LogInformation("Authorization middleware configured");

            // 8. Session middleware
            app.UseSession();
            logger.LogInformation("Session middleware configured");

            // 9. Custom culture/language middleware (Application_AuthenticateRequest replacement)
            app.UseMiddleware<CultureMiddleware>();
            logger.LogInformation("Culture/language middleware configured");

            // 10. Register plugin-contributed routes via endpoint routing
            try
            {
                var typeFinder = app.Services.GetRequiredService<ITypeFinder>();
                var routePublisher = new RoutePublisher(typeFinder, logger);
                logger.LogInformation("Registering plugin routes via RoutePublisher...");
                routePublisher.RegisterRoutes(app);
                logger.LogInformation("Plugin routes registered successfully");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error registering plugin routes");
            }

            // 11. Controller routes
            app.MapControllers();

            // Configure area routes (Admin area)
            app.MapAreaControllerRoute(
                name: "AdminArea",
                areaName: "Administration",
                pattern: "admin/{controller=Home}/{action=Index}/{id?}");

            // Default route
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            logger.LogInformation("Middleware pipeline configured successfully");
        }

        /// <summary>
        /// Initialize the Nop engine and static context
        /// </summary>
        private static void InitializeNopEngine(IServiceProvider serviceProvider)
        {
            try
            {
                // Get the logger for startup diagnostics
                var logger = serviceProvider.GetRequiredService<ILogger<Program>>();

                logger.LogInformation("Initializing Nop engine...");

                // Create a service provider adapter for the engine
                var engine = new AspNetCoreEngine(serviceProvider);

                // Set the HTTP context accessor for the AspNetCoreSafeContainerManager
                var httpContextAccessor = serviceProvider.GetRequiredService<IHttpContextAccessor>();
                AspNetCoreSafeContainerManager.SetHttpContextAccessor(httpContextAccessor);

                // Set the static EngineContext.Current
                EngineContext.Replace(engine);

                logger.LogInformation("Nop engine initialized successfully");
            }
            catch (Exception ex)
            {
                var logger = serviceProvider.GetRequiredService<ILogger<Program>>();
                logger.LogError(ex, "Error initializing Nop engine");
                throw;
            }
        }

        /// <summary>
        /// Initialize application startup logic (replaces Application_Start from Global.asax)
        /// </summary>
        private static void InitializeApplication(IServiceProvider serviceProvider)
        {
            try
            {
                var logger = serviceProvider.GetRequiredService<ILogger<Program>>();
                logger.LogInformation("Running Application_Start equivalent initialization...");

                // Set TLS 1.2 for API providers
                System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12;
                logger.LogInformation("TLS 1.2 security protocol configured");

                // Check if database is installed
                bool databaseInstalled = DataSettingsHelper.DatabaseIsInstalled();

                if (databaseInstalled)
                {
                    logger.LogInformation("Database is installed, running initialization tasks...");

                    // Start scheduled tasks
                    try
                    {
                        var taskManager = Nop.Services.Tasks.TaskManager.Instance;
                        taskManager.Initialize();
                        taskManager.Start();
                        logger.LogInformation("Task manager initialized and started");
                    }
                    catch (Exception ex)
                    {
                        logger.LogError(ex, "Error initializing task manager");
                    }

                    // Log application start
                    try
                    {
                        var engine = EngineContext.Current;
                        var logService = engine.Resolve<ILogger>();
                        logService.Information("Application started", null, null);
                        logger.LogInformation("Application start logged");
                    }
                    catch (Exception ex)
                    {
                        logger.LogWarning(ex, "Could not log application start event");
                    }
                }
                else
                {
                    logger.LogInformation("Database not installed, skipping database-dependent initialization");
                }

                logger.LogInformation("Application initialization completed successfully");
            }
            catch (Exception ex)
            {
                var logger = serviceProvider.GetRequiredService<ILogger<Program>>();
                logger.LogError(ex, "Critical error during application initialization");
                throw;
            }
        }
    }

    /// <summary>
    /// ASP.NET Core implementation of IEngine
    /// </summary>
    public class AspNetCoreEngine : IEngine
    {
        private readonly IServiceProvider _serviceProvider;
        private ContainerManager _containerManager;
        private ILifetimeScope _autofacLifetimeScope;

        public AspNetCoreEngine(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider ?? throw new ArgumentNullException(nameof(serviceProvider));
        }

        public ContainerManager ContainerManager
        {
            get
            {
                if (_containerManager == null)
                {
                    // Get the Autofac lifetime scope from the service provider
                    if (_serviceProvider is AutofacServiceProvider autofacProvider)
                    {
                        _autofacLifetimeScope = autofacProvider.LifetimeScope;
                        
                        // Get the root container from the lifetime scope
                        // ILifetimeScope.ComponentRegistry.Parent gets us to the root container
                        if (_autofacLifetimeScope.ComponentRegistry.Parent != null)
                        {
                            // We're in a nested scope, get to the root
                            var rootScope = _autofacLifetimeScope;
                            while (rootScope.ComponentRegistry.Parent?.Parent != null)
                            {
                                rootScope = rootScope.ComponentRegistry.Parent as ILifetimeScope;
                                if (rootScope == null) break;
                            }
                            _containerManager = new AspNetCoreSafeContainerManager(rootScope);
                        }
                        else
                        {
                            // This is already the root scope/container
                            _containerManager = new AspNetCoreSafeContainerManager(_autofacLifetimeScope);
                        }
                    }
                    else
                    {
                        throw new InvalidOperationException("Service provider must be Autofac service provider");
                    }
                }

                return _containerManager;
            }
        }

        public void Initialize(NopConfig config)
        {
            // Initialization is performed in Program.cs
            // This method is kept for compatibility with IEngine interface
        }

        public T Resolve<T>() where T : class
        {
            return _serviceProvider.GetRequiredService<T>();
        }

        public object Resolve(Type type)
        {
            return _serviceProvider.GetRequiredService(type);
        }

        public T[] ResolveAll<T>()
        {
            return _serviceProvider.GetServices<T>().ToArray();
        }
    }

    /// <summary>
    /// ASP.NET Core-safe container manager wrapper for Autofac ILifetimeScope
    /// Provides ContainerManager-like functionality without depending on System.Web.HttpContext
    /// </summary>
    public class AspNetCoreSafeContainerManager : ContainerManager
    {
        private readonly ILifetimeScope _autofacScope;
        private static IHttpContextAccessor _httpContextAccessor;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="autofacScope">The Autofac lifetime scope (root or nested)</param>
        public AspNetCoreSafeContainerManager(ILifetimeScope autofacScope) : base((IContainer)autofacScope)
        {
            _autofacScope = autofacScope ?? throw new ArgumentNullException(nameof(autofacScope));
        }

        /// <summary>
        /// Set the HTTP context accessor (called from AspNetCoreEngine initialization)
        /// </summary>
        public static void SetHttpContextAccessor(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        /// <summary>
        /// Override Scope() to work properly with ASP.NET Core
        /// In ASP.NET Core, we don't have HttpContext.Current, so we use the lifetime scope directly
        /// </summary>
        public override ILifetimeScope Scope()
        {
            try
            {
                // In ASP.NET Core, we try to get the current request scope from the cached HttpContextAccessor
                if (_httpContextAccessor?.HttpContext != null)
                {
                    // Try to get or create a request lifetime scope
                    var httpContext = _httpContextAccessor.HttpContext;
                    var requestScopeKey = "Autofac.RequestLifetimeScope";
                    
                    if (httpContext.Items.TryGetValue(requestScopeKey, out var existingScope) && existingScope is ILifetimeScope requestScope)
                    {
                        return requestScope;
                    }
                    
                    // Create a new request scope
                    var newScope = _autofacScope.BeginLifetimeScope(Autofac.Core.Lifetime.MatchingScopeLifetimeTags.RequestLifetimeScopeTag);
                    httpContext.Items[requestScopeKey] = newScope;
                    return newScope;
                }
            }
            catch
            {
                // If we can't get HTTP context, fall through to default behavior
            }

            // Fallback: create a new lifetime scope for non-HTTP contexts (e.g., background tasks)
            try
            {
                return _autofacScope.BeginLifetimeScope(Autofac.Core.Lifetime.MatchingScopeLifetimeTags.RequestLifetimeScopeTag);
            }
            catch
            {
                // If we can't create a lifetime scope, return the root scope
                return _autofacScope;
            }
        }
    }

    /// <summary>
    /// Middleware for install detection and redirect logic
    /// Replaces Application_BeginRequest event handler from Global.asax
    /// </summary>
    public class InstallDetectionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<InstallDetectionMiddleware> _logger;

        public InstallDetectionMiddleware(RequestDelegate next, ILogger<InstallDetectionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                // Ignore static resources
                var path = context.Request.Path.Value?.ToLowerInvariant() ?? string.Empty;
                if (IsStaticResource(path))
                {
                    await _next(context);
                    return;
                }

                // Ignore keep-alive requests
                if (path.Contains("/keepalive/"))
                {
                    await _next(context);
                    return;
                }

                // Check if database is installed
                if (!DataSettingsHelper.DatabaseIsInstalled())
                {
                    // Redirect to install page if not already on it
                    if (!path.Contains("/install"))
                    {
                        _logger.LogInformation("Database not installed. Redirecting to install page.");
                        context.Response.Redirect("/install");
                        return;
                    }
                }

                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in install detection middleware");
                throw;
            }
        }

        /// <summary>
        /// Determines if the request is for a static resource
        /// </summary>
        private bool IsStaticResource(string path)
        {
            if (string.IsNullOrEmpty(path))
                return false;

            // Static resource extensions
            var staticExtensions = new[] { ".css", ".js", ".jpg", ".jpeg", ".png", ".gif", ".ico", ".woff", ".woff2", ".ttf", ".svg", ".eot", ".axd", ".ashx" };
            
            return staticExtensions.Any(ext => path.EndsWith(ext, StringComparison.OrdinalIgnoreCase));
        }
    }

    /// <summary>
    /// Middleware for setting culture/language per request
    /// Replaces Application_AuthenticateRequest event handler from Global.asax
    /// </summary>
    public class CultureMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<CultureMiddleware> _logger;

        public CultureMiddleware(RequestDelegate next, ILogger<CultureMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context, IWorkContext workContext)
        {
            try
            {
                // Ignore if database is not installed
                if (!DataSettingsHelper.DatabaseIsInstalled())
                {
                    await _next(context);
                    return;
                }

                var path = context.Request.Path.Value?.ToLowerInvariant() ?? string.Empty;

                // Ignore static resources
                if (IsStaticResource(path))
                {
                    await _next(context);
                    return;
                }

                // Ignore keep-alive requests
                if (path.Contains("/keepalive/"))
                {
                    await _next(context);
                    return;
                }

                // Check if this is admin area
                if (path.Contains("/admin"))
                {
                    // Admin area: Always set culture to 'en-US'
                    // This is required for Kendo UI grid to work correctly in editing decimal values
                    CommonHelper.SetTelerikCulture();
                }
                else
                {
                    // Public store: Set culture based on working language
                    try
                    {
                        var language = workContext.WorkingLanguage;
                        if (language != null && !string.IsNullOrEmpty(language.LanguageCulture))
                        {
                            var culture = new CultureInfo(language.LanguageCulture);
                            Thread.CurrentThread.CurrentCulture = culture;
                            Thread.CurrentThread.CurrentUICulture = culture;
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning(ex, "Error setting culture for public store");
                    }
                }

                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in culture middleware");
                throw;
            }
        }

        /// <summary>
        /// Determines if the request is for a static resource
        /// </summary>
        private bool IsStaticResource(string path)
        {
            if (string.IsNullOrEmpty(path))
                return false;

            var staticExtensions = new[] { ".css", ".js", ".jpg", ".jpeg", ".png", ".gif", ".ico", ".woff", ".woff2", ".ttf", ".svg", ".eot", ".axd", ".ashx" };
            return staticExtensions.Any(ext => path.EndsWith(ext, StringComparison.OrdinalIgnoreCase));
        }
    }

    /// <summary>
    /// Middleware for handling unhandled exceptions and logging
    /// Replaces Application_Error event handler from Global.asax
    /// Note: 404 errors are now handled by the default routing (404 responses from failed routing)
    /// </summary>
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;

        public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unhandled exception in middleware pipeline");
                
                // Log the exception using nopCommerce logger
                LogException(ex);

                // If response hasn't started, we can attempt to show error page
                if (!context.Response.HasStarted)
                {
                    context.Response.StatusCode = 500;
                    context.Response.ContentType = "text/html";
                    
                    try
                    {
                        // Write a basic error response
                        await context.Response.WriteAsync(
                            "<html><body><h1>An error occurred while processing your request.</h1>" +
                            "<p>The error has been logged. Please try again later.</p></body></html>");
                    }
                    catch
                    {
                        // If we can't write the response, just rethrow the original exception
                        throw;
                    }
                }
                else
                {
                    // Response already started, just rethrow
                    throw;
                }
            }
        }

        /// <summary>
        /// Log exception using nopCommerce logging infrastructure
        /// </summary>
        private void LogException(Exception exception)
        {
            if (exception == null)
                return;

            if (!DataSettingsHelper.DatabaseIsInstalled())
                return;

            try
            {
                var engine = EngineContext.Current;
                var logger = engine.Resolve<ILogger>();
                var workContext = engine.Resolve<IWorkContext>();

                logger.Error(exception.Message, exception, workContext?.CurrentCustomer);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Error logging exception through nopCommerce logger");
                // Don't throw a new exception if logging fails
            }
        }
    }
}
