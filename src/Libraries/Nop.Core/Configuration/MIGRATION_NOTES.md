# Configuration Migration Notes

## AppSettings Migration - Manual Code Updates Required

### WebHelper.cs Updates

The `WebHelper` class needs to be updated to use `IOptions<AppSettingsConfig>` instead of `ConfigurationManager.AppSettings`.

**Required Changes:**

1. Add using statements at the top of the file (after line 9):
   ```csharp
   using Microsoft.Extensions.Options;
   using Nop.Core.Configuration;
   ```

2. Add private field in the Fields region (after line 21):
   ```csharp
   private readonly AppSettingsConfig _appSettings;
   ```

3. Update constructor (line 31) to inject IOptions:
   ```csharp
   public WebHelper(HttpContextBase httpContext, IOptions<AppSettingsConfig> appSettings)
   {
       this._httpContext = httpContext;
       this._staticFileExtensions = new[] { ".axd", ".ashx", ".bmp", ".css", ".gif", ".htm", ".html", ".ico", ".jpeg", ".jpg", ".js", ".png", ".rar", ".zip" };
       this._appSettings = appSettings?.Value ?? new AppSettingsConfig();
   }
   ```

4. Update `GetCurrentIpAddress()` method (lines 131-137):
   Replace:
   ```csharp
   if (!String.IsNullOrEmpty(ConfigurationManager.AppSettings["ForwardedHTTPheader"]))
   {
       forwardedHttpHeader = ConfigurationManager.AppSettings["ForwardedHTTPheader"];
   }
   ```
   With:
   ```csharp
   if (!String.IsNullOrEmpty(_appSettings.ForwardedHttpHeader))
   {
       forwardedHttpHeader = _appSettings.ForwardedHttpHeader;
   }
   ```

5. Update `IsCurrentConnectionSecured()` method (lines 221-228):
   Replace:
   ```csharp
   if (!string.IsNullOrEmpty(ConfigurationManager.AppSettings["Use_HTTP_CLUSTER_HTTPS"]) &&
      Convert.ToBoolean(ConfigurationManager.AppSettings["Use_HTTP_CLUSTER_HTTPS"]))
   {
       useSsl = ServerVariables("HTTP_CLUSTER_HTTPS") == "on";
   }
   else if (!string.IsNullOrEmpty(ConfigurationManager.AppSettings["Use_HTTP_X_FORWARDED_PROTO"]) &&
      Convert.ToBoolean(ConfigurationManager.AppSettings["Use_HTTP_X_FORWARDED_PROTO"]))
   {
       useSsl = string.Equals(ServerVariables("HTTP_X_FORWARDED_PROTO"), "https", StringComparison.OrdinalIgnoreCase);
   }
   ```
   With:
   ```csharp
   if (_appSettings.UseHttpClusterHttps)
   {
       useSsl = ServerVariables("HTTP_CLUSTER_HTTPS") == "on";
   }
   else if (_appSettings.UseHttpXForwardedProto)
   {
       useSsl = string.Equals(ServerVariables("HTTP_X_FORWARDED_PROTO"), "https", StringComparison.OrdinalIgnoreCase);
   }
   ```

### PluginManager.cs Updates

The `PluginManager` class is a static class with pre-application startup initialization, making it difficult to inject IConfiguration. 

**Required Changes:**

Update lines 68-69 in the `Initialize()` method:
Replace:
```csharp
_clearShadowDirectoryOnStartup = !String.IsNullOrEmpty(ConfigurationManager.AppSettings["ClearPluginsShadowDirectoryOnStartup"]) &&
   Convert.ToBoolean(ConfigurationManager.AppSettings["ClearPluginsShadowDirectoryOnStartup"]);
```
With:
```csharp
// TODO: This needs to be refactored to read from IConfiguration in ASP.NET Core
// For now, defaulting to false. Configure via appsettings.json AppSettings:ClearPluginsShadowDirectoryOnStartup
// Consider refactoring PluginManager to not be static and to support dependency injection
_clearShadowDirectoryOnStartup = false;
```

**Alternative Approach (Recommended for ASP.NET Core):**
Consider refactoring `PluginManager` to:
1. Remove the `PreApplicationStartMethod` attribute
2. Make it non-static
3. Initialize plugins during ASP.NET Core startup in Program.cs
4. Allow proper dependency injection of IConfiguration

## Configuration Sections Added to appsettings.json

The following sections have been added to `appsettings.json`:

### AppSettings Section (Enhanced)
```json
"AppSettings": {
  "OwinAutomaticAppStartup": false,
  "WebPagesVersion": "3.0.0.0",
  "WebPagesEnabled": false,
  "PreserveLoginUrl": true,
  "ClientValidationEnabled": true,
  "UnobtrusiveJavaScriptEnabled": true,
  "UseHttpClusterHttps": false,
  "UseHttpXForwardedProto": false,
  "ForwardedHttpHeader": "",
  "ClearPluginsShadowDirectoryOnStartup": false
}
```

### StaticFiles Section
```json
"StaticFiles": {
  "CacheControlMaxAge": "7.00:00:00",
  "CustomMimeTypes": {
    ".json": "application/json",
    ".bak": "application/octet-stream",
    ".otf": "application/x-font-opentype",
    ".woff": "application/font-woff",
    ".woff2": "application/font-woff2"
  }
}
```

### ImageResizer Section
```json
"ImageResizer": {
  "Plugins": [
    "PrettyGifs"
  ]
}
```

### ErrorPages Section
```json
"ErrorPages": {
  "DefaultErrorPage": "errorpage.htm",
  "NotFoundPage": "filenotfound.htm",
  "ShowDetailedErrorsLocally": true
}
```

## Options Classes Created

The following strongly-typed options classes have been created in `src/Libraries/Nop.Core/Configuration/`:

1. **AppSettingsConfig.cs** - Maps to AppSettings section
2. **StaticFilesConfig.cs** - Maps to StaticFiles section
3. **ImageResizerConfig.cs** - Maps to ImageResizer section
4. **ErrorPagesConfig.cs** - Maps to ErrorPages section

## Program.cs Integration Required

In `Program.cs`, register the options classes:

```csharp
// Configure options from appsettings.json
builder.Services.Configure<AppSettingsConfig>(builder.Configuration.GetSection("AppSettings"));
builder.Services.Configure<StaticFilesConfig>(builder.Configuration.GetSection("StaticFiles"));
builder.Services.Configure<ImageResizerConfig>(builder.Configuration.GetSection("ImageResizer"));
builder.Services.Configure<ErrorPagesConfig>(builder.Configuration.GetSection("ErrorPages"));

// Configure static file options
builder.Services.Configure<StaticFileOptions>(options =>
{
    var staticFilesConfig = builder.Configuration.GetSection("StaticFiles").Get<StaticFilesConfig>();
    if (staticFilesConfig != null)
    {
        // Configure cache headers
        if (TimeSpan.TryParse(staticFilesConfig.CacheControlMaxAge, out var maxAge))
        {
            options.OnPrepareResponse = ctx =>
            {
                ctx.Context.Response.Headers.Append("Cache-Control", $"public,max-age={maxAge.TotalSeconds}");
            };
        }

        // Configure custom MIME types
        var provider = new FileExtensionContentTypeProvider();
        foreach (var mimeType in staticFilesConfig.CustomMimeTypes)
        {
            if (!provider.Mappings.ContainsKey(mimeType.Key))
            {
                provider.Mappings.Add(mimeType.Key, mimeType.Value);
            }
        }
        options.ContentTypeProvider = provider;
    }
});
```

## Middleware Configuration Required

Add error handling middleware in `Program.cs`:

```csharp
var errorPagesConfig = app.Services.GetRequiredService<IOptions<ErrorPagesConfig>>().Value;

if (app.Environment.IsDevelopment() || !errorPagesConfig.ShowDetailedErrorsLocally)
{
    app.UseExceptionHandler($"/{errorPagesConfig.DefaultErrorPage}");
}
else
{
    app.UseDeveloperExceptionPage();
}

app.UseStatusCodePagesWithReExecute($"/{errorPagesConfig.NotFoundPage}", "?statusCode={{0}}");
```

## Testing Checklist

After applying the manual code changes:

- [ ] Verify WebHelper.GetCurrentIpAddress() correctly reads ForwardedHttpHeader from configuration
- [ ] Verify WebHelper.IsCurrentConnectionSecured() correctly reads load balancer settings
- [ ] Verify static files are cached with 7-day max-age header
- [ ] Verify custom MIME types (.json, .bak, .woff, .woff2, .otf) are correctly served
- [ ] Verify ImageResizer PrettyGifs plugin is loaded
- [ ] Verify custom error pages are displayed correctly
- [ ] Verify 404 not found page works as expected
- [ ] Remove all remaining references to ConfigurationManager.AppSettings

## Migration Completion

Once all manual updates are applied and tested:
1. Remove System.Configuration reference from projects
2. Delete or comment out Web.config appSettings section
3. Update deployment documentation to reference appsettings.json instead of Web.config
