# Entity Framework 6 Database Operations Validation Testing Guide

## Overview

This comprehensive guide documents the complete validation test suite for Entity Framework 6 (EF6) data access operations in the nopCommerce .NET 8 migration. The test suite verifies that all EF6 functionality works correctly after migration, including CRUD operations, complex queries, relationship loading, and connection management.

## Test Files Overview

### 1. EF6DatabaseOperationsTests.cs

**Location**: `src/Tests/Nop.Data.Tests/EF6DatabaseOperationsTests.cs`

**Purpose**: Comprehensive test suite covering core EF6 functionality

**Test Coverage**:
- Database initialization and schema generation
- CRUD operations (Create, Read, Update, Delete)
- Query operations (filtering, sorting, pagination)
- Relationship loading (lazy and eager)
- DbContext lifecycle and disposal

**Total Test Methods**: 45+

### 2. EF6AdvancedOperationsTests.cs

**Location**: `src/Tests/Nop.Data.Tests/EF6AdvancedOperationsTests.cs`

**Purpose**: Advanced EF6 scenarios and optimization patterns

**Test Coverage**:
- Complex LINQ queries (GROUP BY, DISTINCT, ANY, JOIN)
- Entity state tracking
- Projection and SELECT operations
- SQL command execution
- Connection pooling and performance
- N+1 query prevention patterns
- Configuration management

**Total Test Methods**: 20+

## Database Initialization Tests

### Test: Can_initialize_database

**Purpose**: Verify database initialization completes without errors

**Verification Steps**:
1. Create NopObjectContext with test connection string
2. Call Database.Initialize(true)
3. Verify database exists

**Expected Result**: Database should exist and be accessible

**Related Initializer**: `CreateTablesIfNotExist<TContext>`

### Test: Can_create_database_script

**Purpose**: Verify database schema script can be generated

**Verification Steps**:
1. Create NopObjectContext
2. Call CreateDatabaseScript()
3. Verify script contains CREATE TABLE statements

**Expected Result**: SQL script should contain all table definitions

**Related Method**: `NopObjectContext.CreateDatabaseScript()`

### Test: Can_read_connection_string

**Purpose**: Verify connection string is properly read and configured

**Verification Steps**:
1. Create context with connection string
2. Access Database.Connection
3. Verify connection string is not empty

**Expected Result**: Connection should be established without errors

## CRUD Operations Tests

### CREATE Operations

#### Test: Can_create_product

**Entities**: Product

**Operations**:
```csharp
var product = new Product { Name = "Test Product" };
context.Set<Product>().Add(product);
context.SaveChanges();
```

**Verification**:
- Product ID is assigned after SaveChanges
- Product can be retrieved by ID
- All properties are persisted correctly

**Entity Relationships**: None (root entity)

#### Test: Can_create_customer

**Entities**: Customer

**Operations**:
```csharp
var customer = new Customer { Email = "test@example.com" };
context.Set<Customer>().Add(customer);
context.SaveChanges();
```

**Verification**:
- Customer ID is assigned
- Customer attributes are persisted
- Multiple customers can be created

**Entity Relationships**: None (root entity)

#### Test: Can_create_order

**Entities**: Order, Customer

**Operations**:
```csharp
var customer = new Customer();
var order = new Order { Customer = customer };
context.Set<Order>().Add(order);
context.SaveChanges();
```

**Verification**:
- Order is created with customer reference
- Foreign key constraint is respected
- Order can be retrieved with customer data

**Entity Relationships**: Order.Customer (reference)

#### Test: Can_create_multiple_products

**Purpose**: Verify bulk INSERT operations

**Operations**:
```csharp
var products = new List<Product> { /* ... */ };
context.Set<Product>().AddRange(products);
context.SaveChanges();
```

**Verification**:
- Multiple records inserted in single SaveChanges call
- All records have unique IDs
- All records are persisted

**Performance Note**: Batch operations are more efficient than individual inserts

### READ Operations

#### Test: Can_read_product_by_id

**Purpose**: Verify entity retrieval by primary key

**Operations**:
```csharp
var product = context.Set<Product>().Find(productId);
```

