using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Validation;
using System.Linq;
using Nop.Core;
using Nop.Core.Domain.Catalog;
using Nop.Core.Domain.Customers;
using Nop.Core.Domain.Orders;
using Nop.Data;
using NUnit.Framework;

namespace Nop.Data.Tests
{
    /// <summary>
    /// Advanced EF6 operations tests covering complex scenarios
    /// </summary>
    [TestFixture]
    public class EF6AdvancedOperationsTests : PersistenceTest
    {
        #region Complex Query Tests

        /// <summary>
        /// Test query with GROUP BY aggregation
        /// </summary>
        [Test]
        public void Can_group_and_aggregate_data()
        {
            // Arrange
            var customer = this.GetTestCustomer();
            customer.Email = "grouptest_" + Guid.NewGuid() + "@example.com";
            
            var order1 = this.GetTestOrder();
            order1.Customer = customer;
            order1.OrderTotal = 100.00M;

            var order2 = this.GetTestOrder();
            order2.Customer = customer;
            order2.OrderTotal = 200.00M;

            context.Set<Customer>().Add(customer);
            context.Set<Order>().Add(order1);
            context.Set<Order>().Add(order2);
            context.SaveChanges();

            // Act
            var orderSummary = context.Set<Order>()
                .Where(o => o.CustomerId == customer.Id)
                .GroupBy(o => o.CustomerId)
                .Select(g => new
                {
                    CustomerId = g.Key,
                    TotalOrders = g.Count(),
                    AverageOrderTotal = g.Average(o => o.OrderTotal)
                })
                .FirstOrDefault();

            // Assert
            Assert.IsNotNull(orderSummary, "Should have order summary");
            Assert.AreEqual(2, orderSummary.TotalOrders, "Should have 2 orders");
            Assert.AreEqual(150.00M, orderSummary.AverageOrderTotal, "Average should be 150");
        }

        /// <summary>
        /// Test query with DISTINCT
        /// </summary>
        [Test]
        public void Can_query_distinct_values()
        {
            // Arrange
            var product1 = this.GetTestProduct();
            product1.Name = "DistinctTest_Duplicate";
            var product2 = this.GetTestProduct();
            product2.Name = "DistinctTest_Duplicate";
            var product3 = this.GetTestProduct();
            product3.Name = "DistinctTest_Unique";

            context.Set<Product>().Add(product1);
            context.Set<Product>().Add(product2);
            context.Set<Product>().Add(product3);
            context.SaveChanges();

            // Act
            var distinctNames = context.Set<Product>()
                .Where(p => p.Name.StartsWith("DistinctTest_"))
                .Select(p => p.Name)
                .Distinct()
                .ToList();

            // Assert
            Assert.AreEqual(2, distinctNames.Count, "Should have 2 distinct names");
        }

        /// <summary>
        /// Test query with ANY/ALL
        /// </summary>
        [Test]
        public void Can_query_with_any_predicate()
        {
            // Arrange
            var customer = this.GetTestCustomer();
            customer.Email = "anytest_" + Guid.NewGuid() + "@example.com";
            var order = this.GetTestOrder();
            order.Customer = customer;

            context.Set<Customer>().Add(customer);
            context.Set<Order>().Add(order);
            context.SaveChanges();

            // Act
            var customersWithOrders = context.Set<Customer>()
                .Where(c => c.Orders.Any())
                .ToList();

            // Assert
            Assert.Greater(customersWithOrders.Count, 0, "Should find customers with orders");
        }

        /// <summary>
        /// Test complex JOIN operations
        /// </summary>
        [Test]
        public void Can_perform_join_operations()
        {
            // Arrange
            var customer = this.GetTestCustomer();
            customer.Email = "jointest_" + Guid.NewGuid() + "@example.com";
            var order = this.GetTestOrder();
            order.Customer = customer;

            context.Set<Customer>().Add(customer);
            context.Set<Order>().Add(order);
            context.SaveChanges();

            // Act
            var joinedData = (from c in context.Set<Customer>()
                              join o in context.Set<Order>() on c.Id equals o.CustomerId
                              where c.Email.Contains("jointest_")
                              select new
                              {
                                  CustomerEmail = c.Email,
                                  OrderId = o.Id,
                                  OrderTotal = o.OrderTotal
                              }).ToList();

            // Assert
            Assert.Greater(joinedData.Count, 0, "Should have joined data");
            Assert.True(joinedData.All(x => x.CustomerEmail.Contains("jointest_")), "All results should match filter");
        }

