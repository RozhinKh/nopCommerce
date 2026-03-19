# Task 42: Static File Serving - Implementation Checklist

**Purpose**: Step-by-step configuration and setup of static file serving in ASP.NET Core  
**Duration**: 2-3 hours for complete setup  
**Audience**: DevOps engineers, Developers  

---

## Phase 1: Pre-Implementation Analysis (30 min)

### Step 1.1: Verify Current Directory Structure

**Objective**: Understand what static assets exist and where they are located

**Actions**:
```powershell
# Navigate to web project
cd src/Presentation/Nop.Web

# List all static asset directories
dir Content /s /b
dir Scripts /s /b
dir Themes /s /b
```

**Findings**:
- [ ] Content directory exists with subdirectories
- [ ] Scripts directory exists with .js files
- [ ] Themes directory exists (e.g., DefaultClean)
- [ ] Document count and types of files found

**Count Results**:
```
CSS files found: ___
JavaScript files found: ___
Image files found: ___
Font files found: ___
Total static assets: ___
```

### Step 1.2: Verify Program.cs Configuration

**Objective**: Check current middleware configuration

**Actions**:
```
1. Open: src/Presentation/Nop.Web/Program.cs
2. Find: ConfigurePipeline method (around line 529)
3. Look for: app.UseStaticFiles() (around line 555)
4. Verify order in middleware chain
```

**Checklist**:
- [ ] UseStaticFiles() method exists
- [ ] UseStaticFiles() comes BEFORE UseRouting()
- [ ] UseStaticFiles() comes AFTER exception handling
- [ ] No custom StaticFileOptions currently configured

**Current State**:
```
Line 555 shows: app.UseStaticFiles();
Status: Basic configuration without custom MIME types
```

### Step 1.3: Check web.config IIS Settings

**Objective**: Verify IIS MIME type mappings

**Actions**:
```
1. Open: src/Presentation/Nop.Web/web.config
2. Find: system.webServer > staticContent (around line 79)
3. Check for MIME type mappings
```

**Checklist**:
- [ ] web.config has staticContent section
- [ ] Font MIME types are configured (.woff, .woff2, .otf)
- [ ] JSON MIME type configured
- [ ] Client-side cache configured

**Current MIME Types Configured**:
```
✓ .json: application/json
✓ .woff: application/font-woff
✓ .woff2: application/font-woff2
✓ .otf: application/x-font-opentype
✓ .bak: application/octet-stream
✓ Cache: 7 days max age
```

---

## Phase 2: wwwroot Directory Setup (30 min)

### Step 2.1: Create wwwroot Structure

**Objective**: Organize static assets in ASP.NET Core's wwwroot directory

**Recommended Structure**:
```
wwwroot/
├── css/                         # Global CSS files
│   ├── bootstrap.min.css
│   ├── jquery-ui.css
│   └── site.css
├── js/                          # Global JavaScript files
│   ├── jquery.min.js
│   ├── jquery.validate.min.js
│   ├── jquery.validate.unobtrusive.min.js
│   └── site.js
├── images/                      # Global images
│   ├── logo.png
│   ├── icons/
│   └── banners/
├── fonts/                       # Web fonts
│   ├── fontawesome.woff2
│   ├── custom-font.woff
│   └── custom-font.woff2
├── content/                     # Third-party content
│   ├── magnific-popup/
│   ├── ionicons/
│   └── jquery-ui-themes/
└── favicon.ico
```

**Actions**:
```powershell
# Create main directories
mkdir wwwroot
mkdir wwwroot/css
mkdir wwwroot/js
mkdir wwwroot/images
mkdir wwwroot/fonts
mkdir wwwroot/content
mkdir wwwroot/content/magnific-popup
mkdir wwwroot/content/ionicons
mkdir wwwroot/content/jquery-ui-themes
mkdir wwwroot/themes
mkdir wwwroot/themes/DefaultClean
mkdir wwwroot/themes/DefaultClean/css
mkdir wwwroot/themes/DefaultClean/images
```

**Checklist**:
- [ ] wwwroot directory created
- [ ] All subdirectories created
- [ ] Directory structure matches organization plan

### Step 2.2: Migrate Global CSS Files

