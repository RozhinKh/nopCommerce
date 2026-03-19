# Task 42: Static File Serving - Manual Testing Guide

**Purpose**: Step-by-step browser-based testing of static asset loading, MIME types, and caching behavior  
**Duration**: 60-90 minutes  
**Tools Required**: Chrome, Edge, or Firefox with DevTools  
**Audience**: QA Engineers, Developers  

---

## Part 1: Browser Setup & Preparation (5 min)

### Step 1.1: Launch Application

```
1. Open Command Prompt / Terminal
2. Navigate to: src/Presentation/Nop.Web
3. Run: dotnet run
4. Wait for: "Now listening on: http://localhost:5000"
```

Expected output:
```
info: Microsoft.AspNetCore.Hosting.Listener[0]
      Now listening on: http://localhost:5000
```

### Step 1.2: Open Browser & DevTools

```
1. Open Chrome, Edge, or Firefox
2. Navigate to: http://localhost:5000 (or https if configured)
3. Press F12 to open DevTools
4. Click on "Network" tab
5. Leave Network tab open during all tests
```

### Step 1.3: Reload Page with Network Capture

```
1. With Network tab open
2. Press Ctrl+R (or Cmd+R on Mac) to reload
3. Watch for all requests to appear in Network tab
4. Page should load completely
```

**Expected Observations**:
- CSS files load (look for .css files)
- JS files load (look for .js files)
- Images load (look for .png, .jpg files)
- All files show Status code 200
- Page displays with styling applied

---

## Part 2: CSS File Verification (15 min)

### Test 2.1: CSS File Loading

**Procedure**:
```
1. In Network tab, scroll to find a CSS file (e.g., site.css or jquery-ui.css)
2. Click on the CSS filename
3. A details panel opens on the right
4. Look at the "Response" tab
5. Should see CSS code (looks like: "body { margin: 0; }")
```

**What to Check**:
- [ ] File appears in Network tab (not filtered out)
- [ ] Status shows "200 OK" (green)
- [ ] Response tab shows actual CSS content
- [ ] Response is not blank or error message

**Document Findings**:
```
CSS File: [filename]
Status: 200
Content-Type: text/css
Response Length: [bytes]
Notes: [observations]
```

### Test 2.2: CSS Headers Inspection

**Procedure**:
```
1. Click the CSS file in Network tab
2. Click "Headers" tab in details panel
3. Scroll to "Response Headers" section
4. Look for these headers:
```

**Required Headers**:

| Header | Expected Value | ✓ |
|--------|---|---|
| Status Code | 200 (not 404) | [ ] |
| Content-Type | text/css | [ ] |
| ETag | (should have a value) | [ ] |
| Cache-Control | (should have a value) | [ ] |
| Last-Modified | (date when file changed) | [ ] |

**If Missing Headers**:
```
This is normal - ASP.NET Core may not include all headers by default
But ETag should almost always be present
```

### Test 2.3: CSS Application to Page

**Procedure**:
```
1. Look at the webpage (behind DevTools)
2. Observe page styling:
   - Colors applied?
   - Fonts styled correctly?
   - Layout has margins/padding?
   - NOT plain white background with black text?
```

**Check List**:
- [ ] Page has colors (not plain white)
- [ ] Text is properly formatted
- [ ] Buttons/links styled
- [ ] Layout has proper spacing
- [ ] Images styled with borders/shadows if applicable

**Example of GOOD styling**:
```
✓ Page has blue header, white background, properly spaced content
```

**Example of BAD styling**:
```
✗ Page is plain white, no colors, all text left-aligned, looks broken
```

### Test 2.4: Multiple CSS Files

**Procedure**:
```
1. In Network tab, filter by ".css" files
2. Find multiple CSS files
3. For each file, check:
   - Status is 200 (green)
   - Content-Type is text/css
   - Response has content (not blank)
```

**Expected Files** (may vary):
- jquery-ui.css
- bootstrap.css or site.css
- theme-specific CSS
- Any custom CSS

**Document Results**:

| CSS File | Status | Content-Type | Has Content |
|----------|--------|---|---|
| [file1] | 200 | text/css | ✓ |
| [file2] | 200 | text/css | ✓ |
| [file3] | 200 | text/css | ✓ |

---

## Part 3: JavaScript File Verification (15 min)

### Test 3.1: JavaScript File Loading

**Procedure**:
```
1. In Network tab, filter by ".js" files
2. Look for common JS files:
   - jquery-*.js (jQuery library)
   - site.js or public.*.js (custom scripts)
   - jquery.validate.js (validation)
3. Click on each JS file
4. Check "Response" tab
5. Should see JavaScript code
```

**What to Check**:
- [ ] jQuery file loads (usually jquery-x.x.x.min.js)
- [ ] Status is 200 (not 404)
- [ ] Response shows JS code (not blank)
- [ ] Multiple JS files present

