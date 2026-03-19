# Task 36: Admin Panel Workflow - Detailed Test Scenarios

**Workflow**: Admin Panel (Products, Orders, Settings)  
**Test Phase**: Smoke Testing - Critical User Workflows  
**Target Component**: Admin Controllers (ProductController, OrderController, etc.)  
**Priority**: HIGH

---

## Workflow Overview

The Admin Panel allows administrators to:
1. Access admin dashboard
2. Manage products (CRUD operations)
3. Manage categories and manufacturers
4. View and manage orders
5. View customer information
6. Access reports and analytics
7. Manage settings and configuration

---

## Test Environment Setup

### Prerequisites
- Admin user account configured
- Admin panel accessible
- Sufficient permissions for all operations
- Sample product data exists

### Test Data
```
Admin Account:
Email: admin@example.com
Password: AdminPass123!

Test Product for Creation:
Name: Test Product Smoke 36
SKU: SMOKE-36-001
Price: $99.99
Cost: $50.00
Stock: 100
Description: Test product for smoke testing
Category: [Select appropriate]
```

---

## Detailed Test Scenarios

### Scenario 1: Admin Login

**Objective**: Verify admin can login to admin panel.

#### Steps
1. Navigate to admin URL (typically /admin/)
2. Verify login form appears
3. Enter admin credentials:
   - Email: admin@example.com
   - Password: AdminPass123!
4. Click "Login"
5. Verify redirect to admin dashboard
6. Observe dashboard load

#### Expected Outcomes
- [ ] Admin login page accessible
- [ ] Valid credentials accepted
- [ ] Dashboard loads successfully
- [ ] No HTTP 500 errors

#### Success Criteria
✅ Admin login successful

---

### Scenario 2: Admin Dashboard

**Objective**: Verify admin dashboard displays correctly.

#### Steps
1. After admin login, verify dashboard page
2. Observe dashboard sections:
   - [ ] Total sales/revenue widget
   - [ ] Total orders widget
   - [ ] Total customers widget
   - [ ] Recent orders list
   - [ ] Sales chart/graph
   - [ ] Admin menu/navigation
3. Click on different menu items
4. Verify pages load without errors

#### Expected Outcomes
- [ ] Dashboard loads quickly
- [ ] All widgets display data
- [ ] Charts/graphs render
- [ ] Navigation menu accessible
- [ ] No errors or missing sections

#### Success Criteria
✅ Dashboard displays correctly

---

### Scenario 3: Product List

**Objective**: Verify admin can view product list.

#### Steps
1. From admin menu, go to Catalog > Products
2. Verify product list page loads
3. Observe table with columns:
   - [ ] Name
   - [ ] SKU
   - [ ] Stock Quantity
   - [ ] Price
   - [ ] Status (Published/Unpublished)
   - [ ] Edit/Delete buttons
4. Verify products display correctly
5. Check pagination if many products

#### Expected Outcomes
- [ ] Product list loads
- [ ] All products displayed
- [ ] Table properly formatted
- [ ] Action buttons available
- [ ] No errors

#### Success Criteria
✅ Product list functional

---

### Scenario 4: Search Products

**Objective**: Verify product search in admin.

#### Steps
1. From product list, locate search field
2. Search for product: "Laptop"
3. Verify search results show matching products only
4. Search for non-existent product
5. Verify "No results" message
6. Clear search (empty results)
7. Verify full product list returns

#### Expected Outcomes
- [ ] Search field functional
- [ ] Results filter correctly
- [ ] No results handled gracefully
- [ ] Can clear search
- [ ] Performance acceptable

#### Success Criteria
✅ Product search works correctly

---

### Scenario 5: Create Product

**Objective**: Verify admin can create new products.

#### Steps
1. From product list, click "Add Product" button
2. Verify product form loads with sections:
   - General (name, description, SKU)
   - Pricing (price, cost)
   - Stock (quantity, backorders)
   - Images (upload)
   - Categories
   - SEO
3. Fill form with test data:
   - Name: "Test Product Smoke 36"
   - Description: "Test product"
   - SKU: "SMOKE-36-001"
   - Price: $99.99
   - Cost: $50.00
   - Stock: 100
4. Click "Save Product"
5. Verify success message
6. Search for product to confirm creation

#### Expected Outcomes
- [ ] Product form loads
- [ ] All fields accessible
- [ ] Product saves successfully
- [ ] Confirmation message
- [ ] Product appears in list
- [ ] Data saved correctly

#### Success Criteria
✅ Product creation successful

---

### Scenario 6: Edit Product

**Objective**: Verify admin can edit existing products.

#### Steps
1. From product list, find "Test Product Smoke 36"
2. Click "Edit" button
3. Verify product form loads with current data
4. Modify a field:
   - Change price from $99.99 to $79.99
   - Change stock from 100 to 50
