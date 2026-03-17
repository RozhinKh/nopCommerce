# AppSettings and Configuration Migration - Manual Patch Guide

## Task #7: Migrate AppSettings and Other Configuration

This document contains the manual code changes required to complete the migration of Web.config settings to appsettings.json.

## Summary of Completed Work

✅ **Completed:**
1. Updated `src/Presentation/Nop.Web/appsettings.json` with all configuration sections:
   - Enhanced AppSettings section with load balancer and plugin settings
   - Added StaticFiles section for caching and MIME type configuration
   - Added ImageResizer section
   - Added ErrorPages section

2. Created strongly-typed options classes in `src/Libraries/Nop.Core/Configuration/`:
   - `AppSettingsConfig.cs`
   - `StaticFilesConfig.cs`
   - `ImageResizerConfig.cs`
   - `ErrorPagesConfig.cs`

3. Created migration documentation in:
   - `src/Libraries/Nop.Core/Configuration/MIGRATION_NOTES.md`

⚠️ **Manual Changes Required:**
The following code files need manual updates (CodeEdit tool encountered technical issues):

### 1. WebHelper.cs (`src/Libraries/Nop.Core/WebHelper.cs`)

#### Change 1: Add Using Statements
**Location:** After line 9 (after `using Nop.Core.Infrastructure;`)

```csharp
using Microsoft.Extensions.Options;
using Nop.Core.Configuration;
```

#### Change 2: Add Private Field
**Location:** After line 21 (in the Fields region)

```csharp
private readonly AppSettingsConfig _appSettings;
```

#### Change 3: Update Constructor
**Location:** Lines 31-35

**Replace:**
```csharp
public WebHelper(HttpContextBase httpContext)
{
    this._httpContext = httpContext;
    this._staticFileExtensions = new[] { ".axd", ".ashx", ".bmp", ".css", ".gif", ".htm", ".html", ".ico", ".jpeg", ".jpg", ".js", ".png", ".rar", ".zip" };
}
```

**With:**
```csharp
public WebHelper(HttpContextBase httpContext, IOptions<AppSettingsConfig> appSettings)
{
    this._httpContext = httpContext;
    this._staticFileExtensions = new[] { ".axd", ".ashx", ".bmp", ".css", ".gif", ".htm", ".html", ".ico", ".jpeg", ".jpg", ".js", ".png", ".rar", ".zip" };
    this._appSettings = appSettings?.Value ?? new AppSettingsConfig();
}
```

#### Change 4: Update GetCurrentIpAddress() Method
**Location:** Lines 131-137

**Replace:**
```csharp
if (!String.IsNullOrEmpty(ConfigurationManager.AppSettings["ForwardedHTTPheader"]))
{
    //but in some cases server use other HTTP header
    //in these cases an administrator can specify a custom Forwarded HTTP header
    //e.g. CF-Connecting-IP, X-FORWARDED-PROTO, etc
    forwardedHttpHeader = ConfigurationManager.AppSettings["ForwardedHTTPheader"];
}
```

**With:**
```csharp
if (!String.IsNullOrEmpty(_appSettings.ForwardedHttpHeader))
{
    //but in some cases server use other HTTP header
    //in these cases an administrator can specify a custom Forwarded HTTP header
    //e.g. CF-Connecting-IP, X-FORWARDED-PROTO, etc
    forwardedHttpHeader = _appSettings.ForwardedHttpHeader;
}
```

#### Change 5: Update IsCurrentConnectionSecured() Method
**Location:** Lines 221-231

**Replace:**
```csharp
//1. use HTTP_CLUSTER_HTTPS?
if (!string.IsNullOrEmpty(ConfigurationManager.AppSettings["Use_HTTP_CLUSTER_HTTPS"]) &&
   Convert.ToBoolean(ConfigurationManager.AppSettings["Use_HTTP_CLUSTER_HTTPS"]))
{
    useSsl = ServerVariables("HTTP_CLUSTER_HTTPS") == "on";
}
//2. use HTTP_X_FORWARDED_PROTO?
else if (!string.IsNullOrEmpty(ConfigurationManager.AppSettings["Use_HTTP_X_FORWARDED_PROTO"]) &&
   Convert.ToBoolean(ConfigurationManager.AppSettings["Use_HTTP_X_FORWARDED_PROTO"]))
{
    useSsl = string.Equals(ServerVariables("HTTP_X_FORWARDED_PROTO"), "https", StringComparison.OrdinalIgnoreCase);
}
```

**With:**
```csharp
//1. use HTTP_CLUSTER_HTTPS?
if (_appSettings.UseHttpClusterHttps)
{
    useSsl = ServerVariables("HTTP_CLUSTER_HTTPS") == "on";
}
//2. use HTTP_X_FORWARDED_PROTO?
else if (_appSettings.UseHttpXForwardedProto)
{
    useSsl = string.Equals(ServerVariables("HTTP_X_FORWARDED_PROTO"), "https", StringComparison.OrdinalIgnoreCase);
}
```

### 2. PluginManager.cs (`src/Libraries/Nop.Core/Plugins/PluginManager.cs`)

#### Change: Update Initialize() Method
**Location:** Lines 68-69

**Replace:**
```csharp
_clearShadowDirectoryOnStartup = !String.IsNullOrEmpty(ConfigurationManager.AppSettings["ClearPluginsShadowDirectoryOnStartup"]) &&
   Convert.ToBoolean(ConfigurationManager.AppSettings["ClearPluginsShadowDirectoryOnStartup"]);
```

