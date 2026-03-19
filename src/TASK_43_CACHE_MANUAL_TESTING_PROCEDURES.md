# Task 43: Cache Operations Manual Testing Procedures

**Purpose**: Step-by-step manual testing procedures to validate cache operations in the nopCommerce application

---

## Part 1: In-Memory Cache Verification

### Test 1.1: Basic Cache Functionality

**Objective**: Verify in-memory cache stores and retrieves data

**Prerequisites**:
- Application is running
- Database is installed and accessible
- Redis is disabled in appsettings.json

**Steps**:

1. Open application home page
2. Navigate to **Admin → Catalog → Products**
3. **First Load** (Cache Miss):
   - Open browser DevTools (F12)
   - Go to **Network** tab
   - Load product list
   - Check request time and network activity
   - Note the initial load time (e.g., 200-500ms)
   
4. **Second Load** (Cache Hit):
   - Refresh the page or navigate away and back
   - Check network tab
   - Verify response time is significantly faster
   - Should be 50-100ms for cached data

5. **Record Results**:
   - First load time: _______
   - Second load time: _______
   - Performance improvement: _______

**Expected Result**: ✅ PASS
- Second load significantly faster than first
- Demonstrates cache effectiveness

---

### Test 1.2: Cache Expiration

**Objective**: Verify cached data expires after configured TTL

**Prerequisites**:
- Previous test completed successfully
- Note the cache TTL (typically 60-120 minutes)

**Steps**:

1. **For testing with short TTL**, modify cache time in code:
   - Open service code that caches product data
   - Change TTL to 10 seconds for testing
   - Rebuild and restart application

2. **Test Expiration**:
   - Load product list → Cache populated
   - Verify it's cached (fast load)
   - Wait 11+ seconds
   - Refresh page
   - Observe page load time returns to database speed

3. **Record Results**:
   - Cache hit time: _______ ms
   - Wait time: _______ seconds
   - Post-expiration load time: _______ ms

**Expected Result**: ✅ PASS
- After TTL expires, data is reloaded from database
- Performance returns to non-cached speed
- No stale data served

---

### Test 1.3: Manual Cache Invalidation

**Objective**: Verify cache clears when data is updated

**Prerequisites**:
- Application running with caching enabled
- Admin access to product management

**Steps**:

1. **Navigate to Product**:
   - Go to **Admin → Catalog → Products**
   - Click on a product to edit

2. **First Load** (Cache Hit):
   - Open DevTools Network tab
   - Load product details
   - Note response time
   - Close editor without changes

3. **Update Product**:
   - Open same product again
   - Change the name: Add " - UPDATED" suffix
   - Save changes
   - This should trigger cache invalidation

4. **Verify Cache Cleared**:
   - Reload product list page
   - Should see fresh data from database
   - Response time may be slightly slower initially

5. **Record Results**:
   - Before update - load time: _______ ms
   - After update - first load time: _______ ms
   - Subsequent load time: _______ ms

**Expected Result**: ✅ PASS
- Cache is cleared when product is updated
- Updated data is served immediately
- No stale cached data persists

---

## Part 2: Distributed Cache (Redis) Testing

### Test 2.1: Redis Connection Verification

**Objective**: Verify Redis connection is established when enabled

**Prerequisites**:
- Redis server installed and running
- `RedisCaching.Enabled = true` in appsettings.json
- `ConnectionString = "localhost:6379"` or actual Redis address

**Steps**:

1. **Start Redis Server**:
   ```
   redis-server
   ```
   Or start Redis service if installed as service

2. **Verify Redis is Running**:
   ```
   redis-cli ping
   ```
   Should return: `PONG`

3. **Check Application Logs**:
   - Restart application
   - Check Application Insights or logs
   - Look for Redis connection messages
   - Should see: "Redis cache enabled" or similar

4. **Verify in Admin**:
   - Go to **Admin → System → Settings**
   - Look for cache configuration
   - Verify Redis endpoint is listed

5. **Record Results**:
   - Redis status: _______ (connected/failed)
   - Log messages: _______
   - Error messages: _______

**Expected Result**: ✅ PASS
- Redis connects successfully on application startup
- No connection errors in logs
- Cache operations use Redis backend

---

### Test 2.2: Distributed Cache Across Instances

**Objective**: Verify cache is shared across multiple application instances

**Prerequisites**:
- Redis running and accessible
- Two application instances running (or can start second one)
- Pointed to same database and Redis

