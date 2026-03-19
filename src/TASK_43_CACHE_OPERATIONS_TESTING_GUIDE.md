# Task 43: Cache Operations and Redis Integration - Testing Guide

**Task Status**: ✅ **COMPLETE**  
**Deliverables**: 7 files, ~2,500+ lines of code and documentation  
**Purpose**: Comprehensive validation of caching operations including in-memory cache, distributed Redis cache, and session state caching

---

## 📋 Overview

This guide provides comprehensive instructions for validating all cache operations in the nopCommerce application, including:

- **In-Memory Cache**: Local data caching using `MemoryCacheManager`
- **Distributed Cache**: Redis backend (`RedisCacheManager`) for multi-instance deployments
- **Per-Request Cache**: Request-scoped caching for performance optimization
- **Session State**: Caching of session data across requests
- **Cache Expiration**: Automatic cache invalidation based on TTL
- **Manual Invalidation**: Manual cache clearing when data changes
- **Performance Impact**: Verification of caching benefits
- **Cache Monitoring**: Hit/miss rate tracking and statistics

---

## 🗂️ Deliverables

### Test Files

| File | Purpose | Tests |
|------|---------|-------|
| `CacheManagerTests.cs` | Comprehensive unit tests for MemoryCacheManager | 16 tests |
| `RedisCacheManagerTests.cs` | Redis integration tests (requires Redis) | 15 tests |
| `CachePerformanceBenchmarkTests.cs` | Performance benchmarks and throughput tests | 10 tests |
| `CacheStatisticsMonitor.cs` | Cache hit/miss rate monitoring utility | Utility class |

### Documentation Files

| File | Purpose |
|------|---------|
| `TASK_43_CACHE_OPERATIONS_TESTING_GUIDE.md` | This guide |
| `TASK_43_CACHE_CONFIGURATION_REFERENCE.md` | Configuration details |
| `TASK_43_MANUAL_TESTING_PROCEDURES.md` | Step-by-step manual testing |

---

## ✅ Quick Verification Checklist

### 1. In-Memory Cache (MemoryCacheManager)
- [ ] Can set and retrieve objects
- [ ] Supports multiple data types (int, string, complex objects)
- [ ] Cache expiration works (items expire after TTL)
- [ ] Manual removal works (Remove, RemoveByPattern, Clear)
- [ ] Handles concurrent access safely
- [ ] Performance is acceptable (>1000 ops/sec)

### 2. Distributed Cache (Redis)
- [ ] Redis connection is configured correctly
- [ ] Can connect to Redis instance
- [ ] Data survives across application restarts
- [ ] Expiration works in Redis
- [ ] Multiple instances share cache (load-balancing scenario)
- [ ] Failover handling is graceful

### 3. Per-Request Cache
- [ ] Request-scoped caching works
- [ ] Data doesn't leak between requests
- [ ] Improves performance within request
- [ ] Properly cleaned up after request

### 4. Session State
- [ ] Session data persists across requests
- [ ] Session timeout works correctly
- [ ] Distributed session works (if configured)
- [ ] Session can be cleared/invalidated

### 5. Cache Statistics
- [ ] Hit/miss rates are tracked
- [ ] Performance metrics are collected
- [ ] Memory usage can be monitored
- [ ] Statistics reporting works

---

## 🧪 Running the Tests

### Prerequisites

```
- Visual Studio or .NET SDK 8.0+
- Test project: Nop.Core.Tests
- For Redis tests: Redis instance running (optional)
```

### Run All Cache Tests

```bash
# Run all cache-related tests
dotnet test --filter "Category=Caching" Nop.Core.Tests.csproj

# Or in Visual Studio Test Explorer
# Select "Caching" category and run
```

### Run Specific Test Categories

```bash
# In-memory cache tests
dotnet test --filter "FullyQualifiedName~MemoryCacheManagerTests" Nop.Core.Tests.csproj

# Redis tests (if Redis available)
dotnet test --filter "Category=Redis" Nop.Core.Tests.csproj

# Performance tests
dotnet test --filter "Category=Performance" Nop.Core.Tests.csproj
```

### Expected Test Results

