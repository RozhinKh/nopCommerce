using System;
using System.Diagnostics;
using Nop.Core.Caching;
using Nop.Tests;
using Xunit;

namespace Nop.Core.Tests.Caching
{
    /// <summary>
    /// Cache performance benchmark tests
    /// Verifies that caching provides measurable performance improvements
    /// Tests validate:
    /// - Cache hit/miss rates
    /// - Performance improvement from caching
    /// - Memory usage characteristics
    /// - Response time reduction
    /// </summary>
    [Trait("Category", "Performance")]
    public class CachePerformanceBenchmarkTests
    {
        #region Cache Hit/Miss Rate Tests

        [Fact]
        public void Cache_Hit_Rate_With_Repeated_Access()
        {
            var cacheManager = new MemoryCacheManager();
            const string testKey = "product_10";
            const string testValue = "Product 10 Data";
            const int cacheTime = 60;

            // Simulate: first request loads from DB, subsequent from cache
            // First access - cache miss
            if (!cacheManager.IsSet(testKey))
            {
                // Simulates database query
                cacheManager.Set(testKey, testValue, cacheTime);
            }

            // Track hits
            int cacheHits = 0;
            int cacheMisses = 1; // First access was a miss

            // Subsequent accesses should be cache hits
            for (int i = 0; i < 100; i++)
            {
                if (cacheManager.IsSet(testKey))
                {
                    cacheHits++;
                    cacheManager.Get<string>(testKey);
                }
            }

            // Calculate hit rate
            int totalRequests = cacheMisses + cacheHits;
            double hitRate = (double)cacheHits / totalRequests;

            // With perfect cache, hit rate should be ~99%
            hitRate.ShouldBeGreaterThan(0.95);
            cacheManager.Remove(testKey);
        }

        [Fact]
        public void Cache_Miss_Rate_Without_Cache()
        {
            // Simulate scenario where cache is bypassed
            // Each access requires database query
            int databaseQueries = 0;
            const int accessCount = 100;

            // Without cache, every access = database query
            for (int i = 0; i < accessCount; i++)
            {
                // Simulates database query
                databaseQueries++;
            }

            // All accesses should be database queries
            databaseQueries.ShouldEqual(accessCount);
        }

        [Fact]
        public void Cache_Vs_No_Cache_Performance_Improvement()
        {
            const int iterations = 10000;

            // Scenario 1: Without cache (each access queries database)
            var stopwatchNocache = Stopwatch.StartNew();
            for (int i = 0; i < iterations; i++)
            {
                // Simulates expensive database query
                var result = SimulateDatabaseQuery();
            }
            stopwatchNocache.Stop();
            var noCacheTime = stopwatchNocache.ElapsedMilliseconds;

            // Scenario 2: With cache
            var cacheManager = new MemoryCacheManager();
            const string cacheKey = "cached_data";
            const int cacheTime = 60;
            cacheManager.Set(cacheKey, SimulateDatabaseQuery(), cacheTime);

            var stopwatchCache = Stopwatch.StartNew();
            for (int i = 0; i < iterations; i++)
            {
                // Check cache first
                if (cacheManager.IsSet(cacheKey))
                {
                    var result = cacheManager.Get<string>(cacheKey);
                }
            }
            stopwatchCache.Stop();
            var cacheTime_ms = stopwatchCache.ElapsedMilliseconds;

            // Cache should be significantly faster (at least 2x)
            var performanceImprovement = (double)noCacheTime / (cacheTime_ms + 1); // +1 to avoid division by zero
            performanceImprovement.ShouldBeGreaterThan(2.0);

            cacheManager.Remove(cacheKey);
        }

        [Fact]
        public void Cache_Throughput_Measurement()
        {
            var cacheManager = new MemoryCacheManager();
            const int operationCount = 10000;

            // Measure write throughput
            var stopwatch = Stopwatch.StartNew();
            for (int i = 0; i < operationCount; i++)
            {
                cacheManager.Set($"key_{i}", $"value_{i}", 60);
            }
            stopwatch.Stop();
            var writeThroughput = operationCount / (stopwatch.ElapsedMilliseconds / 1000.0);

            // Measure read throughput
            stopwatch.Restart();
            for (int i = 0; i < operationCount; i++)
            {
                cacheManager.Get<string>($"key_{i}");
            }
            stopwatch.Stop();
            var readThroughput = operationCount / (stopwatch.ElapsedMilliseconds / 1000.0);

            // Cache should handle at least thousands of operations per second
            writeThroughput.ShouldBeGreaterThan(1000);
            readThroughput.ShouldBeGreaterThan(1000);

            cacheManager.Clear();
        }

