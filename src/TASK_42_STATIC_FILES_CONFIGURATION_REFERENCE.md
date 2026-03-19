# Task 42: Static File Serving - Configuration Reference

**Purpose**: Technical deep-dive into MIME types, caching headers, and ASP.NET Core static file configuration  
**Audience**: Developers, DevOps engineers  
**Duration**: 30-60 minutes to read and understand  

---

## Table of Contents

1. [ASP.NET Core Static Files Middleware](#aspnet-core-static-files-middleware)
2. [MIME Type Configuration](#mime-type-configuration)
3. [Caching Headers & ETags](#caching-headers--etags)
4. [Program.cs Configuration](#programcs-configuration)
5. [Web.config IIS Settings](#webconfig-iis-settings)
6. [Security Headers](#security-headers)
7. [Troubleshooting](#troubleshooting)

---

## ASP.NET Core Static Files Middleware

### Overview

In ASP.NET Core, static files are served by the `UseStaticFiles()` middleware, which:
- Serves files from the `wwwroot` directory by default
- Automatically detects MIME types based on file extension
- Applies caching headers automatically
- Generates ETags for cache validation

### Middleware Order (Critical)

The position of `UseStaticFiles()` in the pipeline affects behavior:

```csharp
// CORRECT ORDER in Program.cs (ConfigurePipeline method):
1. UseMiddleware<ExceptionHandlingMiddleware>()
2. UseDeveloperExceptionPage() or UseExceptionHandler()
3. UseHttpsRedirection()
4. UseStaticFiles() ← Must be BEFORE routing
5. UseMiddleware<InstallDetectionMiddleware>()
6. UseRouting()
7. UseAuthentication()
8. UseAuthorization()
9. UseSession()
```

**Key Point**: `UseStaticFiles()` must come BEFORE `UseRouting()` to serve static files directly without controller intervention.

### Current Implementation

**File**: `src/Presentation/Nop.Web/Program.cs` (Line 555)

```csharp
// 3. Static files middleware (CSS, JavaScript, images, fonts)
app.UseStaticFiles();
logger.LogInformation("Static files middleware configured");
```

**Status**: ✅ Correctly configured

---

## MIME Type Configuration

### Default MIME Types

ASP.NET Core has built-in support for common MIME types. The following are automatically recognized:

| Extension | MIME Type | Category |
|-----------|-----------|----------|
| .css | text/css | Stylesheet |
| .js | application/javascript | Script |
| .json | application/json | Data |
| .png | image/png | Image |
| .jpg, .jpeg | image/jpeg | Image |
| .gif | image/gif | Image |
| .svg | image/svg+xml | Image |
| .ico | image/x-icon | Image |
| .webp | image/webp | Image |
| .ttf | font/ttf | Font |
| .otf | font/otf | Font |
| .eot | application/vnd.ms-fontobject | Font |
| .woff | application/font-woff | Font |
| .woff2 | application/font-woff2 | Font |
| .pdf | application/pdf | Document |
| .txt | text/plain | Text |
| .xml | application/xml | Markup |
| .html | text/html | Markup |

### Custom MIME Type Configuration

To add or override MIME types in ASP.NET Core, use the `StaticFileOptions`:

```csharp
var staticFileOptions = new StaticFileOptions
{
    ContentTypeProvider = new FileExtensionContentTypeProvider
    {
        Mappings =
        {
            { ".json", "application/json" },
            { ".woff", "application/font-woff" },
            { ".woff2", "application/font-woff2" },
            { ".otf", "application/x-font-opentype" },
            { ".svg", "image/svg+xml" }
        }
    }
};

app.UseStaticFiles(staticFileOptions);
```

### Recommended Configuration for Program.cs

To ensure all nopCommerce assets are served with correct MIME types:

```csharp
private static void ConfigurePipeline(WebApplication app)
{
    var logger = app.Services.GetRequiredService<ILogger<Program>>();
    logger.LogInformation("Configuring middleware pipeline...");

    // ... other middleware ...

    // 3. Static files middleware with custom MIME type configuration
    var contentTypeProvider = new FileExtensionContentTypeProvider();
    
    // Add or override MIME types for fonts
    contentTypeProvider.Mappings[".woff"] = "application/font-woff";
    contentTypeProvider.Mappings[".woff2"] = "application/font-woff2";
    contentTypeProvider.Mappings[".otf"] = "application/x-font-opentype";
    contentTypeProvider.Mappings[".eot"] = "application/vnd.ms-fontobject";
    
    // Add MIME types for other assets
    contentTypeProvider.Mappings[".json"] = "application/json";
    contentTypeProvider.Mappings[".svg"] = "image/svg+xml";
    contentTypeProvider.Mappings[".webp"] = "image/webp";

    var staticFileOptions = new StaticFileOptions
    {
        ContentTypeProvider = contentTypeProvider,
        // Optional: Cache for 30 days
        // OnPrepareResponse = ctx =>
        // {
        //     ctx.Context.Response.Headers.Append("Cache-Control", "public, max-age=2592000");
        // }
    };

    app.UseStaticFiles(staticFileOptions);
    logger.LogInformation("Static files middleware configured with custom MIME types");

    // ... rest of pipeline ...
}
```

---

## Caching Headers & ETags

### Understanding HTTP Caching

HTTP caching helps browsers avoid re-downloading unchanged files, improving performance:

1. **First Request**: Browser downloads file, stores in cache with metadata
2. **Subsequent Requests**: Browser checks if file changed using validators
3. **Validators**: ETag, Last-Modified, or Expires headers

### ETag (Entity Tag)

An **ETag** is a unique identifier for a specific version of a file:

```
ETag: "3e86-5e116b25-1" (weak)
or
ETag: "3e86-5e116b25-1" (strong)
```

**How it works**:
1. Browser stores ETag when downloading file
2. On next request, browser sends: `If-None-Match: "3e86-5e116b25-1"`
3. Server compares ETag:
   - **Match**: Returns 304 Not Modified (use cached version)
   - **Mismatch**: Returns 200 OK with new file

**ASP.NET Core Default**: ETags are enabled automatically for static files

### Cache-Control Header

Controls caching behavior and duration:

```
Cache-Control: public, max-age=31536000
```

**Options**:
- `public`: Can be cached by any cache (browser, proxy, CDN)
- `private`: Can only be cached by browser (not proxy/CDN)
- `no-cache`: Must validate with server before using cached copy
- `no-store`: Never cache this resource
- `max-age=<seconds>`: Cache valid for X seconds (2592000 = 30 days)

**Recommended for nopCommerce**:

```
// For versioned assets (CSS, JS with version in filename)
Cache-Control: public, max-age=31536000, immutable

// For non-versioned assets
Cache-Control: public, max-age=3600

// For always-fresh content
Cache-Control: public, max-age=0, must-revalidate
```

### Last-Modified Header

Contains the date the file was last changed:

```
Last-Modified: Wed, 15 Nov 2023 10:20:30 GMT
```

Browser uses this with `If-Modified-Since` header for validation.

### Implementing Custom Cache Control in Program.cs

```csharp
var staticFileOptions = new StaticFileOptions
{
    ContentTypeProvider = contentTypeProvider,
    OnPrepareResponse = context =>
    {
        var path = context.File.PhysicalPath;
        var headers = context.Context.Response.Headers;

        // For versioned assets (contain version number in filename)
        if (path.Contains(".min.") || path.Contains("-v") || path.Contains("?v="))
        {
            // Cache for 1 year - versioned content doesn't change
            headers.Append("Cache-Control", "public, max-age=31536000, immutable");
        }
        else
        {
            // For non-versioned assets, cache for 1 hour
            headers.Append("Cache-Control", "public, max-age=3600");
        }

        // Add CORS header for fonts (allow cross-origin access)
        if (path.EndsWith(".woff") || path.EndsWith(".woff2") || path.EndsWith(".ttf"))
        {
            headers.Append("Access-Control-Allow-Origin", "*");
        }
    }
};

app.UseStaticFiles(staticFileOptions);
```

---

## Program.cs Configuration

### Current Configuration

**File**: `src/Presentation/Nop.Web/Program.cs`

**Lines 554-556**:
```csharp
// 3. Static files middleware (CSS, JavaScript, images, fonts)
app.UseStaticFiles();
logger.LogInformation("Static files middleware configured");
```

**Status**: Basic configuration without custom MIME types

### Enhanced Configuration (Recommended)

Add the following to `ConfigurePipeline()` method:

```csharp
// 3. Static files middleware (CSS, JavaScript, images, fonts)
var contentTypeProvider = new FileExtensionContentTypeProvider();

// Configure MIME types for fonts and custom assets
contentTypeProvider.Mappings[".woff"] = "application/font-woff";
contentTypeProvider.Mappings[".woff2"] = "application/font-woff2";
contentTypeProvider.Mappings[".otf"] = "application/x-font-opentype";
contentTypeProvider.Mappings[".eot"] = "application/vnd.ms-fontobject";
contentTypeProvider.Mappings[".svg"] = "image/svg+xml";
contentTypeProvider.Mappings[".webp"] = "image/webp";

var staticFileOptions = new StaticFileOptions
{
    ContentTypeProvider = contentTypeProvider,
    OnPrepareResponse = context =>
    {
        var path = context.File.PhysicalPath;
        var headers = context.Context.Response.Headers;
        
        // Set appropriate cache control headers
        if (path.Contains(".min.") || path.Contains("jquery") || path.Contains("bootstrap"))
        {
            // Cache for 30 days
            headers.Append("Cache-Control", "public, max-age=2592000");
        }
        else
        {
            // Cache for 1 hour
            headers.Append("Cache-Control", "public, max-age=3600");
        }

        // Allow fonts from any origin
        if (path.EndsWith(".woff") || path.EndsWith(".woff2"))
        {
            headers.Append("Access-Control-Allow-Origin", "*");
        }
    }
};

app.UseStaticFiles(staticFileOptions);
logger.LogInformation("Static files middleware configured with custom MIME types and caching");
```

### Required Usings

```csharp
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.Net.Http.Headers;
```

---

## Web.config IIS Settings

When deploying to IIS, web.config handles static file MIME type configuration:

### Current Configuration

**File**: `src/Presentation/Nop.Web/Web.config` (Lines 79-95)

```xml
<system.webServer>
    <staticContent>
        <!--Cache static content for 7 days-->
        <clientCache cacheControlMode="UseMaxAge" cacheControlMaxAge="7.00:00:00" />
        
        <!--Allow json file loading (used by Roxy Fileman)-->
        <remove fileExtension=".json" />
        <mimeMap fileExtension=".json" mimeType="application/json" />
        
        <!--Allow database backup (.bak) file loading -->
        <remove fileExtension=".bak" />
        <mimeMap fileExtension=".bak" mimeType="application/octet-stream" />
        
        <!--Allow otf, woff, woff2 file loading (used by fontawesome)-->
        <remove fileExtension=".otf" />
        <remove fileExtension=".woff" />
        <remove fileExtension=".woff2" />
        <mimeMap fileExtension=".otf" mimeType="application/x-font-opentype" />
        <mimeMap fileExtension=".woff" mimeType="application/font-woff" />
        <mimeMap fileExtension=".woff2" mimeType="application/font-woff2" />
    </staticContent>
    
    <urlCompression doStaticCompression="true" doDynamicCompression="true" />
</system.webServer>
```

**Status**: ✅ Correctly configured for IIS

### Adding More MIME Types (if needed)

To add additional MIME types for IIS:

```xml
<staticContent>
    <!-- SVG files -->
    <remove fileExtension=".svg" />
    <mimeMap fileExtension=".svg" mimeType="image/svg+xml" />
    
    <!-- WebP images -->
    <remove fileExtension=".webp" />
    <mimeMap fileExtension=".webp" mimeType="image/webp" />
    
    <!-- EOT fonts -->
    <remove fileExtension=".eot" />
    <mimeMap fileExtension=".eot" mimeType="application/vnd.ms-fontobject" />
    
    <!-- Compression settings -->
    <urlCompression doStaticCompression="true" doDynamicCompression="true" />
</staticContent>
```

### Cache Control in Web.config

Modify cache duration in IIS:

```xml
<!-- Cache for 30 days instead of 7 -->
<clientCache cacheControlMode="UseMaxAge" cacheControlMaxAge="30.00:00:00" />

<!-- Or use specific caching mode -->
<clientCache cacheControlMode="UseExpires" httpExpires="Fri, 01 Jan 2099 00:00:00 GMT" />
```

---

## Security Headers

### Recommended Headers for Static Content

Add to web.config or Program.cs to improve security:

```xml
<!-- In Web.config, system.webServer section -->
<httpProtocol>
    <customHeaders>
        <!-- Remove server identification -->
        <remove name="X-Powered-By" />
        
        <!-- Prevent MIME type sniffing -->
        <add name="X-Content-Type-Options" value="nosniff" />
        
        <!-- Enable XSS protection -->
        <add name="X-XSS-Protection" value="1; mode=block" />
        
        <!-- Prevent clickjacking -->
        <add name="X-Frame-Options" value="SAMEORIGIN" />
    </customHeaders>
</httpProtocol>
```

Or in Program.cs:

```csharp
app.Use(async (context, next) =>
{
    context.Response.Headers.Add("X-Content-Type-Options", "nosniff");
    context.Response.Headers.Add("X-XSS-Protection", "1; mode=block");
    context.Response.Headers.Add("X-Frame-Options", "SAMEORIGIN");
    await next();
});
```

---

## Static File Directory Structure

### Recommended wwwroot Organization

```
wwwroot/
├── css/                    # Global stylesheets
│   ├── bootstrap.min.css
│   ├── jquery-ui.min.css
│   └── site.css
├── js/                     # Global JavaScript
│   ├── jquery.min.js
│   ├── jquery.validate.min.js
│   ├── site.js
│   └── lib/               # Third-party libraries
├── images/                # Global images
│   ├── logo.png
│   ├── icons/
│   └── banners/
├── fonts/                 # Web fonts
│   ├── fontawesome.woff2
│   └── custom-font.woff
├── themes/                # Theme-specific assets
│   └── default/
│       ├── css/
│       ├── images/
│       └── fonts/
└── favicon.ico
```

### Current nopCommerce Structure

```
Content/                   # Global assets
├── Images/
├── jquery-ui-themes/
├── magnific-popup/
├── ionicons/
└── BBEditor/

Scripts/                   # JavaScript
├── jquery-*.js
├── public.*.js
└── jquery.validate.*

Themes/                    # Theme assets
└── DefaultClean/
    ├── Content/
    │   ├── css/
    │   └── images/
    └── theme.config
```

---

## Troubleshooting Configuration

### Issue: 404 Errors for Static Files

**Cause 1**: File not in wwwroot
```
Solution: Move Content, Scripts, Themes to wwwroot
```

**Cause 2**: UseStaticFiles() after UseRouting()
```
Solution: Move app.UseStaticFiles() before app.UseRouting()
```

**Cause 3**: Wrong MIME type registered
```
Solution: Add mapping in StaticFileOptions ContentTypeProvider
```

### Issue: Wrong MIME Type Served

**Cause**: File extension not mapped
```
Solution: Add to web.config mimeMap or StaticFileOptions
```

**Example**:
```csharp
contentTypeProvider.Mappings[".woff2"] = "application/font-woff2";
```

### Issue: Stale Cache Not Updating

**Cause 1**: ETag not changing after file modification
```
Solution: File timestamp needs to update (write change to file)
```

**Cause 2**: Cache-Control too aggressive
```
Solution: Use no-cache for frequently updated files
```

**Example**:
```csharp
if (path.Contains("style.css")) // File that changes
{
    headers.Append("Cache-Control", "public, max-age=0, must-revalidate");
}
```

### Issue: Font Files Not Loading

**Check 1**: MIME type is correct
```
Expected: application/font-woff or application/font-woff2
```

**Check 2**: CORS headers for cross-origin fonts
```
Add: Access-Control-Allow-Origin: *
```

**Check 3**: Font-face CSS path is correct
```css
@font-face {
    font-family: 'CustomFont';
    src: url('/fonts/custom.woff2') format('woff2');
}
```

---

## Performance Optimization

### Compression

Enable gzip compression in web.config:

```xml
<urlCompression doStaticCompression="true" doDynamicCompression="true" />
```

### Browser Caching

Aggressive caching for version-specific files:

```csharp
if (path.Contains(".min.") || path.Contains("-v"))
{
    headers.Append("Cache-Control", "public, max-age=31536000, immutable");
}
```

### CDN Considerations

If using CDN, ensure:
- MIME types are preserved in transit
- ETag headers are maintained
- Cache headers allow CDN caching
- Proper Origin headers for fonts

---

## References

- **ASP.NET Core Static Files**: https://docs.microsoft.com/en-us/aspnet/core/fundamentals/static-files
- **MIME Types**: https://developer.mozilla.org/en-US/docs/Web/HTTP/Basics_of_HTTP/MIME_types
- **HTTP Caching**: https://developer.mozilla.org/en-us/docs/Web/HTTP/Caching
- **ETag Headers**: https://developer.mozilla.org/en-US/docs/Web/HTTP/Headers/ETag
- **Web Fonts**: https://developer.mozilla.org/en-US/docs/Web/CSS/@font-face

---

*Configuration Reference | Task 42 | Last Updated: 2024*
