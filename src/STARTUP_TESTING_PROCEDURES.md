# Startup Testing Procedures

## Manual Testing Steps

### Environment Setup

Before starting the application, ensure:

1. **Visual Studio Setup** (if using VS)
   ```
   - Visual Studio 2022 or later
   - .NET 8 SDK installed
   - NopCommerce.sln opened
   ```

2. **Command Line Setup** (if using dotnet CLI)
   ```bash
   # From project root
   cd src/Presentation/Nop.Web
   
   # Verify .NET SDK version
   dotnet --version  # Should be 8.0 or later
   ```

3. **Database Setup**
   ```bash
   # Verify SQL Server is running
   # Test connection:
   sqlcmd -S localhost\SQLEXPRESS -U sa -P <password>
   # Should connect successfully
   ```

### Test 1: Basic Startup (Visual Studio)

**Objective**: Verify application starts without errors

**Steps**:
1. In Visual Studio, right-click on `Nop.Web` project → Set as Startup Project
2. Press `Ctrl+F5` (Start Without Debugging) or `F5` (Start With Debugging)
3. Wait for "Application ready" message in Output window
4. Browser should open to https://localhost:5001

**Expected Results**:
- ✅ Output window shows startup logs
- ✅ No red ERROR entries in Output
- ✅ Browser opens to application homepage
- ✅ HTTP status code 200 (or redirect to /install if needed)

**Log Success Indicators**:
```
[Information] Nop.Web application starting up...
[Information] Initializing Nop engine...
[Information] Nop engine initialized successfully
[Information] Middleware pipeline configured successfully
[Information] Now listening on: https://localhost:5001
```

---

### Test 2: Basic Startup (CLI)

**Objective**: Verify application starts correctly using dotnet CLI

**Steps**:
```bash
cd src/Presentation/Nop.Web

# Start in Development environment (shows detailed errors)
set ASPNETCORE_ENVIRONMENT=Development  # Windows
# export ASPNETCORE_ENVIRONMENT=Development  # Linux/Mac

dotnet run --configuration Debug

# Application should output startup logs to console
```

**Expected Results**:
- ✅ Process starts without exceptions
- ✅ Logs show "Now listening on: https://localhost:5001"
- ✅ No ConnectionRefusedException or other initialization errors

**Exit Application**:
```bash
Press Ctrl+C to stop the application
```

---

### Test 3: EngineContext Verification

**Objective**: Verify EngineContext.Current is properly initialized

**Setup**: Add this code to a test or breakpoint

**Method A: Via Debugger** (if using F5 debugging)
```csharp
// In Visual Studio Immediate Window (Ctrl+Alt+I) once app starts:
?EngineContext.Current
// Result should show AspNetCoreEngine instance

?EngineContext.Current.GetType().Name
// Result: "AspNetCoreEngine"

?EngineContext.Current.ContainerManager
// Result: AspNetCoreSafeContainerManager instance
```

**Method B: Via Log Statement**
Add temporary logging to InitializeNopEngine:
```csharp
logger.LogInformation($"EngineContext.Current type: {EngineContext.Current.GetType().Name}");
logger.LogInformation($"ContainerManager: {EngineContext.Current.ContainerManager?.GetType().Name}");
```

**Expected Results**:
- ✅ EngineContext.Current is not null
- ✅ Type is "AspNetCoreEngine"
- ✅ ContainerManager is "AspNetCoreSafeContainerManager"

---

### Test 4: Service Resolution Verification

**Objective**: Verify core services can be resolved

**Method A: Custom Test Endpoint**

Create temporary test endpoint in a controller:
```csharp
[HttpGet("/test-services")]
public IActionResult TestServices()
{
    try
    {
        var engine = EngineContext.Current;
        var results = new List<string>();
        
        // Test IConfiguration
        var config = engine.Resolve<IConfiguration>();
        results.Add($"IConfiguration: {(config != null ? "OK" : "FAILED")}");
        
        // Test IWorkContext
        var workContext = engine.Resolve<IWorkContext>();
        results.Add($"IWorkContext: {(workContext != null ? "OK" : "FAILED")}");
        
        // Test ILogger
        var logger = engine.Resolve<ILogger>();
        results.Add($"ILogger: {(logger != null ? "OK" : "FAILED")}");
        
        // Test IMapper
        var mapper = engine.Resolve<IMapper>();
        results.Add($"IMapper: {(mapper != null ? "OK" : "FAILED")}");
        
        return Content(string.Join("\n", results), "text/plain");
    }
    catch (Exception ex)
    {
        return Content($"ERROR: {ex.Message}\n{ex.StackTrace}", "text/plain", Encoding.UTF8);
    }
}
```

