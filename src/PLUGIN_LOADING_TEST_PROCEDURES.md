# Plugin Loading Test Procedures - .NET 8 Validation

## Overview

This document provides step-by-step test procedures to validate that plugin discovery and loading works correctly in the migrated nopCommerce .NET 8 application. All tests should be performed after building the application and plugins.

## Prerequisites

✅ **Before Running Tests, Verify**:

1. Solution builds successfully without errors:
   ```bash
   dotnet clean
   dotnet build
   ```

2. All plugin projects build successfully:
   - Nop.Plugin.Widgets.NivoSlider
   - Nop.Plugin.Tax.FixedOrByCountryStateZip
   - Nop.Plugin.ExternalAuth.Facebook
   - Nop.Plugin.Shipping.FixedOrByWeight
   - Nop.Plugin.Pickup.PickupInStore
   - Nop.Plugin.Feed.GoogleShopping
   - And 14 other plugins

3. Plugin DLLs exist in output directory:
   ```
   bin/Debug/Plugins/Bin/  (or bin/Release/Plugins/Bin/)
   ├── Nop.Plugin.Widgets.NivoSlider.dll
   ├── Nop.Plugin.Tax.FixedOrByCountryStateZip.dll
   ├── Nop.Plugin.ExternalAuth.Facebook.dll
   ├── ... (20 total plugin DLLs)
   ```

---

## Test 1: Plugin Assembly Discovery

**Objective**: Verify that all plugin DLLs are discovered and loaded during application startup

### Steps

1. **Run Application**:
   ```bash
   cd src/Presentation/Nop.Web
   dotnet run
   ```

2. **Monitor Debug Output**:
   - Open Debug console in Visual Studio (Debug → Windows → Output)
   - Or redirect console output to file:
     ```bash
     dotnet run > startup.log 2>&1
     ```

3. **Look for Plugin Loading Messages**:
   - Message: `"Loading plugin assemblies from: C:\...\Plugins\Bin"`
   - Message: `"Found X plugin assemblies to load"` (X should be ~20)
   - Messages: `"Loading plugin assembly: Nop.Plugin.XXX"`
   - Message: `"Successfully loaded plugin assembly: Nop.Plugin.XXX"`

4. **Verify No Loading Errors**:
   - No messages starting with `"Failed to load plugin assembly"`
   - No messages starting with `"Error loading plugin assemblies"`

### Expected Output

```
Loading plugin assemblies from: C:\project\bin\Debug\Plugins\Bin
Found 20 plugin assemblies to load
Loading plugin assembly: Nop.Plugin.Widgets.NivoSlider from C:\project\bin\Debug\Plugins\Bin\Nop.Plugin.Widgets.NivoSlider.dll
Successfully loaded plugin assembly: Nop.Plugin.Widgets.NivoSlider
Loading plugin assembly: Nop.Plugin.Tax.FixedOrByCountryStateZip from C:\project\bin\Debug\Plugins\Bin\Nop.Plugin.Tax.FixedOrByCountryStateZip.dll
Successfully loaded plugin assembly: Nop.Plugin.Tax.FixedOrByCountryStateZip
[... similar for all 20 plugins ...]
Plugin assembly loading completed. Loaded 42 assemblies total.
```

### Success Criteria

- ✅ Application starts without crashing
- ✅ All 20 plugins are listed in loading messages
- ✅ No "Failed to load" errors appear
- ✅ Final message shows assemblies loaded

---

## Test 2: IDependencyRegistrar Discovery

**Objective**: Verify that all IDependencyRegistrar implementations are discovered and instantiated

### Steps

1. **Add Logging to Program.cs** (Optional - for more detailed output):
   
   In `RegisterDependencies()` method, add:
   ```csharp
   System.Diagnostics.Debug.WriteLine($"Found {registrarTypes.Count()} IDependencyRegistrar implementations");
   
   foreach (var registrar in registrars)
   {
       System.Diagnostics.Debug.WriteLine($"Registering dependencies from: {registrar.GetType().FullName} (Order: {registrar.Order})");
   }
   ```

2. **Run Application** with logging enabled:
   ```bash
   dotnet run 2>&1 | tee debug.log
   ```

