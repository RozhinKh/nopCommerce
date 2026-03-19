# Plugin Dependency Registrar Inventory

## Overview

This document provides a detailed inventory of all plugins and their dependency registration implementations. It serves as a reference for understanding what services each plugin provides and how they are registered in the Autofac DI container.

## Plugins with IDependencyRegistrar Implementations

### 1. Nop.Plugin.Widgets.NivoSlider

**Location**: `src/Plugins/Nop.Plugin.Widgets.NivoSlider/Infrastructure/DependencyRegistrar.cs`

**Order**: 2

**Implementation Details**:
```csharp
public virtual void Register(ContainerBuilder builder, ITypeFinder typeFinder, NopConfig config)
{
    // Register controller with cache manager dependency
    builder.RegisterType<WidgetsNivoSliderController>()
        .WithParameter(ResolvedParameter.ForNamed<ICacheManager>("nop_cache_static"));
}
```

**Registered Services**:
- `WidgetsNivoSliderController` - with static cache manager injection

**Dependencies**:
- `ICacheManager` (named "nop_cache_static")

**Purpose**: Registers the Nivo Slider widget controller with caching support

**Execution Order**: Last (Order 2) - executes after all Order 1 registrars

---

### 2. Nop.Plugin.Tax.FixedOrByCountryStateZip

**Location**: `src/Plugins/Nop.Plugin.Tax.FixedOrByCountryStateZip/Infrastructure/DependencyRegistrar.cs`

**Order**: 1

**Implementation Details**:
```csharp
public virtual void Register(ContainerBuilder builder, ITypeFinder typeFinder, NopConfig config)
{
    // Register tax provider with cache manager
    builder.RegisterType<FixedOrByCountryStateZipTaxProvider>()
        .WithParameter(ResolvedParameter.ForNamed<ICacheManager>("nop_cache_static"));

    // Register tax calculation service
    builder.RegisterType<CountryStateZipService>()
        .As<ICountryStateZipService>()
        .InstancePerLifetimeScope();

    // Register custom DbContext
    this.RegisterPluginDataContext<CountryStateZipObjectContext>(
        builder, "nop_object_context_tax_country_state_zip");

    // Register repository with custom DbContext
    builder.RegisterType<EfRepository<TaxRate>>()
        .As<IRepository<TaxRate>>()
        .WithParameter(ResolvedParameter.ForNamed<IDbContext>(
            "nop_object_context_tax_country_state_zip"))
        .InstancePerLifetimeScope();
}
```

**Registered Services**:
- `FixedOrByCountryStateZipTaxProvider` - tax provider implementation
- `ICountryStateZipService` - tax rate calculation service
- `CountryStateZipObjectContext` - custom DbContext for tax rates
- `IRepository<TaxRate>` - repository with custom DbContext

**Dependencies**:
- `ICacheManager` (named "nop_cache_static")
- `IDbContext` (named "nop_object_context_tax_country_state_zip")

**Interfaces Provided**:
- `ITaxProvider` (via base class)
- `ICountryStateZipService` (explicit interface)
- `IRepository<TaxRate>` (explicit interface)

**Has IRouteProvider**: Yes (`RouteProvider.cs`)

**Data Access**: Yes - manages tax rates table

---

### 3. Nop.Plugin.ExternalAuth.Facebook

**Location**: `src/Plugins/Nop.Plugin.ExternalAuth.Facebook/DependencyRegistrar.cs`

**Order**: 1

**Implementation Details**:
```csharp
public virtual void Register(ContainerBuilder builder, ITypeFinder typeFinder, NopConfig config)
{
    // Register Facebook OAuth authorizer
    builder.RegisterType<FacebookProviderAuthorizer>()
        .As<IOAuthProviderFacebookAuthorizer>()
        .InstancePerLifetimeScope();
}
```

**Registered Services**:
- `IOAuthProviderFacebookAuthorizer` - Facebook OAuth implementation

**Dependencies**: None (other than Autofac)

**Interfaces Provided**:
- `IOAuthProviderFacebookAuthorizer`

**Has IRouteProvider**: Yes (`RouteProvider.cs`)

**Data Access**: No

---