**Objective**: Copy CSS files from Content/ to wwwroot/css/

**Source Files**:
- From: `src/Presentation/Nop.Web/Content/`
- To: `src/Presentation/Nop.Web/wwwroot/css/`

**Actions**:
```powershell
# Copy CSS files from Content/jquery-ui-themes
copy "Content/jquery-ui-themes/smoothness/*.css" "wwwroot/css/"

# Copy any other CSS files from Content root
copy "Content/*.css" "wwwroot/css/"
```

**Files to Copy**:
- jquery-ui-1.10.3.custom.css
- jquery-ui-1.10.3.custom.min.css
- [any other CSS files in Content directory]

**Verification**:
```
dir wwwroot/css
Expected: Multiple .css files showing up
```

- [ ] All CSS files copied to wwwroot/css/
- [ ] File counts match source
- [ ] No .css files remain in old Content/ location

### Step 2.3: Migrate JavaScript Files

**Objective**: Copy JS files from Scripts/ to wwwroot/js/

**Source Files**:
- From: `src/Presentation/Nop.Web/Scripts/`
- To: `src/Presentation/Nop.Web/wwwroot/js/`

**Actions**:
```powershell
# Copy JavaScript files
copy "Scripts/*.js" "wwwroot/js/"
copy "Scripts/*.min.js" "wwwroot/js/"
copy "Scripts/*.min.map" "wwwroot/js/"
```

**Key Files to Copy**:
- jquery-1.10.2.js
- jquery-1.10.2.min.js
- jquery-1.10.2.min.map
- jquery-ui-1.10.3.custom.js
- jquery-ui-1.10.3.custom.min.js
- jquery.validate.js
- jquery.validate.min.js
- jquery.validate.unobtrusive.js
- jquery.validate.unobtrusive.min.js
- jquery.magnific-popup.js
- jquery.magnific-popup.min.js
- public.*.js files (all custom scripts)

**Verification**:
```
dir wwwroot/js
Expected: 20+ JavaScript files
```

- [ ] All .js files copied
- [ ] All .min.js files copied
- [ ] All .min.map files copied
- [ ] File count verified

### Step 2.4: Migrate Image Files

**Objective**: Copy image files from Content/ to wwwroot/images/

**Actions**:
```powershell
# Copy all images recursively
xcopy "Content/Images/*" "wwwroot/images/" /E /Y
```

**File Types to Copy**:
- .png images
- .jpg images
- .gif images
- .svg images

**Verification**:
- [ ] All product images copied
- [ ] Theme images copied
- [ ] Icon images copied
- [ ] No 404 errors for images

### Step 2.5: Migrate Theme Files

**Objective**: Copy theme-specific assets

**Actions**:
```powershell
# Copy DefaultClean theme
xcopy "Themes/DefaultClean/Content/*" "wwwroot/themes/DefaultClean/" /E /Y
```

**Expected Structure**:
```
wwwroot/themes/DefaultClean/
├── css/
│   ├── [theme CSS files]
└── images/
    ├── [theme-specific images]
```

- [ ] Theme directory copied
- [ ] Theme CSS files present
- [ ] Theme images present
- [ ] theme.config file copied

### Step 2.6: Migrate Third-Party Libraries

**Objective**: Copy magnific-popup, ionicons, jquery-ui-themes

**Actions**:
```powershell
# Copy magnific-popup
xcopy "Content/magnific-popup/*" "wwwroot/content/magnific-popup/" /E /Y

# Copy ionicons
xcopy "Content/ionicons/*" "wwwroot/content/ionicons/" /E /Y

# Copy jquery-ui-themes (remaining files)
xcopy "Content/jquery-ui-themes/*" "wwwroot/content/jquery-ui-themes/" /E /Y
```

- [ ] magnific-popup files copied
- [ ] ionicons files copied
- [ ] jquery-ui-themes files copied

### Step 2.7: Copy favicon.ico

**Actions**:
```powershell
# Copy favicon to wwwroot root
copy "favicon.ico" "wwwroot/favicon.ico"
```

- [ ] favicon.ico in wwwroot root

---

## Phase 3: Program.cs MIME Type Configuration (30 min)

### Step 3.1: Add Required Usings