3. **Check Debug Output** for registrar discovery:
   - Should find exactly 6 registrars:
     1. Nop.Plugin.Widgets.NivoSlider.Infrastructure.DependencyRegistrar
     2. Nop.Plugin.Tax.FixedOrByCountryStateZip.Infrastructure.DependencyRegistrar
     3. Nop.Plugin.ExternalAuth.Facebook.DependencyRegistrar
     4. Nop.Plugin.Shipping.FixedOrByWeight.DependencyRegistrar
     5. Nop.Plugin.Pickup.PickupInStore.Infrastructure.DependencyRegistrar
     6. Nop.Plugin.Feed.GoogleShopping.DependencyRegistrar

4. **Verify Registration Order**:
   - Order 1 registrars execute before Order 2
   - NivoSlider (Order 2) should be last

### Expected Output

```
Found 6 IDependencyRegistrar implementations
Registering dependencies from: Nop.Plugin.Tax.FixedOrByCountryStateZip.Infrastructure.DependencyRegistrar (Order: 1)
Registering dependencies from: Nop.Plugin.ExternalAuth.Facebook.DependencyRegistrar (Order: 1)
Registering dependencies from: Nop.Plugin.Shipping.FixedOrByWeight.DependencyRegistrar (Order: 1)
Registering dependencies from: Nop.Plugin.Pickup.PickupInStore.Infrastructure.DependencyRegistrar (Order: 1)
Registering dependencies from: Nop.Plugin.Feed.GoogleShopping.DependencyRegistrar (Order: 1)
Registering dependencies from: Nop.Plugin.Widgets.NivoSlider.Infrastructure.DependencyRegistrar (Order: 2)
```

### Success Criteria

- ✅ Exactly 6 registrars found
- ✅ All registrar types are from plugins
- ✅ Registration order is correct (Order 1 before Order 2)
- ✅ No instantiation errors

---

## Test 3: Plugin Service Resolution

**Objective**: Verify that services registered by plugins can be resolved from the DI container

### Steps

1. **Create Test Controller** (temporary for testing):
   
   Create `src/Presentation/Nop.Web/Controllers/PluginTestController.cs`:
   ```csharp
   using Microsoft.AspNetCore.Mvc;
   using Nop.Core.Infrastructure;
   using Nop.Plugin.Feed.GoogleShopping.Services;
   using Nop.Plugin.Pickup.PickupInStore.Services;
   using Nop.Plugin.Shipping.FixedOrByWeight.Services;
   using Nop.Plugin.Tax.FixedOrByCountryStateZip.Services;
   using Nop.Plugin.ExternalAuth.Facebook.Core;

   namespace Nop.Web.Controllers
   {
       public class PluginTestController : Controller
       {
           public IActionResult TestPluginServices()
           {
               var engine = EngineContext.Current;
               var result = new System.Text.StringBuilder();

               try
               {
                   var shippingService = engine.Resolve<IShippingByWeightService>();
                   result.AppendLine("✓ IShippingByWeightService resolved successfully");
               }
               catch (Exception ex)
               {
                   result.AppendLine($"✗ IShippingByWeightService failed: {ex.Message}");
               }

               try
               {
                   var taxService = engine.Resolve<ICountryStateZipService>();
                   result.AppendLine("✓ ICountryStateZipService resolved successfully");
               }
               catch (Exception ex)
               {
                   result.AppendLine($"✗ ICountryStateZipService failed: {ex.Message}");
               }

               try
               {
                   var googleService = engine.Resolve<IGoogleService>();
                   result.AppendLine("✓ IGoogleService resolved successfully");
               }
               catch (Exception ex)
               {
                   result.AppendLine($"✗ IGoogleService failed: {ex.Message}");
               }

               try
               {
                   var pickupService = engine.Resolve<IStorePickupPointService>();
                   result.AppendLine("✓ IStorePickupPointService resolved successfully");
               }
               catch (Exception ex)
               {
                   result.AppendLine($"✗ IStorePickupPointService failed: {ex.Message}");
               }

               try
               {
                   var facebookAuth = engine.Resolve<IOAuthProviderFacebookAuthorizer>();
                   result.AppendLine("✓ IOAuthProviderFacebookAuthorizer resolved successfully");
               }
               catch (Exception ex)
               {
                   result.AppendLine($"✗ IOAuthProviderFacebookAuthorizer failed: {ex.Message}");
               }

               return Content(result.ToString(), "text/plain");
           }
       }
   }
   ```

2. **Run Application** and navigate to test endpoint:
   ```
   http://localhost:5000/plugintest/testpluginservices
   ```

3. **Verify All Services Resolve**:
   - All lines should start with `✓`
   - No lines should start with `✗`

### Expected Output