### 4. Nop.Plugin.Shipping.FixedOrByWeight

**Location**: `src/Plugins/Nop.Plugin.Shipping.FixedOrByWeight/DependencyRegistrar.cs`

**Order**: 1

**Implementation Details**:
```csharp
public virtual void Register(ContainerBuilder builder, ITypeFinder typeFinder, NopConfig config)
{
    // Register shipping calculation service
    builder.RegisterType<ShippingByWeightService>()
        .As<IShippingByWeightService>()
        .InstancePerLifetimeScope();

    // Register custom DbContext
    this.RegisterPluginDataContext<ShippingByWeightObjectContext>(
        builder, "nop_object_context_shipping_weight_zip");

    // Register repository with custom DbContext
    builder.RegisterType<EfRepository<ShippingByWeightRecord>>()
        .As<IRepository<ShippingByWeightRecord>>()
        .WithParameter(ResolvedParameter.ForNamed<IDbContext>(
            "nop_object_context_shipping_weight_zip"))
        .InstancePerLifetimeScope();
}
```

**Registered Services**:
- `IShippingByWeightService` - shipping rate calculation service
- `ShippingByWeightObjectContext` - custom DbContext for shipping rates
- `IRepository<ShippingByWeightRecord>` - repository with custom DbContext

**Dependencies**:
- `IDbContext` (named "nop_object_context_shipping_weight_zip")

**Interfaces Provided**:
- `IShippingRateComputationMethod` (via base class)
- `IShippingByWeightService` (explicit interface)
- `IRepository<ShippingByWeightRecord>` (explicit interface)

**Has IRouteProvider**: Yes (`RouteProvider.cs`)

**Data Access**: Yes - manages shipping rates table

---

### 5. Nop.Plugin.Pickup.PickupInStore

**Location**: `src/Plugins/Nop.Plugin.Pickup.PickupInStore/Infrastructure/DependencyRegistrar.cs`

**Order**: 1

**Implementation Details**:
```csharp
public virtual void Register(ContainerBuilder builder, ITypeFinder typeFinder, NopConfig config)
{
    // Register store pickup service
    builder.RegisterType<StorePickupPointService>()
        .As<IStorePickupPointService>()
        .InstancePerLifetimeScope();

    // Register custom DbContext
    this.RegisterPluginDataContext<StorePickupPointObjectContext>(
        builder, "nop_object_context_pickup_in_store-pickup");

    // Register repository with custom DbContext
    builder.RegisterType<EfRepository<StorePickupPoint>>()
        .As<IRepository<StorePickupPoint>>()
        .WithParameter(ResolvedParameter.ForNamed<IDbContext>(
            "nop_object_context_pickup_in_store-pickup"))
        .InstancePerLifetimeScope();
}
```

**Registered Services**:
- `IStorePickupPointService` - store pickup point management service
- `StorePickupPointObjectContext` - custom DbContext for pickup points
- `IRepository<StorePickupPoint>` - repository with custom DbContext

**Dependencies**:
- `IDbContext` (named "nop_object_context_pickup_in_store-pickup")

**Interfaces Provided**:
- `IPickupPointProvider` (via base class)
- `IStorePickupPointService` (explicit interface)
- `IRepository<StorePickupPoint>` (explicit interface)

**Has IRouteProvider**: Yes (`RouteProvider.cs`)

**Data Access**: Yes - manages pickup points table

---

### 6. Nop.Plugin.Feed.GoogleShopping

**Location**: `src/Plugins/Nop.Plugin.Feed.GoogleShopping/DependencyRegistrar.cs`

**Order**: 1

**Implementation Details**:
```csharp
public virtual void Register(ContainerBuilder builder, ITypeFinder typeFinder, NopConfig config)
{
    // Register Google Shopping feed service
    builder.RegisterType<GoogleService>()
        .As<IGoogleService>()
        .InstancePerLifetimeScope();

    // Register custom DbContext
    this.RegisterPluginDataContext<GoogleProductObjectContext>(
        builder, "nop_object_context_google_product");

    // Register repository with custom DbContext
    builder.RegisterType<EfRepository<GoogleProductRecord>>()
        .As<IRepository<GoogleProductRecord>>()
        .WithParameter(ResolvedParameter.ForNamed<IDbContext>(
            "nop_object_context_google_product"))
        .InstancePerLifetimeScope();
}
```