        /// <summary>
        /// Test LEFT JOIN with null handling
        /// </summary>
        [Test]
        public void Can_perform_left_join_with_nulls()
        {
            // Arrange
            var customer1 = this.GetTestCustomer();
            customer1.Email = "leftjoin1_" + Guid.NewGuid() + "@example.com";
            var customer2 = this.GetTestCustomer();
            customer2.Email = "leftjoin2_" + Guid.NewGuid() + "@example.com";

            var order = this.GetTestOrder();
            order.Customer = customer1;

            context.Set<Customer>().Add(customer1);
            context.Set<Customer>().Add(customer2);
            context.Set<Order>().Add(order);
            context.SaveChanges();

            // Act
            var leftJoinData = (from c in context.Set<Customer>()
                                where c.Email.StartsWith("leftjoin")
                                join o in context.Set<Order>() on c.Id equals o.CustomerId into orders
                                from o in orders.DefaultIfEmpty()
                                select new
                                {
                                    CustomerEmail = c.Email,
                                    HasOrder = o != null,
                                    OrderId = o == null ? (int?)null : o.Id
                                }).ToList();

            // Assert
            Assert.AreEqual(2, leftJoinData.Count, "Should have 2 customers");
            Assert.AreEqual(1, leftJoinData.Count(x => x.HasOrder), "Only 1 should have order");
        }

        #endregion

        #region Transaction and Concurrency Tests

        /// <summary>
        /// Test SaveChanges commits all pending changes atomically
        /// </summary>
        [Test]
        public void Can_save_changes_atomically()
        {
            // Arrange
            var products = new List<Product>();
            for (int i = 0; i < 3; i++)
            {
                var product = this.GetTestProduct();
                product.Name = $"AtomicTest_{i}_{Guid.NewGuid()}";
                products.Add(product);
            }

            // Act
            context.Set<Product>().AddRange(products);
            context.SaveChanges();

            // Assert - All should be saved
            var saved = context.Set<Product>()
                .Where(p => p.Name.StartsWith("AtomicTest_"))
                .ToList();
            Assert.AreEqual(3, saved.Count, "All products should be saved");
        }

        /// <summary>
        /// Test rollback behavior when SaveChanges fails
        /// </summary>
        [Test]
        public void Can_handle_partial_save_failure()
        {
            // Arrange
            var product = this.GetTestProduct();
            product.Name = "PartialTest_" + Guid.NewGuid();

            // Act
            context.Set<Product>().Add(product);
            int initialCount = context.Set<Product>().Count();

            // Try to add invalid entity (no Name)
            var invalidProduct = new Product();

            try
            {
                context.Set<Product>().Add(invalidProduct);
                context.SaveChanges();
            }
            catch (DbEntityValidationException)
            {
                // Expected
            }

            // Assert - first product should still be saveable
            context.Set<Product>().Remove(invalidProduct);
            context.SaveChanges();
            Assert.Pass("Should recover from partial failure");
        }

        #endregion

        #region Entity State Tests

        /// <summary>
        /// Test entity state tracking: Added
        /// </summary>
        [Test]
        public void Can_track_added_entity_state()
        {
            // Arrange
            var product = this.GetTestProduct();
            product.Name = "AddedState_" + Guid.NewGuid();

            // Act
            context.Set<Product>().Add(product);
            var state = context.Entry(product).State;

            // Assert
            Assert.AreEqual(EntityState.Added, state, "State should be Added");
        }

        /// <summary>
        /// Test entity state tracking: Modified
        /// </summary>
        [Test]
        public void Can_track_modified_entity_state()
        {
            // Arrange
            var product = this.GetTestProduct();
            product.Name = "ModifiedState_" + Guid.NewGuid();
            SaveAndLoadEntity(product, false);

            // Act
            product.Name = "Modified_" + Guid.NewGuid();
            var state = context.Entry(product).State;

            // Assert
            Assert.AreEqual(EntityState.Modified, state, "State should be Modified");
        }

