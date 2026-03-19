# Task 36: Product Catalog Workflow - Detailed Test Scenarios

**Workflow**: Product Catalog (Browse, Filter, Search)  
**Test Phase**: Smoke Testing - Critical User Workflows  
**Target Component**: CatalogController, ProductController  

---

## Workflow Overview

The Product Catalog workflow allows customers to:
1. Browse product categories and manufacturers
2. View product details
3. Filter by price and attributes
4. Search for specific products
5. Navigate through paginated results
6. Sort products by various criteria

---

## Test Environment Setup

### Prerequisites
- Application running and accessible
- Database with sample products (minimum 15 products)
- Sample categories (minimum 3)
- Sample manufacturers (minimum 2)
- Products with various attributes (color, size, brand)
- Products with different price ranges ($10 - $500)
- Browser: Chrome/Edge/Firefox (latest version)

### Test Data
```
Sample Products for Testing:
- Product A: "Laptop Computer" | Price: $299.99 | Category: Computers | Attributes: Brand, RAM, Storage
- Product B: "Wireless Mouse" | Price: $19.99 | Category: Accessories | Attributes: Color, DPI
- Product C: "Gaming Monitor" | Price: $399.99 | Category: Electronics | Attributes: Size, Resolution
- Product D: "USB Cable" | Price: $9.99 | Category: Accessories | Attributes: Length, Type
- Product E: "Mechanical Keyboard" | Price: $89.99 | Category: Peripherals | Attributes: Layout, Switches
```

---

## Detailed Test Scenarios

### Scenario 1: Home Page and Initial Browsing

**Objective**: Verify homepage loads and displays featured products correctly.

#### Steps
1. Open browser and navigate to application home page
2. Observe page load time and initial rendering
3. Inspect featured products section
4. Verify navigation menu visibility
5. Check for any console errors

#### Expected Outcomes
- [ ] Page loads in < 3 seconds
- [ ] Featured products display with images and prices
- [ ] Navigation menu is visible and accessible
- [ ] No HTTP 500 errors in console
- [ ] No JavaScript errors in console
- [ ] All images load properly
- [ ] Responsive layout adapts to viewport

#### Success Criteria
✅ Homepage is functional and responsive  
✅ No errors preventing page usage  
✅ Featured products visible and clickable  

#### Evidence to Collect
- Screenshot of home page
- Console output (F12 > Console tab)
- Page load time from DevTools (Network tab)

---

### Scenario 2: Category Browse and Navigation

**Objective**: Verify customers can browse and navigate product categories.

#### Steps
1. From home page, locate category navigation (menu or sidebar)
2. Click on "Computers" category
3. Observe category page load
4. Verify product list displays for that category
5. Note the URL structure for category pages
6. Click on a subcategory if available
7. Use browser back button to return
8. Click on different category ("Accessories")
9. Verify products changed appropriately

#### Expected Outcomes
- [ ] Category page loads without errors
- [ ] Product list shows only products in selected category
- [ ] Category name/description visible at top
- [ ] Product list is properly formatted with images and prices
- [ ] Pagination controls appear if > 10 products
- [ ] Back navigation works logically
- [ ] URL changes to reflect category selection
- [ ] Category breadcrumb shows navigation path

#### Success Criteria
✅ All categories are browsable  
✅ Products correctly filtered by category  
✅ Navigation is intuitive and logical  

#### Data to Validate
- Product count in category matches expected
- All displayed products belong to selected category
- Pricing is accurate for all displayed products

---

### Scenario 3: Product Detail Page

**Objective**: Verify product detail pages display complete information.

#### Steps
1. From category page, click on a product (e.g., "Laptop Computer")
2. Wait for product detail page to load
3. Inspect all information sections
4. Verify images display and are zoomable/swappable
5. Check for related/cross-sell products
6. Scroll through entire product detail page
7. Go back to category page
8. Select different product and compare layout

#### Expected Outcomes
- [ ] Product detail page loads in < 2 seconds
- [ ] Page displays:
  - [ ] Product name and SKU
  - [ ] Product images (multiple if available)
  - [ ] Product description (full and brief)
  - [ ] Current price and original price (if on sale)
  - [ ] Availability/stock status
  - [ ] Product attributes (dropdown/selection)
  - [ ] Customer reviews/ratings (if available)
  - [ ] Product specifications
  - [ ] Related products section