5. Click "Save Product"
6. Verify success message
7. Verify changes persisted (reopen product or check list)

#### Expected Outcomes
- [ ] Edit form loads with current data
- [ ] Modifications accepted
- [ ] Save completes successfully
- [ ] Changes persisted
- [ ] No errors

#### Success Criteria
✅ Product editing works correctly

---

### Scenario 7: Delete Product

**Objective**: Verify admin can delete products.

#### Steps
1. From product list, find "Test Product Smoke 36"
2. Click "Delete" button
3. Verify confirmation dialog appears
4. Click "Yes" or "Confirm" to delete
5. Verify success message
6. Verify product no longer in list
7. Search for product to confirm deletion

#### Expected Outcomes
- [ ] Delete option available
- [ ] Confirmation before deletion
- [ ] Product removed successfully
- [ ] Success message displays
- [ ] Product no longer searchable
- [ ] No errors

#### Success Criteria
✅ Product deletion works correctly

---

### Scenario 8: Product Categories

**Objective**: Verify admin can manage categories.

#### Steps
1. From admin menu, go to Catalog > Categories
2. Verify categories list displays
3. Click on a category to edit
4. Modify category name
5. Save changes
6. Verify change persisted
7. Go back and verify change in list

#### Expected Outcomes
- [ ] Categories list accessible
- [ ] Can edit categories
- [ ] Changes save correctly
- [ ] Changes visible after save

#### Success Criteria
✅ Category management works

---

### Scenario 9: Orders List

**Objective**: Verify admin can view orders.

#### Steps
1. From admin menu, go to Sales > Orders
2. Verify orders list loads with:
   - [ ] Order numbers
   - [ ] Customer names
   - [ ] Order totals
   - [ ] Order status
   - [ ] Payment status
   - [ ] Order dates
3. Click on an order to view details
4. Verify order detail page complete
5. Verify all order info displays correctly

#### Expected Outcomes
- [ ] Orders list loads
- [ ] All orders display
- [ ] Order detail page complete
- [ ] No missing information
- [ ] No errors

#### Success Criteria
✅ Orders list and details functional

---

### Scenario 10: Order Status Update

**Objective**: Verify admin can update order status.

#### Steps
1. From orders list, click on an order
2. Locate order status field
3. Change status (e.g., from "Pending" to "Processing")
4. Save changes
5. Verify status updated in database
6. Verify customer notification (if configured)

#### Expected Outcomes
- [ ] Status dropdown functional
- [ ] Status updates successfully
- [ ] Changes persist
- [ ] Appropriate notifications sent (if configured)
- [ ] No errors

#### Success Criteria
✅ Order status updates work

---

### Scenario 11: Add Order Note

**Objective**: Verify admin can add notes to orders.

#### Steps
1. From order detail, locate notes section
2. Click "Add Note" or type in notes field
3. Enter note: "Order verified and ready to ship - Task 36"
4. Click "Add" or "Save"
5. Verify note appears in notes list
6. Reload page
7. Verify note persists

#### Expected Outcomes
- [ ] Notes field accessible
- [ ] Notes save successfully
- [ ] Notes display correctly
- [ ] Notes persist after reload
- [ ] Multiple notes can be added

#### Success Criteria
✅ Order notes functional

---

### Scenario 12: Customer List

**Objective**: Verify admin can view customers.

#### Steps
1. From admin menu, go to Customers > Customers
2. Verify customer list loads
3. Observe columns:
   - [ ] Customer name
   - [ ] Email
   - [ ] Customer group
   - [ ] Last activity
   - [ ] Orders count
4. Search for customer
5. Click on customer to view details

#### Expected Outcomes
- [ ] Customer list accessible
- [ ] All customers display
- [ ] Search functionality works
- [ ] Customer detail page complete
- [ ] No errors

#### Success Criteria
✅ Customer list functional

---

### Scenario 13: Reports

**Objective**: Verify admin reports are accessible.

#### Steps
1. From admin menu, go to Reports
2. Verify report categories:
   - [ ] Best Sellers
   - [ ] Sales
   - [ ] Customers
3. Click on a report (e.g., Best Sellers)
4. Verify report loads with data
5. Observe report format (table, chart, etc.)
6. If filters available, apply filters
7. Verify report data updates

#### Expected Outcomes
- [ ] Reports menu accessible
- [ ] Reports load successfully
- [ ] Reports display data
- [ ] Filters functional (if available)
- [ ] Report formatting professional
- [ ] No errors

#### Success Criteria
✅ Reports accessible and functional

---

### Scenario 14: System Settings

**Objective**: Verify admin can access and modify settings.