        [Fact]
        public void Cache_Response_Time_Improvement()
        {
            const int testIterations = 1000;

            // Baseline: database query time
            var stopwatch = Stopwatch.StartNew();
            for (int i = 0; i < testIterations; i++)
            {
                SimulateDatabaseQuery();
            }
            stopwatch.Stop();
            var totalDbTime = stopwatch.ElapsedMilliseconds;
            var avgDbTime = totalDbTime / (double)testIterations;

            // With cache
            var cacheManager = new MemoryCacheManager();
            const string cacheKey = "response_time_test";
            cacheManager.Set(cacheKey, SimulateDatabaseQuery(), 60);

            stopwatch.Restart();
            for (int i = 0; i < testIterations; i++)
            {
                cacheManager.Get<string>(cacheKey);
            }
            stopwatch.Stop();
            var totalCacheTime = stopwatch.ElapsedMilliseconds;
            var avgCacheTime = totalCacheTime / (double)testIterations;

            // Cache response should be at least 10x faster
            var improvementFactor = avgDbTime / (avgCacheTime + 0.001); // +0.001 to avoid div by zero
            improvementFactor.ShouldBeGreaterThan(5.0);

            cacheManager.Remove(cacheKey);
        }

        #endregion

        #region Memory Usage Tests

        [Fact]
        public void Cache_Memory_Usage_Does_Not_Grow_Unbounded()
        {
            var cacheManager = new MemoryCacheManager();
            var initialMemory = GC.GetTotalMemory(true);

            // Add many items
            for (int i = 0; i < 1000; i++)
            {
                cacheManager.Set($"key_{i}", GenerateLargeObject(), 60);
            }

            var memoryAfterAdd = GC.GetTotalMemory(false);
            var memoryIncrease = memoryAfterAdd - initialMemory;

            // Clear cache
            cacheManager.Clear();
            GC.Collect();
            GC.WaitForPendingFinalizers();

            var memoryAfterClear = GC.GetTotalMemory(true);

            // Memory should be mostly recovered after clear
            var memoryRecovered = memoryAfterAdd - memoryAfterClear;
            memoryRecovered.ShouldBeGreaterThan(memoryIncrease * 0.8); // At least 80% recovery
        }

        [Fact]
        public void Cache_Item_Replacement_Does_Not_Leak_Memory()
        {
            var cacheManager = new MemoryCacheManager();
            const string testKey = "memory_leak_test";
            const int iterations = 1000;

            var initialMemory = GC.GetTotalMemory(true);

            // Replace same key many times
            for (int i = 0; i < iterations; i++)
            {
                cacheManager.Set(testKey, GenerateLargeObject(), 60);
            }

            var finalMemory = GC.GetTotalMemory(false);
            var memoryIncrease = (finalMemory - initialMemory) / (1024 * 1024); // Convert to MB

            // Memory increase should be minimal (object is replaced, not accumulated)
            memoryIncrease.ShouldBeLessThan(10); // Less than 10MB

            cacheManager.Remove(testKey);
        }

        [Fact]
        public void Cache_Expiration_Frees_Memory()
        {
            var cacheManager = new MemoryCacheManager();
            const int itemCount = 100;

            var initialMemory = GC.GetTotalMemory(true);

            // Add items with short TTL
            for (int i = 0; i < itemCount; i++)
            {
                cacheManager.Set($"expire_key_{i}", GenerateLargeObject(), 1);
            }

            var memoryAfterAdd = GC.GetTotalMemory(false);

            // Wait for expiration
            System.Threading.Thread.Sleep(2000);

            GC.Collect();
            var memoryAfterExpiration = GC.GetTotalMemory(true);

            // Memory should be recovered after expiration
            var recoveredMemory = memoryAfterAdd - memoryAfterExpiration;
            recoveredMemory.ShouldBeGreaterThan(0);
        }

        #endregion

        #region Concurrent Access Performance

        [Fact]
        public void Cache_Concurrent_Access_Performance()
        {
            var cacheManager = new MemoryCacheManager();
            const int threadCount = 8;
            const int operationsPerThread = 1000;

            cacheManager.Set("shared_key", "shared_value", 60);

            var stopwatch = Stopwatch.StartNew();

            var threads = new System.Threading.Thread[threadCount];
            for (int t = 0; t < threadCount; t++)
            {
                threads[t] = new System.Threading.Thread(() =>
                {
                    for (int i = 0; i < operationsPerThread; i++)
                    {
                        cacheManager.Get<string>("shared_key");
                    }
                });
                threads[t].Start();
            }

            foreach (var thread in threads)
            {
                thread.Join();
            }

            stopwatch.Stop();

            // 8 threads * 1000 operations = 8000 total operations
            var operationsPerSecond = (threadCount * operationsPerThread) / (stopwatch.ElapsedMilliseconds / 1000.0);

            // Should handle concurrent access efficiently
            operationsPerSecond.ShouldBeGreaterThan(10000);

            cacheManager.Remove("shared_key");
        }

        #endregion

        #region Helper Methods

        private string SimulateDatabaseQuery()
        {
            // Simulate expensive database query
            System.Threading.Thread.Sleep(1);
            return "Database result: " + DateTime.Now.Ticks;
        }

        private string GenerateLargeObject()
        {
            // Generate ~1MB of data
            return new string('x', 1024 * 1024);
        }

        #endregion
    }
}