```
✓ IShippingByWeightService resolved successfully
✓ ICountryStateZipService resolved successfully
✓ IGoogleService resolved successfully
✓ IStorePickupPointService resolved successfully
✓ IOAuthProviderFacebookAuthorizer resolved successfully
```

### Success Criteria

- ✅ All 5 plugin services resolve without errors
- ✅ No resolution exceptions
- ✅ Services are not null

---

## Test 4: Plugin Repository Resolution

**Objective**: Verify that plugin repositories with custom DbContexts work correctly

### Steps

1. **Create Repository Test Controller**:
   
   Create `src/Presentation/Nop.Web/Controllers/PluginRepositoryTestController.cs`:
   ```csharp
   using Microsoft.AspNetCore.Mvc;
   using Nop.Core.Data;
   using Nop.Core.Infrastructure;
   using Nop.Plugin.Feed.GoogleShopping.Domain;
   using Nop.Plugin.Pickup.PickupInStore.Domain;
   using Nop.Plugin.Shipping.FixedOrByWeight.Domain;
   using Nop.Plugin.Tax.FixedOrByCountryStateZip.Domain;

   namespace Nop.Web.Controllers
   {
       public class PluginRepositoryTestController : Controller
       {
           public IActionResult TestRepositories()
           {
               var engine = EngineContext.Current;
               var result = new System.Text.StringBuilder();

               try
               {
                   var repo = engine.Resolve<IRepository<ShippingByWeightRecord>>();
                   result.AppendLine("✓ IRepository<ShippingByWeightRecord> resolved");
               }
               catch (Exception ex)
               {
                   result.AppendLine($"✗ ShippingByWeightRecord repository failed: {ex.Message}");
               }

               try
               {
                   var repo = engine.Resolve<IRepository<TaxRate>>();
                   result.AppendLine("✓ IRepository<TaxRate> resolved");
               }
               catch (Exception ex)
               {
                   result.AppendLine($"✗ TaxRate repository failed: {ex.Message}");
               }

               try
               {
                   var repo = engine.Resolve<IRepository<GoogleProductRecord>>();
                   result.AppendLine("✓ IRepository<GoogleProductRecord> resolved");
               }
               catch (Exception ex)
               {
                   result.AppendLine($"✗ GoogleProductRecord repository failed: {ex.Message}");
               }

               try
               {
                   var repo = engine.Resolve<IRepository<StorePickupPoint>>();
                   result.AppendLine("✓ IRepository<StorePickupPoint> resolved");
               }
               catch (Exception ex)
               {
                   result.AppendLine($"✗ StorePickupPoint repository failed: {ex.Message}");
               }

               return Content(result.ToString(), "text/plain");
           }
       }
   }
   ```

2. **Run Application** and navigate to test endpoint:
   ```
   http://localhost:5000/pluginrepositorytest/testrepositories
   ```

3. **Verify All Repositories Resolve**:
   - All lines should start with `✓`
   - No lines should start with `✗`

### Expected Output

```
✓ IRepository<ShippingByWeightRecord> resolved
✓ IRepository<TaxRate> resolved
✓ IRepository<GoogleProductRecord> resolved
✓ IRepository<StorePickupPoint> resolved
```

### Success Criteria

- ✅ All 4 plugin repositories resolve without errors
- ✅ Custom DbContexts are properly configured
- ✅ No missing dependency errors

---

## Test 5: Plugin DbContext Resolution

**Objective**: Verify that plugin custom DbContexts are properly registered and functional

### Steps

1. **Create DbContext Test Controller**:
   
   Create `src/Presentation/Nop.Web/Controllers/PluginDbContextTestController.cs`:
   ```csharp
   using Microsoft.AspNetCore.Mvc;
   using Nop.Core.Infrastructure;
   using Nop.Plugin.Feed.GoogleShopping.Data;
   using Nop.Plugin.Pickup.PickupInStore.Data;
   using Nop.Plugin.Shipping.FixedOrByWeight.Data;
   using Nop.Plugin.Tax.FixedOrByCountryStateZip.Data;

   namespace Nop.Web.Controllers
   {
       public class PluginDbContextTestController : Controller
       {
           public IActionResult TestDbContexts()
           {
               var engine = EngineContext.Current;
               var result = new System.Text.StringBuilder();

               try
               {
                   var context = engine.Resolve<ShippingByWeightObjectContext>();
                   result.AppendLine("✓ ShippingByWeightObjectContext resolved");
               }
               catch (Exception ex)
               {
                   result.AppendLine($"✗ ShippingByWeightObjectContext failed: {ex.Message}");
               }

               try
               {
                   var context = engine.Resolve<CountryStateZipObjectContext>();
                   result.AppendLine("✓ CountryStateZipObjectContext resolved");
               }
               catch (Exception ex)
               {
                   result.AppendLine($"✗ CountryStateZipObjectContext failed: {ex.Message}");
               }

               try
               {
                   var context = engine.Resolve<GoogleProductObjectContext>();
                   result.AppendLine("✓ GoogleProductObjectContext resolved");
               }
               catch (Exception ex)
               {
                   result.AppendLine($"✗ GoogleProductObjectContext failed: {ex.Message}");
               }

               try
               {
                   var context = engine.Resolve<StorePickupPointObjectContext>();
                   result.AppendLine("✓ StorePickupPointObjectContext resolved");
               }
               catch (Exception ex)
               {
                   result.AppendLine($"✗ StorePickupPointObjectContext failed: {ex.Message}");
               }

               return Content(result.ToString(), "text/plain");
           }
       }
   }
   ```

