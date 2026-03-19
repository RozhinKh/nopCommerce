# Task 42: Static File Serving - 10-Minute Quick Reference

**Objective**: Verify all static assets (CSS, JS, images, fonts) are correctly served with proper MIME types and caching.

**Time**: 10 minutes  
**Tools**: Browser + DevTools (F12)  
**Result**: Pass/Fail checklist

---

## ⚡ The 10-Minute Verification

### Step 1: Start Application (1 min)
```
1. Run the application (dotnet run)
2. Open browser to http://localhost:5000 (or configured port)
3. Verify page loads and displays (not blank, has styling)
```

### Step 2: Open Browser DevTools (1 min)
```
Windows/Linux: Press F12
Mac: Press Cmd+Option+I
Click "Network" tab
Reload page (F5 or Ctrl+R)
```

### Step 3: Verify CSS Loading (2 min)

**In Network tab, find CSS files:**
- Look for `.css` files in the list
- Click on first CSS file
- Check "Response Headers" section:

| Header | Expected Value | Status |
|--------|---|---|
| Status | 200 OK | ☐ |
| Content-Type | text/css | ☐ |
| ETag | (present) | ☐ |
| Cache-Control | (present) | ☐ |

**Page appearance check:**
- Is page styled? (Colors, fonts, layout applied) | ☐ |
- No plain HTML text appearance? | ☐ |

### Step 4: Verify JavaScript Loading (2 min)

**In Network tab, find JS files:**
- Look for `.js` files (jQuery, custom scripts)
- Click on first JS file
- Check "Response Headers":

| Header | Expected Value | Status |
|--------|---|---|
| Status | 200 OK | ☐ |
| Content-Type | application/javascript | ☐ |
| ETag | (present) | ☐ |

**Functionality check:**
- Page interactions work? (Buttons, forms respond) | ☐ |
- jQuery exists in Network tab? | ☐ |

### Step 5: Verify Images Loading (2 min)

**In Network tab, filter by images:**
- Click on any image file
- Check "Response Headers":

| Header | Expected Value | Status |
|--------|---|---|
| Status | 200 OK | ☐ |
| Content-Type | image/png, image/jpeg, etc. | ☐ |

**Visible check:**
- Product images visible? | ☐ |
- Theme images render correctly? | ☐ |
- No 404 errors for images? | ☐ |

### Step 6: Verify Fonts Loading (1 min)

**In Network tab, search for fonts:**
- Look for `.woff` or `.woff2` files
- Click on font file
- Check "Response Headers":

| Header | Expected Value | Status |
|--------|---|---|
| Status | 200 OK | ☐ |
| Content-Type | application/font-woff or application/font-woff2 | ☐ |

### Step 7: Check Console for Errors (1 min)

**In DevTools, click "Console" tab:**
- Look for red error messages
- Filter by "Errors"
- Note any messages mentioning:
  - 404 (file not found)
  - "Failed to load"
  - "Uncaught" (JS error)

**Status check:**
- No 404 errors for static files? | ☐ |
- No "Failed to load" messages? | ☐ |
- No console errors? | ☐ |

---

## ✅ Quick Pass/Fail Checklist

### CSS Files
- [ ] CSS files return 200 OK
- [ ] Content-Type is `text/css`
- [ ] ETag header present
- [ ] Page is styled (not plain HTML)
- [ ] No 404 errors in Network tab

### JavaScript Files
- [ ] JS files return 200 OK
- [ ] Content-Type is `application/javascript`
- [ ] ETag header present
- [ ] jQuery loads successfully
- [ ] No console JS errors

### Images
- [ ] All images return 200 OK
- [ ] Content-Type correct (image/png, image/jpeg, etc.)
- [ ] Product images visible
- [ ] No broken image icons
- [ ] No 404 errors in Network tab

### Fonts
- [ ] Font files return 200 OK
- [ ] Content-Type is `application/font-woff` or `application/font-woff2`
- [ ] Custom fonts render (not fallback fonts)
- [ ] No 404 errors in Network tab

### Caching Headers
- [ ] ETag headers present on static files
- [ ] Cache-Control headers present
- [ ] Last-Modified headers present
- [ ] Browser respects cache (no re-download on refresh)

### Console & Errors
- [ ] No 404 errors in console
- [ ] No "Failed to load" messages
- [ ] No JavaScript errors
- [ ] No security warnings

---

## 🚨 Common Issues & Quick Fixes

### Problem: "404 Not Found" for CSS/JS
**Quick Fix:**
1. Check file path in Network tab
2. Verify file exists in project
3. Rebuild solution
4. Clear browser cache (Ctrl+Shift+Del)
5. Hard refresh (Ctrl+Shift+R)

### Problem: Page Not Styled
**Quick Fix:**
1. Check CSS file Status (should be 200)
2. Check Content-Type (should be text/css)
3. Open CSS file in Network tab, click "Preview"
4. Verify CSS content is there (not blank)

### Problem: "Failed to load script"
**Quick Fix:**
1. Check JS file Status (should be 200)
2. Check Content-Type (should be application/javascript)
3. Verify no syntax errors in console
4. Check script dependencies (jQuery before other scripts)

### Problem: Images Show as Broken
**Quick Fix:**
1. Check image Status in Network tab (200 vs 404)
2. Verify image path is correct
3. Check image file format
4. Try different browser (not browser-specific)

### Problem: Custom Fonts Not Appearing
**Quick Fix:**
1. Check .woff/.woff2 files load (Status 200)
2. Verify MIME type is `application/font-woff*`
3. Check browser console for font loading errors
4. Verify font-face CSS rule has correct file path

---

## 📊 Quick Summary Table

| Asset Type | File Extension | Expected MIME Type | Expected Status |
|---|---|---|---|
| Stylesheet | .css | text/css | 200 |
| JavaScript | .js | application/javascript | 200 |
| PNG Image | .png | image/png | 200 |
| JPEG Image | .jpg, .jpeg | image/jpeg | 200 |
| Web Font | .woff | application/font-woff | 200 |
| Web Font 2.0 | .woff2 | application/font-woff2 | 200 |
| SVG | .svg | image/svg+xml | 200 |
| JSON | .json | application/json | 200 |

---

## 🎯 Pass Criteria

**PASS**: All items in the checklist are ✅  
**FAIL**: Any item is ❌ or shows error status

---

## 📝 Document Results

After completing this 10-minute check:
1. If ALL items are ✅: Static files serving is working correctly
2. If ANY item is ❌: Use the Manual Testing Guide for detailed troubleshooting
3. Document findings in the Test Report Template

---

## 🔗 Next Steps

- **If PASS**: Proceed to full Manual Testing Guide for comprehensive validation
- **If FAIL**: Review troubleshooting section, fix issues, and re-run this guide
- **For Details**: See `TASK_42_MANUAL_TESTING_GUIDE.md` for step-by-step procedures

---

*Time: 10 minutes | Complexity: Low | Audience: All stakeholders*