**Registered Services**:
- `IGoogleService` - Google Shopping feed generation service
- `GoogleProductObjectContext` - custom DbContext for Google products
- `IRepository<GoogleProductRecord>` - repository with custom DbContext

**Dependencies**:
- `IDbContext` (named "nop_object_context_google_product")

**Interfaces Provided**:
- `IProductFeed` (via base class)
- `IGoogleService` (explicit interface)
- `IRepository<GoogleProductRecord>` (explicit interface)

**Has IRouteProvider**: No

**Data Access**: Yes - manages Google product mappings table

---

## Plugins WITHOUT IDependencyRegistrar

These plugins don't register custom services in the DI container:

| Plugin Name | Type | Notes |
|------------|------|-------|
| Nop.Plugin.DiscountRules.CustomerRoles | Discount Rule | Has RouteProvider for admin UI |
| Nop.Plugin.DiscountRules.HasOneProduct | Discount Rule | Has RouteProvider for admin UI |
| Nop.Plugin.ExchangeRate.EcbExchange | Exchange Rate Provider | Simple service, no DI registration needed |
| Nop.Plugin.Payments.CheckMoneyOrder | Payment Method | Simple processor, no DI registration needed |
| Nop.Plugin.Payments.Manual | Payment Method | Simple processor, no DI registration needed |
| Nop.Plugin.Payments.PayPalDirect | Payment Method | Complex processor, has RouteProvider |
| Nop.Plugin.Payments.PayPalStandard | Payment Method | Complex processor, has RouteProvider |
| Nop.Plugin.Payments.PurchaseOrder | Payment Method | Simple processor, no DI registration needed |
| Nop.Plugin.Shipping.AustraliaPost | Shipping Method | Simple provider, no DI registration needed |
| Nop.Plugin.Shipping.CanadaPost | Shipping Method | Simple provider, no DI registration needed |
| Nop.Plugin.Shipping.Fedex | Shipping Method | Simple provider, no DI registration needed |
| Nop.Plugin.Shipping.UPS | Shipping Method | Simple provider, no DI registration needed |
| Nop.Plugin.Shipping.USPS | Shipping Method | Simple provider, no DI registration needed |
| Nop.Plugin.Widgets.GoogleAnalytics | Widget | Simple widget, no DI registration needed |

---

## Registration Extension Methods

### RegisterPluginDataContext<TContext>()

**Purpose**: Register a custom DbContext for a plugin with proper naming

**Location**: Extension method in nopCommerce core (Nop.Web.Framework.Mvc)

**Signature**:
```csharp
public static void RegisterPluginDataContext<TContext>(
    this IDependencyRegistrar registrar,
    ContainerBuilder builder,
    string contextName)
    where TContext : DbContext
```

**What It Does**:
1. Creates a named registration for the DbContext
2. Ensures database schema is initialized if needed
3. Registers the context as InstancePerLifetimeScope

**Usage Example**:
```csharp
this.RegisterPluginDataContext<CountryStateZipObjectContext>(
    builder, "nop_object_context_tax_country_state_zip");
```

---

## IRepositor Registration Pattern

All data-accessing plugins use the same pattern:

```csharp
builder.RegisterType<EfRepository<TEntity>>()
    .As<IRepository<TEntity>>()
    .WithParameter(ResolvedParameter.ForNamed<IDbContext>("context_name"))
    .InstancePerLifetimeScope();
```

**Why This Pattern**:
- Creates a new repository instance per lifetime scope (per request in web)
- Uses named DbContext parameter to support multiple DbContexts
- Allows standard repository operations on plugin-specific tables

---

## Registration Order Analysis

### Execution Sequence:

1. **Order 1 Registrars** (execute in this order based on discovery):
   - Nop.Plugin.Tax.FixedOrByCountryStateZip (registers tax data context)
   - Nop.Plugin.ExternalAuth.Facebook (simple service)
   - Nop.Plugin.Shipping.FixedOrByWeight (registers shipping data context)
   - Nop.Plugin.Pickup.PickupInStore (registers pickup data context)
   - Nop.Plugin.Feed.GoogleShopping (registers Google data context)