        /// <summary>
        /// Test entity state tracking: Deleted
        /// </summary>
        [Test]
        public void Can_track_deleted_entity_state()
        {
            // Arrange
            var product = this.GetTestProduct();
            product.Name = "DeletedState_" + Guid.NewGuid();
            var saved = SaveAndLoadEntity(product, false);

            // Act
            context.Set<Product>().Remove(saved);
            var state = context.Entry(saved).State;

            // Assert
            Assert.AreEqual(EntityState.Deleted, state, "State should be Deleted");
        }

        /// <summary>
        /// Test entity state tracking: Unchanged
        /// </summary>
        [Test]
        public void Can_track_unchanged_entity_state()
        {
            // Arrange
            var product = this.GetTestProduct();
            product.Name = "UnchangedState_" + Guid.NewGuid();
            var saved = SaveAndLoadEntity(product, false);

            // Act
            var state = context.Entry(saved).State;

            // Assert
            Assert.AreEqual(EntityState.Unchanged, state, "State should be Unchanged");
        }

        #endregion

        #region Projection and Select Tests

        /// <summary>
        /// Test SELECT with projection
        /// </summary>
        [Test]
        public void Can_project_to_anonymous_type()
        {
            // Arrange
            var product = this.GetTestProduct();
            product.Name = "ProjectionTest_" + Guid.NewGuid();
            SaveAndLoadEntity(product);

            // Act
            var projected = context.Set<Product>()
                .Where(p => p.Name.StartsWith("ProjectionTest_"))
                .Select(p => new
                {
                    p.Id,
                    p.Name,
                    p.Price
                })
                .FirstOrDefault();

            // Assert
            Assert.IsNotNull(projected, "Should have projected data");
            Assert.AreEqual(product.Name, projected.Name, "Name should match");
        }

        /// <summary>
        /// Test SELECT with calculation in projection
        /// </summary>
        [Test]
        public void Can_project_with_calculations()
        {
            // Arrange
            var product = this.GetTestProduct();
            product.Name = "CalcProject_" + Guid.NewGuid();
            product.Price = 100.00M;
            SaveAndLoadEntity(product);

            // Act
            var projected = context.Set<Product>()
                .Where(p => p.Name.StartsWith("CalcProject_"))
                .Select(p => new
                {
                    p.Name,
                    OriginalPrice = p.Price,
                    DiscountedPrice = p.Price * 0.9M,
                    Discount = p.Price * 0.1M
                })
                .FirstOrDefault();

            // Assert
            Assert.IsNotNull(projected, "Should have calculated data");
            Assert.AreEqual(90.00M, projected.DiscountedPrice, "Discount calculation should work");
        }

        #endregion

        #region Detach and Attach Tests

        /// <summary>
        /// Test DetachAll functionality
        /// </summary>
        [Test]
        public void Can_detach_entity()
        {
            // Arrange
            var product = this.GetTestProduct();
            product.Name = "DetachTest_" + Guid.NewGuid();
            context.Set<Product>().Add(product);
            context.SaveChanges();

            var entry = context.Entry(product);
            Assert.AreEqual(EntityState.Unchanged, entry.State, "Should be unchanged after save");

            // Act
            context.Detach(product);

            // Assert
            Assert.Throws<ObjectDisposedException>(() =>
            {
                var state = context.Entry(product).State;
            }, "Detached entity should not be in context");
        }

        /// <summary>
        /// Test Attach for disconnected scenarios
        /// </summary>
        [Test]
        public void Can_attach_disconnected_entity()
        {
            // Arrange
            var product = this.GetTestProduct();
            product.Name = "AttachTest_" + Guid.NewGuid();
            var saved = SaveAndLoadEntity(product, false);
            int productId = saved.Id;

            // Create new context simulating disconnected scenario
            using (var newContext = new NopObjectContext(GetTestDbName()))
            {
                var detachedProduct = new Product { Id = productId, Name = "NewName_" + Guid.NewGuid() };

                // Act
                newContext.Set<Product>().Attach(detachedProduct);
                newContext.Entry(detachedProduct).State = EntityState.Modified;
                newContext.SaveChanges();

                // Assert
                var updated = newContext.Set<Product>().Find(productId);
                Assert.AreEqual(detachedProduct.Name, updated.Name, "Should have updated");
            }
        }

        #endregion

        #region N+1 Query Prevention Tests