#### Steps
1. From admin menu, go to Settings
2. Locate General Settings
3. Verify settings form displays
4. Observe various setting categories:
   - [ ] Store name
   - [ ] Store description
   - [ ] Admin email
   - [ ] Contact email
   - [ ] Currency
   - [ ] Tax settings
5. Modify a setting (e.g., store name)
6. Save changes
7. Verify change persisted

#### Expected Outcomes
- [ ] Settings page accessible
- [ ] All settings display
- [ ] Settings save correctly
- [ ] Changes persist
- [ ] No errors
- [ ] Settings validated if applicable

#### Success Criteria
✅ Settings management works

---

### Scenario 15: Payment Settings

**Objective**: Verify payment plugin configuration accessible.

#### Steps
1. From admin menu, go to Settings > Payment Methods
2. Verify payment methods list displays
3. Observe:
   - [ ] Credit Card payment
   - [ ] PayPal (if configured)
   - [ ] Other methods (if available)
4. Click on payment method to configure
5. Verify configuration page loads
6. Check for enable/disable option
7. Verify test credentials fields (if applicable)

#### Expected Outcomes
- [ ] Payment methods list visible
- [ ] Configuration pages accessible
- [ ] Enable/disable toggle available
- [ ] Settings form functional
- [ ] No errors

#### Success Criteria
✅ Payment settings accessible

---

### Scenario 16: Activity Log

**Objective**: Verify admin activity logging.

#### Steps
1. From admin menu, go to System > Activity Log
2. Verify activity log displays with:
   - [ ] Timestamp
   - [ ] Admin user
   - [ ] Action description
   - [ ] Details
3. Search activity log
4. Filter by user or action type
5. Verify recent actions match what was tested

#### Expected Outcomes
- [ ] Activity log accessible
- [ ] Actions logged correctly
- [ ] Timestamps accurate
- [ ] Search/filter functional
- [ ] No missing entries

#### Success Criteria
✅ Activity logging functional

---

### Scenario 17: Admin on Mobile

**Objective**: Verify admin panel functions on mobile (if needed).

#### Steps
1. Activate mobile viewport (375x812)
2. Navigate to admin login
3. Login on mobile
4. Verify dashboard displays
5. Test navigation menu on mobile
6. Access product list
7. Verify tables/forms mobile-responsive
8. Test product edit on mobile

#### Expected Outcomes
- [ ] Admin login works on mobile
- [ ] Dashboard mobile-responsive
- [ ] Navigation accessible
- [ ] Forms usable on mobile
- [ ] Touch targets >= 44px
- [ ] No horizontal scrolling
- [ ] Tables responsive

#### Success Criteria
✅ Admin functionality works on mobile (if required)

---

## Test Execution Summary

**Tester Name**: _____________________  
**Test Date**: _____________________  

| Scenario | Status | Issues | Notes |
|----------|--------|--------|-------|
| 1. Admin Login | [ ] Pass / [ ] Fail | [ ] None / [ ] Yes | |
| 2. Dashboard | [ ] Pass / [ ] Fail | [ ] None / [ ] Yes | |
| 3. Product List | [ ] Pass / [ ] Fail | [ ] None / [ ] Yes | |
| 4. Search Products | [ ] Pass / [ ] Fail | [ ] None / [ ] Yes | |
| 5. Create Product | [ ] Pass / [ ] Fail | [ ] None / [ ] Yes | |
| 6. Edit Product | [ ] Pass / [ ] Fail | [ ] None / [ ] Yes | |
| 7. Delete Product | [ ] Pass / [ ] Fail | [ ] None / [ ] Yes | |
| 8. Categories | [ ] Pass / [ ] Fail | [ ] None / [ ] Yes | |
| 9. Orders List | [ ] Pass / [ ] Fail | [ ] None / [ ] Yes | |
| 10. Update Status | [ ] Pass / [ ] Fail | [ ] None / [ ] Yes | |
| 11. Add Notes | [ ] Pass / [ ] Fail | [ ] None / [ ] Yes | |
| 12. Customers | [ ] Pass / [ ] Fail | [ ] None / [ ] Yes | |
| 13. Reports | [ ] Pass / [ ] Fail | [ ] None / [ ] Yes | |
| 14. Settings | [ ] Pass / [ ] Fail | [ ] None / [ ] Yes | |
| 15. Payment Settings | [ ] Pass / [ ] Fail | [ ] None / [ ] Yes | |
| 16. Activity Log | [ ] Pass / [ ] Fail | [ ] None / [ ] Yes | |
| 17. Mobile Admin | [ ] Pass / [ ] Fail | [ ] None / [ ] Yes | |

### Overall Assessment
- [ ] **PASS** - All scenarios passed
- [ ] **FAIL** - Issues found
- [ ] **CONDITIONAL PASS** - Minor issues

---

**Workflow Sign-Off**: _______________  
**Date**: _______________  