2. **Run Application** and navigate to test endpoint:
   ```
   http://localhost:5000/plugindbcontexttest/testdbcontexts
   ```

3. **Verify All DbContexts Resolve**:
   - All lines should start with `✓`
   - No lines should start with `✗`

### Expected Output

```
✓ ShippingByWeightObjectContext resolved
✓ CountryStateZipObjectContext resolved
✓ GoogleProductObjectContext resolved
✓ StorePickupPointObjectContext resolved
```

### Success Criteria

- ✅ All 4 plugin DbContexts resolve
- ✅ DbContexts can be instantiated
- ✅ No entity configuration errors

---

## Test 6: Plugin Controller Resolution

**Objective**: Verify that plugin controllers can be resolved and injected with dependencies

### Steps

1. **Create Controller Test**:
   
   Add to existing test controller:
   ```csharp
   using Nop.Plugin.Widgets.NivoSlider.Controllers;

   public IActionResult TestPluginControllers()
   {
       var engine = EngineContext.Current;
       var result = new System.Text.StringBuilder();

       try
       {
           var controller = engine.Resolve<WidgetsNivoSliderController>();
           result.AppendLine("✓ WidgetsNivoSliderController resolved");
       }
       catch (Exception ex)
       {
           result.AppendLine($"✗ WidgetsNivoSliderController failed: {ex.Message}");
       }

       return Content(result.ToString(), "text/plain");
   }
   ```

2. **Run Application** and navigate to test endpoint:
   ```
   http://localhost:5000/test/testplugincontrollers
   ```

3. **Verify Controller Resolves**:
   - Should show `✓ WidgetsNivoSliderController resolved`

### Expected Output

```
✓ WidgetsNivoSliderController resolved
```

### Success Criteria

- ✅ Plugin controller resolves from DI container
- ✅ All controller dependencies are injected

---

## Test 7: Application Startup Validation

**Objective**: Verify that application starts without plugin-related errors

### Steps

1. **Clean Build**:
   ```bash
   dotnet clean
   dotnet build
   ```

2. **Start Application**:
   ```bash
   cd src/Presentation/Nop.Web
   dotnet run
   ```

3. **Monitor Startup**:
   - Check console output for errors
   - Look for any exceptions related to plugins
   - Verify application reaches "Now listening on" message

4. **Access Application**:
   - Navigate to `http://localhost:5000/`
   - Application should load without errors
   - No error page should appear

### Expected Behavior

- Application starts without hanging
- No "Failed to load" errors appear
- Application responds to HTTP requests
- Admin panel accessible (if database installed)

### Success Criteria

- ✅ Application starts cleanly
- ✅ No plugin-related startup errors
- ✅ Application responsive to requests

---

## Test 8: Debug Output Analysis

**Objective**: Analyze complete debug output for plugin loading sequence

### Steps

1. **Capture Debug Output**:
   ```bash
   dotnet run > plugin_loading.log 2>&1
   ```

2. **Wait for Startup** (5-10 seconds)

3. **Analyze Log**:
   ```bash
   # Count loaded assemblies
   grep -c "Successfully loaded plugin assembly" plugin_loading.log
   # Should show: 20
   
   # Check for errors
   grep "Failed to" plugin_loading.log
   # Should show: nothing (or minimal)
   
   # Find registrar messages
   grep "Registering dependencies from" plugin_loading.log
   # Should show: 6 registrars
   ```

4. **Expected Sequence**:
   - ✅ ConfigureLogging messages
   - ✅ Plugin assembly loading start
   - ✅ Assembly loading messages (1 per DLL)
   - ✅ Assembly loading completion
   - ✅ Dependency registrar discovery
   - ✅ Service configuration
   - ✅ Application ready message