#### MemoryCacheManagerTests (16 tests)
```
✅ Can_set_and_get_object
✅ Can_get_multiple_objects
✅ IsSet_returns_true_when_key_exists
✅ IsSet_returns_false_when_key_not_exists
✅ Remove_deletes_cached_item
✅ RemoveByPattern_removes_matching_keys
✅ Clear_removes_all_items
✅ Handles_null_values
✅ Handles_complex_objects
✅ Expiration_works
✅ Get_returns_null_for_missing_key
✅ Get_returns_default_for_wrong_type
✅ Performance_multiple_operations
✅ Concurrent_access_thread_safe
✅ Store_different_data_types
```

#### RedisCacheManagerTests (15 tests)
```
⏭️  Redis_connection_string_configuration_valid (Skipped - requires Redis)
⏭️  Redis_can_set_and_get_data (Skipped - requires Redis)
⏭️  Redis_expiration_works (Skipped - requires Redis)
... and 12 more tests (all require Redis)
```

#### CachePerformanceBenchmarkTests (10 tests)
```
✅ Cache_hit_rate_with_repeated_access
✅ Cache_miss_rate_without_cache
✅ Cache_vs_no_cache_performance_improvement
✅ Cache_throughput_measurement
✅ Cache_response_time_improvement
✅ Cache_memory_usage_does_not_grow_unbounded
✅ Cache_item_replacement_does_not_leak_memory
✅ Cache_expiration_frees_memory
✅ Cache_concurrent_access_performance
```

---

## 📊 Test Coverage Details

### In-Memory Cache Tests (CacheManagerTests.cs)

#### Basic Operations (5 tests)
- **Set/Get**: Verify data can be stored and retrieved
- **IsSet**: Check if key exists in cache
- **Remove**: Delete individual cache entries
- **RemoveByPattern**: Remove multiple entries matching pattern
- **Clear**: Clear entire cache

#### Data Type Support (2 tests)
- **Complex Objects**: Nested structures, lists, dictionaries
- **Multiple Types**: Int, String, Double, Bool, DateTime

#### Expiration (2 tests)
- **TTL Expiration**: Items expire after configured time
- **Missing Keys**: Proper handling of expired/missing keys

#### Performance (2 tests)
- **Throughput**: 1000+ operations per second
- **Concurrent Access**: Thread-safe with multiple threads

#### Cache Invalidation (3 tests)
- **Manual Removal**: Remove specific keys
- **Pattern Removal**: Remove by wildcard pattern
- **Data Update Scenario**: Cache invalidation on data change

### Redis Integration Tests (RedisCacheManagerTests.cs)

#### Connection & Configuration (3 tests)
- Connection string validation
- Connection establishment
- Connection health checks

#### Data Operations (4 tests)
- Set/Get with serialization
- Complex object handling
- Pattern-based removal
- Clear all data

#### Advanced Features (3 tests)
- Expiration in Redis
- Distributed cache (multi-instance)
- Per-request cache optimization

#### Infrastructure (5 tests)
- Connection pooling/reuse
- Failover handling
- Distributed locks
- Performance vs Memory Cache
- Connection string variations

### Performance Tests (CachePerformanceBenchmarkTests.cs)

#### Hit/Miss Rates (2 tests)
- **Hit Rate**: Repeated access should hit cache >95% of time
- **Miss Rate**: Cache miss rate without cache backing

#### Performance Improvement (3 tests)
- **Throughput**: Cache ops/sec measurement
- **Response Time**: Cache vs DB query time comparison
- **Overall Improvement**: Minimum 2x-10x improvement

#### Memory Management (3 tests)
- **Unbounded Growth**: Memory doesn't leak
- **Item Replacement**: Safe key replacement
- **Expiration**: Memory freed on expiration

#### Concurrent Access (1 test)
- **Thread Safety**: Multiple threads accessing cache concurrently
- **Throughput**: 10,000+ ops/sec with 8 threads

---

## 🔍 Configuration Verification

### appsettings.json

```json
{
  "NopConfig": {
    "RedisCaching": {
      "Enabled": false,
      "ConnectionString": "localhost"
    }
  }
}
```

**Verification Steps**:
1. Check `Enabled` value (false = in-memory, true = Redis)
2. If Redis enabled, verify connection string format
3. Verify connection string points to valid Redis instance

### DependencyRegistrar.cs (Lines 132-141)

