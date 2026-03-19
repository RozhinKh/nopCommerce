# Plugin Discovery and Loading Validation Guide - .NET 8 Migration

## Executive Summary

This document provides comprehensive validation procedures for the plugin discovery and loading mechanism in the migrated nopCommerce .NET 8 application. The plugin system discovers plugins from the `Plugins/bin/` directory, loads their assemblies with proper dependency resolution, and initializes their services through IDependencyRegistrar implementations.

## Architecture Overview

### Plugin Loading Pipeline

```
Program.cs (ConfigureServices)
    ↓
RegisterDependencies()
    ├─ LoadPluginAssemblies()
    │   ├─ Scan Plugins/Bin directory for DLL files
    │   ├─ Load each DLL into AssemblyLoadContext
    │   ├─ Resolve plugin dependencies using AssemblyDependencyResolver
    │   └─ Track loaded assemblies to prevent duplicates
    │
    ├─ Discover IDependencyRegistrar implementations
    │   ├─ Use ITypeFinder.FindClassesOfType<IDependencyRegistrar>()
    │   ├─ Instantiate each registrar
    │   └─ Sort by Order property (ascending)
    │
    └─ Call Register() on each registrar
        ├─ Register plugin services in Autofac container
        ├─ Register custom interfaces (IRouteProvider, etc.)
        └─ Register DbContext and repositories for data plugins
```

### Key Components

#### 1. **LoadPluginAssemblies() in Program.cs**
- **Location**: `src/Presentation/Nop.Web/Program.cs` (lines 328-444)
- **Purpose**: Load all plugin DLLs from `Plugins/Bin` directory
- **Process**:
  1. Constructs path to `Plugins/Bin` directory
  2. Retrieves all `.dll` files recursively
  3. Gets current AssemblyLoadContext
  4. For each DLL:
     - Creates AssemblyDependencyResolver for dependency resolution
     - Loads DLL using `loadContext.LoadFromAssemblyPath()`
     - Registers dependency resolver to handle nested dependencies
  5. Logs summary of loaded assemblies

#### 2. **RegisterDependencies() in Program.cs**
- **Location**: `src/Presentation/Nop.Web/Program.cs` (lines 283-323)
- **Purpose**: Discover and register all IDependencyRegistrar implementations
- **Process**:
  1. Calls LoadPluginAssemblies() to load plugin DLLs
  2. Uses ITypeFinder to find all IDependencyRegistrar types
  3. Instantiates each registrar via Activator.CreateInstance()
  4. Sorts registrars by Order property (ascending)
  5. Calls Register() on each registrar in order
  6. Logs any errors but continues on failure

#### 3. **WebAppTypeFinder & AppDomainTypeFinder**
- **Location**: 
  - `src/Libraries/Nop.Core/Infrastructure/WebAppTypeFinder.cs`
  - `src/Libraries/Nop.Core/Infrastructure/AppDomainTypeFinder.cs`
- **Purpose**: Discover types from loaded assemblies
- **Methods**:
  - `FindClassesOfType<T>()` - Finds all concrete implementations of type T
  - `GetAssemblies()` - Returns all loaded assemblies from AssemblyLoadContext
  - `LoadMatchingAssemblies()` - Loads assemblies from bin directory

### Plugin Directory Structure

```
Plugins/
├── Nop.Plugin.Discount.CustomerRoles/
├── Nop.Plugin.Discount.HasOneProduct/
├── Nop.Plugin.ExchangeRate.EcbExchange/
├── Nop.Plugin.ExternalAuth.Facebook/
├── Nop.Plugin.Feed.GoogleShopping/
├── Nop.Plugin.Payments.CheckMoneyOrder/
├── Nop.Plugin.Payments.Manual/
├── Nop.Plugin.Payments.PayPalDirect/
├── Nop.Plugin.Payments.PayPalStandard/
├── Nop.Plugin.Payments.PurchaseOrder/
├── Nop.Plugin.Pickup.PickupInStore/
├── Nop.Plugin.Shipping.AustraliaPost/
├── Nop.Plugin.Shipping.CanadaPost/
├── Nop.Plugin.Shipping.Fedex/
├── Nop.Plugin.Shipping.FixedOrByWeight/
├── Nop.Plugin.Shipping.UPS/
├── Nop.Plugin.Shipping.USPS/
├── Nop.Plugin.Tax.FixedOrByCountryStateZip/
├── Nop.Plugin.Widgets.GoogleAnalytics/
└── Nop.Plugin.Widgets.NivoSlider/
    └── bin/  (After build, contains compiled DLLs)
```

## Plugin Inventory

### Plugins with DependencyRegistrar Implementations

These plugins have custom service registration logic:

| Plugin | DependencyRegistrar | Order | Key Registrations |
|--------|-------------------|-------|-------------------|
| **Nop.Plugin.Widgets.NivoSlider** | `Infrastructure/DependencyRegistrar.cs` | 2 | Controller with cache manager |
| **Nop.Plugin.Tax.FixedOrByCountryStateZip** | `Infrastructure/DependencyRegistrar.cs` | 1 | Tax provider, service, DbContext, repository |
| **Nop.Plugin.ExternalAuth.Facebook** | `DependencyRegistrar.cs` | 1 | Facebook OAuth authorizer |
| **Nop.Plugin.Shipping.FixedOrByWeight** | `DependencyRegistrar.cs` | 1 | Shipping service, DbContext, repository |
| **Nop.Plugin.Pickup.PickupInStore** | `Infrastructure/DependencyRegistrar.cs` | 1 | Pickup service, DbContext, repository |
| **Nop.Plugin.Feed.GoogleShopping** | `DependencyRegistrar.cs` | 1 | Google service, DbContext, repository |

**Note**: Order determines registration sequence. NivoSlider (Order 2) registers after others (Order 1).

### Plugins WITHOUT DependencyRegistrar

These plugins don't have custom service registration:

| Plugin | Notes |
|--------|-------|
| Nop.Plugin.DiscountRules.CustomerRoles | Has RouteProvider |
| Nop.Plugin.DiscountRules.HasOneProduct | Has RouteProvider |
| Nop.Plugin.ExchangeRate.EcbExchange | Simple service plugin |
| Nop.Plugin.Payments.CheckMoneyOrder | Simple payment provider |
| Nop.Plugin.Payments.Manual | Simple payment provider |
| Nop.Plugin.Payments.PayPalDirect | Simple payment provider, has RouteProvider |
| Nop.Plugin.Payments.PayPalStandard | Complex payment provider, has RouteProvider |
| Nop.Plugin.Payments.PurchaseOrder | Simple payment provider |
| Nop.Plugin.Shipping.AustraliaPost | Simple shipping provider |
| Nop.Plugin.Shipping.CanadaPost | Simple shipping provider |
| Nop.Plugin.Shipping.Fedex | Simple shipping provider |
| Nop.Plugin.Shipping.UPS | Simple shipping provider |
| Nop.Plugin.Shipping.USPS | Simple shipping provider |
| Nop.Plugin.Widgets.GoogleAnalytics | Simple widget |

### Plugins with IRouteProvider

These plugins define custom routes:

| Plugin | Location |
|--------|----------|
| Nop.Plugin.DiscountRules.HasOneProduct | `RouteProvider.cs` |
| Nop.Plugin.Tax.FixedOrByCountryStateZip | `RouteProvider.cs` |
| Nop.Plugin.Payments.PayPalStandard | `RouteProvider.cs` |
| Nop.Plugin.Shipping.FixedOrByWeight | `RouteProvider.cs` |
| Nop.Plugin.ExternalAuth.Facebook | `RouteProvider.cs` |
| Nop.Plugin.DiscountRules.CustomerRoles | `RouteProvider.cs` |
| Nop.Plugin.Payments.PayPalDirect | `RouteProvider.cs` |
| Nop.Plugin.Pickup.PickupInStore | `RouteProvider.cs` |

## Validation Checklist

### Pre-Startup Validation (Code Review)

- [ ] **Plugin Directory Exists**
  - Verify `src/Plugins/` directory contains at least one plugin project
  - Example: `src/Plugins/Nop.Plugin.Widgets.NivoSlider/`

- [ ] **LoadPluginAssemblies() Implemented**
  - Verify `Program.cs` has `LoadPluginAssemblies()` method
  - Check for AssemblyLoadContext usage (lines 328-444)
  - Verify AssemblyDependencyResolver for dependency resolution
  - Check error handling with try-catch blocks

- [ ] **RegisterDependencies() Calls Plugin Loading**
  - Verify `Program.cs` has `RegisterDependencies()` method (lines 283-323)
  - Check that `LoadPluginAssemblies()` is called first
  - Verify IDependencyRegistrar discovery via `typeFinder.FindClassesOfType<IDependencyRegistrar>()`
  - Check sorting by `Order` property
  - Verify error handling for registrar instantiation and registration

- [ ] **WebAppTypeFinder Implements ITypeFinder**
  - Verify `WebAppTypeFinder` extends `AppDomainTypeFinder`
  - Check `GetAssemblies()` method returns loaded assemblies
  - Verify `LoadMatchingAssemblies()` uses `AssemblyLoadContext`