### Success Criteria

- ✅ 20 assemblies loaded
- ✅ 6 registrars executed
- ✅ No error messages
- ✅ Clean shutdown

---

## Test 9: Missing Plugin Handling

**Objective**: Verify that missing plugins are handled gracefully

### Steps

1. **Rename One Plugin Assembly**:
   ```bash
   mv bin/Debug/Plugins/Bin/Nop.Plugin.Widgets.NivoSlider.dll \
      bin/Debug/Plugins/Bin/Nop.Plugin.Widgets.NivoSlider.dll.bak
   ```

2. **Run Application**:
   ```bash
   dotnet run
   ```

3. **Check Output**:
   - Should show 19 assemblies loaded (not 20)
   - No crash or unhandled exception
   - Application should still start

4. **Restore Plugin**:
   ```bash
   mv bin/Debug/Plugins/Bin/Nop.Plugin.Widgets.NivoSlider.dll.bak \
      bin/Debug/Plugins/Bin/Nop.Plugin.Widgets.NivoSlider.dll
   ```

### Expected Behavior

- Application handles missing plugins gracefully
- Only available plugins are loaded
- No cascading failures

### Success Criteria

- ✅ Application starts with fewer plugins
- ✅ No unhandled exceptions
- ✅ Other plugins load successfully

---

## Test 10: Duplicate Plugin Prevention

**Objective**: Verify that duplicate assemblies are not loaded twice

### Steps

1. **Add Logging** in `LoadPluginAssemblies()`:
   ```csharp
   System.Diagnostics.Debug.WriteLine($"Assembly '{name}' already loaded, skipping.");
   ```

2. **Run Application**:
   ```bash
   dotnet run > plugin_loading.log 2>&1
   ```

3. **Check for Duplicate Loading**:
   ```bash
   grep "already loaded" plugin_loading.log
   ```

4. **Verify No Duplicates**:
   - Should show minimal "already loaded" messages
   - Each plugin should load only once

### Expected Behavior

- Plugins not loaded twice
- Total assembly count = expected count

### Success Criteria

- ✅ No plugin loaded more than once
- ✅ Duplicate detection working
- ✅ Assembly tracking functional

---

## Cleanup After Testing

### Remove Test Controllers

After all tests pass, remove temporary test controllers:

```bash
rm src/Presentation/Nop.Web/Controllers/PluginTestController.cs
rm src/Presentation/Nop.Web/Controllers/PluginRepositoryTestController.cs
rm src/Presentation/Nop.Web/Controllers/PluginDbContextTestController.cs
```

---

## Quick Test Checklist

Run through this checklist for quick validation:

- [ ] Application starts without errors
- [ ] Debug output shows 20 plugins loaded
- [ ] All 6 registrars execute
- [ ] Plugin services resolve from DI
- [ ] Plugin repositories resolve
- [ ] Plugin DbContexts resolve
- [ ] Plugin controllers resolve
- [ ] No error messages in debug output
- [ ] Application responds to HTTP requests
- [ ] Admin panel loads (if database installed)

---

## Troubleshooting Test Failures

| Test Failure | Likely Cause | Debug Steps |
|--------------|--------------|-------------|
| Plugin assemblies not found | Plugins not built | Run `dotnet build` for all plugins |
| Registrar not discovered | Plugin not loaded | Check Plugins/Bin directory |
| Service resolution fails | DependencyRegistrar not executed | Check registration order |
| DbContext not found | RegisterPluginDataContext() not called | Review DependencyRegistrar code |
| Controller injection fails | Dependencies not registered | Check controller constructor |
| Application won't start | Critical plugin error | Check debug output for specific error |

---

## Performance Expectations

| Operation | Expected Time |
|-----------|---------------|
| Application startup (cold) | 5-10 seconds |
| Plugin assembly loading | 1-2 seconds |
| Service registration | 2-3 seconds |
| Service resolution | < 1ms |
| Repository resolution | < 1ms |

---

## Success Summary

✅ **Plugin discovery and loading is working correctly when**:

1. All 20 plugins are discovered and loaded during startup
2. All 6 IDependencyRegistrar implementations are executed
3. All plugin services can be resolved from the DI container
4. All plugin repositories work with custom DbContexts
5. Plugin controllers can be instantiated with dependencies
6. No errors appear in debug output related to plugins
7. Application starts and responds to requests without plugin-related errors

