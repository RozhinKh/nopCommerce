# Routing and Endpoint Configuration Validation

## Overview

This document provides comprehensive validation procedures for ASP.NET Core endpoint routing and endpoint configuration in the migrated nopCommerce application. It covers the migration from legacy `RouteTable.MapRoute` to modern ASP.NET Core endpoint routing via `IEndpointRouteBuilder`.

## Validation Status: READY FOR TESTING

All routing configuration is in place in `Program.cs` and plugin implementations are ready for validation.

---

## Architecture Overview

### Routing Pipeline in Program.cs

The routing pipeline is configured in `ConfigurePipeline()` method (lines 529-610):

```
0.  ExceptionHandlingMiddleware (catches exceptions, logs them)
1.  DeveloperExceptionPage or UseExceptionHandler (environment-specific)
2.  UseHttpsRedirection
3.  UseStaticFiles (CSS, JS, images bypass custom logic)
4.  InstallDetectionMiddleware (database installation check)
5.  UseRouting (routing engine)
6.  UseAuthentication (cookie-based authentication)
7.  UseAuthorization (authorization checks)
8.  UseSession (session state)
9.  CultureMiddleware (culture/language setup)
10. RoutePublisher.RegisterRoutes() (plugin-contributed routes)
11. app.MapControllers() (attribute-routed controllers)
12. app.MapAreaControllerRoute() (Admin area: pattern="admin/{controller=Home}/{action=Index}/{id?}")
13. app.MapControllerRoute() (Default route: pattern="{controller=Home}/{action=Index}/{id?}")
```

### Routing Layers (in priority order)

1. **Attribute Routes** (via MapControllers) - Highest priority
   - Routes defined with `[Route]` and `[HttpGet/Post/etc]` attributes
   - Processed first by ASP.NET Core

2. **Plugin Routes** (via RoutePublisher.RegisterRoutes)
   - Routes defined by plugin `IRouteProvider` implementations
   - Registered before convention-based routes
   - 8 plugins with custom route providers

3. **Area Routes** (via MapAreaControllerRoute)
   - "Administration" area with pattern: `admin/{controller=Home}/{action=Index}/{id?}`
   - Controllers must have `[Area("Administration")]` attribute
   - Applied before default routes

4. **Convention Routes** (via MapControllerRoute)
   - Default route: `{controller=Home}/{action=Index}/{id?}`
   - Lowest priority, acts as fallback
   - Works for public store controllers

---

## Routing Configuration Details

### 1. Admin Area Routing

**Pattern**: `admin/{controller=Home}/{action=Index}/{id?}`

**Area Name**: `Administration`

**Requirement**: All admin controllers must inherit from `BaseAdminController` which has `[Area("Administration")]` attribute

**Location**: Program.cs, line 599-602

```csharp
app.MapAreaControllerRoute(
    name: "AdminArea",
    areaName: "Administration",
    pattern: "admin/{controller=Home}/{action=Index}/{id?}");
```

**Admin Controllers Location**: `./src/Presentation/Nop.Web/Administration/Controllers/`

**Example Routes**:
- `/admin/home/index` → HomeController.Index()
- `/admin/product/list` → ProductController.List()
- `/admin/customer/edit/5` → CustomerController.Edit(5)

**BaseAdminController Attributes**:
- `[Area("Administration")]` - Required for area routing
- `[NopHttpsRequirement(SslRequirement.Yes)]` - Forces HTTPS
- `[AdminValidateIpAddress]` - Validates admin IP address
- `[AdminAuthorize]` - Requires admin authentication
- `[AdminAntiForgery]` - CSRF protection
- `[AdminVendorValidation]` - Vendor-specific validation

### 2. Default Route (Public Store)

**Pattern**: `{controller=Home}/{action=Index}/{id?}`

**Requirement**: Controllers in `./src/Presentation/Nop.Web/Controllers/` inherit from `BasePublicController`

**Location**: Program.cs, line 605-607