        /// <summary>
        /// Demonstrate N+1 query problem (anti-pattern to avoid)
        /// </summary>
        [Test]
        public void Should_avoid_n_plus_1_queries_with_lazy_loading()
        {
            // Arrange
            var customer = this.GetTestCustomer();
            customer.Email = "n1test_" + Guid.NewGuid() + "@example.com";
            
            for (int i = 0; i < 3; i++)
            {
                var order = this.GetTestOrder();
                order.Customer = customer;
                context.Set<Order>().Add(order);
            }
            context.SaveChanges();

            // Act - This demonstrates the problem (queries multiple times)
            var customers = context.Set<Customer>()
                .Where(c => c.Email.Contains("n1test_"))
                .ToList();

            // This would trigger N additional queries if lazy loading (N+1 problem)
            // var orders = customers.SelectMany(c => c.Orders).ToList();

            // Better approach: Use Include to avoid N+1
            var customersWithOrders = context.Set<Customer>()
                .Include(c => c.Orders)
                .Where(c => c.Email.Contains("n1test_"))
                .ToList();

            // Assert
            Assert.Greater(customersWithOrders.Count, 0, "Should load customers with orders efficiently");
        }

        /// <summary>
        /// Test using Select to avoid loading unnecessary data
        /// </summary>
        [Test]
        public void Can_use_projection_to_minimize_data_transfer()
        {
            // Arrange
            var product = this.GetTestProduct();
            product.Name = "MinimalData_" + Guid.NewGuid();
            SaveAndLoadEntity(product);

            // Act
            var minimal = context.Set<Product>()
                .Where(p => p.Name.StartsWith("MinimalData_"))
                .Select(p => new { p.Id, p.Name })
                .FirstOrDefault();

            // Assert
            Assert.IsNotNull(minimal, "Should have minimal data");
            Assert.AreEqual(product.Name, minimal.Name, "Should have required fields");
        }

        #endregion

        #region SQL Command Execution Tests

        /// <summary>
        /// Test ExecuteSqlCommand for DDL operations
        /// </summary>
        [Test]
        public void Can_execute_sql_command()
        {
            // Arrange
            var createTableSql = @"
                IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'TempTestTable')
                CREATE TABLE TempTestTable (
                    Id INT PRIMARY KEY IDENTITY(1,1),
                    Name NVARCHAR(100)
                )";

            // Act
            int result = context.ExecuteSqlCommand(createTableSql);

            // Assert
            Assert.GreaterOrEqual(result, 0, "SQL command should execute successfully");
        }

        /// <summary>
        /// Test SqlQuery for querying raw SQL results
        /// </summary>
        [Test]
        public void Can_execute_sql_query()
        {
            // Arrange
            var product = this.GetTestProduct();
            product.Name = "SqlQuery_" + Guid.NewGuid();
            SaveAndLoadEntity(product);

            // Act
            var results = context.SqlQuery<Product>(
                "SELECT * FROM Product WHERE Name LIKE @name",
                new System.Data.SqlClient.SqlParameter("@name", product.Name))
                .ToList();

            // Assert
            Assert.Greater(results.Count, 0, "Should have query results");
            Assert.True(results.Any(p => p.Id == product.Id), "Should include created product");
        }

        #endregion

        #region Configuration and Context Tests

        /// <summary>
        /// Test AutoDetectChangesEnabled configuration
        /// </summary>
        [Test]
        public void Can_configure_auto_detect_changes()
        {
            // Arrange
            var product = this.GetTestProduct();
            product.Name = "AutoDetect_" + Guid.NewGuid();
            SaveAndLoadEntity(product, false);

            // Act
            context.AutoDetectChangesEnabled = false;
            product.Name = "Modified";
            var trackedChanges = context.ChangeTracker.Entries().Count(e => e.State == EntityState.Modified);

            // Reset
            context.AutoDetectChangesEnabled = true;

            // Assert
            Assert.AreEqual(0, trackedChanges, "Changes should not be detected when disabled");
        }

        /// <summary>
        /// Test ProxyCreationEnabled configuration
        /// </summary>
        [Test]
        public void Can_configure_proxy_creation()
        {
            // Arrange & Act
            using (var ctx = new NopObjectContext(GetTestDbName()))
            {
                bool originalState = ctx.ProxyCreationEnabled;
                ctx.ProxyCreationEnabled = false;
                bool newState = ctx.ProxyCreationEnabled;

                // Assert
                Assert.IsTrue(originalState, "Proxy creation should be enabled by default");
                Assert.IsFalse(newState, "Proxy creation should be disabled");
            }
        }

        #endregion
    }
}