**File**: `src/Presentation/Nop.Web/Program.cs`

**Add to top of file**:
```csharp
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.Net.Http.Headers;
```

**Checklist**:
- [ ] Usings added to Program.cs
- [ ] FileExtensionContentTypeProvider imported
- [ ] HeaderNames available for response headers

### Step 3.2: Update ConfigurePipeline Method

**Location**: Around line 555 in Program.cs

**Current Code**:
```csharp
// 3. Static files middleware (CSS, JavaScript, images, fonts)
app.UseStaticFiles();
logger.LogInformation("Static files middleware configured");
```

**Replacement Code**:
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
contentTypeProvider.Mappings[".json"] = "application/json";

var staticFileOptions = new StaticFileOptions
{
    ContentTypeProvider = contentTypeProvider,
    OnPrepareResponse = context =>
    {
        var path = context.File.PhysicalPath;
        var headers = context.Context.Response.Headers;
        
        // Set cache control headers based on file type
        if (path.Contains(".min.") || path.Contains("jquery") || path.Contains("bootstrap"))
        {
            // Cache minified and popular libraries for 30 days
            headers.Append("Cache-Control", "public, max-age=2592000");
        }
        else
        {
            // Cache other files for 1 hour
            headers.Append("Cache-Control", "public, max-age=3600");
        }

        // Allow fonts from any origin (CORS)
        if (path.EndsWith(".woff") || path.EndsWith(".woff2") || path.EndsWith(".ttf"))
        {
            headers.Append("Access-Control-Allow-Origin", "*");
        }
    }
};

app.UseStaticFiles(staticFileOptions);
logger.LogInformation("Static files middleware configured with custom MIME types and caching");
```

**Steps to Implement**:
```
1. Open src/Presentation/Nop.Web/Program.cs
2. Find ConfigurePipeline method (line 529)
3. Find app.UseStaticFiles() call (line 555)
4. Replace 3 lines with the replacement code above
5. Verify code compiles: dotnet build
6. Save file
```

**Verification Checklist**:
- [ ] FileExtensionContentTypeProvider created
- [ ] All MIME types mapped correctly
- [ ] StaticFileOptions configured
- [ ] OnPrepareResponse callback defined
- [ ] Cache-Control headers set
- [ ] CORS headers set for fonts
- [ ] Code compiles without errors
- [ ] No IntelliSense errors

### Step 3.3: Test Compilation

**Actions**:
```powershell
cd src/Presentation/Nop.Web
dotnet build
```

**Expected Output**:
```
Build succeeded with 0 errors
```

**If Errors**:
1. Check usings are added
2. Verify FileExtensionContentTypeProvider is available
3. Check syntax of code additions
4. Verify closing braces match

- [ ] dotnet build succeeds
- [ ] No compilation errors
- [ ] No warning messages

---

## Phase 4: Web.config IIS Configuration (15 min)

### Step 4.1: Verify Current web.config

**File**: `src/Presentation/Nop.Web/web.config`

**Location to Check**: Lines 79-95

**Current Status**: ✓ Already correctly configured

**Configured MIME Types**:
```xml
<staticContent>
    <clientCache cacheControlMode="UseMaxAge" cacheControlMaxAge="7.00:00:00" />
    <remove fileExtension=".json" />
    <mimeMap fileExtension=".json" mimeType="application/json" />
    <remove fileExtension=".bak" />
    <mimeMap fileExtension=".bak" mimeType="application/octet-stream" />
    <remove fileExtension=".otf" />
    <remove fileExtension=".woff" />
    <remove fileExtension=".woff2" />
    <mimeMap fileExtension=".otf" mimeType="application/x-font-opentype" />
    <mimeMap fileExtension=".woff" mimeType="application/font-woff" />
    <mimeMap fileExtension=".woff2" mimeType="application/font-woff2" />