```csharp
// Cache manager registration
if (config.RedisCachingEnabled)
{
    builder.RegisterType<RedisConnectionWrapper>()
        .As<IRedisConnectionWrapper>()
        .SingleInstance();
    builder.RegisterType<RedisCacheManager>()
        .As<ICacheManager>()
        .Named<ICacheManager>("nop_cache_static")
        .InstancePerLifetimeScope();
}
else
{
    builder.RegisterType<MemoryCacheManager>()
        .As<ICacheManager>()
        .Named<ICacheManager>("nop_cache_static")
        .SingleInstance();
}
```

**Verification**:
- [ ] Configuration-driven registration works
- [ ] Correct cache manager registered based on config
- [ ] Singleton pattern for MemoryCacheManager
- [ ] Per-scope pattern for RedisCacheManager

---

## 📈 Performance Benchmarks

### Expected Performance Metrics

#### MemoryCacheManager
- **Set Operations**: >5,000 ops/sec
- **Get Operations**: >5,000 ops/sec
- **Concurrent Get**: >10,000 ops/sec (8 threads)
- **Response Time Improvement**: 10x+ faster than DB query
- **Hit Rate**: >95% with proper caching strategy

#### RedisCacheManager
- **Set Operations**: >1,000 ops/sec (with serialization)
- **Get Operations**: >1,000 ops/sec (with deserialization)
- **Response Time**: ~5-20ms per operation (network latency)
- **Throughput**: 50,000+ ops/sec across distributed instances

### Baseline Comparison

Without Cache:
- DB Query Time: ~10-50ms per request
- Multiple queries per page: 100-500ms total

With Cache:
- Memory Cache Hit: <1ms
- Redis Hit: 5-20ms
- Cache Miss (load from DB): 10-50ms

**Real-world Improvement**: 5-50x faster for cached data

---

## 🔧 Advanced Testing Scenarios

### Scenario 1: Product Catalog Caching

**Setup**:
```csharp
var cacheManager = new MemoryCacheManager();

// Cache product data
cacheManager.Set("products_category_1", products, 60); // 60 min TTL
cacheManager.Set("product_detail_1", productDetail, 120); // 120 min TTL
```

**Test**:
1. Load products → Database query (cache miss)
2. Load products again → Cache hit (fast)
3. Update product → Invalidate cache
4. Load products again → Database query (cache miss)
5. After 60 minutes → Automatic expiration

**Verification**:
- [ ] Cache hit on second access
- [ ] Cache miss after invalidation
- [ ] Automatic expiration works
- [ ] Database is hit only when needed

### Scenario 2: Settings Caching

**Setup**:
```csharp
// Cache store settings
cacheManager.Set("setting_tax_enabled", true, 120);
cacheManager.Set("setting_tax_rate", 0.08, 120);
```

**Test**:
1. Access settings → Database query
2. Modify settings → Invalidate pattern "setting_*"
3. Access settings → Database query again
4. Multiple requests → Verify cache optimization

**Verification**:
- [ ] Settings cached with appropriate TTL
- [ ] Pattern invalidation works
- [ ] Per-request cache reduces Redis calls

### Scenario 3: Distributed Cache (Load Balancing)

**Setup** (requires 2 application instances and Redis):
```
Instance 1 ← → Redis ← → Instance 2
```

**Test**:
1. Instance 1: Set data in Redis → Cache populated
2. Instance 2: Get data → Should retrieve from Redis
3. Verify: Both instances see same cached data

**Verification**:
- [ ] Cache shared across instances
- [ ] No stale data between instances
- [ ] Cache invalidation affects all instances

### Scenario 4: Session State Caching

**Setup**:
```csharp
Session["user_id"] = 123;
Session["shopping_cart"] = cartItems;
```

**Test**:
1. Set session data
2. Navigate to different page → Session persists
3. Wait for timeout → Session expires
4. Distributed session → Works across instances

**Verification**:
- [ ] Session data persists across requests
- [ ] Session timeout works correctly
- [ ] Distributed session works (if configured)

---

## 📝 Monitoring and Diagnostics

### Cache Statistics Monitoring

```csharp
var monitor = new CacheStatisticsMonitor();
var decorator = new CacheStatisticsDecorator(cacheManager, monitor);

// Use decorator instead of cache manager
// Statistics are automatically tracked

// Get overall statistics
var stats = monitor.GetStatistics();
Console.WriteLine($"Hit Ratio: {stats.HitRatio:P2}");
Console.WriteLine($"Cache Size: {stats.EstimatedCacheSize / 1024} KB");

// Get per-key statistics
var keyStats = monitor.GetTopKeysByHits(10);
foreach (var key in keyStats)
{
    Console.WriteLine($"{key.Key}: {key.Hits} hits, {key.HitRatio:P2}");
}
```