**Steps**:
1. Add above code to HomeController or similar
2. Start application
3. Navigate to https://localhost:5001/test-services
4. Check response

**Expected Results**:
```
IConfiguration: OK
IWorkContext: OK
ILogger: OK
IMapper: OK
```

**Method B: Visual Studio Watch Window**

1. Set breakpoint in a controller action
2. F5 to start debugging
3. Trigger action via browser
4. At breakpoint, use Watch window:
   ```
   EngineContext.Current
   EngineContext.Current.Resolve<IConfiguration>()
   EngineContext.Current.Resolve<IWorkContext>()
   EngineContext.Current.Resolve<IMapper>()
   ```

---

### Test 5: Configuration Loading Verification

**Objective**: Verify configuration is loaded from appsettings.json

**Method A: Application Settings in UI**

If application has admin panel:
1. Navigate to Admin area
2. Check Settings/Configuration pages
3. Verify values match appsettings.json

**Method B: Code Verification**

Add endpoint to verify configuration:
```csharp
[HttpGet("/test-config")]
public IActionResult TestConfiguration()
{
    var config = EngineContext.Current.Resolve<IConfiguration>();
    var connString = config.GetConnectionString("DefaultConnection");
    var nopConfigEnabled = config.GetValue<bool>("NopConfig:RedisCaching:Enabled", false);
    
    return Content($"ConnectionString: {connString}\nRedis Enabled: {nopConfigEnabled}", 
                   "text/plain");
}
```

**Expected Results**:
- ✅ Connection string matches appsettings.json
- ✅ NopConfig values are properly loaded
- ✅ Environment-specific values override base values

---

### Test 6: Database Installation Verification

**Objective**: Verify database detection and installation flow

**Scenario A: Database Not Yet Installed**

**Steps**:
1. Delete or empty the nopCommerce database (or use new connection string)
2. Start application
3. Observe redirect behavior

**Expected Results**:
- ✅ Application logs: `"Database not installed. Redirecting to install page."`
- ✅ Browser redirects to https://localhost:5001/install
- ✅ Install page loads without errors

**Scenario B: Database Already Installed**

**Steps**:
1. Ensure nopCommerce database exists with proper schema
2. Start application
3. Observe normal startup

**Expected Results**:
- ✅ Application logs: `"Database is installed, running initialization tasks..."`
- ✅ Application logs: `"Task manager initialized and started"`
- ✅ Homepage loads normally without redirect

---

### Test 7: Middleware Pipeline Verification

**Objective**: Verify all middleware is properly configured

**Create test for each middleware**:

1. **Exception Handling Middleware**
   - Intentionally trigger an exception (e.g., divide by zero)
   - Should see error logged and proper error response

2. **Static Files Middleware**
   - Request CSS/JS file: https://localhost:5001/Content/style.css
   - Should return 200 OK with file content (or 404 if not found)
   - Should NOT go through controller routing

3. **Install Detection Middleware**
   - Without database: accessing any page should redirect to /install
   - With database: normal routing should work

4. **Authentication Middleware**
   - Access public pages: should work
   - Access admin pages without login: should redirect to login

5. **Session Middleware**
   - Session should be created on first request
   - Session cookie should be present in response headers

---

### Test 8: Plugin Assembly Loading Verification

**Objective**: Verify plugins can be discovered and loaded

**Steps**:
1. Check `src/Presentation/Nop.Web/Plugins/Bin/` directory
2. Note any plugin assemblies present
3. Start application
4. Check startup logs for plugin loading

**Expected Log Messages**:
```
Loading plugin assemblies from: ...
Found X plugin assemblies to load
Successfully loaded plugin assembly: PluginName
Plugin assembly loading completed. Loaded Y assemblies total.
```

**Expected Results**:
- ✅ Plugin assemblies are discovered
- ✅ No FileNotFoundException or TypeLoadException
- ✅ Plugins load without blocking startup

---

### Test 9: Startup Timing Verification

**Objective**: Verify startup completes within acceptable time

**Steps**:
1. Note the start time when beginning startup
2. Observe when "Now listening" message appears
3. Calculate elapsed time

**Expected Results**:
- ✅ First startup: < 10 seconds (typical: 3-5 seconds)
- ✅ Subsequent startups: < 5 seconds
- ✅ No long pauses or hangs

**Performance Baseline**:
- Cold start (first run, JIT compilation): 5-8 seconds
- Warm start (subsequent runs): 2-4 seconds
- With database operations: +2-5 seconds

---

### Test 10: Multi-Environment Testing

**Objective**: Verify application works in different environments

**Test in Development Environment**:
```bash
set ASPNETCORE_ENVIRONMENT=Development
dotnet run
# Should show detailed error pages
# Logs should include debug information
```