- [ ] **IDependencyRegistrar Interface**
  - Verify interface exists at `Nop.Core.Infrastructure.DependencyManagement.IDependencyRegistrar`
  - Check `Register()` method signature
  - Verify `Order` property

### Startup Validation (During Application Run)

- [ ] **Plugins Directory Created**
  - After building plugins, verify `bin/Plugins/Bin/` or `bin/Debug/Plugins/Bin/` contains plugin DLLs
  - Expected DLLs:
    - `Nop.Plugin.Widgets.NivoSlider.dll`
    - `Nop.Plugin.Tax.FixedOrByCountryStateZip.dll`
    - `Nop.Plugin.ExternalAuth.Facebook.dll`
    - `Nop.Plugin.Shipping.FixedOrByWeight.dll`
    - `Nop.Plugin.Pickup.PickupInStore.dll`
    - `Nop.Plugin.Feed.GoogleShopping.dll`
    - And 14 other plugin DLLs

- [ ] **Debug Output Messages**
  - Look for: `"Loading plugin assemblies from: ..."`
  - Look for: `"Found X plugin assemblies to load"` (X ≈ 20)
  - Look for: `"Loading plugin assembly: [PluginName]"`
  - Look for: `"Successfully loaded plugin assembly: [PluginName]"`
  - Look for: `"Plugin assembly loading completed. Loaded X assemblies total."`

- [ ] **No Plugin Loading Errors**
  - Verify debug output has no `"Failed to load plugin assembly"` messages
  - Verify debug output has no `"Failed to instantiate dependency registrar"` messages
  - Verify debug output has no `"Failed to register dependencies from"` messages

- [ ] **DependencyRegistrar Execution**
  - Verify 6 registrars are discovered and executed:
    1. Nop.Plugin.Widgets.NivoSlider.Infrastructure.DependencyRegistrar (Order 2)
    2. Nop.Plugin.Tax.FixedOrByCountryStateZip.Infrastructure.DependencyRegistrar (Order 1)
    3. Nop.Plugin.ExternalAuth.Facebook.DependencyRegistrar (Order 1)
    4. Nop.Plugin.Shipping.FixedOrByWeight.DependencyRegistrar (Order 1)
    5. Nop.Plugin.Pickup.PickupInStore.Infrastructure.DependencyRegistrar (Order 1)
    6. Nop.Plugin.Feed.GoogleShopping.DependencyRegistrar (Order 1)

### Runtime Validation (After Startup)

- [ ] **Resolve Plugin Services**
  - Can resolve registered plugin services from EngineContext:
    ```csharp
    var engine = EngineContext.Current;
    var shippingService = engine.Resolve<IShippingByWeightService>();
    var taxService = engine.Resolve<ICountryStateZipService>();
    var googleService = engine.Resolve<IGoogleService>();
    var pickupService = engine.Resolve<IStorePickupPointService>();
    var facebookAuth = engine.Resolve<IOAuthProviderFacebookAuthorizer>();
    ```

- [ ] **Resolve Plugin Controllers**
  - Can resolve plugin controllers that were registered:
    ```csharp
    var engine = EngineContext.Current;
    var controller = engine.Resolve<WidgetsNivoSliderController>();
    ```

- [ ] **IRouteProvider Implementations Registered**
  - Plugins with IRouteProvider should have routes registered
  - Routes should be discoverable in routing system
  - Can navigate to plugin-specific routes (e.g., admin plugin configuration pages)

- [ ] **Plugin DbContext Registrations**
  - Plugins with data context should have DbContext registered:
    ```csharp
    var engine = EngineContext.Current;
    var context = engine.Resolve<ShippingByWeightObjectContext>();
    var context = engine.Resolve<CountryStateZipObjectContext>();
    var context = engine.Resolve<GoogleProductObjectContext>();
    var context = engine.Resolve<StorePickupPointObjectContext>();
    ```

## Expected Behavior

### Assembly Loading

1. Application starts and calls `ConfigureServices()` in `Program.cs`
2. `RegisterDependencies()` is called during service configuration
3. `LoadPluginAssemblies()` scans `Plugins/Bin` directory
4. For each plugin DLL:
   - Assembly metadata is read via `AssemblyName.GetAssemblyName()`
   - AssemblyDependencyResolver is created for dependency resolution
   - Assembly is loaded via `loadContext.LoadFromAssemblyPath()`
   - Loaded assembly is tracked to prevent duplicate loading
5. All plugin assemblies are now available in AssemblyLoadContext
6. No assembly binding errors occur

### Type Discovery

1. After assemblies are loaded, type discovery begins
2. `ITypeFinder.FindClassesOfType<IDependencyRegistrar>()` is called
3. AppDomainTypeFinder searches all loaded assemblies
4. For each assembly:
   - `assembly.GetTypes()` is called
   - Each type is checked if it implements `IDependencyRegistrar`
   - Concrete (non-abstract) types are returned