```csharp
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
```

**Public Controllers Location**: `./src/Presentation/Nop.Web/Controllers/`

**Example Routes**:
- `/` or `/home/index` → HomeController.Index()
- `/product/details/5` → ProductController.Details(5)
- `/cart/add` → ShoppingCartController.Add()
- `/checkout/index` → CheckoutController.Index()

**BasePublicController Attributes**:
- `[NopHttpsRequirement(SslRequirement.No)]` - Optional HTTPS
- No area specification (default public area)

### 3. Plugin Routes

**Pattern**: Varies by plugin, typically `Plugins/{PluginName}/{Action}`

**Mechanism**: `RoutePublisher.RegisterRoutes()` discovers and registers all `IRouteProvider` implementations

**Location**: Program.cs, lines 582-593 (registration)

```csharp
var typeFinder = app.Services.GetRequiredService<ITypeFinder>();
var routePublisher = new RoutePublisher(typeFinder, logger);
routePublisher.RegisterRoutes(app);
```

**Registration Order**: Routes sorted by `Priority` property (descending)

---

## Plugin Route Providers (8 Total)

### 1. Nop.Plugin.Payments.PayPalStandard

**File**: `./src/Plugins/Nop.Plugin.Payments.PayPalStandard/RouteProvider.cs`

**Priority**: 0

**Routes**:
| Route Name | Pattern | Controller | Action |
|------------|---------|-----------|--------|
| Plugin.Payments.PayPalStandard.PDTHandler | `Plugins/PaymentPayPalStandard/PDTHandler` | PaymentPayPalStandard | PDTHandler |
| Plugin.Payments.PayPalStandard.IPNHandler | `Plugins/PaymentPayPalStandard/IPNHandler` | PaymentPayPalStandard | IPNHandler |
| Plugin.Payments.PayPalStandard.CancelOrder | `Plugins/PaymentPayPalStandard/CancelOrder` | PaymentPayPalStandard | CancelOrder |

**Test Endpoints**:
- http://localhost/Plugins/PaymentPayPalStandard/PDTHandler
- http://localhost/Plugins/PaymentPayPalStandard/IPNHandler
- http://localhost/Plugins/PaymentPayPalStandard/CancelOrder

### 2. Nop.Plugin.Shipping.FixedOrByWeight

**File**: `./src/Plugins/Nop.Plugin.Shipping.FixedOrByWeight/RouteProvider.cs`

**Priority**: 0

**Routes**:
| Route Name | Pattern | Controller | Action |
|------------|---------|-----------|--------|
| Plugin.Shipping.FixedOrByWeight.Configure | `Plugins/ShippingFixedOrByWeight/Configure` | ShippingFixedOrByWeight | Configure |

**Test Endpoint**:
- http://localhost/Plugins/ShippingFixedOrByWeight/Configure

### 3. Nop.Plugin.ExternalAuth.Facebook

**File**: `./src/Plugins/Nop.Plugin.ExternalAuth.Facebook/RouteProvider.cs`

**Priority**: 0

**Routes**:
| Route Name | Pattern | Controller | Action |
|------------|---------|-----------|--------|
| Plugin.ExternalAuth.Facebook.Login | `Plugins/ExternalAuthFacebook/Login` | ExternalAuthFacebook | Login |
| Plugin.ExternalAuth.Facebook.LoginCallback | `Plugins/ExternalAuthFacebook/LoginCallback` | ExternalAuthFacebook | LoginCallback |

**Test Endpoints**:
- http://localhost/Plugins/ExternalAuthFacebook/Login
- http://localhost/Plugins/ExternalAuthFacebook/LoginCallback

### 4. Nop.Plugin.Pickup.PickupInStore

**File**: `./src/Plugins/Nop.Plugin.Pickup.PickupInStore/RouteProvider.cs`

**Priority**: 0

