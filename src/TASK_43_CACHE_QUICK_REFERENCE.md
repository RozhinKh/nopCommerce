# Task 43: Cache Operations - 10-Minute Quick Reference

**Purpose**: Quick verification checklist for cache operations - complete in ~10 minutes

---

## ⚡ 10-Minute Verification

### 1. Check Configuration (1 minute)

```bash
# Open appsettings.json
# Check these settings:
```

- [ ] `RedisCaching.Enabled`: false (for in-memory) or true (for Redis)
- [ ] `RedisCaching.ConnectionString`: "localhost" (default) or actual Redis address

### 2. Verify Cache Registration (1 minute)

**Location**: `./src/Presentation/Nop.Web.Framework/DependencyRegistrar.cs` (Lines 132-141)

```csharp
// Check that one of these is registered:
if (config.RedisCachingEnabled)
{
    // ✅ RedisCacheManager registered for distributed cache
    builder.RegisterType<RedisCacheManager>()
        .As<ICacheManager>()
        .Named<ICacheManager>("nop_cache_static");
}
else
{
    // ✅ MemoryCacheManager registered for in-memory cache
    builder.RegisterType<MemoryCacheManager>()
        .As<ICacheManager>()
        .Named<ICacheManager>("nop_cache_static");
}
```

- [ ] Correct cache manager is registered based on config

### 3. Test In-Memory Cache (3 minutes)

```bash
# Run memory cache tests
dotnet test --filter "FullyQualifiedName~MemoryCacheManagerTests" Nop.Core.Tests.csproj
```

**Expected**: All tests should PASS ✅

```
✅ Can_set_and_get_object
✅ RemoveByPattern_removes_matching_keys
✅ Clear_removes_all_items
✅ Expiration_works
✅ Concurrent_access_thread_safe
[... and 11 more tests]
```

- [ ] MemoryCacheManagerTests: All pass

### 4. Browser Test - Cache Hit (2 minutes)

```
1. Open application in browser
2. Navigate to Admin → Catalog → Products
   - Record load time: _______ ms
   - This is FIRST load (cache miss)

3. Refresh page or navigate away and back
   - Record load time: _______ ms
   - This is SECOND load (cache hit)

4. Compare times:
   - First load: _______ ms
   - Second load: _______ ms
   - Improvement: _______ x faster
```

**Expected**: Second load 2-10x faster than first ✅

- [ ] Second load significantly faster than first

### 5. Check Expiration (2 minutes)

```
1. Note a cached page load time: _______ ms
2. Wait 2-3 minutes (cache should expire if TTL is ~2-3 min)
3. Refresh page again
4. Observe if load time increased (fresh DB query)
```

**Expected**: After expiration, load time returns to original speed ✅

- [ ] Cache expiration is working

### 6. Verify Session State (1 minute)

```
1. Log in as customer
2. Add item to shopping cart
3. Navigate to different page
4. Check shopping cart page
   - Item should still be there
```

**Expected**: Session data persists across pages ✅

- [ ] Session state is persisting correctly

---

## 🎯 Quick Assessment Matrix

| Component | Check | Status |
|-----------|-------|--------|
| **Configuration** | `RedisCaching` section exists | ✅/❌ |
| **Registration** | Correct cache manager registered | ✅/❌ |
| **In-Memory Cache** | Unit tests pass | ✅/❌ |
| **Cache Hits** | Second load is faster | ✅/❌ |
| **Expiration** | Cache expires after TTL | ✅/❌ |
| **Session** | Data persists across requests | ✅/❌ |

---

## 🚀 Run All Cache Tests (command)

```bash
# Run all cache-related tests
dotnet test --filter "Category=Caching" Nop.Core.Tests.csproj

# Or specific test categories:
dotnet test --filter "FullyQualifiedName~MemoryCacheManagerTests" Nop.Core.Tests.csproj
dotnet test --filter "Category=Performance" Nop.Core.Tests.csproj
```

---

## 📊 Expected Results

### If Using In-Memory Cache (RedisCaching.Enabled = false)

✅ **PASS Indicators**:
- Unit tests all pass
- Second page load significantly faster
- Memory usage increases initially then stabilizes
- Cache expires after configured TTL

### If Using Redis (RedisCaching.Enabled = true)

✅ **PASS Indicators**:
- Redis is running: `redis-cli ping` → PONG
- Unit tests all pass
- Cache works across multiple instances
- Redis data survives application restart

---

## ⚠️ Quick Troubleshooting

| Problem | Solution |
|---------|----------|
| Cache not faster | Check TTL, verify cache is enabled, review logs |
| Data not updating | Invalidate cache after data update |
| Memory growing | Verify TTL expiration, check for memory leaks |
| Redis failing | Check Redis running, verify connection string |
| Session lost | Check session timeout, verify distributed session config |

---

## 📋 Pass/Fail Summary

- [ ] **Configuration**: Cache configuration present and valid
- [ ] **Registration**: Correct cache manager registered based on config
- [ ] **Unit Tests**: All cache unit tests pass
- [ ] **Performance**: Cache provides measurable speed improvement
- [ ] **Expiration**: Cache items expire after configured TTL
- [ ] **Session**: Session data persists across requests
- [ ] **Memory**: Memory usage remains reasonable

**Overall Status**: ✅ PASS / ❌ FAIL

---

## 📚 For Detailed Info

- Full testing guide: `TASK_43_CACHE_OPERATIONS_TESTING_GUIDE.md`
- Configuration details: `TASK_43_CACHE_CONFIGURATION_REFERENCE.md`
- Manual procedures: `TASK_43_CACHE_MANUAL_TESTING_PROCEDURES.md`