**Example Good Response**:
```javascript
!function(e,t){"use strict";var n={...}} // minified code
```

**Example Bad Response**:
```
404 Not Found
or
File not found error
```

### Test 3.2: JavaScript Headers

**Procedure**:
```
1. Click a JS file in Network tab
2. Click "Headers" tab
3. Check Response Headers:
```

| Header | Expected Value | ✓ |
|--------|---|---|
| Status Code | 200 | [ ] |
| Content-Type | application/javascript | [ ] |
| ETag | (should be present) | [ ] |

### Test 3.3: JavaScript Functionality Test

**Procedure**:
```
1. Look at the webpage
2. Try interactive features:
   - Click buttons or links
   - If form exists, try clicking elements
   - Hover over links (should show cursor change)
3. Open DevTools Console (press Ctrl+Shift+K)
4. Look for any error messages (red text)
```

**Functionality Tests**:
- [ ] Page elements respond to clicks
- [ ] Dropdowns/menus work
- [ ] Form fields are interactive
- [ ] No red errors in Console
- [ ] No "ReferenceError: jQuery is not defined"

**Expected Behavior**:
```
✓ jQuery is loaded and $ variable available
✓ Page interactions are smooth
✓ Console shows no errors
```

**If Issues Found**:
- Check if jQuery file loaded (look in Network tab)
- Verify Status is 200 for jQuery file
- Check Console for specific error messages

### Test 3.4: Console Error Check

**Procedure**:
```
1. Press Ctrl+Shift+K (or right-click > Inspect > Console)
2. Console tab opens at bottom
3. Look for red error messages
4. Ignore yellow warnings for now
5. Note any errors mentioning:
   - 404 (file not found)
   - Uncaught error
   - Failed to load
```

**Pass Criteria**:
- [ ] No red errors
- [ ] No messages about missing .js files
- [ ] jQuery and other libs log successful loading

**Example of Problem**:
```
❌ Uncaught ReferenceError: $ is not defined
   (means jQuery didn't load)
```

---

## Part 4: Image File Verification (15 min)

### Test 4.1: Product/Catalog Images

**Procedure**:
```
1. In Network tab, filter by "img" or ".png" or ".jpg"
2. Look for image files with Status 200
3. Check each image:
   - Status should be 200 (not 404)
   - Size should be reasonable (not 0 bytes)
```

**How to Filter**:
```
1. In Network tab, find filter box at top
2. Type: "png" or "jpg"
3. Shows only image files
```

**Check Images**:
- [ ] Product images load (Status 200)
- [ ] Theme images load (Status 200)
- [ ] No broken image icons visible
- [ ] All images in Network tab show 200 status

### Test 4.2: Image MIME Types

**Procedure**:
```
1. Click an image file in Network tab
2. Click "Headers" tab
3. Find Content-Type header
4. Verify it matches file type:
```

| File Type | Expected Content-Type |
|-----------|---|
| .png | image/png |
| .jpg | image/jpeg |
| .gif | image/gif |
| .svg | image/svg+xml |
| .webp | image/webp |

**Test for Each Image Type**:

| Image File | Content-Type | Correct? |
|---|---|---|
| [name].png | image/png | ✓/✗ |
| [name].jpg | image/jpeg | ✓/✗ |
| [name].svg | image/svg+xml | ✓/✗ |

### Test 4.3: Image Visibility

**Procedure**:
```
1. Look at webpage (not DevTools)
2. Scroll through different pages:
   - Homepage
   - Product pages
   - Category pages
3. Verify images appear correctly:
   - No broken image icons
   - Images are properly sized
   - No distorted or stretched images
```

**Visual Inspection**:
- [ ] Product images visible
- [ ] Logo displays correctly
- [ ] Theme images (banners, backgrounds) present
- [ ] Icons render properly
- [ ] No placeholder/broken image icons

---

## Part 5: Font File Verification (10 min)

### Test 5.1: Font File Loading

**Procedure**:
```
1. In Network tab, filter by ".woff" or ".woff2" or ".ttf"
2. Look for font files
3. Click on a font file
4. Check Status (should be 200)
```

**Expected Font Files**:
- .woff files (Web Open Font Format)
- .woff2 files (newer, compressed)
- .ttf files (TrueType)
- .otf files (OpenType)

**Check Results**:
- [ ] Font files load (Status 200)
- [ ] No 404 errors for fonts
- [ ] File size reasonable (not 0)

### Test 5.2: Font MIME Types

**Procedure**:
```
1. Click a font file
2. Click "Headers" tab
3. Check Content-Type:
```

| File Type | Expected Content-Type |
|-----------|---|
| .woff | application/font-woff |
| .woff2 | application/font-woff2 |
| .ttf | font/ttf |
| .otf | application/x-font-opentype |