**Routes**:
| Route Name | Pattern | Controller | Action |
|------------|---------|-----------|--------|
| Plugin.Pickup.PickupInStore.Configure | `Plugins/PickupPickupInStore/Configure` | PickupPickupInStore | Configure |
| Plugin.Pickup.PickupInStore.StoreList | `Plugins/PickupPickupInStore/StoreList` | PickupPickupInStore | StoreList |

**Test Endpoints**:
- http://localhost/Plugins/PickupPickupInStore/Configure
- http://localhost/Plugins/PickupPickupInStore/StoreList

### 5. Nop.Plugin.Tax.FixedOrByCountryStateZip

**File**: `./src/Plugins/Nop.Plugin.Tax.FixedOrByCountryStateZip/RouteProvider.cs`

**Priority**: 0

**Routes**:
| Route Name | Pattern | Controller | Action |
|------------|---------|-----------|--------|
| Plugin.Tax.FixedOrByCountryStateZip.Configure | `Plugins/TaxFixedOrByCountryStateZip/Configure` | TaxFixedOrByCountryStateZip | Configure |

**Test Endpoint**:
- http://localhost/Plugins/TaxFixedOrByCountryStateZip/Configure

### 6. Nop.Plugin.DiscountRules.HasOneProduct

**File**: `./src/Plugins/Nop.Plugin.DiscountRules.HasOneProduct/RouteProvider.cs`

**Priority**: 0

**Routes**:
| Route Name | Pattern | Controller | Action |
|------------|---------|-----------|--------|
| Plugin.DiscountRules.HasOneProduct.Configure | `Plugins/DiscountRulesHasOneProduct/Configure` | DiscountRulesHasOneProduct | Configure |

**Test Endpoint**:
- http://localhost/Plugins/DiscountRulesHasOneProduct/Configure

### 7. Nop.Plugin.DiscountRules.CustomerRoles

**File**: `./src/Plugins/Nop.Plugin.DiscountRules.CustomerRoles/RouteProvider.cs`

**Priority**: 0

**Routes**:
| Route Name | Pattern | Controller | Action |
|------------|---------|-----------|--------|
| Plugin.DiscountRules.CustomerRoles.Configure | `Plugins/DiscountRulesCustomerRoles/Configure` | DiscountRulesCustomerRoles | Configure |

**Test Endpoint**:
- http://localhost/Plugins/DiscountRulesCustomerRoles/Configure

### 8. Nop.Plugin.Payments.PayPalDirect

**File**: `./src/Plugins/Nop.Plugin.Payments.PayPalDirect/RouteProvider.cs`

**Priority**: 0

**Routes**:
| Route Name | Pattern | Controller | Action |
|------------|---------|-----------|--------|
| Plugin.Payments.PayPalDirect.ConfirmOrder | `Plugins/PaymentPayPalDirect/ConfirmOrder` | PaymentPayPalDirect | ConfirmOrder |

**Test Endpoint**:
- http://localhost/Plugins/PaymentPayPalDirect/ConfirmOrder

---

## 404 Error Handling

### How 404s Work in ASP.NET Core Routing

When a request comes to an invalid route (e.g., `/nonexistent/route`):