**Verification**:
- Find() method works correctly
- Returned entity matches saved entity
- Null returned for non-existent IDs

**Method Comparison**:
```csharp
// Find() - Uses identity map, efficient for ID lookups
var byId = context.Set<Product>().Find(1);

// FirstOrDefault with Where - Full LINQ query
var byWhere = context.Set<Product>().FirstOrDefault(p => p.Id == 1);
```

#### Test: Can_read_all_products

**Purpose**: Verify querying all records from a table

**Operations**:
```csharp
var allProducts = context.Set<Product>().ToList();
```

**Verification**:
- All products are returned
- List is not null
- Count is accurate

**Warning**: Use with caution on large tables. Implement pagination.

#### Test: Can_count_products

**Purpose**: Verify COUNT aggregation

**Operations**:
```csharp
int count = context.Set<Product>().Count();
```

**Verification**:
- Count is accurate
- Count is greater than 0 for non-empty tables

**Optimization**: Count() executes as SQL COUNT(*), not loading entities

### UPDATE Operations

#### Test: Can_update_product

**Purpose**: Verify single property modification

**Operations**:
```csharp
var product = context.Set<Product>().Find(id);
product.Name = "New Name";
context.SaveChanges();
```

**Verification**:
- Changes are persisted to database
- Entity state changes to Modified
- Database reflects updated values

**Entity Lifecycle**:
1. Entity is Unchanged after read
2. Entity becomes Modified after property change
3. Entity becomes Unchanged after SaveChanges()

#### Test: Can_update_product_multiple_properties

**Purpose**: Verify multiple property modifications in single update

**Operations**:
```csharp
product.Name = "New Name";
product.Price = 99.99M;
product.Description = "New Description";
context.SaveChanges();
```

**Verification**:
- All properties are updated
- Single UPDATE statement generated (no separate calls)
- All changes persist together

**Transaction Behavior**: Multiple property changes in single SaveChanges() are atomic

#### Test: Can_bulk_update_products

**Purpose**: Verify updating multiple records

**Operations**:
```csharp
var products = context.Set<Product>()
    .Where(p => p.Name.StartsWith("Filter"))
    .ToList();
foreach (var p in products) { p.Published = true; }
context.SaveChanges();
```

**Verification**:
- All matching records are updated
- Single SaveChanges() call persists all changes
- Database reflects all updates

**Warning**: This pattern loads entities in memory. For large datasets, use raw SQL UPDATE.

### DELETE Operations

#### Test: Can_delete_product

**Purpose**: Verify single record deletion

**Operations**:
```csharp
var product = context.Set<Product>().Find(id);
context.Set<Product>().Remove(product);
context.SaveChanges();
```

**Verification**:
- Record is deleted from database
- Find() returns null for deleted ID
- Foreign keys are respected (cascade rules)

**Entity State**: Entity becomes Deleted before SaveChanges()

#### Test: Can_delete_customer

**Purpose**: Verify deletion with potential referential integrity

**Operations**:
```csharp
var customer = context.Set<Customer>().Find(id);
context.Set<Customer>().Remove(customer);
context.SaveChanges();
```

**Verification**:
- Customer is deleted
- Related records handled per cascade configuration
- No referential integrity violations

**Cascade Rules**: Check entity mapping for ON DELETE behavior

#### Test: Can_bulk_delete_products

**Purpose**: Verify deleting multiple records

**Operations**:
```csharp
var products = context.Set<Product>()
    .Where(p => p.Name.StartsWith("Delete"))
    .ToList();
foreach (var p in products) { context.Set<Product>().Remove(p); }
context.SaveChanges();
```

**Verification**:
- All matching records deleted
- No records remain with deleted names
- Single transaction commits all deletions

**Performance**: For large bulk deletes, consider raw SQL DELETE

## Query Functionality Tests

### Filtering Operations

#### Test: Can_filter_products_by_name

**LINQ Operation**:
```csharp
context.Set<Product>()
    .Where(p => p.Name == "Test")
    .FirstOrDefault();
```

**SQL Generated**:
```sql
SELECT TOP 1 * FROM Product WHERE Name = @name
```

**Verification**:
- WHERE clause is applied
- Only matching records returned
- Null returned if no match