</staticContent>
```

### Step 4.2: Optional - Add Additional MIME Types

**If deploying to IIS with additional asset types**, add to web.config:

```xml
<staticContent>
    <!-- Existing mappings above... -->
    
    <!-- SVG images -->
    <remove fileExtension=".svg" />
    <mimeMap fileExtension=".svg" mimeType="image/svg+xml" />
    
    <!-- WebP images -->
    <remove fileExtension=".webp" />
    <mimeMap fileExtension=".webp" mimeType="image/webp" />
    
    <!-- TrueType fonts -->
    <remove fileExtension=".ttf" />
    <mimeMap fileExtension=".ttf" mimeType="font/ttf" />
    
    <!-- Embedded OpenType fonts -->
    <remove fileExtension=".eot" />
    <mimeMap fileExtension=".eot" mimeType="application/vnd.ms-fontobject" />
</staticContent>
```

**Checklist**:
- [ ] web.config MIME types adequate
- [ ] Additional types added if needed
- [ ] No syntax errors in XML
- [ ] Cache control settings appropriate

---

## Phase 5: View File References Update (30 min)

### Step 5.1: Update Stylesheet References in Views

**Objective**: Update href paths to point to wwwroot instead of old locations

**Key Views to Check**:
```
_Layout.cshtml (Master layout)
Home/Index.cshtml (Homepage)
Product/Details.cshtml
[Any other views referencing CSS]
```

**Old Path Pattern**:
```html
<link rel="stylesheet" href="/Content/jquery-ui-themes/smoothness/jquery-ui.css" />
```

**New Path Pattern**:
```html
<link rel="stylesheet" href="/css/jquery-ui.css" />
```

**To Find & Replace**:
```
1. Open Find in Files (Ctrl+H)
2. Search: /Content/
3. Replace: /css/ or /content/ (depending on file)
4. Scope: Views directory
5. Replace all
```

**Common Replacements**:
```
/Content/ → /content/ or /css/ (depending on file type)
/Scripts/ → /js/
/Themes/ → /themes/
```

**Steps**:
```
1. Find all <link> tags referencing /Content/
2. Update href to point to /css/ or /content/
3. Find all <script src=> tags referencing /Scripts/
4. Update src to point to /js/
5. Verify page still loads after changes
```

- [ ] CSS links updated in _Layout.cshtml
- [ ] JS script tags updated in _Layout.cshtml
- [ ] Theme CSS references updated
- [ ] jQuery references updated

### Step 5.2: Update Image src References

**Objective**: Update img src attributes to new locations

**Search & Replace**:
```
<img src="/Content/Images/ → <img src="/images/
<img src="/Themes/ → <img src="/themes/
```

- [ ] Image paths updated in views
- [ ] Logo paths updated
- [ ] Banner paths updated
- [ ] Product image paths reviewed

### Step 5.3: Test Page Load

**Actions**:
```
1. Start application: dotnet run
2. Open http://localhost:5000
3. Open DevTools (F12) Network tab
4. Check for 404 errors
5. Verify CSS applies (page is styled)
6. Verify images load
```

**Checklist**:
- [ ] Page loads without 404 errors
- [ ] CSS styling applied
- [ ] Images visible
- [ ] JavaScript functions work

---

## Phase 6: Testing & Verification (30 min)

### Step 6.1: Quick Verification Test

**Actions**:
```powershell
# Start application
cd src/Presentation/Nop.Web
dotnet run
```

**In Browser**:
```
1. Navigate to http://localhost:5000
2. Open DevTools (F12)
3. Click Network tab
4. Reload page (F5)
5. Check results:
```

**Verify**:
- [ ] All CSS files load (Status 200)
- [ ] All JS files load (Status 200)
- [ ] All images load (Status 200)
- [ ] No red 404 errors in Network tab
- [ ] Page is styled (not plain HTML)
- [ ] No console errors (Ctrl+Shift+K)

### Step 6.2: MIME Type Verification

**Procedure**:
```
1. In Network tab, click a CSS file
2. Click "Headers" tab
3. Find "Content-Type" response header
4. Should show: text/css
```

**Verify Each Type**:

| File Type | Expected MIME Type | Verified |
|-----------|---|---|
| .css | text/css | [ ] |
| .js | application/javascript | [ ] |
| .png | image/png | [ ] |
| .jpg | image/jpeg | [ ] |
| .woff | application/font-woff | [ ] |
| .woff2 | application/font-woff2 | [ ] |

### Step 6.3: Cache Headers Verification

**Procedure**:
```
1. In Network tab, click a .css file
2. Click "Headers" tab
3. Look for "Cache-Control" header
```

**Expected Values**:
```
Cache-Control: public, max-age=3600
or
Cache-Control: public, max-age=2592000 (for minified files)
```

- [ ] Cache-Control header present
- [ ] ETag header present
- [ ] Last-Modified header present

### Step 6.4: Caching Behavior Test

**Procedure**:
```
1. In Network tab, find a CSS file
2. Note its Status (should be 200)
3. Reload page (F5)
4. Check Network tab again
5. CSS file should show 304 (Not Modified) or 200 with same ETag
```

- [ ] First load: 200 OK
- [ ] Reload: 304 Not Modified
- [ ] ETag unchanged (if not modified)

---

## Phase 7: Cleanup & Documentation (30 min)

### Step 7.1: Remove Old Static File Locations (Optional)

**Warning**: Only delete after confirming wwwroot has all files

**Actions**:
```powershell
# After verifying all files copied:
# Delete old directories
rmdir /s /q Content
rmdir /s /q Scripts
rmdir /s /q Themes
```

**Checklist**:
- [ ] All files copied to wwwroot
- [ ] Verification complete
- [ ] Application still works with new paths
- [ ] Decision made: Keep or delete old directories

### Step 7.2: Update .csproj File

**File**: `src/Presentation/Nop.Web/Nop.Web.csproj`

**Current Content Items** (Lines 30-36):
```xml
<ItemGroup>
    <Content Include="Content\**\*" />
    <Content Include="Scripts\**\*" />
    <Content Include="Themes\**\*" />