- [ ] Add to Cart button is prominent and functional
- [ ] "Share" buttons for social media (if available)
- [ ] Related/suggested products display
- [ ] No missing images or broken layouts

#### Success Criteria
✅ All product information is accurate and complete  
✅ Product detail page is responsive and well-formatted  
✅ Images display and function correctly  

#### Data Validation
- Product name matches clicked product
- Price matches database/admin panel
- Description is complete (not truncated)
- Attributes are selectable
- Stock status is accurate

---

### Scenario 4: Product Attributes and Selections

**Objective**: Verify product attributes are selectable and working.

#### Steps
1. Navigate to product detail page with attributes (e.g., laptop with RAM/Storage options)
2. Locate attribute selection dropdowns
3. Select different attribute values:
   - RAM: 8GB, 16GB, 32GB
   - Storage: 256GB SSD, 512GB SSD, 1TB SSD
4. Observe if price updates based on selection
5. Select incompatible attributes (if applicable)
6. Verify attribute combinations are valid
7. Try selecting all available attribute combinations

#### Expected Outcomes
- [ ] Attribute dropdowns are present and functional
- [ ] Selections can be made without errors
- [ ] Price updates dynamically if attribute affects price
- [ ] Add to Cart respects selected attributes
- [ ] Selected attributes persist when adding to cart
- [ ] Invalid attribute combinations are prevented or warned
- [ ] Stock availability updates based on selected attributes

#### Success Criteria
✅ All product attributes are selectable  
✅ Price calculations are accurate  
✅ Attribute selections are respected in cart  

#### Data to Log
- Selected attribute values
- Price changes for each combination
- Final price when added to cart

---

### Scenario 5: Price Filtering

**Objective**: Verify price filter works correctly on category pages.

#### Steps
1. Navigate to category page with diverse price products
2. Locate price filter/slider (typically left sidebar)
3. Set minimum price: $50
4. Verify product list updates to show only items >= $50
5. Set maximum price: $200
6. Verify product list shows items between $50-$200
7. Adjust price range (e.g., $100-$150)
8. Count products in range and verify accuracy
9. Clear price filter
10. Verify full product list returns

#### Expected Outcomes
- [ ] Price filter is accessible and functional
- [ ] Price range selection updates product list
- [ ] Only products within price range display
- [ ] Price filter persists on page refresh (optional, verify behavior)
- [ ] Product count changes appropriately
- [ ] No products outside selected range appear
- [ ] Filtering is responsive (no page reload visible)
- [ ] Clear/reset option available

#### Success Criteria
✅ Price filtering is accurate  
✅ All products within range display  
✅ No products outside range appear  

#### Validation Data
- Count products in price range manually
- Verify each displayed product's price
- Confirm no products are missing or extra

---

### Scenario 6: Attribute Filtering

**Objective**: Verify attribute-based filtering works correctly.

#### Steps
1. Navigate to category with products having attributes (e.g., color, brand)
2. Locate attribute filter panel
3. Select "Brand: Apple" (if available)
4. Verify product list shows only Apple products
5. Select "Color: Red" (if multiple colors available)
6. Verify list updates to show only Red items from Brand: Apple
7. Select additional color "Color: Blue"
8. Verify items that are Red OR Blue from Apple display
9. Clear one attribute, verify other persists
10. Clear all attributes

#### Expected Outcomes
- [ ] Attribute filters are visible and selectable
- [ ] Selecting attribute updates product list
- [ ] Multiple attributes can be selected
- [ ] Products match all selected attribute criteria
- [ ] Clear option removes specific or all filters
- [ ] Filter state persists appropriately
- [ ] Product count updates correctly
- [ ] No unrelated products appear in results

#### Success Criteria
✅ Attribute filtering is accurate  
✅ Multiple filter combinations work  
✅ Product list updates correctly  

---

### Scenario 7: Product Search

**Objective**: Verify search functionality returns relevant results.

#### Steps
1. Locate search box (typically header)
2. Search for product name: "Laptop"
3. Verify search results display
4. Verify all results contain "Laptop" in name/description
5. Search for partial name: "Mono"
6. Search for brand name: "Apple"
7. Search for category name: "Accessories"
8. Verify search is case-insensitive
9. Search with special characters: "USB-C"
10. Search for non-existent product: "xyz123abc"
11. Verify "No results" message appears