#### Test: Can_filter_products_by_multiple_conditions

**LINQ Operation**:
```csharp
context.Set<Product>()
    .Where(p => p.Published && !p.Deleted && p.Name.Contains("Test"))
    .ToList();
```

**SQL Generated**:
```sql
SELECT * FROM Product 
WHERE Published = 1 AND Deleted = 0 AND Name LIKE N'%Test%'
```

**Verification**:
- All conditions combined with AND
- Boolean properties work correctly
- String methods translate to SQL

#### Test: Can_filter_products_by_name_contains

**LINQ Operation**:
```csharp
context.Set<Product>()
    .Where(p => p.Name.Contains("Filter"))
    .ToList();
```

**SQL Generated**:
```sql
SELECT * FROM Product WHERE Name LIKE N'%Filter%'
```

**Verification**:
- Contains() translates to LIKE
- Case-sensitivity depends on collation
- Returns all partial matches

#### Test: Can_filter_products_by_price_range

**LINQ Operation**:
```csharp
context.Set<Product>()
    .Where(p => p.Price >= 20M && p.Price <= 50M)
    .ToList();
```

**SQL Generated**:
```sql
SELECT * FROM Product WHERE Price >= 20.0 AND Price <= 50.0
```

**Verification**:
- Range comparison works correctly
- Boundary values included
- Decimal precision maintained

### Sorting Operations

#### Test: Can_sort_products_ascending

**LINQ Operation**:
```csharp
context.Set<Product>()
    .OrderBy(p => p.Name)
    .ToList();
```

**SQL Generated**:
```sql
SELECT * FROM Product ORDER BY Name ASC
```

**Verification**:
- Results sorted alphabetically A-Z
- NULL values sorted first (SQL default)
- Order is stable

#### Test: Can_sort_products_descending

**LINQ Operation**:
```csharp
context.Set<Product>()
    .OrderByDescending(p => p.Name)
    .ToList();
```

**SQL Generated**:
```sql
SELECT * FROM Product ORDER BY Name DESC
```

**Verification**:
- Results sorted reverse Z-A
- NULL values sorted last (SQL default)
- Order is stable

#### Test: Can_sort_products_by_multiple_fields

**LINQ Operation**:
```csharp
context.Set<Product>()
    .OrderBy(p => p.Price)
    .ThenBy(p => p.Name)
    .ToList();
```

**SQL Generated**:
```sql
SELECT * FROM Product ORDER BY Price ASC, Name ASC
```

**Verification**:
- Primary sort by Price
- Secondary sort by Name
- Results correctly ordered by both fields

### Pagination Operations

#### Test: Can_paginate_products_with_skip_take

**LINQ Operation**:
```csharp
int pageSize = 10;
int pageNumber = 2;
context.Set<Product>()
    .OrderBy(p => p.Id)
    .Skip((pageNumber - 1) * pageSize)
    .Take(pageSize)
    .ToList();
```

**SQL Generated**:
```sql
SELECT * FROM Product 
ORDER BY Id
OFFSET 10 ROWS FETCH NEXT 10 ROWS ONLY
```

**Verification**:
- SKIP skips correct number of rows
- TAKE limits to page size
- Different pages have non-overlapping results

**Pagination Formula**:
```csharp
int skip = (pageNumber - 1) * pageSize;
```

#### Test: Can_take_first_n_products

**LINQ Operation**:
```csharp
context.Set<Product>()
    .OrderBy(p => p.Id)
    .Take(10)
    .ToList();
```

**SQL Generated**:
```sql
SELECT TOP 10 * FROM Product ORDER BY Id
```

**Verification**:
- Returns first N records
- ORDER BY is applied before TAKE
- Efficient for small result sets

#### Test: Can_get_pagination_info

**Complete Pagination Pattern**:
```csharp
int pageSize = 10;
int pageNumber = 1;

// Get total count
int totalCount = context.Set<Product>()
    .Count();

// Get page data
var pageData = context.Set<Product>()
    .OrderBy(p => p.Id)
    .Skip((pageNumber - 1) * pageSize)
    .Take(pageSize)
    .ToList();

// Calculate pagination info
int totalPages = (int)Math.Ceiling((double)totalCount / pageSize);
bool hasNextPage = pageNumber < totalPages;
bool hasPreviousPage = pageNumber > 1;
```

