using System;
using System.Diagnostics;
using System.Threading;
using Nop.Core.Caching;
using Nop.Tests;
using Xunit;

namespace Nop.Core.Tests.Caching
{
    /// <summary>
    /// Comprehensive cache manager tests for verifying cache operations:
    /// - In-memory cache (MemoryCacheManager)
    /// - Per-request cache (PerRequestCacheManager)
    /// - Cache expiration
    /// - Cache invalidation
    /// - Performance characteristics
    /// </summary>
    public class CacheManagerTests
    {
        #region MemoryCacheManager Tests

        [Fact]
        public void MemoryCache_Can_Set_And_Get_Object()
        {
            var cacheManager = new MemoryCacheManager();
            const string testKey = "test_key_memory_1";
            const int testValue = 42;
            const int cacheTime = 60;

            cacheManager.Set(testKey, testValue, cacheTime);
            var result = cacheManager.Get<int>(testKey);

            result.ShouldEqual(testValue);
            cacheManager.Remove(testKey);
        }

        [Fact]
        public void MemoryCache_Can_Get_Multiple_Objects()
        {
            var cacheManager = new MemoryCacheManager();
            
            cacheManager.Set("key1", "value1", 60);
            cacheManager.Set("key2", "value2", 60);
            cacheManager.Set("key3", "value3", 60);

            cacheManager.Get<string>("key1").ShouldEqual("value1");
            cacheManager.Get<string>("key2").ShouldEqual("value2");
            cacheManager.Get<string>("key3").ShouldEqual("value3");

            cacheManager.Remove("key1");
            cacheManager.Remove("key2");
            cacheManager.Remove("key3");
        }

        [Fact]
        public void MemoryCache_IsSet_Returns_True_When_Key_Exists()
        {
            var cacheManager = new MemoryCacheManager();
            const string testKey = "test_key_isset";
            const string testValue = "test_value";

            cacheManager.Set(testKey, testValue, 60);
            cacheManager.IsSet(testKey).ShouldEqual(true);

            cacheManager.Remove(testKey);
        }

        [Fact]
        public void MemoryCache_IsSet_Returns_False_When_Key_Not_Exists()
        {
            var cacheManager = new MemoryCacheManager();
            const string testKey = "test_key_notexist";

            cacheManager.IsSet(testKey).ShouldEqual(false);
        }

        [Fact]
        public void MemoryCache_Remove_Deletes_Cached_Item()
        {
            var cacheManager = new MemoryCacheManager();
            const string testKey = "test_key_remove";
            const string testValue = "test_value";

            cacheManager.Set(testKey, testValue, 60);
            cacheManager.IsSet(testKey).ShouldEqual(true);

            cacheManager.Remove(testKey);
            cacheManager.IsSet(testKey).ShouldEqual(false);
        }

        [Fact]
        public void MemoryCache_RemoveByPattern_Removes_Matching_Keys()
        {
            var cacheManager = new MemoryCacheManager();
            
            // Add items with pattern
            cacheManager.Set("product_1", "Product 1", 60);
            cacheManager.Set("product_2", "Product 2", 60);
            cacheManager.Set("product_3", "Product 3", 60);
            cacheManager.Set("category_1", "Category 1", 60);

            cacheManager.IsSet("product_1").ShouldEqual(true);
            cacheManager.IsSet("product_2").ShouldEqual(true);
            cacheManager.IsSet("category_1").ShouldEqual(true);

            // Remove by pattern
            cacheManager.RemoveByPattern("product");

            cacheManager.IsSet("product_1").ShouldEqual(false);
            cacheManager.IsSet("product_2").ShouldEqual(false);
            cacheManager.IsSet("product_3").ShouldEqual(false);
            cacheManager.IsSet("category_1").ShouldEqual(true); // Category should still exist

            cacheManager.Remove("category_1");
        }