2. **Order 2 Registrars** (execute after all Order 1):
   - Nop.Plugin.Widgets.NivoSlider (depends on services from Order 1)

### Why Order Matters:

- **Order 1**: Core services and DbContexts that other components depend on
- **Order 2**: Plugins that consume services registered by Order 1 plugins

If NivoSlider registered at Order 1, it might not find required services from Order 1 plugins yet.

---

## Service Lifecycle Scopes

### InstancePerLifetimeScope()

**Meaning**: New instance created per DI scope (typically per HTTP request)

**Used For**:
- Services with dependencies on request context
- DbContexts (must be per-scope for EF)
- Repositories (tied to specific DbContext scope)
- Business services (need fresh state per request)

**Example**:
```csharp
builder.RegisterType<IShippingByWeightService>()
    .InstancePerLifetimeScope();
```

### WithParameter() for Dependencies

**Meaning**: Explicitly inject named dependency

**Used For**:
- Providing named service instances
- Ensuring correct DbContext used by repository

**Example**:
```csharp
builder.RegisterType<EfRepository<TaxRate>>()
    .WithParameter(ResolvedParameter.ForNamed<IDbContext>(
        "nop_object_context_tax_country_state_zip"))
    .InstancePerLifetimeScope();
```

---

## Testing Registered Services

### Verify Registration

```csharp
// In application after startup
var engine = EngineContext.Current;

// Test Order 1 registrations
var shippingService = engine.Resolve<IShippingByWeightService>();
var taxService = engine.Resolve<ICountryStateZipService>();
var googleService = engine.Resolve<IGoogleService>();
var pickupService = engine.Resolve<IStorePickupPointService>();
var facebookAuth = engine.Resolve<IOAuthProviderFacebookAuthorizer>();

// Test Order 2 registrations (depend on Order 1)
var controller = engine.Resolve<WidgetsNivoSliderController>();

// Test repositories
var shippingRepo = engine.Resolve<IRepository<ShippingByWeightRecord>>();
var taxRepo = engine.Resolve<IRepository<TaxRate>>();
var pickupRepo = engine.Resolve<IRepository<StorePickupPoint>>();
var googleRepo = engine.Resolve<IRepository<GoogleProductRecord>>();
```

### Verify DbContext

```csharp
var engine = EngineContext.Current;

// These should resolve correctly if plugin is loaded
var taxContext = engine.Resolve<CountryStateZipObjectContext>();
var shippingContext = engine.Resolve<ShippingByWeightObjectContext>();
var googleContext = engine.Resolve<GoogleProductObjectContext>();
var pickupContext = engine.Resolve<StorePickupPointObjectContext>();

// Verify they are functional
Assert.NotNull(taxContext);
Assert.NotNull(shippingContext);
```

---

## Troubleshooting Registrations

| Issue | Cause | Solution |
|-------|-------|----------|
| `"No registration for service"` error | Service not registered by plugin | Verify DependencyRegistrar.Register() was called |
| `"Multiple registrations found"` | Service registered twice | Check if plugin registered after core |
| DbContext resolve fails | Custom DbContext not registered | Check RegisterPluginDataContext() call |
| Repository resolve fails | Named DbContext not found | Verify WithParameter() references correct context name |
| Service has null dependencies | Dependency not registered | Check all service dependencies are registered |
| Plugin controller not found | Controller not registered in DI | Verify controller registration in DependencyRegistrar |

---

## Summary Statistics

| Metric | Value |
|--------|-------|
| Total Plugins | 20 |
| Plugins with DependencyRegistrar | 6 |
| Plugins with RouteProvider | 8 |
| Plugins with Data Context | 5 |
| Total Registered Services | ~15 unique service types |
| Order 1 Registrars | 5 |
| Order 2 Registrars | 1 |

---

## Related Documentation

- `PLUGIN_DISCOVERY_VALIDATION.md` - Overview of plugin discovery mechanism
- `PLUGIN_LOADING_TEST_PROCEDURES.md` - How to test these registrations
- `TASK_25_PLUGIN_LOADING_SUMMARY.md` - Technical implementation details

