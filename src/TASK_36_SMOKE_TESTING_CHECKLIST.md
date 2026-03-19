# Task 36: Smoke Testing of Critical User Workflows - Master Checklist

**Task Type**: Manual Functional Testing  
**Status**: Smoke Testing Documentation & Procedures  
**Last Updated**: Comprehensive Testing Plan

---

## Executive Summary

This document provides a comprehensive checklist for performing manual functional testing (smoke testing) of nopCommerce's critical business workflows. Smoke testing ensures that core functionality has not regressed and that basic user interactions work as expected across all major workflows.

### Testing Focus Areas
1. **Product Catalog** - Browse, filter, search
2. **Shopping Cart** - Add, remove, update quantities
3. **Checkout Process** - Shipping, payment, order review
4. **Customer Account** - Registration, login, profile management
5. **Admin Panel** - Product management, order management, reports
6. **Payment Integration** - Transaction processing

### Test Environment Assumptions
- **Application**: nopCommerce (ASP.NET MVC)
- **Database**: Properly initialized with sample data
- **Browser**: Chrome/Edge/Firefox (latest versions)
- **Viewport Testing**: Desktop (1920x1080) and Mobile (375x812)
- **Test Data**: Valid email addresses, proper quantities, valid payment info (sandbox mode)

---

## 1. PRODUCT CATALOG WORKFLOW

### 1.1 Browse Products and Categories

**Objective**: Verify that customers can navigate the product catalog and view categories.

#### Prerequisite Checklist
- [ ] Application is running and accessible
- [ ] Database contains sample products and categories
- [ ] Home page loads without HTTP 500 errors

#### Test Cases