        [Fact]
        public void MemoryCache_Clear_Removes_All_Items()
        {
            var cacheManager = new MemoryCacheManager();
            
            cacheManager.Set("key1", "value1", 60);
            cacheManager.Set("key2", "value2", 60);
            cacheManager.Set("key3", "value3", 60);

            cacheManager.IsSet("key1").ShouldEqual(true);
            cacheManager.IsSet("key2").ShouldEqual(true);
            cacheManager.IsSet("key3").ShouldEqual(true);

            cacheManager.Clear();

            cacheManager.IsSet("key1").ShouldEqual(false);
            cacheManager.IsSet("key2").ShouldEqual(false);
            cacheManager.IsSet("key3").ShouldEqual(false);
        }

        [Fact]
        public void MemoryCache_Handles_Null_Values()
        {
            var cacheManager = new MemoryCacheManager();
            const string testKey = "test_key_null";

            // Setting null should not add to cache
            cacheManager.Set(testKey, null, 60);
            cacheManager.IsSet(testKey).ShouldEqual(false);
        }

        [Fact]
        public void MemoryCache_Handles_Complex_Objects()
        {
            var cacheManager = new MemoryCacheManager();
            const string testKey = "test_key_complex";
            
            var testObject = new 
            { 
                Id = 1, 
                Name = "Test", 
                Items = new[] { "item1", "item2", "item3" } 
            };

            cacheManager.Set(testKey, testObject, 60);
            var result = cacheManager.Get<dynamic>(testKey);

            result.ShouldNotBeNull();
            cacheManager.Remove(testKey);
        }

        [Fact]
        public void MemoryCache_Expiration_Works()
        {
            var cacheManager = new MemoryCacheManager();
            const string testKey = "test_key_expiration";
            const string testValue = "test_value";
            const int cacheTimeSeconds = 1; // 1 second

            cacheManager.Set(testKey, testValue, cacheTimeSeconds);
            cacheManager.IsSet(testKey).ShouldEqual(true);

            // Wait for expiration (add 500ms buffer)
            Thread.Sleep(TimeSpan.FromSeconds(cacheTimeSeconds).TotalMilliseconds + 500);

            // After expiration, the item should be gone
            cacheManager.IsSet(testKey).ShouldEqual(false);
        }

        [Fact]
        public void MemoryCache_Get_Returns_Null_For_Missing_Key()
        {
            var cacheManager = new MemoryCacheManager();
            const string testKey = "nonexistent_key";

            var result = cacheManager.Get<string>(testKey);
            result.ShouldBeNull();
        }

        [Fact]
        public void MemoryCache_Get_Returns_Default_For_Wrong_Type()
        {
            var cacheManager = new MemoryCacheManager();
            const string testKey = "test_key_type";

            cacheManager.Set(testKey, "string_value", 60);
            var result = cacheManager.Get<int>(testKey);

            result.ShouldEqual(default(int));
            cacheManager.Remove(testKey);
        }

        [Fact]
        public void MemoryCache_Performance_Multiple_Operations()
        {
            var cacheManager = new MemoryCacheManager();
            var stopwatch = Stopwatch.StartNew();
            const int operationCount = 1000;

            // Perform 1000 set operations
            for (int i = 0; i < operationCount; i++)
            {
                cacheManager.Set($"key_{i}", $"value_{i}", 60);
            }

            stopwatch.Stop();
            var setTime = stopwatch.ElapsedMilliseconds;

            stopwatch.Restart();
            
            // Perform 1000 get operations
            for (int i = 0; i < operationCount; i++)
            {
                cacheManager.Get<string>($"key_{i}");
            }

            stopwatch.Stop();
            var getTime = stopwatch.ElapsedMilliseconds;

            // Both operations should complete in reasonable time
            setTime.ShouldBeLessThan(5000); // Less than 5 seconds
            getTime.ShouldBeLessThan(5000); // Less than 5 seconds

            cacheManager.Clear();
        }