#### Expected Outcomes
- [ ] Search results load quickly (< 2 seconds)
- [ ] Results are relevant to search term
- [ ] Case-insensitive search works
- [ ] Partial word search works (e.g., "Mono" finds "Monitor")
- [ ] Special characters handled correctly
- [ ] Empty search handled gracefully
- [ ] No results shows helpful message
- [ ] Search filters available (by category, price on results)
- [ ] Result count displayed

#### Success Criteria
✅ Search returns relevant results  
✅ Search is case-insensitive and forgiving  
✅ No results handled gracefully  

#### Test Data
- Search terms: "Laptop", "Mouse", "Monitor", "USB", "Computer"
- Expected results count for each term

---

### Scenario 8: Sorting Options

**Objective**: Verify all product sorting options work correctly.

#### Steps
1. Navigate to category with multiple products
2. Locate sort dropdown
3. Select "Name: A to Z"
4. Verify products sort alphabetically (A first)
5. Select "Name: Z to A"
6. Verify reverse alphabetical order
7. Select "Price: Low to High"
8. Manually verify prices are ascending
9. Select "Price: High to Low"
10. Verify prices are descending
11. Select "Newest First" (if available)
12. Select "Most Popular" (if available)
13. Select default sort

#### Expected Outcomes
- [ ] All sort options work without errors
- [ ] Products reorder immediately (no page reload visible)
- [ ] Name sorting is alphabetically accurate
- [ ] Price sorting is numerically accurate
- [ ] Newest sorting by date is correct
- [ ] Sort selection persists on page
- [ ] Pagination adapts to sort order
- [ ] Product list remains complete after sorting

#### Success Criteria
✅ All sort options are functional  
✅ Products sort in correct order  
✅ Sorting is responsive  

#### Manual Verification
- Compare first 3 and last 3 products for alphabetical sort
- Compare first 3 and last 3 products for price sort
- Verify product integrity (all products present, no duplicates)

---

### Scenario 9: Pagination Navigation

**Objective**: Verify pagination works for browsing large product lists.

#### Steps
1. Navigate to category with 20+ products
2. Verify pagination controls appear at bottom
3. Note first page shows products 1-10
4. Click "Next" button
5. Verify page 2 loads with products 11-20
6. Click "Previous"
7. Verify back to page 1 with products 1-10
8. Click on page number "2" (if available)
9. Verify direct page navigation
10. Go to last page
11. Verify "Next" button is disabled or absent
12. Apply sort and verify pagination updates

#### Expected Outcomes
- [ ] Pagination controls are visible and functional
- [ ] Page numbers show current page highlighted
- [ ] Products change when navigating pages
- [ ] No products are repeated across pages
- [ ] All products are displayed across all pages
- [ ] Page load time is < 2 seconds per page
- [ ] Product count per page is consistent (10, 20, etc.)
- [ ] Sort order persists across page navigation
- [ ] Filters persist across page navigation

#### Success Criteria
✅ Pagination works correctly  
✅ All products are accessible via pagination  
✅ No duplicate or missing products  

#### Data Validation
- Count total products expected
- Verify count matches pagination total
- Sample random pages and verify product accuracy

---

### Scenario 10: Mobile Responsive Browsing

**Objective**: Verify catalog is fully functional on mobile devices.

#### Steps
1. Open browser DevTools (F12)
2. Activate mobile device emulation (375x812 - iPhone dimensions)
3. Navigate to home page
4. Verify layout reflows appropriately
5. Test category navigation (hamburger menu if present)
6. Browse category page
7. Verify product list displays in mobile-friendly format
8. Click on product detail
9. Verify product images are swipeable or zoomable
10. Scroll through mobile product detail page
11. Locate and test Add to Cart button
12. Test filters and search on mobile

#### Expected Outcomes
- [ ] Layout adapts to mobile viewport
- [ ] Navigation is mobile-friendly (hamburger menu)
- [ ] Products display in single column
- [ ] Images scale appropriately
- [ ] Touch targets are >= 44px
- [ ] Horizontal scrolling is not required
- [ ] Text is readable without zooming
- [ ] Filter controls are easily accessible
- [ ] Search box is functional on mobile
- [ ] No layout shifts or broken elements

#### Success Criteria
✅ Mobile layout is responsive and usable  
✅ All functions work on mobile  
✅ Content is readable and accessible  