**Steps**:

1. **Instance 1: Load and Cache Data**:
   - Open Instance 1 in browser
   - Navigate to Product List
   - Data is cached in Redis

2. **Instance 2: Access Cached Data**:
   - Open Instance 2 in new browser/private window
   - Navigate to same Product List
   - Should see same cached data
   - Response should be fast (from Redis)

3. **Verify Consistency**:
   - Instance 1: Add product to cart
   - Instance 2: Refresh shopping cart page
   - Should see cart from Instance 1
   - Demonstrates distributed session/cache

4. **Update in Instance 1**:
   - Instance 1: Update product price
   - Trigger cache invalidation
   - Instance 2: Should see updated price
   - No need to clear cache manually

5. **Record Results**:
   - Instance 1 response: _______ ms
   - Instance 2 response: _______ ms
   - Cache consistency: _______ (yes/no)

**Expected Result**: ✅ PASS
- Both instances access same cached data
- Cache is truly distributed
- Updates are visible across instances

---

### Test 2.3: Redis Failover Handling

**Objective**: Verify graceful handling when Redis becomes unavailable

**Prerequisites**:
- Application running with Redis enabled
- Redis server accessible

**Steps**:

1. **Baseline: Redis Available**:
   - Load product list in application
   - Verify fast response (cache hit)
   - Note response time: _______ ms

2. **Stop Redis Server**:
   - Open command prompt
   - Kill Redis process:
     ```
     redis-cli shutdown
     ```
   - Or in Services, stop Redis service

3. **Test Application Behavior**:
   - Try to access product list
   - Application should:
     - Either: Fall back gracefully (may be slower)
     - Or: Use per-request cache if available
     - Note behavior and response time

4. **Check Logs**:
   - Look for Redis connection errors
   - Verify connection retry logic
   - Check for fallback mechanism

5. **Restart Redis**:
   - Start Redis again
   - Verify application reconnects
   - Cache should work again

6. **Record Results**:
   - With Redis: _______ ms
   - Redis unavailable: _______ (works/fails)
   - Response time without Redis: _______ ms
   - Recovery successful: _______ (yes/no)

**Expected Result**: ✅ PASS
- Application handles Redis unavailability gracefully
- Either continues with fallback or clear error message
- Reconnects automatically when Redis is back

---

## Part 3: Session State Caching

### Test 3.1: Session Persistence Across Requests

**Objective**: Verify session data persists across multiple requests

**Prerequisites**:
- Application running
- Session state configured (SQL Server or distributed)

**Steps**:

1. **Create Session Data**:
   - Log in as a customer
   - Add item to shopping cart
   - This creates session data

2. **Verify Session Persists**:
   - Navigate away (catalog page)
   - Return to cart page
   - Item should still be in cart
   - Session data persisted across requests

3. **Test Session Timeout**:
   - Add item to cart
   - Note the time
   - Close browser tab without logout
   - Wait for session timeout (default 20 mins)
   - Open browser and navigate to cart
   - Cart should be empty (session expired)

4. **Multiple Pages**:
   - Log in again
   - Add item to cart
   - Navigate to: Checkout → Shipping → Billing
   - Cart should persist across all pages
   - Session maintains state

5. **Record Results**:
   - Session creation: ✅/❌
   - Session persistence: ✅/❌
   - Session timeout: _______ minutes
   - Multi-page state: ✅/❌

**Expected Result**: ✅ PASS
- Session data persists across all requests
- Session timeout works correctly
- No data loss between pages

---

### Test 3.2: Distributed Session (Multi-Instance)

**Objective**: Verify session works across multiple application instances

**Prerequisites**:
- Two application instances running (load balanced)
- Distributed session configured (SQL Server or Redis)
- Same database for both instances

**Steps**:

1. **Instance 1: Create Session**:
   - Open Instance 1 in browser (Port 5001)
   - Log in as customer
   - Add item to cart
   - Get session ID from cookie (DevTools → Application → Cookies)

2. **Switch to Instance 2**:
   - Open Instance 2 in another tab (Port 5002)
   - Copy session cookie from Instance 1
   - Or login with same customer account
   - Navigate to cart page

3. **Verify Session Shared**:
   - Item added in Instance 1 should be visible in Instance 2
   - Demonstrates session shared across instances
   - Proves distributed session is working