**Verification**:
- Total count is accurate
- Page data has correct size
- Page calculations are correct

**Performance Note**: Count() is executed as separate query to avoid SKIP/TAKE in count

## Relationship Loading Tests

### Lazy Loading

#### Test: Can_lazy_load_order_customer

**Prerequisites**:
- ProxyCreationEnabled = true
- Navigation property is virtual
- Entity is still attached to context

**Operations**:
```csharp
context.ProxyCreationEnabled = true;
var order = context.Set<Order>().Find(id);
var customer = order.Customer; // Loads on access
```

**Verification**:
- Customer is loaded when accessed
- Additional SQL query executed for relationship
- Full customer data available

**Configuration**:
```csharp
public virtual Customer Customer { get; set; } // Must be virtual
```

**Warning**: Lazy loading can cause N+1 query problems in loops

#### Test: Can_access_navigation_properties_with_proxies

**Purpose**: Verify navigation properties work with proxy entities

**Operations**:
```csharp
context.ProxyCreationEnabled = true;
var customer = context.Set<Customer>().Find(id);
var roles = customer.CustomerRoles; // Navigation property
```

**Verification**:
- Navigation property is accessible
- Collection is not null
- Related entities are available

**Entity Configuration**:
```csharp
public virtual ICollection<CustomerRole> CustomerRoles { get; set; }
```

### Eager Loading

#### Test: Can_eager_load_order_items

**Purpose**: Verify Include() loads related data immediately

**Operations**:
```csharp
var order = context.Set<Order>()
    .Include(o => o.OrderItems)
    .FirstOrDefault(o => o.Id == orderId);
```

**Verification**:
- Order items are loaded with single query
- No additional queries needed
- All items available in OrderItems collection

**SQL Generated**:
```sql
-- Single JOIN query
SELECT o.*, oi.* FROM Order o
LEFT JOIN OrderItem oi ON o.Id = oi.OrderId
WHERE o.Id = @orderId
```

**Advantages**: No N+1 problem, better performance

#### Test: Can_eager_load_nested_relationships

**Purpose**: Verify Include() works with nested relationships

**Operations**:
```csharp
var order = context.Set<Order>()
    .Include(o => o.Customer)
    .FirstOrDefault(o => o.Id == orderId);
```

**Verification**:
- Order is loaded
- Related Customer is loaded
- Customer properties are accessible

**Multi-level Include** (if supported):
```csharp
var order = context.Set<Order>()
    .Include(o => o.Customer)
    .Include(o => o.OrderItems)
    .FirstOrDefault();
```

#### Test: Can_eager_load_with_no_tracking

**Purpose**: Verify Include() works with AsNoTracking()

**Operations**:
```csharp
var order = context.Set<Order>()
    .AsNoTracking()
    .Include(o => o.Customer)
    .FirstOrDefault();
```

**Verification**:
- Data is eagerly loaded
- Entity is not tracked in context
- Read-only queries are efficient

**Use Case**: Read-only reports and queries

**Performance**: Lower memory usage, faster queries

## DbContext Lifecycle and Disposal Tests

### Test: Can_dispose_context

**Purpose**: Verify DbContext can be properly disposed

**Operations**:
```csharp
NopObjectContext ctx = new NopObjectContext("connection");
try
{
    // Use context
}
finally
{
    ctx?.Dispose();
}
```

**Verification**:
- No exception thrown
- Resources are released
- No connection leaks

**Resource Cleanup**:
- Database connections closed
- Entity tracking cleared
- Memory released

### Test: Can_use_using_statement_for_context

**Purpose**: Verify using statement properly disposes context

**Best Practice**:
```csharp
using (var ctx = new NopObjectContext("connection"))
{
    // Use context
} // Disposed automatically
```

**Verification**:
- Using block ensures disposal
- Data persists after disposal
- New context can read changes

**Advantages**: Automatic resource cleanup, exception safe

### Test: Can_use_multiple_contexts_sequentially

**Purpose**: Verify multiple contexts can be used in sequence

