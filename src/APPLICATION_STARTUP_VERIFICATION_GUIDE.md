# Application Startup Verification Guide

## Overview

This document describes how to verify that the migrated nopCommerce ASP.NET Core application initializes and starts cleanly without critical errors.

## Key Startup Components

### 1. **Program.cs Main Entry Point**
- **File**: `src/Presentation/Nop.Web/Program.cs`
- **Responsibility**: Application initialization, DI container setup, middleware configuration
- **Startup Sequence**:
  1. ConfigureLogging() - Sets up console and debug logging
  2. ConfigureServices() - Registers all services and Autofac
  3. Build application with WebApplication.CreateBuilder()
  4. ConfigurePipeline() - Sets up middleware pipeline
  5. InitializeNopEngine() - Creates AspNetCoreEngine and sets EngineContext.Current
  6. InitializeApplication() - Runs application startup tasks
  7. app.Run() - Starts listening for HTTP requests

### 2. **AspNetCoreEngine Implementation**
- **File**: `src/Presentation/Nop.Web/Program.cs` (inner class)
- **Purpose**: Adapter that implements IEngine interface using ASP.NET Core IServiceProvider
- **Key Methods**:
  - `ContainerManager` property: Provides Autofac container access for backward compatibility
  - `Resolve<T>()`: Uses IServiceProvider.GetRequiredService()
  - `ResolveAll<T>()`: Uses IServiceProvider.GetServices()
- **LifetimeScope Handling**: Properly wraps Autofac ILifetimeScope through AspNetCoreSafeContainerManager

### 3. **AspNetCoreSafeContainerManager**
- **Purpose**: Makes ContainerManager work with ASP.NET Core by:
  - Accepting ILifetimeScope instead of IContainer
  - Handling request-scoped dependencies via HttpContext.Items
  - Providing fallback for non-HTTP contexts (background tasks)
- **HTTP Context Handling**: Caches IHttpContextAccessor to avoid circular dependencies

### 4. **Configuration Loading**
- **Sources** (in priority order):
  1. `appsettings.json` - Base configuration
  2. `appsettings.{Environment}.json` - Environment-specific overrides
  3. Environment variables - Runtime overrides
- **Sections**:
  - `ConnectionStrings:DefaultConnection` - Database connection
  - `NopConfig` - nopCommerce custom settings
  - `Logging` - Logging configuration
  - `AppSettings` - Legacy web.config settings

### 5. **Middleware Pipeline Order**
1. ExceptionHandlingMiddleware - Catches unhandled exceptions
2. DeveloperExceptionPage/ExceptionHandler - Shows error details
3. HTTPS redirection
4. Static files middleware
5. InstallDetectionMiddleware - Redirects to install if needed
6. Routing
7. Authentication middleware
8. Authorization middleware
9. Session middleware
10. CultureMiddleware - Sets culture/language

## Startup Verification Checklist

### Pre-Startup Verification

- [ ] **Configuration Files Exist**
  - [ ] `src/Presentation/Nop.Web/appsettings.json` exists
  - [ ] `src/Presentation/Nop.Web/appsettings.Development.json` exists (for dev environment)
  - [ ] Database connection string is configured in appsettings.json

- [ ] **Project Files Valid**
  - [ ] `src/Presentation/Nop.Web/Nop.Web.csproj` is valid and has all required package references
  - [ ] `src/Presentation/Nop.Web/Program.cs` compiles without errors
  - [ ] All NuGet packages are restored (run `dotnet restore`)

- [ ] **Plugin Directory Structure**
  - [ ] `src/Presentation/Nop.Web/Plugins/Bin/` directory exists (can be empty initially)
  - [ ] Plugin assemblies can be in this directory but are optional

- [ ] **Database Setup**
  - [ ] SQL Server instance is accessible at the configured connection string
  - [ ] Database can be auto-created or exists with proper schema
  - [ ] Appropriate user permissions are configured

### Startup Execution

#### Step 1: Start Application in Debug Mode

