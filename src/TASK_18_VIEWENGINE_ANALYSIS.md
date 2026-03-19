# Task 18: Custom ViewEngine Compatibility Analysis

## Current State

### Existing Implementation (MVC5)
The project currently has a custom view engine hierarchy:
- **ThemeableRazorViewEngine** (derives from ThemeableVirtualPathProviderViewEngine)
  - Inherits from System.Web.Mvc.VirtualPathProviderViewEngine (MVC5 only)
  - Manages view location formats including theme support
  - Supports areas and themed views
  
- **ThemeableVirtualPathProviderViewEngine** (abstract base class)
  - Derives from System.Web.Mvc.VirtualPathProviderViewEngine
  - Implements complex view caching logic
  - Integrates with IThemeContext to resolve current theme
  - Uses System.Web.Mvc, System.Web.Routing, System.Web.WebPages namespaces
  - Creates System.Web.Mvc.RazorView instances

### Dependencies
- Uses EngineContext.Current.Resolve<IThemeContext>() to get working theme name
- Theme resolution: IThemeContext.WorkingThemeName
- Theme validation: IThemeProvider.ThemeConfigurationExists()
- View caching: ViewLocationCache (MVC5 specific)
- Display modes: DisplayModeProvider (MVC5 specific)

### Theme Directory Structure
```
Themes/
├── DefaultClean/
│   ├── Views/
│   │   ├── Shared/
│   │   │   └── Head.cshtml
│   │   └── Web.config
│   ├── Content/
│   ├── preview.jpg
│   └── theme.config
Views/
├── [Multiple Controllers]/
├── Shared/
└── _ViewStart.cshtml
```

### View Location Formats (Current MVC5)
```
Non-area views:
- ~/Themes/{2}/Views/{1}/{0}.cshtml          (theme-specific)
- ~/Themes/{2}/Views/Shared/{0}.cshtml       (theme-shared)
- ~/Views/{1}/{0}.cshtml                     (default)
- ~/Views/Shared/{0}.cshtml                  (default shared)
- ~/Administration/Views/{1}/{0}.cshtml      (admin)
- ~/Administration/Views/Shared/{0}.cshtml   (admin shared)

Area views:
- ~/Areas/{2}/Themes/{3}/Views/{1}/{0}.cshtml
- ~/Areas/{2}/Themes/{3}/Views/Shared/{0}.cshtml
- ~/Areas/{2}/Views/{1}/{0}.cshtml
- ~/Areas/{2}/Views/Shared/{0}.cshtml
```

## Critical Incompatibilities with ASP.NET Core

### 1. **VirtualPathProviderViewEngine Does Not Exist in Core**
- MVC5: ViewEngines are registered globally and implement VirtualPathProviderViewEngine
- Core: View engines either extend RazorViewEngine or implement IViewEngine
- Core uses IViewLocationExpander for customizing view locations

### 2. **Virtual Path System
- MVC5: Uses virtual paths with ~ notation and app-relative URL syntax
- Core: Uses file system paths directly; virtual path concept is mostly obsolete
- Core views are resolved from wwwroot or physical file system paths

### 3. **View Engine Registration
- MVC5: `ViewEngines.Engines.Add(new ThemeableRazorViewEngine());` in Application_Start
- Core: Must configure via AddControllers().AddRazorOptions() in ConfigureServices

### 4. **RazorView Creation
- MVC5: Takes ControllerContext, paths, and creates System.Web.Mvc.RazorView
- Core: RazorViewEngine handles view creation internally
- Core uses IView interface, not System.Web.Mvc.IView

### 5. **View Caching
- MVC5: Uses ViewLocationCache to manage caching
- Core: RazorViewEngine handles caching internally via CompiledViewDescriptor
- No need to manage caching manually

### 6. **Display Modes
- MVC5: Uses DisplayModeProvider for display modes (mobile, etc.)
- Core: Built-in but handled differently in Razor view engine

### 7. **ControllerContext
- MVC5: Uses System.Web.Mvc.ControllerContext
- Core: Uses Microsoft.AspNetCore.Mvc.ControllerContext (different interface)

## ASP.NET Core Solution Architecture

### Approach: IViewLocationExpander
The recommended approach for ASP.NET Core is to use IViewLocationExpander:

```csharp
public interface IViewLocationExpander
{
    void PopulateValues(ViewLocationExpanderContext context);
    IEnumerable<string> ExpandViewLocations(ViewLocationExpanderContext context);
}
```

### Implementation Strategy
1. Create `ThemeViewLocationExpander : IViewLocationExpander`
2. In ExpandViewLocations(), inject theme-specific paths before default paths
3. Register in Program.cs via `AddRazorOptions()`
4. Keep RazorViewEngine's default location formats
5. Insert theme paths at appropriate priority level

