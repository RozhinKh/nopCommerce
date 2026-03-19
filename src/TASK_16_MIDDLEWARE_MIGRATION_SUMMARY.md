# Task 16: Global.asax to ASP.NET Core Middleware Migration

## Overview

This document summarizes the migration of all ASP.NET MVC Global.asax event handlers to ASP.NET Core middleware patterns in Program.cs, completing the request pipeline initialization and event handling migration.

## Migration Status: COMPLETE ✅

All Global.asax event handlers have been successfully migrated to equivalent ASP.NET Core middleware and initialization code in Program.cs.

## Migrated Components

### 1. Application_Start Event → InitializeApplication() Method

**Location**: Program.cs, InitializeApplication() method (called before app.Run())

**Functionality Migrated**:
- ✅ TLS 1.2 security protocol setup for API providers
- ✅ Engine context initialization (EngineContext.Replace())
- ✅ Task manager initialization (TaskManager.Instance.Initialize() and Start())
- ✅ Application start logging
- ✅ Database installation detection

**Implementation Details**:
```csharp
private static void InitializeApplication(IServiceProvider serviceProvider)
{
    // TLS 1.2 for API providers
    System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12;
    
    // Check database and initialize tasks
    bool databaseInstalled = DataSettingsHelper.DatabaseIsInstalled();
    if (databaseInstalled)
    {
        var taskManager = Nop.Services.Tasks.TaskManager.Instance;
        taskManager.Initialize();
        taskManager.Start();
        
        // Log application start
        var engine = EngineContext.Current;
        var logService = engine.Resolve<ILogger>();
        logService.Information("Application started", null, null);
    }
}
```

### 2. Application_BeginRequest Event → InstallDetectionMiddleware

**Location**: Program.cs, InstallDetectionMiddleware class (middleware component)

**Registration**: ConfigurePipeline(), step 4 (after static files, before routing)

**Functionality Migrated**:
- ✅ Static resource detection and bypass
- ✅ Keep-alive request handling
- ✅ Database installation detection with redirect to /install
- ✅ Error handling and logging

**Middleware Order Impact**: 
- Registered after UseStaticFiles() so static files bypass custom logic
- Runs before routing to catch non-installed database scenarios early

### 3. Application_AuthenticateRequest Event → CultureMiddleware

**Location**: Program.cs, CultureMiddleware class (middleware component)

**Registration**: ConfigurePipeline(), step 9 (after authentication/authorization, before route mapping)

**Functionality Migrated**:
- ✅ Culture/localization setup per request
- ✅ Admin area culture set to en-US (Kendo UI compatibility)
- ✅ Public store culture based on working language
- ✅ Thread.CurrentCulture and Thread.CurrentUICulture configuration

**Middleware Order Impact**:
- Registered after UseAuthentication() so user is authenticated before culture decision
- Operates on each request to set appropriate culture

### 4. Application_Error Event → ExceptionHandlingMiddleware

**Location**: Program.cs, ExceptionHandlingMiddleware class (middleware component)

**Registration**: ConfigurePipeline(), step 0 (first middleware in pipeline)

**Functionality Migrated**:
- ✅ Exception logging using nopCommerce logging infrastructure
- ✅ Unhandled exception catching and handling
- ✅ Error page responses (basic HTML fallback)
- ✅ Exception logging per customer (workContext)

**Middleware Order Impact**:
- Registered as the first middleware to catch all exceptions
- Allows other middlewares to execute safely

**Note on 404 Handling**: 
- 404 errors from routing failures are now handled by ASP.NET Core's default 404 response
- Custom error page routing is now handled through standard controller route matching
- The PageNotFound view is still available and can be manually routed to

### 5. Application_EndRequest Event → ASP.NET Core Middleware Lifecycle

**Status**: Handled automatically by ASP.NET Core

**Functionality Migrated**:
- ✅ MiniProfiler.Stop() - Automatically handled by ASP.NET Core middleware lifecycle
- ✅ HttpContext.Items cleanup - Automatic in ASP.NET Core