**Test in Production Environment**:
```bash
set ASPNETCORE_ENVIRONMENT=Production
dotnet run
# Should show generic error pages
# Detailed errors should be logged but not displayed
```

**Expected Results**:
- ✅ Development: detailed error information
- ✅ Production: generic error pages
- ✅ Configuration loads correct environment-specific file

---

## Automated Testing

### Unit Test Example

```csharp
[TestFixture]
public class StartupTests
{
    [Test]
    public void EngineContext_Should_Be_Initialized()
    {
        // Arrange & Act
        var engine = EngineContext.Current;
        
        // Assert
        Assert.IsNotNull(engine);
        Assert.IsInstanceOf<AspNetCoreEngine>(engine);
    }
    
    [Test]
    public void ContainerManager_Should_Be_Accessible()
    {
        // Arrange & Act
        var engine = EngineContext.Current;
        var containerManager = engine.ContainerManager;
        
        // Assert
        Assert.IsNotNull(containerManager);
        Assert.IsInstanceOf<AspNetCoreSafeContainerManager>(containerManager);
    }
    
    [Test]
    public void Core_Services_Should_Be_Resolvable()
    {
        // Arrange
        var engine = EngineContext.Current;
        
        // Act & Assert
        Assert.DoesNotThrow(() => engine.Resolve<IConfiguration>());
        Assert.DoesNotThrow(() => engine.Resolve<IWorkContext>());
        Assert.DoesNotThrow(() => engine.Resolve<ILogger>());
        Assert.DoesNotThrow(() => engine.Resolve<IMapper>());
    }
}
```

### Integration Test Example

```csharp
[TestFixture]
public class ApplicationStartupTests
{
    private WebApplicationFactory<Program> _factory;
    
    [SetUp]
    public void Setup()
    {
        _factory = new WebApplicationFactory<Program>();
    }
    
    [TearDown]
    public void TearDown()
    {
        _factory?.Dispose();
    }
    
    [Test]
    public async Task Homepage_Should_Return_Success()
    {
        // Arrange
        var client = _factory.CreateClient();
        
        // Act
        var response = await client.GetAsync("/");
        
        // Assert
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK)
                    .Or.EqualTo(HttpStatusCode.Redirect));
    }
}
```

---

## Troubleshooting Guide

### Issue: "The type initializer for 'Nop.Core.Infrastructure.EngineContext' threw an exception"

**Diagnosis**:
- Startup method threw exception before EngineContext was set
- Check InitializeNopEngine method

**Resolution**:
1. Check detailed error in Visual Studio Output window
2. Look at Inner Exception stack trace
3. Verify all dependencies in Program.cs ConfigureServices

### Issue: "No service for type 'IWorkContext' has been registered"

**Diagnosis**:
- IDependencyRegistrar didn't register required services
- Autofac container not properly configured

**Resolution**:
1. Check DependencyRegistrar.cs implementations
2. Verify IDependencyRegistrar.Register() is being called
3. Test service registration in unit test

### Issue: "Application keeps redirecting to /install"

**Diagnosis**:
- Database detection returning false
- Connection string invalid
- Database doesn't exist

**Resolution**:
1. Verify connection string in appsettings.json
2. Test SQL Server connectivity manually
3. Check database file (if using file-based)
4. Verify database schema exists

### Issue: "Request timeout during startup"

**Diagnosis**:
- Infinite loop or deadlock during initialization
- Database query taking too long
- Plugin loading hanging

**Resolution**:
1. Attach debugger and pause to see where it hangs
2. Check Task Manager for SQL Server queries
3. Disable plugins temporarily
4. Check application event log for database errors

---

## Verification Checklist

**Pre-Startup**:
- [ ] appsettings.json exists and is valid JSON
- [ ] Connection string is configured
- [ ] SQL Server is running and accessible
- [ ] Project compiles without errors (Build solution)
- [ ] NuGet packages are restored

**During Startup**:
- [ ] Logs show "Nop engine initialized successfully"
- [ ] Logs show "Middleware pipeline configured successfully"
- [ ] No ERROR level log entries
- [ ] Application "listening on" message appears
- [ ] Startup completes in <10 seconds

**Post-Startup**:
- [ ] First HTTP request returns 200 or expected redirect
- [ ] EngineContext.Current is accessible
- [ ] Core services can be resolved
- [ ] No unhandled exceptions in logs
- [ ] Static files are served correctly

---

## Success Indicators

✅ **Application is ready for production** when:
1. Startup verification checklist is 100% complete
2. No ERROR log entries during startup
3. EngineContext properly initialized
4. First HTTP request successful
5. All core services resolvable
6. Database operations working
7. Authentication/authorization functional
8. Static files being served correctly
9. Middleware pipeline fully operational
10. No performance degradation over time