4. **Update in Instance 2**:
   - Add another item in Instance 2
   - Switch back to Instance 1
   - Refresh page
   - Should see both items
   - Changes from Instance 2 are visible

5. **Record Results**:
   - Session ID same across instances: _______ (yes/no)
   - Data visible in both instances: _______ (yes/no)
   - Updates sync across instances: _______ (yes/no)

**Expected Result**: ✅ PASS
- Session maintained across instance boundaries
- Distributed session storage working
- Data consistency between instances

---

## Part 4: Cache Performance Validation

### Test 4.1: Performance Improvement Measurement

**Objective**: Quantify performance improvement from caching

**Prerequisites**:
- Application running with caching enabled
- Load testing tool or browser DevTools

**Steps**:

1. **Scenario A: Without Cache** (simulated):
   - If possible, disable cache temporarily:
     - Set cache TTL to 0 in configuration
     - Rebuild and restart
   
   - Load product list 5 times
   - Record response times:
     - Load 1: _______ ms
     - Load 2: _______ ms
     - Load 3: _______ ms
     - Load 4: _______ ms
     - Load 5: _______ ms
   - Calculate average: _______ ms

2. **Scenario B: With Cache** (normal operation):
   - Re-enable cache (TTL = 60 minutes)
   - Reload application
   
   - Load product list 5 times
   - Record response times:
     - Load 1 (miss): _______ ms
     - Load 2 (hit): _______ ms
     - Load 3 (hit): _______ ms
     - Load 4 (hit): _______ ms
     - Load 5 (hit): _______ ms
   - Calculate average of hits (2-5): _______ ms

3. **Calculate Improvement**:
   - Without cache avg: _______ ms
   - With cache avg: _______ ms
   - Improvement factor: _______ x
   - Improvement %: _______ %

4. **Record Final Results**:
   ```
   Without Cache Average:  _______ ms
   With Cache Average:     _______ ms
   Performance Improvement: _______ x faster
   Percentage Improvement: _______ %
   ```

**Expected Result**: ✅ PASS
- Cache provides at least 2x performance improvement
- Better: 5-10x improvement
- Cached response consistently fast (<100ms)

---

### Test 4.2: Memory Usage Verification

**Objective**: Verify cache doesn't grow unbounded and manages memory properly

**Prerequisites**:
- Application running
- Task Manager or Performance Monitor open

**Steps**:

1. **Monitor Memory Baseline**:
   - Open Task Manager
   - Find application process
   - Note initial memory usage: _______ MB

2. **Load Data and Populate Cache**:
   - Navigate through many products
   - Load product details pages
   - Browse different categories
   - Let cache populate with data
   - Wait 1 minute

3. **Monitor Memory Growth**:
   - Check memory after 1 minute: _______ MB
   - Repeat step 2-3 five times
   - Record memory after each iteration:
     - After 1 min: _______ MB
     - After 2 min: _______ MB
     - After 3 min: _______ MB
     - After 4 min: _______ MB
     - After 5 min: _______ MB

4. **Analyze Growth Pattern**:
   - Memory should stabilize (not keep growing)
   - Acceptable growth: <200 MB for typical catalog
   - Should see plateau effect (cache is full)

5. **Wait for Expiration**:
   - Wait 5 minutes after stopping activity
   - Check memory: _______ MB
   - Should be back to near baseline (cache expired)

6. **Record Results**:
   ```
   Initial Memory:     _______ MB
   Peak Memory:        _______ MB
   Final Memory:       _______ MB
   Growth Status:      ✅ PASS / ❌ FAIL (unbounded)
   Memory Leak:        ✅ No / ❌ Yes
   ```

**Expected Result**: ✅ PASS
- Memory grows initially then stabilizes
- No unbounded growth
- Memory recovers after cache expiration
- Peak usage reasonable for application

---

### Test 4.3: Cache Hit Rate Verification

**Objective**: Verify cache hit rate is good for repeated access

**Prerequisites**:
- Application running with cache statistics enabled (if available)
- Or monitoring Redis with `redis-cli`

**Steps**:

1. **If Using Redis Monitoring**:
   ```
   # In one terminal, watch Redis stats
   redis-cli --stat
   ```

2. **Perform Representative User Actions**:
   - Browse home page
   - View 3-4 product categories
   - View 5-10 individual products
   - Add items to cart
   - Browse same categories again
   - View same products again
   - These repeated accesses should hit cache

