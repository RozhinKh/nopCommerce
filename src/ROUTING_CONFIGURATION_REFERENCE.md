# Routing Configuration Reference Guide

## Overview

This document provides a quick reference for all routing configuration in the nopCommerce ASP.NET Core application. Use this for quick lookups of routes, patterns, and configuration details.

---

## Table of Contents

1. [Program.cs Routing Configuration](#programcs-routing-configuration)
2. [Admin Area Routes](#admin-area-routes)
3. [Public Store Routes](#public-store-routes)
4. [Plugin Routes](#plugin-routes)
5. [Special Routes](#special-routes)
6. [Route Attributes](#route-attributes)
7. [Route Constraints](#route-constraints)
8. [Quick Lookup Tables](#quick-lookup-tables)

---

## Program.cs Routing Configuration

### Location
`./src/Presentation/Nop.Web/Program.cs` (lines 529-610)

### Middleware Pipeline Order

```
[0] ExceptionHandlingMiddleware
[1] DeveloperExceptionPage / UseExceptionHandler
[2] UseHttpsRedirection
[3] UseStaticFiles
[4] InstallDetectionMiddleware
[5] UseRouting                          ← Routing engine starts
[6] UseAuthentication
[7] UseAuthorization
[8] UseSession
[9] CultureMiddleware
[10] RoutePublisher.RegisterRoutes()    ← Plugin routes registered
[11] app.MapControllers()               ← Attribute routes
[12] app.MapAreaControllerRoute()       ← Admin area routes
[13] app.MapControllerRoute()           ← Default public routes
```

### Key Configuration Code

```csharp
// Line 583-593: Register plugin-contributed routes
var typeFinder = app.Services.GetRequiredService<ITypeFinder>();
var routePublisher = new RoutePublisher(typeFinder, logger);
routePublisher.RegisterRoutes(app);

// Line 596: Handle attribute-routed controllers
app.MapControllers();

// Line 599-602: Configure area routes (Admin area)
app.MapAreaControllerRoute(
    name: "AdminArea",
    areaName: "Administration",
    pattern: "admin/{controller=Home}/{action=Index}/{id?}");

// Line 605-607: Default route (Public store)
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
```

---

## Admin Area Routes

### Configuration

| Property | Value |
|----------|-------|
| Route Name | `AdminArea` |
| Area Name | `Administration` |
| Pattern | `admin/{controller=Home}/{action=Index}/{id?}` |
| Default Controller | `Home` |
| Default Action | `Index` |
| Optional Parameter | `id` |

### Required Controller Attribute

```csharp
[Area("Administration")]
public class SomeController : BaseAdminController { }
```

### Route Pattern Breakdown

```
admin/{controller=Home}/{action=Index}/{id?}
│    │  │                │              │
│    │  │                │              └─ Optional: ID parameter
│    │  │                └─ Default action: Index
│    │  └─ Default controller: Home (optional)
│    └─ Literal: "admin" prefix required
└─ Literal: "admin" prefix required
```

### Example Admin Routes

| URL | Controller | Action | ID |
|-----|-----------|--------|-----|
| `/admin/` | Home | Index | - |
| `/admin/home/index` | Home | Index | - |
| `/admin/product/list` | Product | List | - |
| `/admin/customer/edit/5` | Customer | Edit | 5 |
| `/admin/order/view/12` | Order | View | 12 |

### Admin Controllers Location

`./src/Presentation/Nop.Web/Administration/Controllers/`

### Admin Controllers List (Partial)

- ActivityLogController
- AffiliateController
- BlogController
- CampaignController
- CategoryController
- CommonController
- CustomerController
- DiscountController
- HomeController
- OrderController
- ProductController
- ... (45+ total)

---

## Public Store Routes

### Configuration

| Property | Value |
|----------|-------|
| Route Name | `default` |
| Area Name | (none) |
| Pattern | `{controller=Home}/{action=Index}/{id?}` |
| Default Controller | `Home` |
| Default Action | `Index` |
| Optional Parameter | `id` |

### Route Pattern Breakdown

```
{controller=Home}/{action=Index}/{id?}
│                 │                │
│                 │                └─ Optional: ID parameter
│                 └─ Default action: Index
└─ Default controller: Home (optional)
```

### Example Public Routes

| URL | Controller | Action | ID |
|-----|-----------|--------|-----|
| `/` | Home | Index | - |
| `/home/` | Home | Index | - |
| `/home/index` | Home | Index | - |
| `/product/details/5` | Product | Details | 5 |
| `/cart/add` | ShoppingCart | Add | - |
| `/cart/index` | ShoppingCart | Index | - |
| `/checkout/index` | Checkout | Index | - |
| `/blog/list` | Blog | List | - |
| `/blog/post/3` | Blog | Post | 3 |

### Public Controllers Location

`./src/Presentation/Nop.Web/Controllers/`

### Public Controllers List

- BackInStockSubscriptionController
- BackwardCompatibility1XController
- BackwardCompatibility2XController
- BlogController
- BoardsController
- CatalogController
- CheckoutController
- CommonController
- CustomerController
- DownloadController
- ExternalAuthenticationController
- HomeController
- InstallController
- NewsController
- OrderController
- ProductController
- ShoppingCartController
- TopicController
- VendorController
- ... (27+ total)

---

## Plugin Routes

### Configuration Method

Plugins define routes via `IRouteProvider` implementations:

```csharp
public class RouteProvider : IRouteProvider
{
    public void RegisterRoutes(IEndpointRouteBuilder endpointRouteBuilder)
    {
        endpointRouteBuilder.MapControllerRoute(
            name: "RouteName",
            pattern: "Plugins/PluginName/Action",
            defaults: new { controller = "ControllerName", action = "ActionName" }
        );
    }
    
    public int Priority { get { return 0; } }
}
```

### Plugin Routes Summary

| # | Plugin | Routes | Pattern | Priority |
|----|--------|--------|---------|----------|
| 1 | Nop.Plugin.Payments.PayPalStandard | 3 | `Plugins/PaymentPayPalStandard/*` | 0 |
| 2 | Nop.Plugin.Shipping.FixedOrByWeight | 1 | `Plugins/ShippingFixedOrByWeight/*` | 0 |
| 3 | Nop.Plugin.ExternalAuth.Facebook | 2 | `Plugins/ExternalAuthFacebook/*` | 0 |
| 4 | Nop.Plugin.Pickup.PickupInStore | 2 | `Plugins/PickupPickupInStore/*` | 0 |
| 5 | Nop.Plugin.Tax.FixedOrByCountryStateZip | 1 | `Plugins/TaxFixedOrByCountryStateZip/*` | 0 |
| 6 | Nop.Plugin.DiscountRules.HasOneProduct | 1 | `Plugins/DiscountRulesHasOneProduct/*` | 0 |
| 7 | Nop.Plugin.DiscountRules.CustomerRoles | 1 | `Plugins/DiscountRulesCustomerRoles/*` | 0 |
| 8 | Nop.Plugin.Payments.PayPalDirect | 1 | `Plugins/PaymentPayPalDirect/*` | 0 |

**Total**: 12 plugin routes across 8 plugins

### Plugin Routes by Plugin

#### 1. Nop.Plugin.Payments.PayPalStandard

File: `./src/Plugins/Nop.Plugin.Payments.PayPalStandard/RouteProvider.cs`

| Route Name | Pattern | Controller | Action |
|------------|---------|-----------|--------|
| Plugin.Payments.PayPalStandard.PDTHandler | `Plugins/PaymentPayPalStandard/PDTHandler` | PaymentPayPalStandard | PDTHandler |
| Plugin.Payments.PayPalStandard.IPNHandler | `Plugins/PaymentPayPalStandard/IPNHandler` | PaymentPayPalStandard | IPNHandler |
| Plugin.Payments.PayPalStandard.CancelOrder | `Plugins/PaymentPayPalStandard/CancelOrder` | PaymentPayPalStandard | CancelOrder |

#### 2. Nop.Plugin.Shipping.FixedOrByWeight

File: `./src/Plugins/Nop.Plugin.Shipping.FixedOrByWeight/RouteProvider.cs`

| Route Name | Pattern | Controller | Action |
|------------|---------|-----------|--------|
| Plugin.Shipping.FixedOrByWeight.Configure | `Plugins/ShippingFixedOrByWeight/Configure` | ShippingFixedOrByWeight | Configure |

#### 3. Nop.Plugin.ExternalAuth.Facebook

File: `./src/Plugins/Nop.Plugin.ExternalAuth.Facebook/RouteProvider.cs`

| Route Name | Pattern | Controller | Action |
|------------|---------|-----------|--------|
| Plugin.ExternalAuth.Facebook.Login | `Plugins/ExternalAuthFacebook/Login` | ExternalAuthFacebook | Login |
| Plugin.ExternalAuth.Facebook.LoginCallback | `Plugins/ExternalAuthFacebook/LoginCallback` | ExternalAuthFacebook | LoginCallback |

#### 4. Nop.Plugin.Pickup.PickupInStore

File: `./src/Plugins/Nop.Plugin.Pickup.PickupInStore/RouteProvider.cs`

| Route Name | Pattern | Controller | Action |
|------------|---------|-----------|--------|
| Plugin.Pickup.PickupInStore.Configure | `Plugins/PickupPickupInStore/Configure` | PickupPickupInStore | Configure |
| Plugin.Pickup.PickupInStore.StoreList | `Plugins/PickupPickupInStore/StoreList` | PickupPickupInStore | StoreList |

#### 5. Nop.Plugin.Tax.FixedOrByCountryStateZip

File: `./src/Plugins/Nop.Plugin.Tax.FixedOrByCountryStateZip/RouteProvider.cs`

| Route Name | Pattern | Controller | Action |
|------------|---------|-----------|--------|
| Plugin.Tax.FixedOrByCountryStateZip.Configure | `Plugins/TaxFixedOrByCountryStateZip/Configure` | TaxFixedOrByCountryStateZip | Configure |

#### 6. Nop.Plugin.DiscountRules.HasOneProduct

File: `./src/Plugins/Nop.Plugin.DiscountRules.HasOneProduct/RouteProvider.cs`

| Route Name | Pattern | Controller | Action |
|------------|---------|-----------|--------|
| Plugin.DiscountRules.HasOneProduct.Configure | `Plugins/DiscountRulesHasOneProduct/Configure` | DiscountRulesHasOneProduct | Configure |

#### 7. Nop.Plugin.DiscountRules.CustomerRoles

File: `./src/Plugins/Nop.Plugin.DiscountRules.CustomerRoles/RouteProvider.cs`

| Route Name | Pattern | Controller | Action |
|------------|---------|-----------|--------|
| Plugin.DiscountRules.CustomerRoles.Configure | `Plugins/DiscountRulesCustomerRoles/Configure` | DiscountRulesCustomerRoles | Configure |

#### 8. Nop.Plugin.Payments.PayPalDirect

File: `./src/Plugins/Nop.Plugin.Payments.PayPalDirect/RouteProvider.cs`

| Route Name | Pattern | Controller | Action |
|------------|---------|-----------|--------|
| Plugin.Payments.PayPalDirect.ConfirmOrder | `Plugins/PaymentPayPalDirect/ConfirmOrder` | PaymentPayPalDirect | ConfirmOrder |

---

## Special Routes

### Error/Not Found Routes

| Route | Purpose | Handler |
|-------|---------|---------|
| (any invalid) | 404 Not Found | CommonController.PageNotFound() |
| /Home/Error | 500 Error | HomeController.Error() |
| /Access-Denied | 403 Access Denied | SecurityController.AccessDenied() |

### Installation Routes

| Route | Purpose | Handler |
|-------|---------|---------|
| /install | Installation wizard | InstallController |
| /install/index | Install start | InstallController.Index() |
| /install/configure-store | Store configuration | InstallController.ConfigureStore() |

### Keep-Alive Route

| Route | Purpose | Handler |
|-------|---------|---------|
| /keepalive/ | Application keep-alive | KeepAliveController.Index() |

---

## Route Attributes

### Area Attribute

```csharp
[Area("Administration")]
public class SomeAdminController : BaseAdminController { }
```

- **Location**: On controller class
- **Required for**: Admin controllers to be routed to admin area
- **Value**: "Administration"
- **Effect**: Routes use admin/{controller}/{action} pattern

### Route Attribute

```csharp
[Route("custom/route")]
public IActionResult SomeAction() { }
```

- **Location**: On controller or action
- **Purpose**: Define custom routes outside convention
- **Example**: `[Route("api/products/[action]")]`
- **Priority**: Highest (processed first)

### HttpMethod Attributes

```csharp
[HttpGet]
[HttpPost]
[HttpPut]
[HttpDelete]
[HttpPatch]
```

- **Location**: On action method
- **Purpose**: Restrict action to specific HTTP methods
- **Example**: `[HttpPost] public IActionResult Create(Model model)`

### Authorization Attributes

```csharp
[Authorize]
[AllowAnonymous]
[AdminAuthorize]
[AdminValidateIpAddress]
[AdminVendorValidation]
[AdminAntiForgery]
```

- **Location**: On controller or action
- **Purpose**: Control access to routes
- **Admin-specific**: BaseAdminController has several authorization attributes

### Security Attributes

```csharp
[NopHttpsRequirement(SslRequirement.Yes)]    // Admin routes
[NopHttpsRequirement(SslRequirement.No)]     // Public routes
```

- **Location**: On controller or action
- **Purpose**: Enforce HTTPS requirements
- **Values**: Yes, No, Conditional

---

## Route Constraints

### Built-in Constraints

ASP.NET Core supports route constraints in patterns:

```csharp
// Example: Only match numeric IDs
pattern: "{controller}/{action}/{id:int}"

// Example: Only match email format
pattern: "{controller}/{action}/{email:regex(^[^@\\s]+@[^@\\s]+\\.[^@\\s]+$)}"
```

### Common Constraint Types

| Constraint | Example | Matches |
|-----------|---------|---------|
| int | `{id:int}` | 123 (numbers only) |
| alpha | `{name:alpha}` | ABC (letters only) |
| regex | `{id:regex(^\d{3}$)}` | Regex pattern |
| minlength | `{name:minlength(3)}` | 3+ characters |
| maxlength | `{name:maxlength(10)}` | Max 10 characters |

### Current Application Usage

Current routes use no constraints (accept any values, validate in controller):

```csharp
// Current pattern (no constraints)
pattern: "{controller=Home}/{action=Index}/{id?}"

// All of these match:
/product/details/5
/product/details/abc
/product/details/special-product
```

---

## Quick Lookup Tables

### Route Pattern Cheat Sheet

| Pattern | Matches | Example |
|---------|---------|---------|
| `admin/{controller}/{action}/{id?}` | Admin routes | `/admin/product/edit/5` |
| `{controller}/{action}/{id?}` | Public routes | `/product/details/5` |
| `Plugins/{name}/{action}` | Plugin routes | `/Plugins/PayPalStandard/PDT` |
| `{controller=Home}/{action=Index}` | With defaults | `/` or `/home` or `/home/index` |
| `{id?}` | Optional parameter | `/product/5` or `/product` |

### HTTP Methods Quick Reference

| Method | Use Case | Example |
|--------|----------|---------|
| GET | Retrieve data | `/product/details/5` |
| POST | Create/Update | Form submission |
| PUT | Replace resource | API update |
| DELETE | Remove resource | API delete |
| PATCH | Partial update | API partial update |

### Response Status Codes

| Code | Meaning | Example |
|------|---------|---------|
| 200 | OK | Route matched, action executed |
| 302 | Redirect | Redirect to another URL |
| 400 | Bad Request | Invalid parameters |
| 403 | Forbidden | Access denied (authorization) |
| 404 | Not Found | Invalid route |
| 500 | Server Error | Exception during execution |

---

## Common Route Patterns

### Getting Home Page

```
GET /                          → HomeController.Index()
GET /home                      → HomeController.Index()
GET /home/index                → HomeController.Index()
```

All three work due to default route and default controller/action.

### Getting Product Page

```
GET /product/details/5         → ProductController.Details(5)
GET /Product/Details/5         → ProductController.Details(5)  (case-insensitive)
```

### Getting Admin Page

```
GET /admin/                    → HomeController.Index() in admin area
GET /admin/home                → HomeController.Index() in admin area
GET /admin/home/index          → HomeController.Index() in admin area
GET /admin/product/list        → ProductController.List() in admin area
```

### Plugin Routes

```
GET /Plugins/PayPalStandard/PDTHandler    → PaymentPayPalStandard.PDTHandler()
GET /Plugins/ExternalAuthFacebook/Login  → ExternalAuthFacebook.Login()
```

---

## Troubleshooting Route Issues

### Route Not Found (404)

| Check | Location |
|-------|----------|
| Controller exists | Controllers/ or Administration/Controllers/ |
| Controller inherits from base class | BasePublicController or BaseAdminController |
| Action method exists | Public method in controller |
| Area attribute present (admin) | [Area("Administration")] on controller |
| Route spelled correctly | Check URL spelling |

### Ambiguous Route

| Check | Action |
|-------|--------|
| Duplicate route names | Rename routes to be unique |
| Overlapping patterns | Adjust route patterns |
| Plugin conflicts | Check plugin routes |

### Route Goes to Wrong Action

| Check | Action |
|-------|--------|
| Controller/action name match | Verify names exactly |
| Default values in route | Check defaults in MapControllerRoute |
| Route order | Check route registration order |
| Route attributes conflict | Check [Route] attributes |

---

## Version

- Version: 1.0
- Created: Task 30
- Status: READY FOR REFERENCE