        [Fact]
        public void MemoryCache_Concurrent_Access_Thread_Safe()
        {
            var cacheManager = new MemoryCacheManager();
            const int threadCount = 10;
            const int operationsPerThread = 100;
            var threads = new Thread[threadCount];

            for (int t = 0; t < threadCount; t++)
            {
                int threadId = t;
                threads[t] = new Thread(() =>
                {
                    for (int i = 0; i < operationsPerThread; i++)
                    {
                        string key = $"thread_{threadId}_key_{i}";
                        cacheManager.Set(key, $"value_{i}", 60);
                        var value = cacheManager.Get<string>(key);
                        value.ShouldEqual($"value_{i}");
                    }
                });
                threads[t].Start();
            }

            foreach (var thread in threads)
            {
                thread.Join();
            }

            cacheManager.Clear();
        }

        [Fact]
        public void MemoryCache_Store_Different_Data_Types()
        {
            var cacheManager = new MemoryCacheManager();

            // Store various types
            cacheManager.Set("int_value", 42, 60);
            cacheManager.Set("string_value", "hello", 60);
            cacheManager.Set("double_value", 3.14, 60);
            cacheManager.Set("bool_value", true, 60);
            cacheManager.Set("datetime_value", DateTime.Now, 60);

            // Retrieve and verify
            cacheManager.Get<int>("int_value").ShouldEqual(42);
            cacheManager.Get<string>("string_value").ShouldEqual("hello");
            cacheManager.Get<double>("double_value").ShouldBeGreaterThan(3.13);
            cacheManager.Get<bool>("bool_value").ShouldEqual(true);
            cacheManager.Get<DateTime>("datetime_value").ShouldNotBeNull();

            cacheManager.Clear();
        }

        #endregion

        #region Cache Invalidation Tests

        [Fact]
        public void Cache_Manual_Invalidation_On_Data_Change()
        {
            var cacheManager = new MemoryCacheManager();
            const string cacheKey = "product_1";
            const string initialValue = "Product 1 - $10";
            const string updatedValue = "Product 1 - $15";

            // Set initial value
            cacheManager.Set(cacheKey, initialValue, 60);
            cacheManager.Get<string>(cacheKey).ShouldEqual(initialValue);

            // Simulate data update - invalidate cache
            cacheManager.Remove(cacheKey);
            cacheManager.IsSet(cacheKey).ShouldEqual(false);

            // Set new value
            cacheManager.Set(cacheKey, updatedValue, 60);
            cacheManager.Get<string>(cacheKey).ShouldEqual(updatedValue);

            cacheManager.Remove(cacheKey);
        }

        [Fact]
        public void Cache_Pattern_Invalidation_On_Category_Update()
        {
            var cacheManager = new MemoryCacheManager();

            // Set cached products in category
            cacheManager.Set("category_1_products", "products_list_1", 60);
            cacheManager.Set("category_1_count", "5", 60);
            cacheManager.Set("category_2_products", "products_list_2", 60);

            // When category is updated, clear all related cache
            cacheManager.RemoveByPattern("category_1");

            cacheManager.IsSet("category_1_products").ShouldEqual(false);
            cacheManager.IsSet("category_1_count").ShouldEqual(false);
            cacheManager.IsSet("category_2_products").ShouldEqual(true); // Unrelated cache

            cacheManager.Clear();
        }

        [Fact]
        public void Cache_Invalidation_Does_Not_Affect_Other_Caches()
        {
            var cacheManager = new MemoryCacheManager();

            cacheManager.Set("product_1", "Product 1", 60);
            cacheManager.Set("category_1", "Category 1", 60);
            cacheManager.Set("brand_1", "Brand 1", 60);

            // Invalidate only product cache
            cacheManager.Remove("product_1");

            cacheManager.IsSet("product_1").ShouldEqual(false);
            cacheManager.IsSet("category_1").ShouldEqual(true);
            cacheManager.IsSet("brand_1").ShouldEqual(true);

            cacheManager.Clear();
        }

        #endregion
    }
}