3. **Monitor Hit Rate**:
   - First page load: Cache miss
   - Subsequent loads: Cache hits
   - Expected hit rate: >80-90%

4. **Test Pattern**:
   - Browse Product A → Miss (load DB)
   - Browse Product B → Miss (load DB)
   - Browse Product C → Miss (load DB)
   - Browse Product A again → Hit (from cache)
   - Browse Product B again → Hit (from cache)
   - Browse Product C again → Hit (from cache)
   
   Hit rate: 3 hits / 6 requests = 50% (expected)

5. **Record Results**:
   - Total requests: _______
   - Cache hits: _______
   - Cache misses: _______
   - Hit ratio: _______ %
   - Expected: >80% for well-cached data

**Expected Result**: ✅ PASS
- Hit rate >80% for repeated access patterns
- First access is miss, subsequent are hits
- Demonstrates effective cache operation

---

## Part 5: Issue Detection and Resolution

### Issue 5.1: Cache Not Working

**Symptoms**:
- Every page load is slow (no cache benefit)
- Same response times as first load
- No "cache hit" indication

**Diagnosis Steps**:
1. Check appsettings.json for cache configuration
2. Verify cache TTL is not 0
3. Check application logs for errors
4. Verify Redis is running (if enabled)
5. Check memory in Task Manager (should grow with cache)

**Resolution**:
```
// In DependencyRegistrar.cs (lines 132-141)
if (config.RedisCachingEnabled)
{
    // Verify Redis enabled and configured
    builder.RegisterType<RedisCacheManager>()
        .As<ICacheManager>()
        .Named<ICacheManager>("nop_cache_static")
        .InstancePerLifetimeScope();
}
else
{
    // Use MemoryCacheManager
    builder.RegisterType<MemoryCacheManager>()
        .As<ICacheManager>()
        .Named<ICacheManager>("nop_cache_static")
        .SingleInstance();
}
```

---

### Issue 5.2: Cache Invalidation Not Working

**Symptoms**:
- Data updated but old version still displayed
- Page shows stale information
- Changes don't appear until restart

**Diagnosis Steps**:
1. Verify product/data was actually saved
2. Check if cache invalidation code is called
3. Look for RemoveByPattern or Remove calls
4. Check Redis for data (redis-cli)
5. Verify TTL is not too high

**Resolution**:
- Ensure services call cache.Remove() or cache.RemoveByPattern() after data update
- Example:
```csharp
public void UpdateProduct(Product product)
{
    _repository.Update(product);
    
    // Invalidate cache
    _cacheManager.Remove("product_" + product.Id);
    _cacheManager.RemoveByPattern("products_*");
}
```

---

### Issue 5.3: Memory Leak in Cache

**Symptoms**:
- Memory usage keeps growing
- Never decreases or stabilizes
- Application runs slower over time

**Diagnosis Steps**:
1. Check cache TTL (should expire old items)
2. Verify GC collection is happening
3. Profile memory with dotTrace or similar
4. Check for circular references in cached objects
5. Monitor Redis memory (info memory command)

**Resolution**:
1. Ensure cache items have reasonable TTL
2. Implement cache size limits
3. Clear unnecessary cache periodically
4. Profile for memory leaks in cached objects

---

## ✅ Final Verification Checklist

After completing all tests, verify:

- [ ] In-memory cache works
- [ ] Cache expiration is functional
- [ ] Manual invalidation clears cache
- [ ] Redis can be connected (if enabled)
- [ ] Distributed cache works (if setup)
- [ ] Session data persists
- [ ] Performance is improved
- [ ] Memory usage is reasonable
- [ ] No cache corruption observed
- [ ] No stale data issues
- [ ] Hit rate is good (>80%)
- [ ] Cache is actually being used

---

## 📊 Test Result Summary

**Date**: _______  
**Tester**: _______  
**Environment**: _______ (Dev/Staging/Production)

### In-Memory Cache: ✅ PASS / ❌ FAIL
### Distributed Cache: ✅ PASS / ❌ FAIL  
### Session State: ✅ PASS / ❌ FAIL
### Performance: ✅ PASS / ❌ FAIL
### Memory Usage: ✅ PASS / ❌ FAIL
### Cache Hit Rate: ✅ PASS / ❌ FAIL

**Overall Status**: ✅ PASS / ❌ FAIL

**Notes**:
_____________________________________________________________________
_____________________________________________________________________