**Using Visual Studio:**
```
1. Open NopCommerce.sln in Visual Studio
2. Set Nop.Web as the startup project
3. Press F5 to start with debugging
4. Application should listen on https://localhost:5001 (or configured port)
```

**Using dotnet CLI:**
```bash
cd src/Presentation/Nop.Web
dotnet run --configuration Debug
```

#### Step 2: Monitor Startup Logs

**Expected Log Entries (in order):**
```
[Information] Nop.Web application starting up...
[Information] Configuring services...
[Information] Initializing Nop engine...
[Information] Nop engine initialized successfully
[Information] Running Application_Start equivalent initialization...
[Information] TLS 1.2 security protocol configured
[Information] Database is installed, running initialization tasks...
[Information] Task manager initialized and started
[Information] Application start logged
[Information] Application initialization completed successfully
[Information] Configuring middleware pipeline...
[Information] Custom exception handling middleware configured
[Information] Static files middleware configured
[Information] Install detection middleware configured
[Information] Authentication middleware configured
[Information] Authorization middleware configured
[Information] Session middleware configured
[Information] Culture/language middleware configured
[Information] Registering plugin routes via RoutePublisher...
[Information] Plugin routes registered successfully
[Information] Middleware pipeline configured successfully
[Information] Now listening on: https://localhost:5001
```

#### Step 3: Check for Errors/Warnings

**No Error Entries Should Appear**
- Check Visual Studio Output window
- Check browser console for JavaScript errors
- No exceptions should be logged

**Warning Entries Are Acceptable**
- Database warnings if schema migrations needed
- Missing optional features (e.g., Redis not available)
- Plugin-specific warnings

### Runtime Verification

#### Step 1: EngineContext Verification

**From Application Startup Logs:**
- Look for: `"Nop engine initialized successfully"`
- This indicates EngineContext.Current is properly set

**From Code (if accessible in debugger):**
```csharp
// Should not be null
var engine = EngineContext.Current;

// Should be AspNetCoreEngine instance
Assert.NotNull(engine);
Assert.IsType<AspNetCoreEngine>(engine);

// ContainerManager should be accessible
var containerManager = engine.ContainerManager;
Assert.NotNull(containerManager);
```

#### Step 2: Service Resolution Verification

**Core Services That Must Be Resolvable:**
```csharp
var engine = EngineContext.Current;

// IRepository<T> and related services
IRepository<Customer> customerRepo = engine.Resolve<IRepository<Customer>>();
Assert.NotNull(customerRepo);

// IWorkContext for multi-tenant/culture support
IWorkContext workContext = engine.Resolve<IWorkContext>();
Assert.NotNull(workContext);

// IService implementations
ICategoryService categoryService = engine.Resolve<ICategoryService>();
Assert.NotNull(categoryService);

// ILogger for logging
ILogger logger = engine.Resolve<ILogger>();
Assert.NotNull(logger);

// IMapper for AutoMapper
IMapper mapper = engine.Resolve<IMapper>();
Assert.NotNull(mapper);

// IConfiguration for settings
IConfiguration configuration = engine.Resolve<IConfiguration>();
Assert.NotNull(configuration);
```

#### Step 3: First HTTP Request Verification

**Test Homepage Access:**
```
1. Open browser to https://localhost:5001
2. Expected response: 200 OK with HTML content
3. No 500 Internal Server Error
4. No unhandled exception in logs
```

**Test Install Page (if database not installed):**
```
1. If database not installed, app should redirect to /install
2. Install page should be accessible
3. Installation wizard should start without errors
```

#### Step 4: Assembly Loading Verification

**From Startup Logs:**
- Look for: `"Loading plugin assemblies from: ..."`
- Look for: `"Successfully loaded plugin assembly: ..."`
- No `"Failed to load plugin assembly"` entries (unless expected)

**No Type Resolution Errors:**
- No `"FileNotFoundException"` or `"TypeLoadException"` in logs
- No missing dependency errors

#### Step 5: Middleware Initialization Verification

