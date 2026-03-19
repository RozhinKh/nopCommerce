# Task 18: View Engine Compatibility Testing Guide

## Overview
This guide provides step-by-step instructions to verify that the custom ThemeableRazorViewEngine works correctly with ASP.NET Core MVC, testing all aspects of view resolution including standard views, shared views, themed views, and fallback behavior.

## Implementation Summary

### New Files Created
1. **ThemeViewLocationExpander.cs** - ASP.NET Core compatible view location expander
   - Implements IViewLocationExpander interface
   - Resolves current theme via IThemeContext
   - Expands view locations to include theme-specific paths
   - Provides proper fallback to default views

2. **_ViewImports.cshtml (Root)** - Global view imports
   - Applied to all views in the application
   - Imported by both standard and theme-specific views
   - Contains common namespaces and tag helpers

3. **_ViewImports.cshtml (Theme)** - Theme-specific view imports
   - Located at Themes/DefaultClean/Views/_ViewImports.cshtml
   - Can override or extend root imports for theme-specific behavior

4. **Test Views Created**:
   - `/Views/Home/TestViewResolution.cshtml` - Standard view test
   - `/Views/Shared/TestSharedPartial.cshtml` - Shared partial test
   - `/Themes/DefaultClean/Views/Home/Index.cshtml` - Theme-specific view test
   - `/Themes/DefaultClean/Views/Shared/ThemeTestPartial.cshtml` - Theme-specific shared partial test

### Code Changes Made
1. **Program.cs** - Registered ThemeViewLocationExpander with MVC
   ```csharp
   builder.Services.AddControllers()
       .AddRazorOptions(options =>
       {
           options.ViewLocationExpanders.Add(new Nop.Web.Framework.Themes.ThemeViewLocationExpander());
       });
   ```

## View Resolution Flow

### Resolution Priority (No Theme-Specific Override)
1. `/Themes/{CurrentTheme}/Views/{Controller}/{Action}.cshtml`
2. `/Themes/{CurrentTheme}/Views/Shared/{ViewName}.cshtml`
3. `/Views/{Controller}/{Action}.cshtml` ← Used (default)
4. `/Views/Shared/{ViewName}.cshtml`

### Resolution Priority (With Theme-Specific View)
1. `/Themes/{CurrentTheme}/Views/{Controller}/{Action}.cshtml` ← Used (theme override)
2. (Other paths not checked once found)

## Manual Testing Procedures

### Test 1: Standard View Resolution
**Objective**: Verify that views in the default `Views/` directory are found and rendered

**Steps**:
1. Navigate to `/home/testviewresolution` in your browser
2. Expected Result: 
   - Page loads successfully
   - Message appears: "This view is located at: Views/Home/TestViewResolution.cshtml"
   - Content includes test results for standard view resolution
3. Check browser developer tools - no 404 errors for the view file
4. Check application logs - no view resolution errors

**Success**: View is rendered from standard path without errors

---

### Test 2: Shared View Resolution
**Objective**: Verify that shared views in `Views/Shared/` can be found from any controller

**Steps**:
1. Continue on the test view from Test 1 (or navigate to `/home/testviewresolution`)
2. Look for the "Shared View Resolution Test" section
3. Expected Result:
   - Partial view renders successfully
   - Message appears: "✓ Shared partial view is being resolved correctly!"
   - Shows location: "Views/Shared/TestSharedPartial.cshtml"
4. Check logs - no resolution errors

**Success**: Shared partial is rendered from the standard Shared folder

---

### Test 3: Theme-Specific View Resolution
**Objective**: Verify that theme-specific views override default views

**Prerequisites**:
- DefaultClean theme is configured and active
- `/Themes/DefaultClean/Views/Home/Index.cshtml` exists

**Steps**:
1. Navigate to `/` (home page) or ensure DefaultClean theme is active
2. The application should render the home page
3. Check the page source or view inspection:
   - Look for the content: "Welcome to the DefaultClean Theme"
   - Look for the path indicator: "Themes/DefaultClean/Views/Home/Index.cshtml"
4. If the custom theme view doesn't appear:
   - Verify theme is active in the application configuration
   - Check that the file exists at the correct location
   - Review application logs for any resolution errors

**Success**: Theme-specific view is rendered instead of default view

---

### Test 4: Fallback to Default When Theme-Specific View Missing
**Objective**: Verify that if a theme-specific view doesn't exist, the default view is used