</ItemGroup>
```

**If wwwroot used exclusively**, can change to:
```xml
<ItemGroup>
    <Content Include="wwwroot\**\*" />
</ItemGroup>
```

**Checklist**:
- [ ] .csproj reviewed
- [ ] Static file includes updated (if applicable)
- [ ] Build succeeds: dotnet build

### Step 7.3: Document Configuration

**Create Summary File**:
```markdown
# Static Files Configuration Summary

**Date**: [date]
**Implementer**: [name]

## Configuration Applied
- [x] wwwroot directory structure created
- [x] Static files migrated
- [x] Program.cs MIME types configured
- [x] web.config reviewed/updated
- [x] View references updated
- [x] Caching headers configured
- [x] CORS headers for fonts configured

## Files Modified
1. Program.cs - Added StaticFileOptions
2. View files - Updated asset references
3. web.config - Verified MIME types

## Testing Status
- [x] Application loads
- [x] CSS loads and applies
- [x] JavaScript loads and works
- [x] Images load without 404s
- [x] Fonts load correctly
- [x] Cache headers present

## Known Issues/Notes
[List any issues or special considerations]
```

- [ ] Summary documentation created
- [ ] Changes documented
- [ ] Implementation notes saved

### Step 7.4: Final Full Test

**Actions**:
```
1. Stop application (Ctrl+C)
2. Clean build: dotnet clean && dotnet build
3. Run: dotnet run
4. Navigate to http://localhost:5000
5. Perform complete visual inspection
6. Check all pages (home, products, etc.)
7. Verify all static assets load
```

**Final Checklist**:
- [ ] Application starts successfully
- [ ] No compile errors
- [ ] No runtime errors
- [ ] Homepage displays correctly
- [ ] CSS styling applied
- [ ] Images visible
- [ ] JavaScript functions work
- [ ] All pages tested
- [ ] DevTools Network tab shows no 404s
- [ ] Browser console has no errors

---

## Sign-Off Checklist

**All phases complete when**:

- [ ] Phase 1: Pre-implementation analysis complete
- [ ] Phase 2: wwwroot directory migrated with all files
- [ ] Phase 3: Program.cs configured with MIME types
- [ ] Phase 4: web.config reviewed and adequate
- [ ] Phase 5: View file references updated
- [ ] Phase 6: Testing and verification complete
- [ ] Phase 7: Documentation and cleanup done
- [ ] Full application test passed
- [ ] No 404 errors for static files
- [ ] All MIME types correct
- [ ] Cache headers configured
- [ ] Ready for production testing

**Final Status**: ✓ IMPLEMENTATION COMPLETE

---

*Implementation Checklist | Task 42 | Last Updated: 2024*