**Verify Each**:
- [ ] .woff has Content-Type: application/font-woff
- [ ] .woff2 has Content-Type: application/font-woff2
- [ ] .otf has correct type
- [ ] No .json or text/html types

### Test 5.3: Font Rendering

**Procedure**:
```
1. Look at page text
2. Check if custom fonts are applied:
   - Headings font (usually different from body)
   - Icons (if using font-based icons like FontAwesome)
3. Compare with browser default font
```

**How to Verify**:
```
Right-click on text/heading > Inspect Element
Look at CSS "font-family" property:
- Shows custom font name (e.g., "Montserrat", "FontAwesome")
- NOT browser default (e.g., "Arial", "Times New Roman")
```

**Pass Criteria**:
- [ ] Headings use custom font
- [ ] Icons display as symbols (not squares/boxes)
- [ ] Font-family shows custom name
- [ ] Font weights vary (bold headings vs normal body)

**Fail Indicators**:
- Headings look same as body text
- Icons show as empty boxes or question marks
- Font-family shows only generic fallback

---

## Part 6: Caching Headers & Behavior (10 min)

### Test 6.1: ETag Header Inspection

**Procedure**:
```
1. In Network tab, click any static file (CSS, JS, image)
2. Click "Headers" tab
3. Scroll to "Response Headers"
4. Look for "ETag" header
```

**Expected ETag Format**:
```
ETag: "12345abc-v1"
or
ETag: W/"12345abc-v1"  (weak ETag)
```

**Check Boxes**:
- [ ] CSS files have ETag
- [ ] JS files have ETag
- [ ] Image files have ETag
- [ ] ETag format looks like: "somehash"

### Test 6.2: Cache-Control Header

**Procedure**:
```
1. Click a static file
2. In "Response Headers", find "Cache-Control"
3. Note the value
```

**Expected Values**:
```
Cache-Control: public, max-age=3600
or
Cache-Control: public, max-age=86400
```

**Document Findings**:
```
File: [filename]
Cache-Control: [value]
Max-Age: [seconds] = [hours/days]
```

### Test 6.3: Cache Behavior Testing

**Procedure**:
```
1. Open DevTools Network tab
2. Find a CSS file (e.g., site.css) and note its ETag
3. Reload page normally (F5)
   - Watch Network tab
   - CSS file should show Status 304 (Not Modified) if unchanged
   OR Status 200 with same ETag if force-refreshed
```

**What to Observe**:

| Action | Expected Status | Notes |
|--------|---|---|
| First load | 200 OK | Full file sent |
| Reload (F5) | 304 Not Modified | Browser uses cached copy |
| Hard refresh (Ctrl+Shift+R) | 200 OK | Forces re-download |

**Test Results**:
- [ ] First load returns 200 OK
- [ ] Reload returns 304 Not Modified
- [ ] Hard refresh returns 200 OK with new ETag

### Test 6.4: Cache Invalidation Test (Optional Advanced)

**Procedure**:
```
1. Note a CSS file's ETag from Network tab
2. Make a small change to the CSS file:
   - Open: src/Presentation/Nop.Web/Themes/DefaultClean/Content/css/[file].css
   - Add a comment: /* test update */
   - Save file
3. Rebuild project or restart application
4. Reload webpage (F5)
5. Check Network tab for CSS file
```

**Expected Behavior**:
- [ ] ETag changes (new hash value)
- [ ] Status returns 200 OK (not 304)
- [ ] Browser loads new version
- [ ] Changes are visible on page

**If Test Fails**:
- File change might not trigger recompile
- Restart `dotnet run` to force reload
- Try hard refresh (Ctrl+Shift+R)

---

## Part 7: Comprehensive Error Check (5 min)

### Test 7.1: Network Tab Error Summary

**Procedure**:
```
1. In Network tab, look for any red rows (errors)
2. Red = Status code 4xx or 5xx
3. Count total errors
```

**Filter by Error Status**:
```
In filter box, type: "status:4"
Shows all 4xx errors (404, 403, etc.)
```

**Pass Criteria**:
- [ ] 0 red rows in Network tab
- [ ] All static files show green (200 status)
- [ ] No 404 errors for CSS, JS, images, fonts

### Test 7.2: Console Error Summary

**Procedure**:
```
1. Press Ctrl+Shift+K to open Console
2. Look for red error messages
3. Red = JavaScript runtime error
4. Yellow = warnings (usually safe to ignore)
```

**Count Errors**:
- Red error count: ___
- If > 0, document each:

| Error Type | Message | File |
|---|---|---|
| ReferenceError | description | source.js:123 |
| SyntaxError | description | source.js:456 |

### Test 7.3: Overall Status Report

**Procedure**:
Create a summary table:

| Category | Status | Notes |
|----------|--------|-------|
| CSS Files | ✓ Pass / ✗ Fail | [any issues] |
| JavaScript | ✓ Pass / ✗ Fail | [any issues] |
| Images | ✓ Pass / ✗ Fail | [any issues] |
| Fonts | ✓ Pass / ✗ Fail | [any issues] |
| MIME Types | ✓ Pass / ✗ Fail | [any issues] |
| Caching Headers | ✓ Pass / ✗ Fail | [any issues] |
| Console Errors | ✓ Pass / ✗ Fail | [count] errors |
| Network Errors | ✓ Pass / ✗ Fail | [count] 404s |

---

## Part 8: Documentation & Results (5 min)

### Step 8.1: Document Findings

Use this template to record results:

```markdown
## Static File Serving Test Results

**Date**: [date]
**Tester**: [name]
**Browser**: [Chrome/Edge/Firefox] version [#]
**Application URL**: http://localhost:5000

### CSS Testing
- Files loaded: [count]
- All returned 200 OK: ✓ Yes / ✗ No
- MIME types correct: ✓ Yes / ✗ No
- Styling applied: ✓ Yes / ✗ No
- Issues: [list any]

### JavaScript Testing
- jQuery loaded: ✓ Yes / ✗ No
- Custom scripts loaded: ✓ Yes / ✗ No
- Console errors: [count]
- Functionality working: ✓ Yes / ✗ No
- Issues: [list any]

### Image Testing
- Product images loaded: ✓ Yes / ✗ No
- Theme images loaded: ✓ Yes / ✗ No
- MIME types correct: ✓ Yes / ✗ No
- 404 errors: [count]
- Issues: [list any]

### Font Testing
- Font files loaded: ✓ Yes / ✗ No
- MIME types correct: ✓ Yes / ✗ No
- Custom fonts rendering: ✓ Yes / ✗ No
- Issues: [list any]

### Caching Testing
- ETag headers present: ✓ Yes / ✗ No
- Cache-Control headers: ✓ Yes / ✗ No
- Cache invalidation working: ✓ Yes / ✗ No
- Issues: [list any]

### Overall Status
- **Result**: ✓ PASS / ✗ FAIL
- **Summary**: [overall findings]
```

### Step 8.2: Save Documentation

```
1. Copy this documentation template
2. Fill in your test results
3. Save as: Test_Results_[Date].md
4. Keep for audit trail
```

---

## Troubleshooting Guide

### Problem: CSS Returns 404

**Diagnostic Steps**:
```
1. Check if file exists in project:
   src/Presentation/Nop.Web/[path to CSS file]
2. Verify path in page source matches Network tab URL
3. Check middleware order (UseStaticFiles before routing)
4. Check web.config isn't blocking access
```

**Solution**:
```
1. Restart dotnet run
2. Clear browser cache (Ctrl+Shift+Del)
3. Hard refresh page (Ctrl+Shift+R)
```

### Problem: JavaScript Doesn't Execute

**Diagnostic Steps**:
```
1. Check if .js file loads in Network tab (Status 200)
2. Open Console (Ctrl+Shift+K)
3. Look for error messages
4. Check if jQuery loads before custom scripts
```

**Solution**:
```
1. Verify jQuery file loads first
2. Check for syntax errors in custom .js
3. Check MIME type is application/javascript
```

### Problem: Images Show Broken Icons

**Diagnostic Steps**:
```
1. In Network tab, look for image Status codes
2. Count 404 errors
3. Check image file path
4. Verify files exist in project
```

**Solution**:
```
1. Verify image files exist in src/Presentation/Nop.Web/[path]
2. Check case sensitivity (Linux is case-sensitive)
3. Restart application
4. Hard refresh page
```

### Problem: Fonts Not Loading

**Diagnostic Steps**:
```
1. Search Network tab for .woff or .woff2
2. Check Status (200 vs 404)
3. Check MIME type
4. Check browser console for font loading errors
```

**Solution**:
```
1. Add MIME types to web.config or Program.cs
2. Ensure font files exist
3. Check font-face CSS has correct path
4. Clear browser cache
```

---

## Summary Checklist

After completing all tests, verify:

- [ ] Read through entire guide
- [ ] Completed Part 1: Browser Setup
- [ ] Completed Part 2: CSS Testing
- [ ] Completed Part 3: JavaScript Testing
- [ ] Completed Part 4: Image Testing
- [ ] Completed Part 5: Font Testing
- [ ] Completed Part 6: Caching Testing
- [ ] Completed Part 7: Error Check
- [ ] Completed Part 8: Documentation
- [ ] All tests showing ✓ status
- [ ] Results documented
- [ ] Issues resolved or noted for escalation

**Final Status**: ✓ PASS / ✗ FAIL

---

*Manual Testing Guide | Task 42 | Duration: 60-90 minutes | Last Updated: 2024*