### Advantages
- Clean separation of concerns
- Leverages built-in RazorViewEngine caching
- Standard ASP.NET Core pattern
- No need to rewrite complex view resolution logic
- Full compatibility with Razor compilation

## Implementation Plan

### 1. Create ThemeViewLocationExpander
- Implement IViewLocationExpander interface
- Resolve IThemeContext from view context
- Insert theme-specific paths for: Views, Shared, Areas
- Maintain fallback to default paths

### 2. Update ThemeableRazorViewEngine
- Remove inheritance from ThemeableVirtualPathProviderViewEngine
- Change to derive from RazorViewEngine (if needed) OR remove entirely
- Register as service in DI container if custom behavior needed

### 3. Register in Program.cs
```csharp
builder.Services.AddControllers()
    .AddRazorOptions(options =>
    {
        options.ViewLocationFormats.Clear();
        options.ViewLocationFormats.Add("/Views/{1}/{0}.cshtml");
        options.ViewLocationFormats.Add("/Views/Shared/{0}.cshtml");
        options.ViewLocationFormats.Add("/Administration/Views/{1}/{0}.cshtml");
        options.ViewLocationFormats.Add("/Administration/Views/Shared/{0}.cshtml");
        
        // Register the theme location expander
        options.ViewLocationExpanders.Add(new ThemeViewLocationExpander());
    });
```

### 4. Update Views Directory Structure
- Create proper Views/_ViewImports.cshtml at root
- Create Themes/DefaultClean/Views/_ViewImports.cshtml for theme-specific imports
- Ensure _Layout.cshtml hierarchy is correct

### 5. Testing Strategy
- **Unit Tests**: Verify IViewLocationExpander returns correct paths
- **Integration Tests**: 
  - Load views from standard paths
  - Load views from theme paths
  - Verify fallback behavior
  - Test layout inheritance across themes
  - Test partial view resolution
- **Manual Testing**:
  - Navigate site and verify views render correctly
  - Switch themes and verify theme views are used
  - Check theme-specific CSS/JS loads correctly

## Fallback Logic

### Current (MVC5)
Theme view → Theme shared → Default view → Default shared → Admin paths

### New (Core with IViewLocationExpander)
1. Check if theme-specific view exists
2. If not, check shared view in theme
3. If not, fall back to default paths
4. If not, fall back to admin paths

## Files to Create/Modify

### New Files
- `Nop.Web.Framework/Themes/ThemeViewLocationExpander.cs` - IViewLocationExpander implementation
- `Nop.Web.Framework/Themes/ThemeViewLocationExpanderContext.cs` - Helper class (optional)
- `Nop.Web/Views/_ViewImports.cshtml` - If not exists
- `Nop.Web/Themes/DefaultClean/Views/_ViewImports.cshtml` - If not exists
- Test views in theme directories

### Files to Modify
- `Program.cs` - Register view location expander with MVC options
- Remove or refactor `ThemeableVirtualPathProviderViewEngine.cs`
- Update `ThemeableRazorViewEngine.cs` or remove if no longer needed
- `Global.asax.cs` - Remove ViewEngine registration (if still present)

### Files to Remove
- `ThemeableVirtualPathProviderViewEngine.cs` (if fully replaced by IViewLocationExpander)
- Potentially `ThemeableRazorViewEngine.cs` (if no custom behavior needed)

## Success Criteria

- [ ] All System.Web.Mvc references removed from view engine classes
- [ ] IViewLocationExpander correctly expands view locations with theme paths
- [ ] Standard views resolve from `Views/` directory
- [ ] Shared views resolve from `Views/Shared/` directory
- [ ] Theme-specific views resolve from `Themes/{ThemeName}/Views/`
- [ ] Fallback to default when theme-specific view not found
- [ ] Views render without 404 or resolution errors
- [ ] Theme switching affects which views are rendered
- [ ] Layout pages (_Layout.cshtml) chain correctly
- [ ] Partial views in themed views resolve correctly
- [ ] _ViewImports.cshtml chains properly from root to theme
- [ ] No 404 or 500 errors in logs related to view resolution
- [ ] Performance is acceptable (view compilation caching works)

## Configuration in Program.cs

The MVC view engine configuration should include:

```csharp
builder.Services.AddControllers()
    .AddRazorOptions(options =>
    {
        // Add custom view location expander for theme support
        options.ViewLocationExpanders.Add(new ThemeViewLocationExpander());
    });
```

This approach:
1. Preserves the RazorViewEngine's built-in caching
2. Allows clean injection of theme-aware view locations
3. Follows ASP.NET Core conventions and patterns
4. Is maintainable and testable
5. Has minimal performance impact