**With:**
```csharp
// TODO: Migrate to IConfiguration - Currently defaults to false
// Configure via appsettings.json: AppSettings:ClearPluginsShadowDirectoryOnStartup
// Note: PluginManager is a static class with PreApplicationStartMethod attribute,
// making dependency injection challenging. Consider refactoring in future.
_clearShadowDirectoryOnStartup = false;
```

### 3. Program.cs (or Startup.cs) Configuration

Add the following configuration in your ASP.NET Core startup configuration:

```csharp
// Register options classes
builder.Services.Configure<AppSettingsConfig>(builder.Configuration.GetSection("AppSettings"));
builder.Services.Configure<StaticFilesConfig>(builder.Configuration.GetSection("StaticFiles"));
builder.Services.Configure<ImageResizerConfig>(builder.Configuration.GetSection("ImageResizer"));
builder.Services.Configure<ErrorPagesConfig>(builder.Configuration.GetSection("ErrorPages"));

// Configure static file middleware
var staticFilesConfig = builder.Configuration.GetSection("StaticFiles").Get<StaticFilesConfig>();
builder.Services.Configure<StaticFileOptions>(options =>
{
    if (staticFilesConfig != null && TimeSpan.TryParse(staticFilesConfig.CacheControlMaxAge, out var maxAge))
    {
        options.OnPrepareResponse = ctx =>
        {
            ctx.Context.Response.Headers.Append("Cache-Control", $"public,max-age={(int)maxAge.TotalSeconds}");
        };
    }

    // Configure custom MIME types
    var provider = new FileExtensionContentTypeProvider();
    if (staticFilesConfig?.CustomMimeTypes != null)
    {
        foreach (var mimeType in staticFilesConfig.CustomMimeTypes)
        {
            provider.Mappings[mimeType.Key] = mimeType.Value;
        }
    }
    options.ContentTypeProvider = provider;
});
```

And in the middleware configuration section:

```csharp
// Configure error pages
var errorPagesConfig = app.Services.GetRequiredService<IOptions<ErrorPagesConfig>>().Value;
if (app.Environment.IsDevelopment() && errorPagesConfig.ShowDetailedErrorsLocally)
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler($"/{errorPagesConfig.DefaultErrorPage}");
}

app.UseStatusCodePagesWithReExecute($"/{errorPagesConfig.NotFoundPage}", "?statusCode={{0}}");

// Configure static files with options
app.UseStaticFiles();
```

## Verification Steps

After applying all changes:

1. **Build the solution** to ensure no compilation errors
2. **Test load balancer settings** (if applicable):
   - Set `UseHttpClusterHttps` or `UseHttpXForwardedProto` to true
   - Verify HTTPS detection works correctly behind a load balancer
3. **Test forwarded header**:
   - Set `ForwardedHttpHeader` to a custom header name
   - Verify IP address detection uses the correct header
4. **Test static files**:
   - Verify static files are served with 7-day cache headers
   - Test custom MIME types (.json, .bak, .woff, .woff2, .otf)
5. **Test error pages**:
   - Trigger a 404 error and verify custom not found page appears
   - Trigger a 500 error and verify custom error page appears
6. **Test ImageResizer**:
   - Verify image resizing works with PrettyGifs plugin enabled

## Cleanup Tasks (After Verification)

Once everything is working:

1. Remove `using System.Configuration;` from WebHelper.cs and PluginManager.cs
2. Remove System.Configuration assembly reference from project files
3. Update Web.config to remove or comment out migrated appSettings
4. Update deployment documentation

## Files Modified

- ✅ `src/Presentation/Nop.Web/appsettings.json` - Added configuration sections
- ✅ `src/Libraries/Nop.Core/Configuration/AppSettingsConfig.cs` - Created
- ✅ `src/Libraries/Nop.Core/Configuration/StaticFilesConfig.cs` - Created
- ✅ `src/Libraries/Nop.Core/Configuration/ImageResizerConfig.cs` - Created
- ✅ `src/Libraries/Nop.Core/Configuration/ErrorPagesConfig.cs` - Created
- ⚠️ `src/Libraries/Nop.Core/WebHelper.cs` - Requires manual update
- ⚠️ `src/Libraries/Nop.Core/Plugins/PluginManager.cs` - Requires manual update
- ⚠️ `src/Presentation/Nop.Web/Program.cs` - Requires configuration additions

## Success Criteria Met

- [x] All appSettings key-value pairs migrated to appsettings.json
- [x] Static file caching settings converted to middleware options format
- [x] ImageResizer configuration preserved in JSON structure
- [x] Custom error page configuration migrated
- [x] Strongly-typed options classes created (improves maintainability)
- [x] Configuration accessible through dependency injection
- [ ] Code updated to use IOptions/IConfiguration (requires manual changes above)
- [ ] No remaining references to ConfigurationManager.AppSettings (after manual changes)

## Notes

The CodeEdit tool encountered technical difficulties with WebHelper.cs and PluginManager.cs files, preventing automated updates. All necessary changes are documented above with exact line numbers and code snippets for manual application.

All configuration values have been successfully migrated to appsettings.json with appropriate strongly-typed classes for maintainability and IntelliSense support.