1. **ExceptionHandlingMiddleware** - Does not catch 404 (it's not an exception)
2. **Routing Engine (UseRouting)** - Processes route matching
3. **MapControllers, MapAreaControllerRoute, MapControllerRoute** - No match found
4. **Result**: ASP.NET Core returns a 404 response

### Custom 404 Handling

Option 1: **Catch-all route** (Lowest priority, last route)
```csharp
app.MapFallback(async (context) => {
    context.Response.StatusCode = 404;
    // Render custom 404 page
});
```

Option 2: **Redirect to error controller action**
- Create a catch-all route that captures non-matching requests
- Redirect to CommonController.PageNotFound()

### CommonController.PageNotFound() Action

**Location**: `./src/Presentation/Nop.Web/Controllers/CommonController.cs` (line 106-113)

```csharp
public virtual ActionResult PageNotFound()
{
    this.Response.StatusCode = 404;
    this.Response.TrySkipIisCustomErrors = true;
    this.Response.ContentType = "text/html";
    return View();
}
```

**View**: `./src/Presentation/Nop.Web/Views/Common/PageNotFound.cshtml`

### Testing 404 Handling

Request a non-existent route:
```
GET /nonexistent/route HTTP/1.1
Host: localhost
```

**Expected Response**:
- Status Code: 404
- Content-Type: text/html
- Body: Either default ASP.NET Core 404 page OR custom PageNotFound view
- No 500 Internal Server Error

---

## Pre-Startup Validation Checklist

### Code Review (Before Running Application)

- [ ] **Program.cs Routing Configuration**
  - [ ] Line 596: `app.MapControllers()` present
  - [ ] Line 599-602: `app.MapAreaControllerRoute()` configured for "Administration" area
  - [ ] Line 605-607: Default `app.MapControllerRoute()` configured
  - [ ] Line 582-593: `RoutePublisher.RegisterRoutes()` called before MapControllers
  - [ ] Middleware order correct (UseRouting before UseAuthentication)

- [ ] **BaseAdminController**
  - [ ] File: `./src/Presentation/Nop.Web/Administration/Controllers/BaseAdminController.cs`
  - [ ] Line 14: `[Area("Administration")]` attribute present
  - [ ] All admin controllers inherit from BaseAdminController

- [ ] **Plugin Route Providers**
  - [ ] 8 IRouteProvider implementations found
  - [ ] Each RegisterRoutes() method uses `endpointRouteBuilder.MapControllerRoute()`
  - [ ] No legacy RouteTable.MapRoute() calls remaining
  - [ ] All routes follow "Plugins/{PluginName}/{Action}" pattern

- [ ] **Exception Handling Middleware**
  - [ ] ExceptionHandlingMiddleware registered as first middleware
  - [ ] 404 handling not in ExceptionHandlingMiddleware (correct)
  - [ ] 500 error handling in place for unhandled exceptions

### Compilation Verification

- [ ] Solution compiles without errors
- [ ] No router-related compilation warnings
- [ ] All controller classes compile
- [ ] All RouteProvider classes compile

---

## Startup Validation Checklist

### Application Startup Testing

**Prerequisites**:
- Database is installed and accessible
- Application built to `Plugins/Bin/` directory
- All dependencies resolved

**Steps**:

1. **Start Application**
   ```
   dotnet run
   ```
   
   **Expected Output in Debug Window**:
   ```
   Configuring middleware pipeline...
   Custom exception handling middleware configured
   Static files middleware configured
   Install detection middleware configured
   Registering plugin routes via RoutePublisher...
   Plugin routes registered successfully
   Middleware pipeline configured successfully
   ```

2. **Check Application Logs**
   - Look for errors during RoutePublisher initialization
   - Look for plugin route registration messages
   - Look for route conflicts or ambiguity errors
   - No 500 errors during startup

3. **Verify RoutePublisher Output**
   - Log should show: "Registering plugin routes via RoutePublisher..."
   - Log should show: "Plugin routes registered successfully"
   - No error messages about uninstalled plugins
   - No error messages about missing route providers

4. **Review Debug Output**
   - Plugin route providers should be instantiated without errors
   - Each plugin route should be registered with appropriate priority
   - RoutePublisher should complete successfully before MapControllers

---

## Runtime Validation Checklist

### Test Admin Area Routes

**Test Case 1: Admin Home Page**
```
Request: GET /admin/home/index
Expected: 200 OK response with Admin home page
Should NOT be: 404 or 500
```

**Test Case 2: Admin Product List**
```
Request: GET /admin/product/list
Expected: 200 OK response with product list (or 403 Forbidden if not authorized)
Should NOT be: 404 or 500
```

**Test Case 3: Admin Dashboard**
```
Request: GET /admin/
Expected: 200 OK (redirects to /admin/home/index or loads home page)
Should NOT be: 404 or 500
```

### Test Default Controller/Action Routes

**Test Case 4: Public Home Page**
```
Request: GET /home/index
Expected: 200 OK response with public home page
Should NOT be: 404 or 500
```

**Test Case 5: Home Root Path**
```
Request: GET /
Expected: 200 OK (redirects to /home/index or loads home page)
Should NOT be: 404 or 500
```

**Test Case 6: Public Product Page**
```
Request: GET /product/details/{id}
Expected: 200 OK response with product details (or 404 if product doesn't exist)
Should NOT be: 500
```

**Test Case 7: Public Shopping Cart**
```
Request: GET /shoppingcart/index
Expected: 200 OK response with shopping cart page
Should NOT be: 404 or 500
```

### Test Plugin Routes

**Test Case 8: PayPal Standard Routes**
```
Request: GET /Plugins/PaymentPayPalStandard/PDTHandler
Expected: 200 OK or appropriate handler response
Should NOT be: 404 or 500
```

**Test Case 9: Shipping Plugin Route**
```
Request: GET /Plugins/ShippingFixedOrByWeight/Configure
Expected: 200 OK (or 403 Forbidden if not authorized)
Should NOT be: 404 or 500
```

**Test Case 10: Facebook Authentication Route**
```
Request: GET /Plugins/ExternalAuthFacebook/Login
Expected: 200 OK or appropriate handler response
Should NOT be: 404 or 500
```

**Test Case 11: Pickup In Store Routes**
```
Request: GET /Plugins/PickupPickupInStore/Configure
Expected: 200 OK (or 403 Forbidden if not authorized)
Should NOT be: 404 or 500
```

### Test Custom Route Attributes

**Test Case 12: Routes with [Route] Attribute**
```
Request: GET /any/custom/route-with-attribute
Expected: Depends on controller implementation
Should work: If controller has [Route(...)] attribute
Should NOT be: Always 404 if attribute routing works
```

### Test 404 Error Handling

**Test Case 13: Non-existent Route**
```
Request: GET /nonexistent/route
Expected: 404 response
Content-Type: text/html
Body: Either ASP.NET Core 404 page or custom PageNotFound view
Should NOT be: 500 Internal Server Error
```

**Test Case 14: Mismatched Route Parameters**
```
Request: GET /product/details/not-a-number
Expected: 404 or appropriate error handling
Should NOT be: 500 Internal Server Error
```

**Test Case 15: Invalid Area**
```
Request: GET /invalidarea/home/index
Expected: 404 response
Should NOT be: 500 Internal Server Error
```

### Test Route Conflicts

**Test Case 16: Verify No Conflicting Routes**
```
Purpose: Ensure admin and public routes don't conflict
- Admin routes should only match /admin/* patterns
- Public routes should match /{controller}/{action}
- Plugin routes should match /Plugins/* patterns
Expected: Each route matches only intended requests
```

---

## Detailed Test Procedures

### Procedure 1: Validate Admin Area Routing

**Objective**: Verify that admin area routing works correctly

**Prerequisites**:
- Application running
- Admin user account exists
- Admin authentication working

**Steps**:

1. Open browser and navigate to `http://localhost/admin/home/index`
2. Verify request matches "AdminArea" route pattern
3. Verify response is 200 OK
4. Verify page content is admin home page
5. Try navigating to other admin pages:
   - `/admin/product/list`
   - `/admin/customer/list`
   - `/admin/order/list`
6. Verify each page loads correctly
7. Verify URLs follow `/admin/{controller}/{action}` pattern

**Success Criteria**:
- ✅ All admin routes resolve without 404
- ✅ No 500 errors
- ✅ Page content matches expected admin pages
- ✅ Admin area is not accessible without authentication

### Procedure 2: Validate Default Public Routes

**Objective**: Verify that default controller/action routing works for public store

**Prerequisites**:
- Application running
- Public store accessible

**Steps**:

1. Navigate to `http://localhost/` (root path)
   - Should load home page or redirect to `/home/index`
2. Navigate to `http://localhost/home/index`
   - Should load home page
3. Navigate to other public controller actions:
   - `/product/list`
   - `/cart/index`
   - `/checkout/index`
   - `/blog/list`
4. Verify each page loads correctly
5. Verify URLs follow `/{controller}/{action}` pattern

**Success Criteria**:
- ✅ Root path resolves to home page
- ✅ All public routes resolve without 404
- ✅ No 500 errors
- ✅ Page content matches expected pages

### Procedure 3: Validate Plugin Route Registration

**Objective**: Verify that all plugin routes are discovered and registered

**Prerequisites**:
- Application running
- Plugins built to `Plugins/Bin/` directory
- Application logs accessible

**Steps**:

1. Check application startup logs for plugin route registration messages
2. Verify message: "Registering plugin routes via RoutePublisher..."
3. Verify message: "Plugin routes registered successfully"
4. Look for any error messages about plugins
5. Navigate to each plugin route endpoint:
   - `/Plugins/PaymentPayPalStandard/PDTHandler`
   - `/Plugins/ShippingFixedOrByWeight/Configure`
   - `/Plugins/ExternalAuthFacebook/Login`
   - `/Plugins/PickupPickupInStore/Configure`
   - `/Plugins/TaxFixedOrByCountryStateZip/Configure`
   - `/Plugins/DiscountRulesHasOneProduct/Configure`
   - `/Plugins/DiscountRulesCustomerRoles/Configure`
   - `/Plugins/PaymentPayPalDirect/ConfirmOrder`
6. Verify each endpoint is accessible (may require authentication)

**Success Criteria**:
- ✅ Plugin route registration logged successfully
- ✅ No error messages for plugin routes
- ✅ All 8 plugin routes are accessible
- ✅ 404 errors for uninstalled plugins are expected

### Procedure 4: Validate 404 Error Handling

**Objective**: Verify that invalid routes return proper 404 responses

**Prerequisites**:
- Application running
- Browser developer tools available (for response inspection)

**Steps**:

1. Open Browser Developer Tools (F12)
2. Navigate to Network tab
3. Request a non-existent route: `http://localhost/nonexistent/route`
4. Inspect response:
   - Status Code should be 404
   - Content-Type should be text/html
   - Response body should contain error page
5. Request another invalid route: `http://localhost/invalid/path/here`
6. Verify same 404 behavior
7. Request valid prefix but invalid action: `/home/nonexistentaction`
8. Verify 404 response

**Success Criteria**:
- ✅ Invalid routes return 404, not 500
- ✅ Response content-type is text/html
- ✅ Error page displays correctly
- ✅ No exception stack traces in response (production mode)

### Procedure 5: Validate Route Parameter Constraints

**Objective**: Verify that route parameters work correctly

**Prerequisites**:
- Application running
- Test data with known IDs available

**Steps**:

1. Navigate to valid product detail page: `/product/details/1`
   - Should load product details if ID=1 exists
2. Navigate to invalid product detail page: `/product/details/999999`
   - Should return 404 (product not found) or error page
3. Navigate with non-numeric ID: `/product/details/abc`
   - Should return 404 or error page
4. Navigate to valid order detail: `/order/details/1`
   - Should load order details or authentication error
5. Verify parameter validation is working

**Success Criteria**:
- ✅ Valid IDs load appropriate pages
- ✅ Invalid IDs return 404 or error page
- ✅ Non-numeric IDs handled appropriately
- ✅ No 500 errors from parameter parsing

### Procedure 6: Validate Area Routing Isolation

**Objective**: Verify that admin and public areas don't conflict

**Prerequisites**:
- Application running
- Admin and public pages exist with same controller names

**Steps**:

1. Navigate to public home: `/home/index`
   - Verify page is public home page
2. Navigate to admin home: `/admin/home/index`
   - Verify page is admin home page
3. Verify different views/layouts are used
4. Check response headers for any area information
5. Navigate to controllers existing in both areas:
   - `/product/list` (public)
   - `/admin/product/list` (admin)
6. Verify correct version loads each time

**Success Criteria**:
- ✅ Public and admin areas load correctly
- ✅ No confusion between public/admin pages
- ✅ Different content displays for same controller name
- ✅ Area routing isolation works properly

### Procedure 7: Validate Attribute Routes

**Objective**: Verify that [Route] attributes on controllers/actions work

**Prerequisites**:
- Application running
- Controllers with [Route] attributes exist

**Steps**:

1. Search for controllers with [Route] attributes
2. Document each custom route
3. Test each custom route endpoint
4. Verify routes work alongside convention-based routes
5. Check for route conflicts

**Success Criteria**:
- ✅ Attribute routes resolve correctly
- ✅ No conflicts with convention routes
- ✅ Expected content loads for attribute routes

### Procedure 8: Verify Routing in Application Logs

**Objective**: Monitor routing decisions through application logging

**Prerequisites**:
- Application running with debug logging enabled
- Logs accessible

**Steps**:

1. Open application log file or debug console
2. Make various requests to different route types:
   - Admin route
   - Public route
   - Plugin route
   - Invalid route
3. Look for any route-related errors or warnings
4. Verify no ambiguous route errors
5. Check for any "route not found" warnings

**Success Criteria**:
- ✅ No ambiguous route errors in logs
- ✅ No route resolution failures
- ✅ All routes logged appropriately
- ✅ No suspicious routing warnings

---

## Troubleshooting Guide

### Issue: Admin Routes Return 404

**Possible Causes**:
1. `[Area("Administration")]` attribute missing on BaseAdminController
2. Admin controller doesn't inherit from BaseAdminController
3. Area route not registered in Program.cs
4. Typo in area name ("Admin" vs "Administration")

**Resolution**:
1. Verify BaseAdminController has `[Area("Administration")]` attribute
2. Verify all admin controllers inherit from BaseAdminController
3. Check Program.cs MapAreaControllerRoute() call
4. Verify area name matches: "Administration"
5. Rebuild solution and restart application

### Issue: Plugin Routes Return 404

**Possible Causes**:
1. Plugins not built to `Plugins/Bin/` directory
2. RoutePublisher.RegisterRoutes() not called
3. Plugin not installed or marked as not installed
4. Typo in route pattern or controller name

**Resolution**:
1. Verify plugins are built to `Plugins/Bin/`
2. Check startup logs for "Registering plugin routes" message
3. Verify plugin is marked as installed in database
4. Check RouteProvider.cs for correct spelling
5. Verify controller class exists in plugin assembly
6. Restart application

### Issue: Default Routes Return 404

**Possible Causes**:
1. Default route not registered in Program.cs
2. Default route registered with wrong pattern
3. Controller or action doesn't exist
4. Typo in controller/action names

**Resolution**:
1. Verify MapControllerRoute() is called in Program.cs
2. Check route pattern is `{controller=Home}/{action=Index}/{id?}`
3. Verify controller and action exist
4. Check controller name matches route controller parameter
5. Restart application

### Issue: 500 Error Instead of 404

**Possible Causes**:
1. Exception during route matching
2. Exception in model binding
3. Exception in action execution
4. Exception in view rendering

**Resolution**:
1. Check application logs for exception details
2. Check browser console for JavaScript errors
3. Enable detailed error pages (development environment)
4. Check database connectivity
5. Verify dependency injection working

### Issue: Route Ambiguity Errors

**Possible Causes**:
1. Multiple routes with same pattern
2. Attribute routes conflicting with convention routes
3. Plugin routes conflicting with built-in routes

**Resolution**:
1. Review all route registrations
2. Check for duplicate route names
3. Verify route priorities (if applicable)
4. Check plugin routes for conflicts
5. Adjust route patterns to be unique

### Issue: Area Routes Not Working

**Possible Causes**:
1. [Area] attribute missing from controller
2. Area name mismatch in route registration
3. Area name case sensitivity issue
4. Base controller doesn't have [Area] attribute

**Resolution**:
1. Add `[Area("Administration")]` to controller
2. Verify area name matches registration
3. Check case sensitivity (ASP.NET Core is case-sensitive)
4. Ensure base controller has [Area] attribute
5. Restart application

### Issue: Static Files Being Routed

**Possible Causes**:
1. UseStaticFiles() middleware not configured
2. UseStaticFiles() registered after routing
3. wwwroot folder missing or incorrect path

**Resolution**:
1. Verify UseStaticFiles() is in Program.cs ConfigurePipeline()
2. Verify UseStaticFiles() comes before UseRouting()
3. Verify wwwroot folder exists in correct location
4. Check that static files are being served (check logs)
5. Restart application

---

## Success Criteria Summary

### Routing Configuration: ✅ VERIFIED

All routing configuration is properly implemented in Program.cs:
- ✅ MapControllers() for attribute routes
- ✅ MapAreaControllerRoute() for admin area
- ✅ MapControllerRoute() for default routes
- ✅ RoutePublisher for plugin routes
- ✅ Middleware pipeline correctly ordered

### Plugin Route Providers: ✅ VERIFIED

8 plugins with IRouteProvider implementations:
- ✅ Nop.Plugin.Payments.PayPalStandard (3 routes)
- ✅ Nop.Plugin.Shipping.FixedOrByWeight (1 route)
- ✅ Nop.Plugin.ExternalAuth.Facebook (2 routes)
- ✅ Nop.Plugin.Pickup.PickupInStore (2 routes)
- ✅ Nop.Plugin.Tax.FixedOrByCountryStateZip (1 route)
- ✅ Nop.Plugin.DiscountRules.HasOneProduct (1 route)
- ✅ Nop.Plugin.DiscountRules.CustomerRoles (1 route)
- ✅ Nop.Plugin.Payments.PayPalDirect (1 route)

### Area Routing: ✅ VERIFIED

- ✅ BaseAdminController has [Area("Administration")]
- ✅ Admin area route configured in Program.cs
- ✅ Pattern matches admin/{controller=Home}/{action=Index}/{id?}

### Default Routing: ✅ VERIFIED

- ✅ Default route configured in Program.cs
- ✅ Pattern matches {controller=Home}/{action=Index}/{id?}
- ✅ Public controllers ready for testing

### 404 Handling: ✅ READY

- ✅ Invalid routes will return 404
- ✅ ExceptionHandlingMiddleware for 500 errors
- ✅ CommonController.PageNotFound() available

---

## Next Steps

1. **Build Solution**: Ensure all projects compile successfully
2. **Build Plugins**: Build all plugins to `Plugins/Bin/` directory
3. **Start Application**: Run the application and verify startup logs
4. **Run Test Procedures**: Execute each test procedure in this document
5. **Document Results**: Record test results and any issues found
6. **Fix Issues**: Address any routing issues found during testing
7. **Sign-Off**: Confirm all routing validation criteria met

---

## References

- **Program.cs**: `./src/Presentation/Nop.Web/Program.cs`
  - ConfigurePipeline() method: lines 529-610
  - Routing configuration: lines 582-608
  - Middleware classes: lines 857-1095

- **RoutePublisher**: `./src/Presentation/Nop.Web.Framework/Mvc/Routes/RoutePublisher.cs`

- **IRouteProvider**: `./src/Presentation/Nop.Web.Framework/Mvc/Routes/IRouteProvider.cs`

- **BaseAdminController**: `./src/Presentation/Nop.Web/Administration/Controllers/BaseAdminController.cs`

- **Plugin Routes**: `./src/Plugins/*/RouteProvider.cs`

---

## Document Version

- Version: 1.0
- Created: Task 30
- Status: READY FOR TESTING
- Validation: In Progress