**Prerequisites**:
- Create a test view at `/Views/Test/Fallback.cshtml` (doesn't exist in theme)
- DefaultClean theme is active

**Steps**:
1. If you have a controller method that renders this view, navigate to it
   - Alternative: Modify `TestViewResolution.cshtml` to reference a non-existent theme view
2. Expected Result:
   - View should still render successfully using the default path
   - Content shows it came from default `/Views/` path
   - No 404 errors in logs
3. Add the same view to the theme folder
4. Navigate again
5. Expected Result:
   - Content now shows it came from the theme path
   - Theme version is rendered

**Success**: Fallback mechanism works - default views are used when theme-specific versions don't exist

---

### Test 5: Layout Inheritance Across Themes
**Objective**: Verify that layout pages (_Layout.cshtml) are correctly resolved from theme or default

**Prerequisites**:
- DefaultClean theme is active
- Theme has its own _Layout.cshtml or uses the default

**Steps**:
1. Navigate to any view that uses a layout (like the home page)
2. Inspect the page source code and look for:
   - CSS files from the theme (should reference `/Themes/DefaultClean/Content/`)
   - Layout structure that matches the theme design
3. Verify in browser inspector:
   - CSS files are loading from correct theme path
   - No 404 errors for theme assets
   - Page styling matches the DefaultClean theme
4. Check application logs - no layout resolution errors

**Expected File Lookup Order for _Layout.cshtml**:
1. `/Themes/{Theme}/Views/{Controller}/_Layout.cshtml`
2. `/Themes/{Theme}/Views/Shared/_Layout.cshtml`
3. `/Views/{Controller}/_Layout.cshtml`
4. `/Views/Shared/_Layout.cshtml`

**Success**: Correct layout is used based on theme

---

### Test 6: Partial View Rendering in Themed Views
**Objective**: Verify that partial views work correctly when called from theme-specific views

**Steps**:
1. Modify `/Themes/DefaultClean/Views/Home/Index.cshtml` to include:
   ```html
   @Html.Partial("ThemeTestPartial")
   ```
2. Navigate to the home page
3. Expected Result:
   - Partial view renders successfully
   - Message appears: "This is a theme-specific shared partial view from DefaultClean"
   - Shows location: "Themes/DefaultClean/Views/Shared/ThemeTestPartial.cshtml"
4. Check logs - no resolution errors

**Success**: Theme-specific partial views are found and rendered correctly

---

### Test 7: _ViewImports.cshtml Chain
**Objective**: Verify that view imports are properly discovered and applied

**Prerequisites**:
- Root `/Views/_ViewImports.cshtml` exists
- Theme `/Themes/DefaultClean/Views/_ViewImports.cshtml` exists

**Steps**:
1. Create a test view that uses namespaces/tag helpers from the imports
2. Navigate to the view
3. Expected Result:
   - View renders without "type not found" or namespace errors
   - Tag helpers work correctly (e.g., `<img asp-append-version="true" />`)
   - Custom namespaces are accessible (e.g., `@using Nop.Core.Infrastructure`)
4. Check browser dev tools - no JavaScript errors related to missing namespace
5. Check application logs - no compilation errors about unknown types

**How ASP.NET Core discovers _ViewImports.cshtml**:
1. Looks for `/Themes/DefaultClean/Views/_ViewImports.cshtml` (theme specific)
2. Looks for `/Views/_ViewImports.cshtml` (root)
3. Loads both, with theme-specific taking precedence for conflicts

**Success**: Namespaces and tag helpers from both root and theme imports work correctly

---

### Test 8: Theme Switching
**Objective**: Verify that switching themes changes which views are rendered

**Prerequisites**:
- Multiple themes are configured (e.g., DefaultClean, OtherTheme)
- Each theme has view overrides for the home page
- Application allows theme switching

**Steps**:
1. Note the current theme name
2. Navigate to the home page and verify which views are being rendered
3. If admin UI exists:
   - Go to Settings > Theme
   - Change the active theme
   - Navigate to home page again
4. OR if theme is in config:
   - Update configuration to use different theme
   - Clear cache or restart app if needed
   - Navigate to home page
5. Expected Result:
   - Home page renders different content based on theme
   - Different CSS/images load from theme-specific content folder
   - No errors appear in logs during theme switch

**Success**: Theme switching correctly affects view resolution

---

## Automated Testing Strategy

### Unit Tests for ThemeViewLocationExpander

```csharp
[Fact]
public void ExpandViewLocations_WithTheme_ReturnsThemePathsFirst()
{
    // Arrange
    var expander = new ThemeViewLocationExpander();
    var context = new ViewLocationExpanderContext
    {
        ControllerName = "Home",
        ViewName = "Index",
        AreaName = null,
        Values = new Dictionary<string, string> { { "theme", "DefaultClean" } }
    };

    // Act
    var locations = expander.ExpandViewLocations(context).ToList();

    // Assert
    Assert.Contains("/Themes/DefaultClean/Views/Home/Index.cshtml", locations);
    Assert.True(locations.IndexOf("/Themes/DefaultClean/Views/Home/Index.cshtml") < 
                locations.IndexOf("/Views/Home/Index.cshtml"));
}
```

### Integration Tests

```csharp
[Fact]
public async Task Get_HomeIndex_ReturnsThemeView()
{
    // Arrange
    var client = new WebApplicationFactory<Program>().CreateClient();

    // Act
    var response = await client.GetAsync("/");

    // Assert
    var content = await response.Content.ReadAsStringAsync();
    Assert.Contains("DefaultClean Theme", content);
}
```

## Troubleshooting

### Issue: Views not found (404 or FileNotFound)
**Possible Causes**:
1. ThemeViewLocationExpander not registered in Program.cs
2. File doesn't exist at the expected path
3. Case sensitivity issue (Linux servers are case-sensitive)
4. Incorrect controller/action name mapping

**Resolution**:
- Verify registration in Program.cs
- Check file paths and names carefully
- Review application logs for view resolution errors
- Add debug logging to ThemeViewLocationExpander.PopulateValues()

### Issue: Wrong view being rendered
**Possible Causes**:
1. Theme not properly resolved or cached
2. Multiple views exist with same name at different levels
3. View location expander order is incorrect

**Resolution**:
- Verify IThemeContext.WorkingThemeName returns expected value
- Clear view cache (restart application)
- Check the order of view locations in ExpandViewLocations()

### Issue: Layout not found or not applied
**Possible Causes**:
1. _Layout.cshtml doesn't exist in theme or default paths
2. View doesn't specify layout with @{ Layout = "_Layout"; }
3. Layout resolution also follows location expander patterns

**Resolution**:
- Ensure _Layout.cshtml exists in default path at minimum
- Verify layout is specified in views
- Check logs for layout resolution errors

### Issue: _ViewImports.cshtml not applied
**Possible Causes**:
1. File naming case is incorrect
2. File not in correct location (must be in Views folder or theme Views folder)
3. Namespace or tag helper errors in the imports file

**Resolution**:
- Verify filename is exactly `_ViewImports.cshtml` (case-sensitive on Linux)
- Check both root and theme locations exist
- Validate syntax in the imports file
- Check compilation errors in build output

## Performance Considerations

1. **View Caching**: ASP.NET Core RazorViewEngine handles caching internally
   - View compilation is cached after first access
   - No manual cache invalidation needed
   - Clear application cache when deploying new views

2. **Location Expansion**: IViewLocationExpander is called per request
   - Minimize work in PopulateValues() and ExpandViewLocations()
   - Cache theme resolution if possible
   - Consider whether theme context lookup is necessary on every request

3. **File System Lookups**: Each location is checked via file system
   - Limit number of location formats where possible
   - Use theme-specific folders to reduce search space
   - Monitor disk I/O for performance issues

## Summary of Success Criteria

After completing all tests above, verify:

- ✓ Standard views (`/Views/`) are found and rendered
- ✓ Shared views (`/Views/Shared/`) are found from any controller
- ✓ Theme-specific views (`/Themes/{Theme}/Views/`) override defaults
- ✓ Fallback to default views when theme-specific versions don't exist
- ✓ Layouts are correctly resolved from theme or default
- ✓ Partial views work in theme-specific contexts
- ✓ _ViewImports.cshtml applies to both standard and theme views
- ✓ Theme switching works correctly
- ✓ No 404 or 500 errors related to view resolution
- ✓ Application logs show clean operation
- ✓ Browser tools show no missing resources
- ✓ Performance is acceptable

## Rollback Procedure

If the new view engine implementation causes issues:

1. Remove ThemeViewLocationExpander registration from Program.cs
2. Revert to using the old MVC5-based view engine (if needed)
3. Ensure backward compatibility is maintained
4. Verify views still render from their default locations
