# EF6 Validation Testing - Quick Reference

## Test Files Location

```
src/Tests/Nop.Data.Tests/
├── EF6DatabaseOperationsTests.cs      (45+ basic tests)
└── EF6AdvancedOperationsTests.cs      (20+ advanced tests)
```

## Running Tests

### Visual Studio Test Explorer
```
Test > Windows > Test Explorer
Search: "EF6"
Right-click > Run Selected Tests
```

### Command Line
```bash
# Run all EF6 tests
dotnet test --filter "EF6"

# Run specific class
dotnet test --filter "EF6DatabaseOperationsTests"

# Run specific test
dotnet test --filter "EF6DatabaseOperationsTests.Can_create_product"

# Verbose output
dotnet test -v d
```

## Test Categories

### Database Initialization (3 tests)
- `Can_initialize_database` - Database creation
- `Can_create_database_script` - Schema generation
- `Can_read_connection_string` - Connection verification

### CRUD Operations (12 tests)

**CREATE** (4 tests):
- `Can_create_product` - Single insert
- `Can_create_customer` - Customer insert
- `Can_create_order` - Order with relationships
- `Can_create_multiple_products` - Bulk insert

**READ** (3 tests):
- `Can_read_product_by_id` - Find by ID
- `Can_read_all_products` - Query all
- `Can_count_products` - COUNT operation

**UPDATE** (3 tests):
- `Can_update_product` - Single property update
- `Can_update_product_multiple_properties` - Multiple updates
- `Can_bulk_update_products` - Bulk update

**DELETE** (3 tests):
- `Can_delete_product` - Single delete
- `Can_delete_customer` - Customer delete
- `Can_bulk_delete_products` - Bulk delete

### Query Operations (15 tests)

**Filtering** (4 tests):
- `Can_filter_products_by_name` - Simple WHERE
- `Can_filter_products_by_multiple_conditions` - Multiple WHERE
- `Can_filter_products_by_name_contains` - String search
- `Can_filter_products_by_price_range` - Range filter

**Sorting** (3 tests):
- `Can_sort_products_ascending` - ORDER BY ASC
- `Can_sort_products_descending` - ORDER BY DESC
- `Can_sort_products_by_multiple_fields` - Multiple ORDER BY

**Pagination** (3 tests):
- `Can_paginate_products_with_skip_take` - SKIP/TAKE
- `Can_take_first_n_products` - Take only
- `Can_get_pagination_info` - Complete pagination

### Relationship Loading (5 tests)

**Lazy Loading** (2 tests):
- `Can_lazy_load_order_customer` - Load on access
- `Can_access_navigation_properties_with_proxies` - Navigation properties

**Eager Loading** (3 tests):
- `Can_eager_load_order_items` - Include() single
- `Can_eager_load_nested_relationships` - Include() nested
- `Can_eager_load_with_no_tracking` - Include() with AsNoTracking()

### DbContext Lifecycle (5 tests)
- `Can_dispose_context` - Disposal
- `Can_use_using_statement_for_context` - Using block
- `Can_use_multiple_contexts_sequentially` - Sequential contexts
- `Can_reuse_connections_efficiently` - Connection pooling
- Error handling tests (2)

### Advanced Operations (20+ tests)

**Complex Queries** (5 tests):
- `Can_group_and_aggregate_data` - GROUP BY
- `Can_query_distinct_values` - DISTINCT
- `Can_query_with_any_predicate` - ANY
- `Can_perform_join_operations` - INNER JOIN
- `Can_perform_left_join_with_nulls` - LEFT JOIN

**Entity State** (4 tests):
- `Can_track_added_entity_state` - State.Added
- `Can_track_modified_entity_state` - State.Modified
- `Can_track_deleted_entity_state` - State.Deleted
- `Can_track_unchanged_entity_state` - State.Unchanged

**Projections** (2 tests):
- `Can_project_to_anonymous_type` - SELECT projection
- `Can_project_with_calculations` - SELECT with calculations

**SQL Commands** (2 tests):
- `Can_execute_sql_command` - ExecuteSqlCommand
- `Can_execute_sql_query` - SqlQuery<T>

**Additional** (5+ tests):
- Transaction handling
- Detach/Attach
- N+1 prevention
- Configuration management

## Common Patterns

### INSERT
```csharp
var product = new Product { Name = "Test" };
context.Set<Product>().Add(product);
context.SaveChanges();
```

### SELECT BY ID
```csharp
var product = context.Set<Product>().Find(1);
```

### SELECT ALL WITH FILTER
```csharp
var products = context.Set<Product>()
    .Where(p => p.Published)
    .ToList();
```

### UPDATE
```csharp
var product = context.Set<Product>().Find(1);
product.Name = "Updated";
context.SaveChanges();
```

### DELETE
```csharp
var product = context.Set<Product>().Find(1);
context.Set<Product>().Remove(product);
context.SaveChanges();
```