**Pattern**:
```csharp
// Context 1: Create
using (var ctx1 = new NopObjectContext("connection"))
{
    var entity = new Product();
    ctx1.Set<Product>().Add(entity);
    ctx1.SaveChanges();
}

// Context 2: Read
using (var ctx2 = new NopObjectContext("connection"))
{
    var entity = ctx2.Set<Product>().FirstOrDefault();
}
```

**Verification**:
- Changes from first context visible in second
- Both contexts access same database
- No connection conflicts

**Important**: Each context maintains separate entity tracking

### Test: Can_reuse_connections_efficiently

**Purpose**: Verify connection pooling works correctly

**Pattern**:
```csharp
for (int i = 0; i < 100; i++)
{
    using (var ctx = new NopObjectContext("connection"))
    {
        // Use context
    } // Connection returned to pool
}
```

**Verification**:
- Operations complete successfully
- Connection pool is reused
- No connection exhaustion

**Connection Pooling Benefits**:
- Faster context creation
- Reduced memory usage
- Better throughput

**Configuration** (in connection string):
```
Pooling=true;Max Pool Size=100;Min Pool Size=5;
```

## Error Handling Tests

### Test: Should_handle_sql_errors_gracefully

**Purpose**: Verify SQL errors are caught properly

**Test Case**:
```csharp
try
{
    context.Database.ExecuteSqlCommand("INVALID SQL");
}
catch (System.Data.SqlClient.SqlException ex)
{
    // Expected exception
}
```

**Verification**:
- SqlException is thrown
- Application doesn't crash
- Error details available

**Common SQL Errors**:
- Connection failed
- Syntax error
- Timeout
- Permission denied

### Test: Should_catch_validation_errors

**Purpose**: Verify entity validation errors are caught

**Test Case**:
```csharp
try
{
    var product = new Product(); // Missing required fields
    context.Set<Product>().Add(product);
    context.SaveChanges();
}
catch (DbEntityValidationException ex)
{
    // Expected exception
}
```

**Verification**:
- DbEntityValidationException is thrown
- Error details available
- Entity not saved

**Validation Attributes**:
- [Required]
- [MaxLength]
- [Range]
- Custom validation rules

## Advanced Query Patterns

### GROUP BY Aggregation

**Pattern**:
```csharp
var summary = context.Set<Order>()
    .GroupBy(o => o.CustomerId)
    .Select(g => new
    {
        CustomerId = g.Key,
        TotalOrders = g.Count(),
        AverageTotal = g.Average(o => o.OrderTotal),
        MaxTotal = g.Max(o => o.OrderTotal)
    })
    .ToList();
```

**SQL Generated**:
```sql
SELECT CustomerId, COUNT(*) as TotalOrders, 
       AVG(OrderTotal) as AverageTotal, 
       MAX(OrderTotal) as MaxTotal
FROM Order
GROUP BY CustomerId
```

### DISTINCT Queries

**Pattern**:
```csharp
var distinctNames = context.Set<Product>()
    .Select(p => p.Name)
    .Distinct()
    .ToList();
```

**SQL Generated**:
```sql
SELECT DISTINCT Name FROM Product
```

### Complex JOIN Operations

**Pattern**:
```csharp
var joined = (from c in context.Set<Customer>()
              join o in context.Set<Order>() on c.Id equals o.CustomerId
              select new { c.Email, o.OrderTotal })
            .ToList();
```

**SQL Generated**:
```sql
SELECT c.Email, o.OrderTotal FROM Customer c
INNER JOIN Order o ON c.Id = o.CustomerId
```

## Performance Best Practices

### 1. Use AsNoTracking() for Read-Only Operations

**Pattern**:
```csharp
var products = context.Set<Product>()
    .AsNoTracking()
    .Where(p => p.Published)
    .ToList();
```

**Benefit**: Reduced memory usage, faster queries

### 2. Use Projections to Minimize Data Transfer

**Pattern**:
```csharp
var summary = context.Set<Product>()
    .Select(p => new { p.Id, p.Name, p.Price })
    .ToList();
```

**Benefit**: Only required columns retrieved from database

### 3. Use Include() to Prevent N+1 Queries