#### Mobile Testing Checklist
- [ ] Portrait and landscape orientations
- [ ] No horizontal scrolling
- [ ] Buttons are easily tappable
- [ ] Forms are mobile-optimized
- [ ] Images load on mobile connection (slow 3G simulation if possible)

---

### Scenario 11: Breadcrumb Navigation

**Objective**: Verify breadcrumb navigation shows correct path.

#### Steps
1. Navigate to category: Home > Computers
2. Verify breadcrumb shows: Home > Computers
3. Click on product: Home > Computers > Laptop Computer
4. Verify breadcrumb shows full path
5. Click "Computers" in breadcrumb
6. Verify returns to computers category
7. Click "Home" in breadcrumb
8. Verify returns to home page
9. Test breadcrumb from different category paths

#### Expected Outcomes
- [ ] Breadcrumb displays current page hierarchy
- [ ] All breadcrumb links are functional
- [ ] Clicking breadcrumb navigates correctly
- [ ] Breadcrumb is consistent across site
- [ ] Home link always returns to home page

#### Success Criteria
✅ Breadcrumb navigation is accurate  
✅ Breadcrumb links work correctly  

---

### Scenario 12: Manufacturer Navigation

**Objective**: Verify manufacturer (brand) filtering and navigation.

#### Steps
1. Navigate to Manufacturers page (if available)
2. Verify list of manufacturers displays
3. Click on manufacturer (e.g., "Apple")
4. Verify products from that manufacturer display
5. Verify manufacturer page shows description
6. Filter by price or category on manufacturer page
7. Navigate between manufacturers

#### Expected Outcomes
- [ ] Manufacturers page accessible
- [ ] Manufacturer products display correctly
- [ ] Filtering works on manufacturer pages
- [ ] Manufacturer information is accurate

#### Success Criteria
✅ Manufacturer navigation works correctly  

---

## Issues Found During Testing

### Issue Tracking
[Document any issues encountered using the template below]

```
## Issue #[Number]
Severity: [Critical/High/Medium/Low]
Test Case: TC-Catalog-[XX]
Description: [What went wrong]
Steps to Reproduce: [Exact steps]
Expected: [What should happen]
Actual: [What actually happened]
Evidence: [Screenshot/console output]
Status: [ ] Open [ ] Fixed
```

---

## Test Execution Summary

**Tester Name**: _____________________  
**Test Date**: _____________________  
**Test Environment**: _____________________  
**Browser**: _____________________ Version: _____  
**OS**: _____________________  

### Test Results

| Scenario | Status | Issues | Notes |
|----------|--------|--------|-------|
| 1. Home Page | [ ] Pass / [ ] Fail | [ ] None / [ ] Yes | _____ |
| 2. Category Browse | [ ] Pass / [ ] Fail | [ ] None / [ ] Yes | _____ |
| 3. Product Detail | [ ] Pass / [ ] Fail | [ ] None / [ ] Yes | _____ |
| 4. Attributes | [ ] Pass / [ ] Fail | [ ] None / [ ] Yes | _____ |
| 5. Price Filter | [ ] Pass / [ ] Fail | [ ] None / [ ] Yes | _____ |
| 6. Attribute Filter | [ ] Pass / [ ] Fail | [ ] None / [ ] Yes | _____ |
| 7. Search | [ ] Pass / [ ] Fail | [ ] None / [ ] Yes | _____ |
| 8. Sorting | [ ] Pass / [ ] Fail | [ ] None / [ ] Yes | _____ |
| 9. Pagination | [ ] Pass / [ ] Fail | [ ] None / [ ] Yes | _____ |
| 10. Mobile | [ ] Pass / [ ] Fail | [ ] None / [ ] Yes | _____ |
| 11. Breadcrumb | [ ] Pass / [ ] Fail | [ ] None / [ ] Yes | _____ |
| 12. Manufacturer | [ ] Pass / [ ] Fail | [ ] None / [ ] Yes | _____ |

### Overall Assessment
- [ ] **PASS** - All scenarios completed successfully
- [ ] **FAIL** - Issues found (see issue log below)
- [ ] **CONDITIONAL PASS** - Minor issues, not blocking

### Critical Issues Found
Count: _____ Critical Issues

### Issue Log
[Insert documented issues here]

---

**Workflow Sign-Off**: _______________  
**Date**: _______________  