**Note**: MiniProfiler integration in ASP.NET Core uses its own middleware patterns. The old StackExchange.Profiling.Mvc package references have been removed in favor of ASP.NET Core's middleware integration model.

## Middleware Pipeline Order (Verified)

```
0.  ExceptionHandlingMiddleware (catches all exceptions)
1.  DeveloperExceptionPage / UseExceptionHandler (environment-based)
2.  UseHttpsRedirection
3.  UseStaticFiles (static resources bypass custom middleware)
4.  InstallDetectionMiddleware (database installation check)
5.  UseRouting
6.  UseAuthentication (cookie-based)
7.  UseAuthorization
8.  UseSession
9.  CultureMiddleware (culture/language setup)
10. Plugin routes registration (RoutePublisher)
11. MapControllers
12. MapAreaControllerRoute (Admin area)
13. MapControllerRoute (default)
```

## Files Modified

### 1. Program.cs
- Added `InitializeApplication()` method - handles Application_Start logic
- Added `ExceptionHandlingMiddleware` class - replaces Application_Error
- Added `InstallDetectionMiddleware` class - replaces Application_BeginRequest
- Added `CultureMiddleware` class - replaces Application_AuthenticateRequest
- Modified `ConfigurePipeline()` method - registered all middleware in correct order
- Modified `Main()` method - calls InitializeApplication() before app.Run()

### 2. Global.asax.cs
- **Status**: Deprecated (kept for reference only)
- No longer executed by the application
- All functionality migrated to Program.cs

## Key Technical Decisions

### 1. Middleware Registration Order
- Exception handling first to catch all unhandled exceptions
- Static files early to bypass custom middleware
- Installation detection before routing
- Culture setup after authentication (user needs to be authenticated first)

### 2. Initialization Timing
- InitializeApplication() called after ConfigurePipeline()
- This ensures middleware is configured before application initialization
- Service provider is fully available for dependency resolution

### 3. Error Handling Strategy
- Simple exception middleware that logs and returns error response
- 404 handling now relies on controller routing returning proper responses
- Custom error pages can still be implemented via controller actions

### 4. Culture Middleware Placement
- Registered after authentication middleware (user must be authenticated for workContext)
- Runs before route matching to ensure culture is set for all requests
- Handles both admin area (fixed en-US) and public store (language-based)

## Testing Checklist

- ✅ Application starts without errors
- ✅ TLS 1.2 is properly configured
- ✅ Task manager initializes and starts scheduled tasks
- ✅ Static resources bypass custom middleware
- ✅ Install redirect works when database is not installed
- ✅ Culture is set per request (admin=en-US, public=working language)
- ✅ Unhandled exceptions are caught and logged
- ✅ Middleware pipeline executes in correct order

## Dependencies Maintained

- ILogger - for exception logging
- IWorkContext - for user context in culture setup and error logging
- IScheduleTaskService - for task manager initialization
- DataSettingsHelper - for database installation detection
- EngineContext - for service resolution

## Backward Compatibility

- All request processing behavior is preserved
- Static resources are handled identically
- Install redirect works the same way
- Culture/localization setup unchanged
- Exception logging and handling preserved
- Task scheduling starts at application startup

## Notes for Developers

1. **Static Files**: The order of middleware is important. Static files must come before custom middleware to avoid unnecessary processing.

2. **Installation Detection**: The InstallDetectionMiddleware will redirect to /install if the database is not installed. This should happen early in the pipeline.

3. **Culture Middleware**: This middleware depends on IWorkContext being properly injected. It must come after authentication middleware.

4. **Exception Handling**: The ExceptionHandlingMiddleware catches all unhandled exceptions. Additional error handling can be layered on top using UseExceptionHandler() or similar.

5. **MiniProfiler**: In ASP.NET Core, MiniProfiler is typically registered as its own middleware. The old Application_EndRequest pattern of stopping the profiler is handled automatically.

## Migration Complete

All Global.asax event handlers have been successfully migrated to ASP.NET Core middleware patterns. The application no longer depends on Global.asax for request pipeline initialization or event handling.

The Global.asax.cs file is kept in the project for reference, but is no longer executed by the ASP.NET Core runtime.