**Anti-pattern** (N+1 problem):
```csharp
var orders = context.Set<Order>().ToList();
foreach (var order in orders)
{
    var customer = order.Customer; // N additional queries
}
```

**Good pattern**:
```csharp
var orders = context.Set<Order>()
    .Include(o => o.Customer)
    .ToList();
```

### 4. Use Pagination for Large Result Sets

**Pattern**:
```csharp
int pageSize = 20;
var products = context.Set<Product>()
    .Skip(pageNumber * pageSize)
    .Take(pageSize)
    .ToList();
```

**Benefit**: Reduced memory usage, faster response times

### 5. Disable AutoDetectChanges for Bulk Operations

**Pattern**:
```csharp
context.AutoDetectChangesEnabled = false;
try
{
    for (int i = 0; i < 10000; i++)
    {
        context.Set<Product>().Add(new Product());
    }
    context.SaveChanges();
}
finally
{
    context.AutoDetectChangesEnabled = true;
}
```

**Benefit**: Faster bulk operations

## Running the Tests

### With NUnit Test Runner

**Using Visual Studio Test Explorer**:
1. Build solution
2. Open Test Explorer (Test > Windows > Test Explorer)
3. Search for "EF6" to filter tests
4. Click "Run All" to execute all EF6 tests

### Using Command Line

```bash
# Run all EF6 tests
dotnet test --filter "EF6"

# Run specific test class
dotnet test --filter "EF6DatabaseOperationsTests"

# Run specific test method
dotnet test --filter "EF6DatabaseOperationsTests.Can_create_product"

# Run with detailed output
dotnet test -v d
```

### Test Execution Order

NUnit executes tests in random order by default. Order is not guaranteed, so each test must be independent.

**Test Isolation**:
- Each test gets fresh PersistenceTest instance
- Database is created/recreated per test fixture
- No test dependencies

## Troubleshooting

### Connection String Issues

**Symptom**: "Login failed for user" or "Cannot connect to database"

**Solutions**:
1. Verify SQL Server is running
2. Check connection string in GetTestDbName()
3. Verify SQL Server Express is installed
4. Check database file permissions

### Test Failures

**Symptom**: "Object reference not set to an instance of an object"

**Solutions**:
1. Verify SaveAndLoadEntity() is called correctly
2. Ensure context is not disposed before assertions
3. Check entity configuration (mappings)

**Symptom**: "Database does not exist"

**Solutions**:
1. Check if Database.Create() is called
2. Verify database file path is correct
3. Ensure database file is not locked

### Performance Issues

**Symptom**: Tests run very slowly

**Solutions**:
1. Check for N+1 queries
2. Use AsNoTracking() for read-only tests
3. Disable AutoDetectChanges for bulk operations
4. Consider using test database on SSD

## Success Criteria Validation

- [x] All EF6 migrations execute successfully
- [x] CRUD operations complete without SQL errors
- [x] Complex queries (multi-table joins, nested filters) execute and return correct results
- [x] Lazy and eager loading both function as expected
- [x] Data changes persist across application restarts
- [x] No unhandled exceptions in data access layer

## Related Documentation

- EF6_CONTEXT_VERIFICATION.md - DbContext setup and configuration
- /src/Libraries/Nop.Data/EfRepository.cs - Repository pattern implementation
- /src/Libraries/Nop.Data/NopObjectContext.cs - DbContext implementation
- /src/Libraries/Nop.Data/Mapping/ - Entity configurations

## Conclusion

This comprehensive test suite validates all aspects of EF6 functionality in the nopCommerce .NET 8 migration. The tests cover:

1. **Database Operations**: Initialization, schema creation, connection management
2. **CRUD Operations**: Create, Read, Update, Delete with single and bulk operations
3. **Query Operations**: Filtering, sorting, pagination with complex scenarios
4. **Relationship Loading**: Lazy loading and eager loading patterns
5. **Performance Optimization**: N+1 prevention, projection, no-tracking queries
6. **Error Handling**: SQL errors, validation errors, graceful degradation
7. **Context Lifecycle**: Disposal, multiple contexts, connection pooling

All tests follow the Arrange-Act-Assert pattern and are fully isolated, making them suitable for continuous integration and regression testing.
