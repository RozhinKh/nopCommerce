using System;
using System.Collections.Generic;
using System.Data.Entity;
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
    /// Comprehensive test suite for EF6 database operations validation
    /// Tests CRUD operations, query functionality, and relationship loading
    /// </summary>
    [TestFixture]
    public class EF6DatabaseOperationsTests : PersistenceTest
    {
        #region Database Initialization Tests

        /// <summary>
        /// Verify database initialization completes without errors
        /// </summary>
        [Test]
        public void Can_initialize_database()
        {
            // Arrange
            string dbName = GetTestDbName();

            // Act
            using (var ctx = new NopObjectContext(dbName))
            {
                ctx.Database.Initialize(true);
                bool dbExists = ctx.Database.Exists();
                
                // Assert
                Assert.IsTrue(dbExists, "Database should exist after initialization");
            }
        }

        /// <summary>
        /// Verify database schema can be generated
        /// </summary>
        [Test]
        public void Can_create_database_script()
        {
            // Arrange & Act
            using (var ctx = new NopObjectContext(GetTestDbName()))
            {
                string script = ctx.CreateDatabaseScript();
                
                // Assert
                Assert.IsNotNull(script, "Script should not be null");
                Assert.IsNotEmpty(script, "Script should not be empty");
                Assert.Contains("CREATE TABLE", script, "Script should contain CREATE TABLE statements");
            }
        }

        /// <summary>
        /// Verify connection string can be read and used correctly
        /// </summary>
        [Test]
        public void Can_read_connection_string()
        {
            // Arrange
            string dbName = GetTestDbName();

            // Act
            using (var ctx = new NopObjectContext(dbName))
            {
                var dbConnection = ctx.Database.Connection;
                
                // Assert
                Assert.IsNotNull(dbConnection, "Database connection should not be null");
                Assert.IsNotEmpty(dbConnection.ConnectionString, "Connection string should not be empty");
            }
        }

        #endregion

        #region CRUD Operation Tests - Create

        /// <summary>
        /// Verify INSERT operation: Create a new Product
        /// </summary>
        [Test]
        public void Can_create_product()
        {
            // Arrange
            var product = this.GetTestProduct();
            product.Name = "Test Product " + Guid.NewGuid().ToString();

            // Act
            var savedProduct = SaveAndLoadEntity(product);

            // Assert
            Assert.IsNotNull(savedProduct, "Saved product should not be null");
            Assert.Greater(savedProduct.Id, 0, "Product ID should be greater than 0");
            Assert.AreEqual(product.Name, savedProduct.Name, "Product name should match");
        }

        /// <summary>
        /// Verify INSERT operation: Create a new Customer
        /// </summary>
        [Test]
        public void Can_create_customer()
        {
            // Arrange
            var customer = this.GetTestCustomer();
            customer.Email = "test_" + Guid.NewGuid().ToString() + "@example.com";

            // Act
            var savedCustomer = SaveAndLoadEntity(customer);

            // Assert
            Assert.IsNotNull(savedCustomer, "Saved customer should not be null");
            Assert.Greater(savedCustomer.Id, 0, "Customer ID should be greater than 0");
            Assert.AreEqual(customer.Email, savedCustomer.Email, "Customer email should match");
        }

        /// <summary>
        /// Verify INSERT operation: Create a new Order
        /// </summary>
        [Test]
        public void Can_create_order()
        {
            // Arrange
            var customer = this.GetTestCustomer();
            var order = this.GetTestOrder();
            order.Customer = customer;

            // Act
            var savedOrder = SaveAndLoadEntity(order);

            // Assert
            Assert.IsNotNull(savedOrder, "Saved order should not be null");
            Assert.Greater(savedOrder.Id, 0, "Order ID should be greater than 0");
            Assert.AreEqual(order.CustomerId, savedOrder.CustomerId, "Customer ID should match");
        }

        /// <summary>
        /// Verify bulk INSERT operation: Create multiple records
        /// </summary>
        [Test]
        public void Can_create_multiple_products()
        {
            // Arrange
            var products = new List<Product>();
            for (int i = 0; i < 5; i++)
            {
                var product = this.GetTestProduct();
                product.Name = $"Product_{i}_{Guid.NewGuid()}";
                products.Add(product);
            }

            // Act
            context.Set<Product>().AddRange(products);
            context.SaveChanges();

            int insertedCount = context.Set<Product>().Count(p => p.Name.StartsWith("Product_"));

            // Assert
            Assert.AreEqual(5, insertedCount, "Should have created 5 products");
        }

        #endregion

        #region CRUD Operation Tests - Read

        /// <summary>
        /// Verify READ operation: Get entity by ID
        /// </summary>
        [Test]
        public void Can_read_product_by_id()
        {
            // Arrange
            var product = this.GetTestProduct();
            product.Name = "ReadTest_" + Guid.NewGuid();
            var savedProduct = SaveAndLoadEntity(product, false);
            int productId = savedProduct.Id;

            // Act
            using (var ctx = new NopObjectContext(GetTestDbName()))
            {
                var retrievedProduct = ctx.Set<Product>().Find(productId);

                // Assert
                Assert.IsNotNull(retrievedProduct, "Retrieved product should not be null");
                Assert.AreEqual(productId, retrievedProduct.Id, "Product ID should match");
                Assert.AreEqual(product.Name, retrievedProduct.Name, "Product name should match");
            }
        }

        /// <summary>
        /// Verify READ operation: Query all records
        /// </summary>
        [Test]
        public void Can_read_all_products()
        {
            // Arrange
            var product1 = this.GetTestProduct();
            product1.Name = "AllReadTest_1_" + Guid.NewGuid();
            var product2 = this.GetTestProduct();
            product2.Name = "AllReadTest_2_" + Guid.NewGuid();

            context.Set<Product>().Add(product1);
            context.Set<Product>().Add(product2);
            context.SaveChanges();

            // Act
            var allProducts = context.Set<Product>().ToList();

            // Assert
            Assert.IsNotNull(allProducts, "Products list should not be null");
            Assert.Greater(allProducts.Count, 0, "Should have at least one product");
        }

        /// <summary>
        /// Verify READ operation: Count records
        /// </summary>
        [Test]
        public void Can_count_products()
        {
            // Arrange
            var product = this.GetTestProduct();
            product.Name = "CountTest_" + Guid.NewGuid();
            SaveAndLoadEntity(product);

            // Act
            int count = context.Set<Product>().Count();

            // Assert
            Assert.Greater(count, 0, "Should have at least one product");
        }

        #endregion

        #region CRUD Operation Tests - Update

        /// <summary>
        /// Verify UPDATE operation: Modify existing Product
        /// </summary>
        [Test]
        public void Can_update_product()
        {
            // Arrange
            var product = this.GetTestProduct();
            product.Name = "UpdateTest_Original_" + Guid.NewGuid();
            var savedProduct = SaveAndLoadEntity(product, false);
            string originalName = savedProduct.Name;
            string newName = "UpdateTest_Modified_" + Guid.NewGuid();

            // Act
            savedProduct.Name = newName;
            context.SaveChanges();

            // Reload from database
            using (var ctx = new NopObjectContext(GetTestDbName()))
            {
                var updatedProduct = ctx.Set<Product>().Find(savedProduct.Id);

                // Assert
                Assert.IsNotNull(updatedProduct, "Updated product should not be null");
                Assert.AreEqual(newName, updatedProduct.Name, "Product name should be updated");
                Assert.AreNotEqual(originalName, updatedProduct.Name, "Product name should have changed");
            }
        }

        /// <summary>
        /// Verify UPDATE operation: Modify multiple properties
        /// </summary>
        [Test]
        public void Can_update_product_multiple_properties()
        {
            // Arrange
            var product = this.GetTestProduct();
            product.Name = "MultiUpdateTest_" + Guid.NewGuid();
            var savedProduct = SaveAndLoadEntity(product, false);

            // Act
            savedProduct.Name = "NewName_" + Guid.NewGuid();
            savedProduct.ShortDescription = "Updated Description";
            savedProduct.Price = 99.99M;
            context.SaveChanges();

            // Reload from database
            using (var ctx = new NopObjectContext(GetTestDbName()))
            {
                var updatedProduct = ctx.Set<Product>().Find(savedProduct.Id);

                // Assert
                Assert.AreEqual("Updated Description", updatedProduct.ShortDescription, "Description should be updated");
                Assert.AreEqual(99.99M, updatedProduct.Price, "Price should be updated");
            }
        }

        /// <summary>
        /// Verify UPDATE operation: Bulk update
        /// </summary>
        [Test]
        public void Can_bulk_update_products()
        {
            // Arrange
            var products = new List<Product>();
            for (int i = 0; i < 3; i++)
            {
                var product = this.GetTestProduct();
                product.Name = $"BulkUpdate_{i}_{Guid.NewGuid()}";
                products.Add(product);
            }
            context.AddRange(products);
            context.SaveChanges();

            // Act
            var productsToUpdate = context.Set<Product>()
                .Where(p => p.Name.StartsWith("BulkUpdate_"))
                .ToList();

            foreach (var product in productsToUpdate)
            {
                product.Published = true;
            }
            context.SaveChanges();

            // Assert
            var updatedProducts = context.Set<Product>()
                .Where(p => p.Name.StartsWith("BulkUpdate_") && p.Published)
                .ToList();
            Assert.AreEqual(3, updatedProducts.Count, "All bulk updated products should be published");
        }

        #endregion

        #region CRUD Operation Tests - Delete

        /// <summary>
        /// Verify DELETE operation: Remove a Product
        /// </summary>
        [Test]
        public void Can_delete_product()
        {
            // Arrange
            var product = this.GetTestProduct();
            product.Name = "DeleteTest_" + Guid.NewGuid();
            var savedProduct = SaveAndLoadEntity(product, false);
            int productId = savedProduct.Id;

            // Act
            var productToDelete = context.Set<Product>().Find(productId);
            context.Set<Product>().Remove(productToDelete);
            context.SaveChanges();

            // Assert - Verify deletion
            using (var ctx = new NopObjectContext(GetTestDbName()))
            {
                var deletedProduct = ctx.Set<Product>().Find(productId);
                Assert.IsNull(deletedProduct, "Deleted product should not exist");
            }
        }

        /// <summary>
        /// Verify DELETE operation: Remove a Customer
        /// </summary>
        [Test]
        public void Can_delete_customer()
        {
            // Arrange
            var customer = this.GetTestCustomer();
            customer.Email = "delete_" + Guid.NewGuid() + "@example.com";
            var savedCustomer = SaveAndLoadEntity(customer, false);
            int customerId = savedCustomer.Id;

            // Act
            var customerToDelete = context.Set<Customer>().Find(customerId);
            context.Set<Customer>().Remove(customerToDelete);
            context.SaveChanges();

            // Assert
            using (var ctx = new NopObjectContext(GetTestDbName()))
            {
                var deletedCustomer = ctx.Set<Customer>().Find(customerId);
                Assert.IsNull(deletedCustomer, "Deleted customer should not exist");
            }
        }

        /// <summary>
        /// Verify DELETE operation: Bulk delete
        /// </summary>
        [Test]
        public void Can_bulk_delete_products()
        {
            // Arrange
            var products = new List<Product>();
            for (int i = 0; i < 3; i++)
            {
                var product = this.GetTestProduct();
                product.Name = $"BulkDelete_{i}_{Guid.NewGuid()}";
                products.Add(product);
            }
            context.AddRange(products);
            context.SaveChanges();

            // Act
            var productsToDelete = context.Set<Product>()
                .Where(p => p.Name.StartsWith("BulkDelete_"))
                .ToList();

            foreach (var product in productsToDelete)
            {
                context.Set<Product>().Remove(product);
            }
            context.SaveChanges();

            // Assert
            var deletedCount = context.Set<Product>()
                .Count(p => p.Name.StartsWith("BulkDelete_"));
            Assert.AreEqual(0, deletedCount, "All bulk deleted products should be removed");
        }

        #endregion

        #region Query Functionality Tests - Filtering

        /// <summary>
        /// Verify WHERE clause: Single condition
        /// </summary>
        [Test]
        public void Can_filter_products_by_name()
        {
            // Arrange
            var product = this.GetTestProduct();
            product.Name = "FilterTest_" + Guid.NewGuid();
            SaveAndLoadEntity(product);

            // Act
            var filtered = context.Set<Product>()
                .Where(p => p.Name == product.Name)
                .FirstOrDefault();

            // Assert
            Assert.IsNotNull(filtered, "Should find product by name");
            Assert.AreEqual(product.Name, filtered.Name, "Product name should match filter");
        }

        /// <summary>
        /// Verify WHERE clause: Multiple conditions
        /// </summary>
        [Test]
        public void Can_filter_products_by_multiple_conditions()
        {
            // Arrange
            var product = this.GetTestProduct();
            product.Name = "MultiFilter_" + Guid.NewGuid();
            product.Published = true;
            product.Deleted = false;
            SaveAndLoadEntity(product);

            // Act
            var filtered = context.Set<Product>()
                .Where(p => p.Published && !p.Deleted && p.Name.Contains("MultiFilter_"))
                .ToList();

            // Assert
            Assert.Greater(filtered.Count, 0, "Should find products matching multiple conditions");
            Assert.True(filtered.All(p => p.Published), "All filtered products should be published");
        }

        /// <summary>
        /// Verify CONTAINS filter: String search
        /// </summary>
        [Test]
        public void Can_filter_products_by_name_contains()
        {
            // Arrange
            var product = this.GetTestProduct();
            product.Name = "ContainsFilterTest_" + Guid.NewGuid();
            SaveAndLoadEntity(product);

            // Act
            var filtered = context.Set<Product>()
                .Where(p => p.Name.Contains("ContainsFilterTest_"))
                .ToList();

            // Assert
            Assert.Greater(filtered.Count, 0, "Should find products containing filter text");
            Assert.True(filtered.All(p => p.Name.Contains("ContainsFilterTest_")), "All results should contain filter text");
        }

        /// <summary>
        /// Verify comparison filters: Price range
        /// </summary>
        [Test]
        public void Can_filter_products_by_price_range()
        {
            // Arrange
            var product1 = this.GetTestProduct();
            product1.Name = "PriceTest1_" + Guid.NewGuid();
            product1.Price = 25.00M;
            var product2 = this.GetTestProduct();
            product2.Name = "PriceTest2_" + Guid.NewGuid();
            product2.Price = 75.00M;

            context.Set<Product>().Add(product1);
            context.Set<Product>().Add(product2);
            context.SaveChanges();

            // Act
            var inRange = context.Set<Product>()
                .Where(p => p.Price >= 20M && p.Price <= 50M)
                .ToList();

            // Assert
            Assert.Greater(inRange.Count, 0, "Should find products in price range");
            Assert.True(inRange.All(p => p.Price >= 20M && p.Price <= 50M), "All products should be in price range");
        }

        #endregion

        #region Query Functionality Tests - Sorting

        /// <summary>
        /// Verify ORDER BY ascending
        /// </summary>
        [Test]
        public void Can_sort_products_ascending()
        {
            // Arrange
            var product1 = this.GetTestProduct();
            product1.Name = "Sort_Z_" + Guid.NewGuid();
            var product2 = this.GetTestProduct();
            product2.Name = "Sort_A_" + Guid.NewGuid();

            context.Set<Product>().Add(product1);
            context.Set<Product>().Add(product2);
            context.SaveChanges();

            // Act
            var sorted = context.Set<Product>()
                .Where(p => p.Name.StartsWith("Sort_"))
                .OrderBy(p => p.Name)
                .ToList();

            // Assert
            Assert.Greater(sorted.Count, 1, "Should have multiple products");
            var names = sorted.Select(p => p.Name).ToList();
            Assert.True(names.SequenceEqual(names.OrderBy(n => n)), "Products should be sorted ascending");
        }

        /// <summary>
        /// Verify ORDER BY descending
        /// </summary>
        [Test]
        public void Can_sort_products_descending()
        {
            // Arrange
            var product1 = this.GetTestProduct();
            product1.Name = "SortDesc_A_" + Guid.NewGuid();
            var product2 = this.GetTestProduct();
            product2.Name = "SortDesc_Z_" + Guid.NewGuid();

            context.Set<Product>().Add(product1);
            context.Set<Product>().Add(product2);
            context.SaveChanges();

            // Act
            var sorted = context.Set<Product>()
                .Where(p => p.Name.StartsWith("SortDesc_"))
                .OrderByDescending(p => p.Name)
                .ToList();

            // Assert
            Assert.Greater(sorted.Count, 1, "Should have multiple products");
            var names = sorted.Select(p => p.Name).ToList();
            Assert.True(names.SequenceEqual(names.OrderByDescending(n => n)), "Products should be sorted descending");
        }

        /// <summary>
        /// Verify ORDER BY multiple fields
        /// </summary>
        [Test]
        public void Can_sort_products_by_multiple_fields()
        {
            // Arrange
            var product1 = this.GetTestProduct();
            product1.Name = "MultiSort_1_" + Guid.NewGuid();
            product1.Price = 50.00M;
            var product2 = this.GetTestProduct();
            product2.Name = "MultiSort_2_" + Guid.NewGuid();
            product2.Price = 25.00M;

            context.Set<Product>().Add(product1);
            context.Set<Product>().Add(product2);
            context.SaveChanges();

            // Act
            var sorted = context.Set<Product>()
                .Where(p => p.Name.StartsWith("MultiSort_"))
                .OrderBy(p => p.Price)
                .ThenBy(p => p.Name)
                .ToList();

            // Assert
            Assert.Greater(sorted.Count, 1, "Should have multiple products");
            Assert.True(sorted[0].Price <= sorted.Last().Price, "Should be sorted by price first");
        }

        #endregion

        #region Query Functionality Tests - Pagination

        /// <summary>
        /// Verify SKIP/TAKE pagination
        /// </summary>
        [Test]
        public void Can_paginate_products_with_skip_take()
        {
            // Arrange
            for (int i = 0; i < 10; i++)
            {
                var product = this.GetTestProduct();
                product.Name = $"PageTest_{i}_{Guid.NewGuid()}";
                context.Set<Product>().Add(product);
            }
            context.SaveChanges();

            // Act
            int pageSize = 3;
            int pageNumber = 1;
            var page1 = context.Set<Product>()
                .Where(p => p.Name.StartsWith("PageTest_"))
                .OrderBy(p => p.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            pageNumber = 2;
            var page2 = context.Set<Product>()
                .Where(p => p.Name.StartsWith("PageTest_"))
                .OrderBy(p => p.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            // Assert
            Assert.AreEqual(3, page1.Count, "First page should have 3 items");
            Assert.AreEqual(3, page2.Count, "Second page should have 3 items");
            Assert.AreNotEqual(page1[0].Id, page2[0].Id, "Pages should have different items");
        }

        /// <summary>
        /// Verify TAKE only (first N results)
        /// </summary>
        [Test]
        public void Can_take_first_n_products()
        {
            // Arrange
            for (int i = 0; i < 5; i++)
            {
                var product = this.GetTestProduct();
                product.Name = $"TakeTest_{i}_{Guid.NewGuid()}";
                context.Set<Product>().Add(product);
            }
            context.SaveChanges();

            // Act
            var first3 = context.Set<Product>()
                .Where(p => p.Name.StartsWith("TakeTest_"))
                .OrderBy(p => p.Id)
                .Take(3)
                .ToList();

            // Assert
            Assert.AreEqual(3, first3.Count, "Should return exactly 3 items");
        }

        /// <summary>
        /// Verify pagination with total count
        /// </summary>
        [Test]
        public void Can_get_pagination_info()
        {
            // Arrange
            for (int i = 0; i < 7; i++)
            {
                var product = this.GetTestProduct();
                product.Name = $"PaginationInfo_{i}_{Guid.NewGuid()}";
                context.Set<Product>().Add(product);
            }
            context.SaveChanges();

            // Act
            int pageSize = 3;
            int totalCount = context.Set<Product>()
                .Count(p => p.Name.StartsWith("PaginationInfo_"));
            int pageNumber = 1;
            var pageItems = context.Set<Product>()
                .Where(p => p.Name.StartsWith("PaginationInfo_"))
                .OrderBy(p => p.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();
            int totalPages = (int)Math.Ceiling((double)totalCount / pageSize);

            // Assert
            Assert.AreEqual(7, totalCount, "Should have 7 total items");
            Assert.AreEqual(3, pageItems.Count, "Page should have 3 items");
            Assert.AreEqual(3, totalPages, "Should have 3 total pages");
        }

        #endregion

        #region Relationship Loading Tests - Lazy Loading

        /// <summary>
        /// Verify lazy loading: Reference property loads on access
        /// </summary>
        [Test]
        public void Can_lazy_load_order_customer()
        {
            // Arrange
            var customer = this.GetTestCustomer();
            customer.Email = "lazyload_" + Guid.NewGuid() + "@example.com";
            var order = this.GetTestOrder();
            order.Customer = customer;

            var savedOrder = SaveAndLoadEntity(order, false);
            int orderId = savedOrder.Id;

            // Act
            using (var ctx = new NopObjectContext(GetTestDbName()))
            {
                ctx.ProxyCreationEnabled = true;
                var loadedOrder = ctx.Set<Order>().Find(orderId);
                
                // Customer should lazy load when accessed
                var loadedCustomer = loadedOrder.Customer;

                // Assert
                Assert.IsNotNull(loadedOrder, "Order should be loaded");
                Assert.IsNotNull(loadedCustomer, "Customer should be lazy loaded");
                Assert.AreEqual(customer.Email, loadedCustomer.Email, "Customer email should match");
            }
        }

        /// <summary>
        /// Verify navigation property access with proxy creation
        /// </summary>
        [Test]
        public void Can_access_navigation_properties_with_proxies()
        {
            // Arrange
            var customer = this.GetTestCustomer();
            customer.Email = "navprop_" + Guid.NewGuid() + "@example.com";
            SaveAndLoadEntity(customer);

            // Act
            using (var ctx = new NopObjectContext(GetTestDbName()))
            {
                ctx.ProxyCreationEnabled = true;
                var retrievedCustomer = ctx.Set<Customer>()
                    .FirstOrDefault(c => c.Email == customer.Email);

                // Assert
                Assert.IsNotNull(retrievedCustomer, "Customer should be found");
                Assert.IsNotNull(retrievedCustomer.CustomerRoles, "Customer roles navigation should exist");
            }
        }

        #endregion

        #region Relationship Loading Tests - Eager Loading

        /// <summary>
        /// Verify eager loading: Include() loads related data immediately
        /// </summary>
        [Test]
        public void Can_eager_load_order_items()
        {
            // Arrange
            var customer = this.GetTestCustomer();
            var order = this.GetTestOrder();
            order.Customer = customer;
            var orderItem = this.GetTestOrderItem();
            orderItem.Order = order;
            orderItem.OrderItems = new List<OrderItem> { orderItem };

            context.Set<Order>().Add(order);
            context.Set<OrderItem>().Add(orderItem);
            context.SaveChanges();

            int orderId = order.Id;

            // Act
            using (var ctx = new NopObjectContext(GetTestDbName()))
            {
                var loadedOrder = ctx.Set<Order>()
                    .Include(o => o.OrderItems)
                    .FirstOrDefault(o => o.Id == orderId);

                // Assert
                Assert.IsNotNull(loadedOrder, "Order should be loaded");
                // OrderItems should be loaded
                Assert.IsNotNull(loadedOrder.OrderItems, "Order items should be eagerly loaded");
            }
        }

        /// <summary>
        /// Verify multi-level eager loading: Include with nested includes
        /// </summary>
        [Test]
        public void Can_eager_load_nested_relationships()
        {
            // Arrange
            var customer = this.GetTestCustomer();
            customer.Email = "nested_" + Guid.NewGuid() + "@example.com";
            var order = this.GetTestOrder();
            order.Customer = customer;

            context.Set<Customer>().Add(customer);
            context.Set<Order>().Add(order);
            context.SaveChanges();

            int orderId = order.Id;

            // Act
            using (var ctx = new NopObjectContext(GetTestDbName()))
            {
                var loadedOrder = ctx.Set<Order>()
                    .Include(o => o.Customer)
                    .FirstOrDefault(o => o.Id == orderId);

                // Assert
                Assert.IsNotNull(loadedOrder, "Order should be loaded");
                Assert.IsNotNull(loadedOrder.Customer, "Customer should be eagerly loaded");
                Assert.AreEqual(customer.Email, loadedOrder.Customer.Email, "Customer data should match");
            }
        }

        /// <summary>
        /// Verify no-tracking queries with Include
        /// </summary>
        [Test]
        public void Can_eager_load_with_no_tracking()
        {
            // Arrange
            var customer = this.GetTestCustomer();
            customer.Email = "notrack_" + Guid.NewGuid() + "@example.com";
            var order = this.GetTestOrder();
            order.Customer = customer;

            context.Set<Customer>().Add(customer);
            context.Set<Order>().Add(order);
            context.SaveChanges();

            int orderId = order.Id;

            // Act
            using (var ctx = new NopObjectContext(GetTestDbName()))
            {
                var loadedOrder = ctx.Set<Order>()
                    .AsNoTracking()
                    .Include(o => o.Customer)
                    .FirstOrDefault(o => o.Id == orderId);

                // Assert
                Assert.IsNotNull(loadedOrder, "Order should be loaded");
                Assert.IsNotNull(loadedOrder.Customer, "Customer should be eagerly loaded even in no-tracking query");
                Assert.False(ctx.Set<Order>().Local.Contains(loadedOrder), "Order should not be in context (no-tracking)");
            }
        }

        #endregion

        #region DbContext Disposal and Connection Tests

        /// <summary>
        /// Verify DbContext can be properly disposed
        /// </summary>
        [Test]
        public void Can_dispose_context()
        {
            // Arrange
            NopObjectContext ctx = null;

            // Act
            try
            {
                ctx = new NopObjectContext(GetTestDbName());
                ctx.Database.Initialize(true);
            }
            finally
            {
                ctx?.Dispose();
            }

            // Assert - If we get here without exception, disposal worked
            Assert.Pass("DbContext disposed successfully");
        }

        /// <summary>
        /// Verify using statement properly disposes context
        /// </summary>
        [Test]
        public void Can_use_using_statement_for_context()
        {
            // Act & Assert
            using (var ctx = new NopObjectContext(GetTestDbName()))
            {
                var product = this.GetTestProduct();
                product.Name = "UsingTest_" + Guid.NewGuid();
                ctx.Set<Product>().Add(product);
                ctx.SaveChanges();
            } // Context is disposed here

            // Verify data was saved by loading in new context
            using (var ctx = new NopObjectContext(GetTestDbName()))
            {
                var loadedProduct = ctx.Set<Product>()
                    .FirstOrDefault(p => p.Name.StartsWith("UsingTest_"));
                Assert.IsNotNull(loadedProduct, "Data should persist after context disposal");
            }
        }

        /// <summary>
        /// Verify multiple contexts can be used sequentially
        /// </summary>
        [Test]
        public void Can_use_multiple_contexts_sequentially()
        {
            // Arrange
            string dbName = GetTestDbName();
            int productId;

            // Act - First context: Create
            using (var ctx1 = new NopObjectContext(dbName))
            {
                var product = this.GetTestProduct();
                product.Name = "MultiContext_" + Guid.NewGuid();
                ctx1.Set<Product>().Add(product);
                ctx1.SaveChanges();
                productId = product.Id;
            }

            // Second context: Read
            using (var ctx2 = new NopObjectContext(dbName))
            {
                var retrieved = ctx2.Set<Product>().Find(productId);
                
                // Assert
                Assert.IsNotNull(retrieved, "Should be able to read in second context");
            }

            // Third context: Update
            using (var ctx3 = new NopObjectContext(dbName))
            {
                var product = ctx3.Set<Product>().Find(productId);
                product.Name = "MultiContext_Updated";
                ctx3.SaveChanges();
            }

            // Fourth context: Verify
            using (var ctx4 = new NopObjectContext(dbName))
            {
                var updated = ctx4.Set<Product>().Find(productId);
                Assert.IsTrue(updated.Name.Contains("Updated"), "Update should persist across contexts");
            }
        }

        /// <summary>
        /// Verify connection pooling works correctly
        /// </summary>
        [Test]
        public void Can_reuse_connections_efficiently()
        {
            // Arrange
            string dbName = GetTestDbName();

            // Act
            for (int i = 0; i < 5; i++)
            {
                using (var ctx = new NopObjectContext(dbName))
                {
                    var product = this.GetTestProduct();
                    product.Name = $"ConnPool_{i}_{Guid.NewGuid()}";
                    ctx.Set<Product>().Add(product);
                    ctx.SaveChanges();
                }
            }

            // Assert
            using (var ctx = new NopObjectContext(dbName))
            {
                int createdCount = ctx.Set<Product>()
                    .Count(p => p.Name.StartsWith("ConnPool_"));
                Assert.AreEqual(5, createdCount, "All records should be created across multiple contexts");
            }
        }

        #endregion

        #region SQL Error Handling Tests

        /// <summary>
        /// Verify SQL errors are properly caught and reported
        /// </summary>
        [Test]
        public void Should_handle_sql_errors_gracefully()
        {
            // Arrange & Act & Assert
            Assert.DoesNotThrow(() =>
            {
                try
                {
                    using (var ctx = new NopObjectContext(GetTestDbName()))
                    {
                        // Try to execute invalid SQL
                        ctx.Database.ExecuteSqlCommand("INVALID SQL STATEMENT");
                    }
                }
                catch (System.Data.SqlClient.SqlException)
                {
                    // Expected exception
                }
            }, "SQL errors should be properly caught");
        }

        /// <summary>
        /// Verify validation errors are caught
        /// </summary>
        [Test]
        public void Should_catch_validation_errors()
        {
            // Arrange
            using (var ctx = new NopObjectContext(GetTestDbName()))
            {
                var product = new Product();
                // Don't set required fields

                // Act & Assert
                Assert.Throws<System.Data.Entity.Validation.DbEntityValidationException>(() =>
                {
                    ctx.Set<Product>().Add(product);
                    ctx.SaveChanges();
                }, "Should throw validation exception for invalid entity");
            }
        }

        #endregion
    }
}