**All Middleware Should Be Configured:**
```
[Information] Custom exception handling middleware configured
[Information] Using developer exception page
[Information] Static files middleware configured
[Information] Install detection middleware configured
[Information] Authentication middleware configured
[Information] Authorization middleware configured
[Information] Session middleware configured
[Information] Culture/language middleware configured
[Information] Plugin routes registered successfully
[Information] Middleware pipeline configured successfully
```

## Troubleshooting Startup Issues

### Issue: "Service provider must be Autofac service provider"
- **Cause**: AspNetCoreEngine didn't receive AutofacServiceProvider
- **Solution**: Verify `builder.Host.UseServiceProviderFactory(new AutofacServiceProviderFactory(...))` is called in ConfigureServices

### Issue: "No parameterless constructor found"
- **Cause**: A service requires constructor parameters but they're not registered
- **Solution**: Check IDependencyRegistrar implementations for missing registrations
- **Check**: Look in Libraries/Nop.Services/Infrastructure/DependencyRegistrar.cs and other registrars

### Issue: "Database is not installed" and install fails
- **Cause**: Connection string is invalid or SQL Server is not accessible
- **Solution**: 
  1. Verify connection string in appsettings.json
  2. Test SQL Server connectivity: `sqlcmd -S <server> -U <user> -P <password>`
  3. Ensure user has CREATE DATABASE permission

### Issue: HttpContext is null in middleware
- **Cause**: Trying to access HttpContext outside of request context
- **Solution**: Wrap in try-catch or check for null
- **Example**:
```csharp
var httpContextAccessor = EngineContext.Current.Resolve<IHttpContextAccessor>();
if (httpContextAccessor?.HttpContext != null) {
    // Safe to access HttpContext
}
```

### Issue: Plugin routes not registering
- **Cause**: Plugin assemblies not in Plugins/Bin or IRouteProvider not implemented
- **Solution**:
  1. Verify plugins copied to Plugins/Bin during build
  2. Implement IRouteProvider in plugin
  3. Check plugin install status in database

### Issue: AutoMapper configuration errors
- **Cause**: IMapperConfiguration implementations have errors
- **Solution**:
  1. Check validation errors in ConfigureAutoMapper debug output
  2. Verify all CreateMap() calls have proper source/destination types
  3. Test mapping manually: `IMapper mapper = EngineContext.Current.Resolve<IMapper>()`

## Performance Expectations

**Typical Startup Time (First Run):**
- With empty database and no plugins: 3-5 seconds
- With populated database: 5-10 seconds
- First request after startup may be slower due to JIT compilation and lazy loading

**Subsequent Requests:**
- Should complete in <100ms for typical operations
- Database queries may add latency based on query complexity

## Success Criteria

The application startup is successful when:

1. ✅ Application starts without throwing unhandled exceptions
2. ✅ EngineContext.Current is initialized and not null
3. ✅ AspNetCoreEngine is created and accessible via EngineContext.Current
4. ✅ Core services (IRepository, IService, IMapper, etc.) can be resolved
5. ✅ All project assemblies load without missing type errors
6. ✅ All plugin assemblies load successfully (or with expected failures)
7. ✅ Application logs show no ERROR level entries during startup
8. ✅ First HTTP request completes successfully (200 OK or expected redirect)
9. ✅ Middleware pipeline is fully configured
10. ✅ Startup completes within reasonable time (<10 seconds)

## Additional Resources

- **Configuration Migration**: See `CONFIGURATION_MIGRATION_SUMMARY.md`
- **EF6 Context Verification**: See `EF6_CONTEXT_VERIFICATION.md`
- **Dependency Registration**: Check `src/Libraries/Nop.Services/Infrastructure/DependencyRegistrar.cs`
- **ASP.NET Core Migration**: See `ASPNETCORE_AUTHENTICATION_MIGRATION.md`

## Next Steps

After successful startup verification:
1. Test plugin discovery and loading (Task 29)
2. Run integration tests
3. Test database operations
4. Verify authentication and authorization
5. Load test the application