**TC-Catalog-001: Load Home Page**
- [ ] Navigate to application home page (e.g., http://localhost:port/)
- [ ] Verify page loads within 3 seconds
- [ ] Verify no HTTP 500 errors in browser console
- [ ] Verify featured products display correctly
- [ ] Verify navigation menu is visible and clickable
- **Expected**: Home page displays without errors, contains products/categories

**TC-Catalog-002: Browse Product Categories**
- [ ] From home page, click on "Categories" or main menu
- [ ] Verify categories list loads
- [ ] Click on a category (e.g., "Accessories", "Computers")
- [ ] Verify category page loads with product list
- [ ] Verify category name/description displays
- **Expected**: Category page shows products matching that category

**TC-Catalog-003: Navigate Product Details**
- [ ] Click on a product from category or home page
- [ ] Verify product detail page loads
- [ ] Verify product name, price, description display
- [ ] Verify product images display correctly
- [ ] Verify "Add to Cart" button is visible
- **Expected**: Product detail page displays complete information

**TC-Catalog-004: Back Navigation**
- [ ] From product detail page, use browser back button
- [ ] Verify you return to category page (not home)
- [ ] From category page, use "Continue Shopping" link if available
- [ ] Verify navigation is logical and consistent
- **Expected**: Back navigation works without errors

---

### 1.2 Apply Filters and Attributes

**Objective**: Verify that product filtering by attributes and price works correctly.

#### Test Cases

**TC-Catalog-005: Filter by Price Range**
- [ ] Navigate to category page with multiple products
- [ ] Locate price filter (if available)
- [ ] Select price range (e.g., $10-$50)
- [ ] Verify product list updates to show only items in range
- [ ] Verify price filter state persists on page
- **Expected**: Only products within selected price range display

**TC-Catalog-006: Filter by Product Attributes**
- [ ] Navigate to category with products that have attributes (e.g., Color, Size)
- [ ] Locate attribute filter (if available)
- [ ] Select specific attribute value (e.g., Color: Red)
- [ ] Verify product list updates to show only matching products
- [ ] Select multiple attribute values
- **Expected**: Product list updates based on selected attributes

**TC-Catalog-007: Clear Filters**
- [ ] Apply multiple filters (price, attributes)
- [ ] Locate "Clear filters" button or link
- [ ] Click to clear all filters
- [ ] Verify all products reappear in list
- [ ] **Expected**: All filters removed, full product list displays

**TC-Catalog-008: Filter Persistence**
- [ ] Apply a filter
- [ ] Refresh page
- [ ] Verify filter state is maintained
- [ ] Navigate to another category and back
- [ ] **Expected**: Filters persist appropriately or reset logically

---

### 1.3 Search Functionality

**Objective**: Verify that product search works correctly.

#### Test Cases

**TC-Catalog-009: Basic Product Search**
- [ ] Locate search box (typically in header/navigation)
- [ ] Enter product name (e.g., "Nike", "Laptop", "Monitor")
- [ ] Press Enter or click Search button
- [ ] Verify search results display matching products
- [ ] Verify search query appears in results page
- **Expected**: Search results show relevant products

**TC-Catalog-010: Empty Search**
- [ ] Enter empty text in search box
- [ ] Submit search
- [ ] Verify appropriate message displays (all products or "No results")
- [ ] **Expected**: Graceful handling of empty search

**TC-Catalog-011: No Results Search**
- [ ] Search for non-existent product (e.g., "xyz123abc")
- [ ] Verify "No products found" message displays
- [ ] Verify message is helpful and clear
- [ ] **Expected**: Clear message when no products match

**TC-Catalog-012: Search Filtering**
- [ ] Perform a search that returns results
- [ ] Apply filters to search results
- [ ] Verify filters work on search results
- [ ] Verify filter reduces product count appropriately
- [ ] **Expected**: Filtering works correctly on search results

---

### 1.4 Product Sorting

**Objective**: Verify that product sorting options work correctly.

#### Test Cases

**TC-Catalog-013: Sort by Name**
- [ ] Navigate to category with 3+ products
- [ ] Locate sort dropdown
- [ ] Select "Name: A to Z"
- [ ] Verify products sort alphabetically
- [ ] Select "Name: Z to A"
- [ ] Verify reverse alphabetical sort
- **Expected**: Products display in correct sort order

**TC-Catalog-014: Sort by Price**
- [ ] Select "Price: Low to High"
- [ ] Verify products sort by ascending price
- [ ] Select "Price: High to Low"
- [ ] Verify products sort by descending price
- **Expected**: Price sort order is accurate

**TC-Catalog-015: Sort by Newest/Popularity**
- [ ] Select "Newest" or "Most Popular" if available
- [ ] Verify products display in correct order
- [ ] **Expected**: Sorting maintains data integrity

---

### 1.5 Pagination

**Objective**: Verify pagination on category and search results.

#### Test Cases

**TC-Catalog-016: Browse Multiple Pages**
- [ ] Navigate to category with 10+ products (requires pagination)
- [ ] Verify "Next" button appears
- [ ] Click "Next" to go to page 2
- [ ] Verify different products display
- [ ] Click "Previous" to return to page 1
- [ ] Verify original products reappear
- **Expected**: Pagination navigates correctly through product pages

**TC-Catalog-017: Page Numbers**
- [ ] Verify current page is highlighted
- [ ] Click on page number (if available)
- [ ] Verify page changes to selected number
- [ ] **Expected**: Direct page selection works

---

## 2. SHOPPING CART WORKFLOW

### 2.1 Add Items to Cart

**Objective**: Verify that products can be added to shopping cart.

#### Test Cases

**TC-Cart-001: Add Single Item to Cart**
- [ ] Navigate to product detail page
- [ ] Verify quantity field shows "1" (or default)
- [ ] Click "Add to Cart" button
- [ ] Verify success message appears (e.g., "Product added to cart")
- [ ] Verify cart count increases in header (e.g., "Cart (1)")
- **Expected**: Product successfully added, cart count updates

**TC-Cart-002: Add Item with Custom Quantity**
- [ ] Navigate to product detail page
- [ ] Change quantity to 3
- [ ] Click "Add to Cart"
- [ ] Verify cart count shows 3 items (or reflects total)
- [ ] Verify quantity was respected
- **Expected**: Quantity is correctly applied

**TC-Cart-003: Add Multiple Different Items**
- [ ] Add product A (qty: 1)
- [ ] Add product B (qty: 2)
- [ ] Add product C (qty: 1)
- [ ] Verify cart shows all 3 products
- [ ] Verify total quantity is 4 items
- **Expected**: Multiple different items coexist in cart

**TC-Cart-004: Add Same Item Twice**
- [ ] Add product A (qty: 1)
- [ ] Navigate back and add product A again (qty: 1)
- [ ] Verify quantities combine (qty: 2) or are listed separately based on design
- **Expected**: System handles duplicate item additions appropriately

---

### 2.2 Cart Persistence

**Objective**: Verify that cart contents persist across page refreshes and navigation.

#### Test Cases

**TC-Cart-005: Cart Persists on Page Refresh**
- [ ] Add items to cart (3+ different products)
- [ ] Note cart contents
- [ ] Refresh page (F5 or Ctrl+R)
- [ ] Verify cart still contains all items with same quantities
- **Expected**: Cart contents survive page refresh

**TC-Cart-006: Cart Persists on Navigation**
- [ ] Add items to cart
- [ ] Navigate to category page
- [ ] Navigate to another product
- [ ] Return to cart
- [ ] Verify cart contains all original items
- **Expected**: Cart persists during site navigation

**TC-Cart-007: Cart Persists on Browser Closure (if logged in or cookies enabled)**
- [ ] Add items to cart
- [ ] Close browser tab/window
- [ ] Reopen application in new tab/window
- [ ] Check if cart is preserved (depends on authentication/cookies)
- **Expected**: Cart persists appropriately (behavior depends on configuration)

---

### 2.3 View and Manage Cart

**Objective**: Verify shopping cart page functionality.

#### Test Cases

**TC-Cart-008: View Cart Page**
- [ ] Add items to cart
- [ ] Click cart icon or "View Cart" link
- [ ] Verify cart page loads
- [ ] Verify all items display with:
  - [ ] Product name
  - [ ] Product price
  - [ ] Quantity
  - [ ] Subtotal per item
- [ ] Verify cart total/subtotal displays at bottom
- **Expected**: Cart page shows complete item information

**TC-Cart-009: Update Item Quantity**
- [ ] From cart page, find an item
- [ ] Change quantity in text field (e.g., from 1 to 3)
- [ ] Click "Update" button (or equivalent)
- [ ] Verify:
    - [ ] Item quantity updates
    - [ ] Item subtotal recalculates
    - [ ] Cart total recalculates
- **Expected**: Quantity updates trigger price recalculation

**TC-Cart-010: Remove Item from Cart**
- [ ] From cart page, locate "Remove" button for an item
- [ ] Click to remove
- [ ] Verify:
    - [ ] Item disappears from cart
    - [ ] Cart total updates
    - [ ] Cart count in header decreases
- [ ] **Expected**: Item removed and totals update

**TC-Cart-011: Empty Cart**
- [ ] Add multiple items to cart
- [ ] Remove all items one by one
- [ ] Verify cart is empty
- [ ] Verify empty cart message displays (e.g., "Your cart is empty")
- [ ] Verify "Continue Shopping" link appears
- **Expected**: Empty cart shows appropriate message

**TC-Cart-012: Continue Shopping from Cart**
- [ ] Add items to cart
- [ ] From cart page, click "Continue Shopping" button
- [ ] Verify you navigate back to catalog/products
- [ ] Verify cart items are still preserved
- **Expected**: Navigation works, cart not affected

---

### 2.4 Cart Calculations

**Objective**: Verify that cart totals are calculated correctly.

#### Test Cases

**TC-Cart-013: Subtotal Calculation**
- [ ] Add items with prices: $10, $20, $15
- [ ] Verify subtotal = $45 (or with correct currency)
- [ ] Update quantity of first item to 2
- [ ] Verify subtotal updates to $55
- **Expected**: Subtotal accurately reflects items and quantities

**TC-Cart-014: Discount Application** (if discount codes supported)
- [ ] Add items to cart ($50 subtotal)
- [ ] Apply discount code (e.g., "SAVE10" for 10% off)
- [ ] Verify discount displays
- [ ] Verify subtotal reduces correctly
- [ ] **Expected**: Discounts apply correctly to cart total

---

## 3. CHECKOUT PROCESS WORKFLOW

### 3.1 Initiate Checkout

**Objective**: Verify checkout can be initiated from cart.

#### Test Cases

**TC-Checkout-001: Checkout Button Available**
- [ ] Add items to cart
- [ ] Navigate to cart page
- [ ] Verify "Proceed to Checkout" button is visible and enabled
- [ ] Click button
- [ ] Verify checkout page/process begins
- **Expected**: Checkout initiates successfully

**TC-Checkout-002: Guest vs. Registered Checkout**
- [ ] Start checkout as guest (not logged in)
- [ ] Verify option to login or continue as guest
- [ ] Proceed as guest
- [ ] **Expected**: Guest checkout available

---

### 3.2 Billing and Shipping Address

**Objective**: Verify address collection during checkout.

#### Test Cases

**TC-Checkout-003: Enter Billing Address**
- [ ] Start checkout process
- [ ] Verify billing address form appears with fields:
  - [ ] Name
  - [ ] Email
  - [ ] Phone
  - [ ] Address Line 1
  - [ ] Address Line 2 (optional)
  - [ ] City
  - [ ] State/Province
  - [ ] Postal Code
  - [ ] Country
- [ ] Fill form with valid test data
- [ ] Click "Continue" or "Next"
- **Expected**: Billing address form collects information

**TC-Checkout-004: Shipping Address**
- [ ] Verify shipping address form appears
- [ ] Option to "Use same as billing" exists and works
- [ ] Or enter different shipping address
- [ ] Verify all required fields are present
- [ ] Click "Continue"
- **Expected**: Shipping address captured correctly

**TC-Checkout-005: Address Validation**
- [ ] Try submitting form with missing required fields
- [ ] Verify error message appears for each empty field
- [ ] Fill in required fields
- [ ] Try invalid postal code format
- [ ] Verify validation error appears
- [ ] Enter valid postal code
- [ ] Click continue
- **Expected**: Form validates before proceeding

---

### 3.3 Shipping Method Selection

**Objective**: Verify shipping method selection during checkout.

#### Test Cases

**TC-Checkout-006: Shipping Method Options**
- [ ] After entering address, verify shipping method selection page
- [ ] Verify multiple shipping methods display (e.g., Standard, Express, Overnight)
- [ ] Each method shows:
  - [ ] Name
  - [ ] Description
  - [ ] Estimated delivery time
  - [ ] Cost/Price
- [ ] Select a shipping method
- [ ] Click "Continue"
- **Expected**: Shipping options display and selection works

**TC-Checkout-007: Shipping Cost Updates Cart**
- [ ] Note cart subtotal before selecting shipping
- [ ] Select a shipping method
- [ ] Verify cart total updates to include shipping cost
- [ ] Verify shipping cost displays separately from subtotal
- **Expected**: Shipping cost calculated and added to total

**TC-Checkout-008: Change Shipping Method**
- [ ] Select shipping method A
- [ ] Change to shipping method B (go back or select different)
- [ ] Verify:
    - [ ] Cart total updates to reflect new shipping cost
    - [ ] Correct shipping method is shown as selected
- **Expected**: Changing shipping method updates totals

---

### 3.4 Payment Method Selection

**Objective**: Verify payment method selection.

#### Test Cases

**TC-Checkout-009: Payment Method Options**
- [ ] After shipping selection, verify payment method page
- [ ] Verify available payment methods display (e.g., Credit Card, PayPal)
- [ ] Each method shows description
- [ ] Select a payment method (e.g., Credit Card)
- [ ] Click "Continue"
- **Expected**: Payment method selection works

**TC-Checkout-010: Payment Information Entry**
- [ ] For Credit Card payment, verify form appears with:
  - [ ] Card Number field
  - [ ] Expiration Date fields
  - [ ] CVV/Security Code field
  - [ ] Cardholder Name field
- [ ] Form should NOT pre-fill sensitive data
- [ ] **Expected**: Secure payment form displays

**TC-Checkout-011: Payment Method Change**
- [ ] Select Payment Method A
- [ ] Go back or navigate to change payment method
- [ ] Select Payment Method B
- [ ] Verify form updates to show method B's fields
- **Expected**: Payment method change reflects correctly

---

### 3.5 Order Review

**Objective**: Verify order summary before final confirmation.

#### Test Cases

**TC-Checkout-012: Review Order Summary**
- [ ] After all selections, verify order review page
- [ ] Verify order contains:
  - [ ] Product list with quantities and prices
  - [ ] Subtotal
  - [ ] Shipping method and cost
  - [ ] Tax (if applicable)
  - [ ] Final total
  - [ ] Billing address
  - [ ] Shipping address
  - [ ] Payment method (without sensitive details)
- **Expected**: Complete order information displays

**TC-Checkout-013: Edit Order Details**
- [ ] From review page, verify links to edit:
  - [ ] Cart items
  - [ ] Addresses
  - [ ] Shipping method
  - [ ] Payment method
- [ ] Click to edit items
- [ ] Change quantity
- [ ] Return to review
- [ ] Verify changes reflected in order total
- **Expected**: Editing flows work from review page

---

### 3.6 Complete Purchase (Sandbox/Test Mode)

**Objective**: Verify checkout completion.

#### Test Cases

**TC-Checkout-014: Complete Order with Test Payment**
- [ ] On review page, click "Place Order" or "Complete Order"
- [ ] Verify loading indicator appears
- [ ] For test/sandbox payment:
  - [ ] Use test credit card (e.g., 4111111111111111)
  - [ ] Use any future expiration date
  - [ ] Use any 3-digit CVV
- [ ] Verify order is processed
- [ ] Verify success page displays with:
  - [ ] Confirmation message
  - [ ] Order number
  - [ ] Order details summary
- **Expected**: Order successfully processed

**TC-Checkout-015: Order Confirmation Email** (if configured)
- [ ] After completing order, verify confirmation email sent
- [ ] Check email inbox for order confirmation
- [ ] Verify email contains:
  - [ ] Order number
  - [ ] Order details
  - [ ] Total amount
- **Expected**: Confirmation email received with correct details

**TC-Checkout-016: Account Order History** (if registered customer)
- [ ] Log in to customer account
- [ ] Navigate to "My Orders" or "Order History"
- [ ] Verify completed order appears in list
- [ ] Verify order status is "Completed" or "Pending"
- [ ] Click to view order details
- **Expected**: Order appears in customer account

---

## 4. CUSTOMER ACCOUNT WORKFLOW

### 4.1 Register New Customer Account

**Objective**: Verify new customer account creation.

#### Test Cases

**TC-Account-001: Access Registration Page**
- [ ] Navigate to website
- [ ] Locate "Register" or "Create Account" link (typically header)
- [ ] Click to go to registration page
- [ ] Verify registration form loads
- **Expected**: Registration page accessible

**TC-Account-002: Register with Valid Data**
- [ ] Fill registration form:
  - [ ] First Name: "John"
  - [ ] Last Name: "Doe"
  - [ ] Email: "john.doe.test.36@example.com" (unique email)
  - [ ] Password: "TestPassword123!"
  - [ ] Confirm Password: "TestPassword123!"
  - [ ] Gender/Company/DOB: Fill if required
  - [ ] Accept terms if checkbox required
- [ ] Click "Register" button
- [ ] Verify success message
- [ ] Verify logged in as new customer
- **Expected**: Account created successfully

**TC-Account-003: Registration Form Validation**
- [ ] Try registering with invalid data:
  - [ ] Passwords don't match
  - [ ] Email already exists
  - [ ] Missing required fields
  - [ ] Invalid email format
- [ ] Verify appropriate error message for each
- [ ] **Expected**: Form validates and shows helpful errors

**TC-Account-004: Registration Email** (if confirmation required)
- [ ] After registration, verify confirmation email sent
- [ ] Check email for account confirmation link
- [ ] Click confirmation link
- [ ] Verify account is activated
- **Expected**: Email confirmation process works

---

### 4.2 Customer Login

**Objective**: Verify customer login functionality.

#### Test Cases

**TC-Account-005: Login with Valid Credentials**
- [ ] Navigate to login page (typically from header "Login" link)
- [ ] Enter email: "john.doe.test.36@example.com"
- [ ] Enter password: "TestPassword123!"
- [ ] Click "Login" button
- [ ] Verify redirected to account dashboard or home page
- [ ] Verify customer name appears in header
- **Expected**: Login successful, logged in state confirmed

**TC-Account-006: Login Invalid Credentials**
- [ ] Enter valid email, wrong password
- [ ] Click "Login"
- [ ] Verify error message (e.g., "Invalid login attempt")
- [ ] Verify still on login page
- **Expected**: Appropriate error, not logged in

**TC-Account-007: Login Non-Existent Email**
- [ ] Enter non-existent email
- [ ] Enter any password
- [ ] Click "Login"
- [ ] Verify error message
- **Expected**: Error message, login fails

**TC-Account-008: Logout**
- [ ] While logged in, locate "Logout" or "Sign Out" link
- [ ] Click to logout
- [ ] Verify redirected to home or login page
- [ ] Verify customer name no longer in header
- **Expected**: Logout successful

---

### 4.3 Customer Dashboard/Profile

**Objective**: Verify customer account page functionality.

#### Test Cases

**TC-Account-009: Access Account Dashboard**
- [ ] While logged in, click on customer name or "My Account" link
- [ ] Verify account dashboard/profile page loads
- [ ] Verify displays:
  - [ ] Customer name
  - [ ] Email address
  - [ ] Recent orders (if any)
  - [ ] Account menu with options
- **Expected**: Account dashboard displays correctly

**TC-Account-010: View Account Information**
- [ ] From dashboard, verify section showing:
  - [ ] First Name
  - [ ] Last Name
  - [ ] Email
  - [ ] Phone (if collected)
  - [ ] Company (if collected)
- [ ] **Expected**: Account information visible

**TC-Account-011: Edit Customer Profile**
- [ ] From dashboard, click "Edit Profile" or "Account Information"
- [ ] Modify fields:
  - [ ] Change phone number
  - [ ] Change company name
  - [ ] Change password
- [ ] Save changes
- [ ] Verify success message
- [ ] Refresh page
- [ ] Verify changes persisted
- **Expected**: Profile updates saved and persist

**TC-Account-012: Change Password**
- [ ] From account settings, locate "Change Password" option
- [ ] Enter current password
- [ ] Enter new password: "NewPassword456!"
- [ ] Confirm new password
- [ ] Click "Save"
- [ ] Verify success message
- [ ] Log out
- [ ] Log back in with new password
- [ ] Verify login works with new password
- **Expected**: Password change successful

---

### 4.4 Address Management

**Objective**: Verify customer can manage addresses.

#### Test Cases

**TC-Account-013: View Saved Addresses**
- [ ] From account dashboard, go to "Addresses" section
- [ ] Verify displays list of saved addresses (or empty message)
- [ ] **Expected**: Address list displays

**TC-Account-014: Add New Address**
- [ ] From addresses page, click "Add Address" button
- [ ] Fill address form:
  - [ ] First Name
  - [ ] Last Name
  - [ ] Email
  - [ ] Phone
  - [ ] Address Line 1
  - [ ] City
  - [ ] State/Province
  - [ ] Postal Code
  - [ ] Country
- [ ] Click "Save"
- [ ] Verify success message
- [ ] Verify address appears in list
- **Expected**: Address added and saved

**TC-Account-015: Edit Saved Address**
- [ ] From addresses list, click "Edit" on an address
- [ ] Modify address (e.g., change city)
- [ ] Save changes
- [ ] Verify change persisted in list
- **Expected**: Address update successful

**TC-Account-016: Delete Address**
- [ ] From addresses list, click "Delete" on an address
- [ ] Confirm deletion if prompted
- [ ] Verify address removed from list
- **Expected**: Address deletion works

---

### 4.5 Order History

**Objective**: Verify customer can view order history.

#### Test Cases

**TC-Account-017: View Order History**
- [ ] From account dashboard, go to "My Orders"
- [ ] If customer has orders, verify list displays:
  - [ ] Order number
  - [ ] Order date
  - [ ] Order status
  - [ ] Order total
- [ ] **Expected**: Order list displays correctly

**TC-Account-018: View Order Details**
- [ ] From order list, click on an order
- [ ] Verify order detail page shows:
  - [ ] Order number
  - [ ] Order date
  - [ ] All items purchased
  - [ ] Quantities and prices
  - [ ] Shipping address
  - [ ] Shipping method
  - [ ] Payment method (masked)
  - [ ] Order total
  - [ ] Order status
- [ ] **Expected**: Complete order information available

**TC-Account-019: Reorder**
- [ ] From order detail, verify "Reorder" button if available
- [ ] Click to reorder
- [ ] Verify items added to new cart
- [ ] Proceed through checkout to verify reorder works
- **Expected**: Reorder functionality works

---

## 5. ADMIN PANEL WORKFLOW

### 5.1 Admin Access and Authentication

**Objective**: Verify admin panel access control.

#### Test Cases

**TC-Admin-001: Access Admin Panel**
- [ ] Navigate to admin URL (typically http://localhost:port/admin/)
- [ ] Verify login page appears (if not already logged in as admin)
- [ ] Enter admin credentials
- [ ] Click "Login"
- [ ] Verify logged into admin dashboard
- **Expected**: Admin login works, dashboard accessible

**TC-Admin-002: Admin Dashboard**
- [ ] Verify admin dashboard loads with:
  - [ ] Dashboard menu/navigation
  - [ ] Summary widgets (orders, customers, sales, etc.)
  - [ ] Recent orders list
  - [ ] System information
  - [ ] Quick access links
- [ ] **Expected**: Dashboard displays without errors

**TC-Admin-003: Non-Admin Access Denied**
- [ ] Log out (if possible while testing)
- [ ] Try accessing admin panel with regular customer account
- [ ] Verify access denied or redirect to login
- **Expected**: Admin panel protected from regular customers

---

### 5.2 Product Management

**Objective**: Verify admin can manage products (Create, Read, Update, Delete).

#### Test Cases

**TC-Admin-004: View Product List**
- [ ] From admin menu, go to Catalog > Products
- [ ] Verify product list page loads with:
  - [ ] Search/filter options
  - [ ] Product list with columns:
    - Name
    - SKU
    - Status (Published/Unpublished)
    - Stock quantity
    - Price
  - [ ] Pagination if many products
- [ ] **Expected**: Product list displays all products

**TC-Admin-005: Search Products**
- [ ] From product list, search for a product name (e.g., "Laptop")
- [ ] Verify search results show matching products only
- [ ] Search for non-existent product
- [ ] Verify "No results" message
- **Expected**: Product search works

**TC-Admin-006: Create New Product**
- [ ] Click "Add New Product" button
- [ ] Verify product creation form loads with sections:
  - [ ] General: Name, SKU, Description
  - [ ] Pricing: Price, Cost, Quantity
  - [ ] Inventory: Stock, Backorders allowed
  - [ ] Categories: Select categories
  - [ ] Images: Upload product images
  - [ ] SEO: Meta title, description, URL
- [ ] Fill form with test data:
  - [ ] Name: "Test Product Smoke 36"
  - [ ] SKU: "TEST-SMOKE-36"
  - [ ] Price: $99.99
  - [ ] Description: "Test product for smoke testing"
  - [ ] Stock: 50
  - [ ] Category: Select appropriate category
  - [ ] Publish: Check "Published" checkbox
- [ ] Click "Save" button
- [ ] Verify success message
- [ ] Verify product appears in product list
- **Expected**: New product created successfully

**TC-Admin-007: Edit Product**
- [ ] From product list, click "Edit" on a product
- [ ] Verify product edit form loads with existing data
- [ ] Modify a field (e.g., change price from $99.99 to $79.99)
- [ ] Click "Save"
- [ ] Verify success message
- [ ] Verify change persisted (check product list or reopen)
- **Expected**: Product edit successful

**TC-Admin-008: Delete Product**
- [ ] From product list, locate "Test Product Smoke 36" (just created)
- [ ] Click "Delete" button
- [ ] Confirm deletion if prompted
- [ ] Verify success message
- [ ] Verify product no longer appears in list
- **Expected**: Product deletion successful

---

### 5.3 Order Management

**Objective**: Verify admin can manage orders.

#### Test Cases

**TC-Admin-009: View Orders List**
- [ ] From admin menu, go to Sales > Orders
- [ ] Verify orders list page loads with:
  - [ ] Order list with columns:
    - Order number
    - Customer name
    - Order total
    - Order status
    - Payment status
    - Shipping status
    - Order date
  - [ ] Search/filter options
  - [ ] Pagination
- [ ] **Expected**: Orders list displays

**TC-Admin-010: Search Orders**
- [ ] Search for an order by order number or customer name
- [ ] Verify search results match criteria
- [ ] **Expected**: Order search works

**TC-Admin-011: View Order Details**
- [ ] Click on an order from the list
- [ ] Verify order detail page displays:
  - [ ] Order number and date
  - [ ] Customer information
  - [ ] Items in order
  - [ ] Quantities and prices
  - [ ] Order total
  - [ ] Shipping address
  - [ ] Billing address
  - [ ] Shipping method
  - [ ] Payment method
  - [ ] Current order status
  - [ ] Payment status
  - [ ] Shipping status
  - [ ] Admin actions (e.g., Mark as Shipped, Add Note)
- [ ] **Expected**: Complete order information displays

**TC-Admin-012: Update Order Status**
- [ ] From order detail, locate status dropdown
- [ ] Change order status (e.g., from "Pending" to "Processing")
- [ ] Click "Save" or confirm change
- [ ] Verify status updates
- [ ] **Expected**: Order status update works

**TC-Admin-013: Add Order Note**
- [ ] From order detail, locate notes section
- [ ] Click "Add Note" or type in notes field
- [ ] Enter note: "Smoke test note - Task 36"
- [ ] Click "Save" or "Add"
- [ ] Verify note appears in notes list
- **Expected**: Order notes can be added and saved

---

### 5.4 Report Functionality

**Objective**: Verify admin reports are accessible.

#### Test Cases

**TC-Admin-014: Access Reports**
- [ ] From admin menu, locate "Reports" section
- [ ] Verify reports menu items load
- [ ] Click on "Best Sellers" or "Incomplete Orders" report
- [ ] Verify report page loads
- [ ] Verify report displays data in table/chart format
- **Expected**: Reports accessible and display data

**TC-Admin-015: Report Filters** (if available)
- [ ] From a report page, locate filter options
- [ ] Apply filters (e.g., date range, category)
- [ ] Verify report data updates based on filters
- [ ] **Expected**: Report filtering works

---

### 5.5 Settings and Configuration

**Objective**: Verify admin can access settings.

#### Test Cases

**TC-Admin-016: Access Settings**
- [ ] From admin menu, go to Settings
- [ ] Verify settings categories display:
  - [ ] General Settings
  - [ ] Catalog Settings
  - [ ] Shipping Settings
  - [ ] Payment Settings
  - [ ] etc.
- [ ] Click on "General Settings"
- [ ] Verify settings form loads with fields
- [ ] **Expected**: Settings pages accessible

---

## 6. PAYMENT INTEGRATION WORKFLOW

### 6.1 Payment Plugin Availability

**Objective**: Verify payment plugins are loaded and accessible.

#### Test Cases

**TC-Payment-001: Payment Methods Available During Checkout**
- [ ] Complete checkout to payment method selection step
- [ ] Verify at least one payment method displays (e.g., Credit Card)
- [ ] Verify method has description and icon
- [ ] **Expected**: Payment methods available

**TC-Payment-002: Admin Payment Settings**
- [ ] From admin panel, go to Settings > Payment Methods
- [ ] Verify list of available payment plugins
- [ ] Verify plugins have enable/disable toggle
- [ ] Verify plugin configuration links available
- **Expected**: Payment plugins listed in admin

---

### 6.2 Test Payment Processing (Sandbox Mode)

**Objective**: Verify payment processing completes successfully.

#### Test Cases

**TC-Payment-003: Complete Purchase with Test Card**
- [ ] Add product to cart
- [ ] Proceed to checkout
- [ ] Complete address, shipping, and select payment method
- [ ] On payment page, enter test credit card details:
  - [ ] Card Number: 4111111111111111 (Visa test card)
  - [ ] Expiration: 12/25 (future date)
  - [ ] CVV: 123 (any 3 digits)
  - [ ] Cardholder Name: Test User
- [ ] Click "Place Order"
- [ ] Verify:
  - [ ] Payment processes without errors
  - [ ] Order success page appears
  - [ ] Order number displays
  - [ ] Confirmation message shows
- **Expected**: Test payment completes successfully

**TC-Payment-004: Payment Error Handling**
- [ ] Add product to cart
- [ ] Proceed to checkout with test payment
- [ ] Use invalid test card (e.g., 4000000000000002)
- [ ] Attempt payment
- [ ] Verify:
  - [ ] Payment is declined
  - [ ] Clear error message displays
  - [ ] Customer can retry with different payment info
  - [ ] No partial orders created
- **Expected**: Graceful error handling for failed payments

**TC-Payment-005: Transaction Verification**
- [ ] Complete successful test payment
- [ ] From customer account, view order
- [ ] Verify payment status shows "Paid" or "Processed"
- [ ] If available, verify transaction ID/reference displays
- **Expected**: Payment status correctly recorded

---

## 7. CROSS-CUTTING CONCERNS

### 7.1 Error Handling

**Objective**: Verify application gracefully handles errors.

#### Test Cases

**TC-Error-001: No HTTP 500 Errors**
- [ ] Throughout all test scenarios above, monitor browser console
- [ ] Verify no HTTP 500 errors appear in network tab
- [ ] If errors appear, verify user-friendly message displays
- [ ] Verify back/retry options available
- **Expected**: No unhandled server errors

**TC-Error-002: Database Error Handling**
- [ ] If database becomes temporarily unavailable during testing
- [ ] Verify application displays friendly error message
- [ ] Verify error does not expose technical details
- [ ] Verify user can retry or navigate elsewhere
- **Expected**: Database errors handled gracefully

**TC-Error-003: Network Error Handling**
- [ ] Simulate network delay/timeout (if possible)
- [ ] Verify loading spinner/message appears
- [ ] Verify timeout message if request takes too long
- [ ] Verify no orphaned page state
- **Expected**: Network errors handled appropriately

---

### 7.2 UI/UX Quality

**Objective**: Verify UI renders correctly and is usable.

#### Test Cases

**TC-UI-001: Responsive Design - Desktop**
- [ ] Test all workflows on desktop viewport (1920x1080)
- [ ] Verify:
  - [ ] All buttons are clickable
  - [ ] Forms are properly aligned
  - [ ] Images display at correct size
  - [ ] Text is readable
  - [ ] Navigation menu is accessible
  - [ ] No layout shifts or broken elements
- **Expected**: Desktop experience is polished

**TC-UI-002: Responsive Design - Mobile**
- [ ] Test key workflows on mobile viewport (375x812)
- [ ] Verify:
  - [ ] Layout reflows appropriately
  - [ ] Touch targets are large enough (44px minimum)
  - [ ] Forms are easily fillable on mobile
  - [ ] Navigation is mobile-friendly (hamburger menu)
  - [ ] Images scale appropriately
  - [ ] No horizontal scrolling required
  - [ ] Text is readable without zooming
- [ ] Test workflows:
  - [ ] Browse products
  - [ ] Add to cart
  - [ ] Checkout
- **Expected**: Mobile experience is functional and usable

**TC-UI-003: Styling and Branding**
- [ ] Verify consistent branding throughout:
  - [ ] Logo displays correctly
  - [ ] Color scheme is consistent
  - [ ] Fonts are readable
  - [ ] Spacing/padding is consistent
- [ ] Verify no missing CSS (no unstyled elements)
- [ ] **Expected**: Professional appearance throughout

**TC-UI-004: Navigation Clarity**
- [ ] Verify all navigation is intuitive:
  - [ ] Current page is highlighted in menu
  - [ ] Back buttons work logically
  - [ ] Links lead to expected pages
  - [ ] No broken links (404 errors)
- [ ] **Expected**: Navigation is clear and consistent

---

### 7.3 Performance

**Objective**: Verify application performance is acceptable.

#### Test Cases

**TC-Perf-001: Page Load Time**
- [ ] Test key pages for load time:
  - [ ] Home page: < 3 seconds
  - [ ] Category page: < 2 seconds
  - [ ] Product detail: < 2 seconds
  - [ ] Cart page: < 1 second
  - [ ] Checkout: < 2 seconds
- [ ] Use browser developer tools to measure
- [ ] **Expected**: Pages load within acceptable time

**TC-Perf-002: Search/Filter Performance**
- [ ] Perform search on large product list
- [ ] Verify results display within 2 seconds
- [ ] Apply filters
- [ ] Verify filtered results display within 2 seconds
- [ ] **Expected**: Filter/search is responsive

**TC-Perf-003: No Console Errors**
- [ ] Open browser developer console
- [ ] Perform all test workflows
- [ ] Verify no JavaScript errors (red X icons)
- [ ] Minor warnings are acceptable, but no console errors
- **Expected**: Clean JavaScript execution

---

## 8. ISSUE TRACKING AND DOCUMENTATION

### Issue Template

When issues are encountered, document them in the following format:

```
## Issue #[Number]
**Severity**: [Critical / High / Medium / Low]
**Workflow**: [Which workflow the issue affects]
**Test Case**: [TC-XXXX-###]
**Environment**: [Browser, OS, resolution]

**Description**:
[What is the issue?]

**Steps to Reproduce**:
1. [Step 1]
2. [Step 2]
3. [Step 3]

**Expected Result**:
[What should happen]

**Actual Result**:
[What actually happened]

**Evidence**:
[Screenshot, error message, network trace, etc.]

**Root Cause Analysis** (if applicable):
[What is causing the issue?]

**Suggested Fix**:
[How to fix the issue]

**Status**:
[ ] Open
[ ] In Progress
[ ] Fixed
[ ] Won't Fix
[ ] Blocked by Issue #[X]
```

---

## 9. EXECUTION GUIDELINES

### Prerequisites
1. ✅ Application is built and running
2. ✅ Database is initialized with sample data
3. ✅ All plugins are loaded (especially payment plugins)
4. ✅ HTTPS is properly configured (SSL certificate)
5. ✅ Email sending is configured (for confirmation emails)

### Test Execution Order
1. **Product Catalog** (foundational - no cart modification)
2. **Shopping Cart** (builds on catalog, uses product data)
3. **Checkout Process** (requires items in cart)
4. **Customer Account** (register new customer for checkout)
5. **Payment Integration** (final step of checkout)
6. **Admin Panel** (optional, doesn't affect customer data)

### Parallel Testing
- Workflows 1, 5, and 6 can be run in parallel with different testers
- Workflows 2-4 should be sequential as they build on each other

### Test Data Requirements
- **Products**: Minimum 10 products across 2+ categories
- **Categories**: Minimum 2 categories with products
- **Test Customer**: Create dedicated test customer account
- **Payment Gateway**: Sandbox credentials configured

### Success Criteria - Summary
✅ All test cases in checklist PASS  
✅ No HTTP 500 errors encountered  
✅ All workflows complete end-to-end  
✅ Data persists correctly (cart, orders, accounts)  
✅ UI renders correctly on desktop and mobile  
✅ No unhandled exceptions in logs  
✅ Performance meets expectations  

---

## 10. SIGN-OFF

### Testing Completion Record

| Workflow | Tester Name | Date | Status | Issues Found |
|----------|-------------|------|--------|--------------|
| Product Catalog | [Name] | [Date] | [ ] Pass / [ ] Fail | [Count] |
| Shopping Cart | [Name] | [Date] | [ ] Pass / [ ] Fail | [Count] |
| Checkout Process | [Name] | [Date] | [ ] Pass / [ ] Fail | [Count] |
| Customer Account | [Name] | [Date] | [ ] Pass / [ ] Fail | [Count] |
| Admin Panel | [Name] | [Date] | [ ] Pass / [ ] Fail | [Count] |
| Payment Integration | [Name] | [Date] | [ ] Pass / [ ] Fail | [Count] |

### Overall Test Result
- [ ] **All Workflows PASS** - Ready for deployment
- [ ] **Issues Found** - See Issue Log below

### Issue Log
[Document any issues found in checklist format above]

---

**Document Version**: 1.0  
**Last Updated**: Task 36 Smoke Testing Phase  
**Prepared By**: Software Testing Team  
**Status**: READY FOR TESTING EXECUTION