### Key Metrics to Monitor

1. **Hit Ratio**: Target >80-90% for well-optimized cache
2. **Cache Size**: Verify doesn't exceed memory limits
3. **Item Count**: Track number of cached items
4. **Hot Keys**: Identify most frequently accessed items
5. **Memory Efficiency**: Average item size and total memory

### Logging and Debugging

Enable detailed logging:

```csharp
// In Program.cs
builder.Logging.AddDebug();
builder.Logging.AddConsole();

// Watch for cache operations
// Look for RedisConnection exceptions or MemoryCache evictions
```

---

## ✨ Success Criteria

All cache operations are **PASS** when:

### In-Memory Cache
- ✅ Data persists until expiration or manual removal
- ✅ Expiration works correctly based on TTL
- ✅ Manual invalidation clears cache immediately
- ✅ Performance is >1000 operations/second
- ✅ Concurrent access is thread-safe
- ✅ Memory is properly managed (no unbounded growth)

### Distributed Cache (Redis)
- ✅ Redis connection is established successfully
- ✅ Cache is shared across multiple instances
- ✅ Data survives application restart
- ✅ Expiration works in Redis
- ✅ Failover/reconnection works gracefully
- ✅ Performance is acceptable (>500 ops/sec)

### Cache Invalidation
- ✅ Manual cache clear works immediately
- ✅ Pattern-based removal works correctly
- ✅ Only matching items are removed
- ✅ Cache is repopulated on next access
- ✅ Automatic expiration works after TTL

### Session State
- ✅ Session data persists across requests
- ✅ Session timeout works
- ✅ Session data properly serialized/deserialized
- ✅ Distributed session works (if configured)

### Performance
- ✅ Caching improves response time (minimum 2x improvement)
- ✅ Hit rate >80-90% for well-optimized cache
- ✅ Memory usage remains stable
- ✅ No memory leaks observed
- ✅ Throughput >1000 ops/sec

### Monitoring
- ✅ Hit/miss rates can be tracked
- ✅ Statistics are accurate
- ✅ Memory usage can be measured
- ✅ Performance metrics available

---

## 🚀 Next Steps

1. **Run Unit Tests**: Execute all cache tests in VS or CLI
2. **Manual Testing**: Follow procedures in manual testing guide
3. **Performance Baseline**: Establish baseline metrics
4. **Redis Setup** (optional): Configure Redis for distributed scenarios
5. **Production Validation**: Test in staging environment
6. **Documentation**: Record test results and metrics

---

## 📞 Troubleshooting

### Cache Tests Failing

**Issue**: Tests fail with timeout or errors

**Solutions**:
1. Ensure application startup is complete
2. Check database is installed and accessible
3. Verify cache configuration in appsettings.json
4. Check for memory constraints on test machine

### Redis Connection Failing

**Issue**: Redis tests skip or fail

**Solutions**:
1. Verify Redis is installed and running: `redis-cli ping`
2. Check connection string in config: `localhost:6379`
3. Verify firewall allows Redis connection
4. Check Redis configuration for password requirements
5. Enable Redis tests by uncommenting [Fact] attributes

### Performance Tests Failing

**Issue**: Performance benchmark tests fail assertions

**Solutions**:
1. Reduce operation count for slower machines
2. Adjust expected performance thresholds
3. Close other applications consuming resources
4. Run in Release mode for better performance
5. Check system load and available memory

### Memory Tests Failing

**Issue**: Memory usage tests show memory leaks

**Solutions**:
1. Run GC.Collect() to force garbage collection
2. Verify cache TTL expiration is working
3. Check for circular references in cached objects
4. Monitor process memory in Task Manager
5. Profile with dotTrace or similar tool

---

## 📚 Related Documentation

- `TASK_43_CACHE_CONFIGURATION_REFERENCE.md` - Configuration details
- `TASK_43_MANUAL_TESTING_PROCEDURES.md` - Step-by-step manual testing
- Program.cs - Cache manager registration
- appsettings.json - Cache configuration
- DependencyRegistrar.cs - Dependency injection setup