5. Found registrar types are instantiated via `Activator.CreateInstance()`
6. Registrars are sorted by `Order` property

### Dependency Registration

1. Registrars are called in order (Order 1, then Order 2, etc.)
2. Each registrar's `Register()` method is called with:
   - `ContainerBuilder builder` - Autofac container for service registration
   - `ITypeFinder typeFinder` - Type finder for discovering types
   - `NopConfig config` - nopCommerce configuration
3. Registrar registers plugin services in Autofac container
4. All registrar errors are caught and logged but don't block startup
5. After registration, all plugin services are available in DI container

### Service Resolution

1. After plugin registration, services can be resolved:
   ```csharp
   var engine = EngineContext.Current;
   var service = engine.Resolve<IPluginService>();
   ```
2. If service isn't found, an exception is thrown
3. Resolved services have all dependencies injected
4. Request-scoped services get new instances per request

## Troubleshooting

### Issue: "No plugin assemblies found in Plugins/Bin directory"

**Cause**: Plugins haven't been built to the output directory
**Solution**:
1. Ensure all plugin projects are built: `dotnet build`
2. Check that plugin DLLs exist in output directory (e.g., `bin/Debug/Plugins/Bin/`)
3. Verify `LoadPluginAssemblies()` is using correct path construction

### Issue: "Failed to load plugin assembly: [PluginName]"

**Cause**: Plugin DLL or its dependency couldn't be loaded
**Solution**:
1. Check plugin DLL exists in `Plugins/Bin`
2. Verify all plugin dependencies are copied to output
3. Check for missing NuGet dependencies in plugin project
4. Look for dependent assembly not found errors
5. Enable assembly binding redirection if needed

### Issue: IDependencyRegistrar not found

**Cause**: Plugin assembly loaded but registrar type not discovered
**Solution**:
1. Verify DLL is in `Plugins/Bin` directory
2. Check that registrar class implements `IDependencyRegistrar`
3. Verify registrar class is public and not abstract
4. Check namespace is correct: `[PluginNamespace].Infrastructure` or `[PluginNamespace]`
5. Rebuild plugin project to ensure latest code is compiled

### Issue: Service resolution fails "No registration for IService"

**Cause**: Plugin service was not registered by DependencyRegistrar
**Solution**:
1. Verify DependencyRegistrar.Register() was called (check Order property)
2. Verify correct interface is being registered in DependencyRegistrar
3. Check Autofac registration syntax in DependencyRegistrar
4. Verify service implementation class exists in plugin
5. Check for exceptions in RegisterDependencies() error handling

### Issue: Plugin DbContext not registered

**Cause**: Plugin didn't call `RegisterPluginDataContext()` extension method
**Solution**:
1. Check if plugin has DependencyRegistrar implementing registration
2. Look for `RegisterPluginDataContext<T>()` call in Register() method
3. Verify `using Nop.Web.Framework.Mvc;` is included for extension method
4. Check if plugin schema needs to be initialized

## Success Criteria

✅ **All of the following must be true for plugin discovery and loading to work correctly**:

1. All plugin DLLs (20 total) are present in `bin/Debug/Plugins/Bin/` or equivalent output directory
2. Application starts without plugin-loading-related errors
3. Debug output shows "Plugin assembly loading completed" message
4. No "Failed to load plugin assembly" errors in debug output
5. 6 IDependencyRegistrar implementations are discovered and registered
6. Plugin services can be resolved from EngineContext.Current.Resolve<T>()
7. Plugin DbContext registrations work correctly
8. IRouteProvider implementations from plugins are properly registered
9. Plugin controllers can be instantiated via DI container
10. Application runs without critical errors related to plugin loading

## Dependencies

This validation depends on successful completion of:

- **Task #12**: Plugin project .csproj conversion to SDK-style format
- **Task #15-18**: NuGet dependency migration for all plugins
- **Task #20**: Autofac setup and IDependencyRegistrar discovery
- **Task #25**: Plugin assembly loading mechanism migration to .NET 8
- **Task #28**: Application startup verification

## Related Documents

- `PLUGIN_DEPENDENCY_REGISTRARS.md` - Detailed inventory of all plugin registrations
- `PLUGIN_LOADING_TEST_PROCEDURES.md` - Step-by-step test procedures
- `TASK_25_PLUGIN_LOADING_SUMMARY.md` - Previous task implementation details
- `APPLICATION_STARTUP_VERIFICATION_GUIDE.md` - Overall application startup
- `STARTUP_TESTING_PROCEDURES.md` - Comprehensive startup testing guide