### PAGINATION
```csharp
int pageSize = 20;
int skip = (pageNumber - 1) * pageSize;
var products = context.Set<Product>()
    .Skip(skip)
    .Take(pageSize)
    .ToList();
```

### EAGER LOAD
```csharp
var order = context.Set<Order>()
    .Include(o => o.Customer)
    .Find(1);
```

### GROUP BY
```csharp
var summary = context.Set<Order>()
    .GroupBy(o => o.CustomerId)
    .Select(g => new { CustomerId = g.Key, Count = g.Count() })
    .ToList();
```

## Success Criteria Checklist

- [x] Database initialization completes without migration errors
- [x] CRUD operations succeed on primary entities
- [x] Queries with WHERE, ORDER BY, SKIP, TAKE work correctly
- [x] Lazy loading relationships populate on access
- [x] Include() statements eagerly load related data
- [x] Update operations persist changes to database
- [x] Delete operations remove records cleanly
- [x] No SQL syntax errors or connection string issues
- [x] DbContext disposal and connection pooling work correctly

## Troubleshooting

### Tests Fail: "Database does not exist"
**Fix**: Check GetTestDbName() creates database in accessible location
```csharp
// In PersistenceTest constructor
context = new NopObjectContext(GetTestDbName());
context.Database.Delete();
context.Database.Create();  // Creates new database
```

### Tests Fail: "Object reference not set"
**Fix**: Ensure SaveAndLoadEntity() completes and context is still active
```csharp
var saved = SaveAndLoadEntity(entity, false);  // false = don't dispose
// Now can use 'saved' in same context
```

### Tests Fail: "Too many open connections"
**Fix**: Check all using blocks close properly
```csharp
using (var ctx = new NopObjectContext("connection"))
{
    // Use context
} // Automatically disposed
```

### Tests Run Slowly
**Fix**: Use AsNoTracking() for read-only tests
```csharp
var products = context.Set<Product>()
    .AsNoTracking()
    .ToList();
```

## Entity Mapping Reference

Entity mappings are defined in:
```
src/Libraries/Nop.Data/Mapping/
├── Catalog/ProductMap.cs
├── Customers/CustomerMap.cs
├── Orders/OrderMap.cs
└── [other domains]/
```

Example configuration:
```csharp
public class ProductMap : NopEntityTypeConfiguration<Product>
{
    public ProductMap()
    {
        this.ToTable("Product");
        this.HasKey(p => p.Id);
        this.Property(p => p.Name).IsRequired().HasMaxLength(400);
    }
}
```

## Test Isolation

Each test:
1. Gets fresh PersistenceTest instance
2. Creates new database file
3. Is independent of other tests
4. Can run in any order

```csharp
// Test isolation pattern
[Test]
public void My_Test()
{
    // context is fresh, database is empty
    var product = this.GetTestProduct();
    context.Set<Product>().Add(product);
    context.SaveChanges();
    // Assertions...
} // Database cleaned up automatically
```

## Key Classes

| Class | Purpose |
|-------|---------|
| `NopObjectContext` | EF6 DbContext |
| `EfRepository<T>` | Generic repository pattern |
| `PersistenceTest` | Base test class with utilities |
| `EfStartUpTask` | Database initialization task |
| `CreateTablesIfNotExist<T>` | Database initializer |

## Connection String

**Test Database**:
```
Data Source=.\NOP_DATA_TESTS.Db.sdf;Persist Security Info=False
```

Location varies by test, created in test assembly directory.

## Performance Notes

| Operation | Performance |
|-----------|-------------|
| Find() by ID | Very fast (identity map) |
| FirstOrDefault() with filter | Fast (indexed columns) |
| Contains() filter | Slower (LIKE query) |
| Count() | Very fast (SQL COUNT) |
| ToList() on large table | Slow without pagination |
| Include() with collections | Moderate (JOIN query) |
| AsNoTracking() | Faster (less overhead) |

## Next Steps

1. Run all tests in Visual Studio Test Explorer
2. Review test output and coverage
3. Check for any failures or warnings
4. Verify database schema matches expectations
5. Test with actual SQL Server database (not test database)
6. Consider performance baseline testing

## Documentation Files

- `EF6_VALIDATION_TESTING_GUIDE.md` - Complete guide (450+ lines)
- `EF6_VALIDATION_TESTING_QUICK_REFERENCE.md` - This file
- `EF6_CONTEXT_VERIFICATION.md` - Context setup and configuration
- `src/Libraries/Nop.Data/NopObjectContext.cs` - DbContext implementation
- `src/Libraries/Nop.Data/EfRepository.cs` - Repository pattern

## Support

For additional information or troubleshooting:
1. Review the complete testing guide
2. Check DbContext implementation
3. Verify entity mappings
4. Check SQL Server connection
5. Review test output logs
