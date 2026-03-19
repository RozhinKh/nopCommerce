# Task 43: Cache Operations - Configuration Reference

**Purpose**: Complete technical reference for cache configuration and implementation

---

## 📋 Configuration Overview

The nopCommerce application supports multiple caching strategies:

1. **In-Memory Cache** (MemoryCacheManager): Local process memory
2. **Distributed Cache** (RedisCacheManager): Shared across instances via Redis
3. **Per-Request Cache**: Request-scoped temporary cache
4. **Session State**: User session persistence

### Decision Tree

```
Is application single-instance?
├─ YES → Use In-Memory Cache (MemoryCacheManager)
└─ NO → Multi-instance deployment?
        ├─ YES → Use Redis (RedisCacheManager)
        └─ NO → Consider both or specific scenario
```

---

## 🔧 Configuration Files

### 1. appsettings.json

**Location**: `./src/Presentation/Nop.Web/appsettings.json`

**Cache Configuration Section**:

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

#### Configuration Parameters

| Parameter | Type | Default | Description |
|-----------|------|---------|-------------|
| `Enabled` | bool | false | Enable/disable Redis caching |
| `ConnectionString` | string | "localhost" | Redis connection details |

#### Enabled = false (In-Memory Cache)

```json
{
  "RedisCaching": {
    "Enabled": false,
    "ConnectionString": "localhost"
  }
}
```

**Usage**: Single-instance deployment, development
- **Cache Manager**: `MemoryCacheManager`
- **Storage**: Process memory
- **Scope**: Single application instance
- **TTL**: Configurable per cache item

#### Enabled = true (Redis Cache)

```json
{
  "RedisCaching": {
    "Enabled": true,
    "ConnectionString": "localhost:6379"
  }
}
```

**Usage**: Multi-instance, load-balanced, high-availability
- **Cache Manager**: `RedisCacheManager`
- **Storage**: Redis server
- **Scope**: Across all application instances
- **TTL**: Redis-managed expiration

### Connection String Formats

#### Basic (Default Redis)
```
localhost
localhost:6379
```

#### With Custom Port
```
localhost:6379
server.example.com:6379
192.168.1.100:6380
```

#### With Password
```
localhost:6379,password=mypassword
server.example.com:6379,password=secretkey
```

#### With SSL/TLS
```
localhost:6380,ssl=true
server.example.com:6380,ssl=true,password=key
```

#### Multiple Endpoints (Cluster/Sentinel)
```
server1:6379,server2:6379,server3:6379
server1:26379,server2:26379,server3:26379
```

---

### 2. Program.cs

**Location**: `./src/Presentation/Nop.Web/Program.cs`

**Cache Registration** (Lines 180-200):

```csharp
// Load Nop configuration
var nopConfig = LoadNopConfig();

// Register NopConfig for use in DependencyRegistrar
builder.Services.AddSingleton(nopConfig);

// Add session middleware
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(20);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Configuration is passed to DependencyRegistrar
builder.Host.UseServiceProviderFactory(new AutofacServiceProviderFactory(containerBuilder =>
{
    // NopConfig is available in RegisterCoreServices
    RegisterCoreServices(containerBuilder, nopConfig, builder.Configuration);
}));
```

**Session Configuration**:

```csharp
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(20);    // 20-minute idle timeout
    options.Cookie.HttpOnly = true;                     // Prevent JS access
    options.Cookie.IsEssential = true;                  // Required even with consent
    options.Cookie.SameSite = SameSiteMode.Lax;        // CSRF protection
    options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest; // HTTPS in production
});
```

#### Adjusting Session Configuration

**Increase Session Timeout**:
```csharp
options.IdleTimeout = TimeSpan.FromMinutes(60); // 1 hour
```

**Secure HTTPS Only** (Production):
```csharp
options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
```

**Strict Same-Site Policy** (Enhanced Security):
```csharp
options.Cookie.SameSite = SameSiteMode.Strict;
```

---

### 3. DependencyRegistrar.cs

**Location**: `./src/Presentation/Nop.Web.Framework/DependencyRegistrar.cs`

**Cache Manager Registration** (Lines 131-141):

```csharp
// Cache managers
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

builder.RegisterType<PerRequestCacheManager>()
    .As<ICacheManager>()
    .Named<ICacheManager>("nop_cache_per_request")
    .InstancePerLifetimeScope();
```

#### Named Registrations

| Name | Purpose | Lifetime | Used By |
|------|---------|----------|---------|
| `nop_cache_static` | Long-term caching | Singleton (Memory) / Per-scope (Redis) | Product, Category, Settings services |
| `nop_cache_per_request` | Request-scoped cache | Per-lifetime-scope | Temporary data within request |

#### Service Dependencies Using Cache

```csharp
// These services use the static cache
builder.RegisterType<ProductTagService>()
    .As<IProductTagService>()
    .WithParameter(ResolvedParameter.ForNamed<ICacheManager>("nop_cache_static"))
    .InstancePerLifetimeScope();

builder.RegisterType<PermissionService>()
    .As<IPermissionService>()
    .WithParameter(ResolvedParameter.ForNamed<ICacheManager>("nop_cache_static"))
    .InstancePerLifetimeScope();

builder.RegisterType<LocalizationService>()
    .As<ILocalizationService>()
    .WithParameter(ResolvedParameter.ForNamed<ICacheManager>("nop_cache_static"))
    .InstancePerLifetimeScope();
```

---

## 💾 Cache Manager Implementation Details

### MemoryCacheManager

**File**: `./src/Libraries/Nop.Core/Caching/MemoryCacheManager.cs`

**Characteristics**:
- Uses .NET `System.Runtime.Caching.MemoryCache`
- Stored in process memory
- Singleton lifetime (shared across requests)
- Single instance only (thread-safe)

**Configuration**:
```csharp
public class MemoryCacheManager : ICacheManager
{
    protected ObjectCache Cache
    {
        get { return MemoryCache.Default; }
    }
    
    public virtual void Set(string key, object data, int cacheTime)
    {
        if (data == null) return;
        
        var policy = new CacheItemPolicy();
        policy.AbsoluteExpiration = DateTime.Now + TimeSpan.FromMinutes(cacheTime);
        Cache.Add(new CacheItem(key, data), policy);
    }
}
```

**Limitations**:
- Single instance only (no distribution)
- Lost on application restart
- Competes with application memory
- No automatic cleanup (relies on GC)

**Best For**:
- Development environments
- Single-instance deployments
- High-performance local caching
- Scenarios where cache loss is acceptable

---

### RedisCacheManager

**File**: `./src/Libraries/Nop.Core/Caching/RedisCacheManager.cs`

**Characteristics**:
- Uses StackExchange.Redis
- Stored on Redis server
- Per-lifetime-scope (new instance per request)
- Distributed across instances

**Configuration**:
```csharp
public class RedisCacheManager : ICacheManager
{
    private readonly IRedisConnectionWrapper _connectionWrapper;
    private readonly IDatabase _db;
    private readonly ICacheManager _perRequestCacheManager;
    
    public RedisCacheManager(NopConfig config, IRedisConnectionWrapper connectionWrapper)
    {
        this._connectionWrapper = connectionWrapper;
        this._db = _connectionWrapper.GetDatabase();
        
        // Optimization: cache in per-request for duration of request
        this._perRequestCacheManager = EngineContext.Current.Resolve<ICacheManager>();
    }
}
```

**Features**:
- Automatic serialization (JSON)
- Per-request cache optimization (reduces Redis calls)
- Pattern-based key removal
- Distributed lock support (RedLock)

**Limitations**:
- Network latency (5-20ms per operation)
- Requires Redis server running
- More complex deployment
- Serialization overhead

**Best For**:
- Multi-instance deployments
- Load-balanced environments
- Cloud deployments (Azure, AWS)
- High-availability scenarios
- Shared cache across services

---

### PerRequestCacheManager

**File**: `./src/Libraries/Nop.Core/Caching/PerRequestCacheManager.cs`

**Characteristics**:
- Stores data in `HttpContext.Items`
- Lifetime: Single HTTP request
- Automatic cleanup: After request ends
- No serialization needed

**Configuration**:
```csharp
public class PerRequestCacheManager : ICacheManager
{
    private readonly HttpContextBase _context;
    
    protected virtual IDictionary GetItems()
    {
        if (_context != null)
            return _context.Items;
        return null;
    }
}
```

**Usage**:
- Caching within single request
- Avoid repeated DB queries in same request
- Temporary data (form state, UI values)
- Automatic cleanup (no leaks)

**Best For**:
- Request-scoped data
- Preventing N+1 queries
- Temporary state within request
- Always paired with long-term cache

---

### RedisConnectionWrapper

**File**: `./src/Libraries/Nop.Core/Caching/RedisConnectionWrapper.cs`

**Responsibilities**:
- Manages Redis connection (ConnectionMultiplexer)
- Lazy initialization
- Connection pooling and reuse
- Endpoint management
- Distributed lock factory creation

**Key Methods**:
```csharp
public IDatabase GetDatabase(int? db = null)
{
    return GetConnection().GetDatabase(db ?? -1);
}

public IServer GetServer(EndPoint endPoint)
{
    return GetConnection().GetServer(endPoint);
}

public EndPoint[] GetEndPoints()
{
    return GetConnection().GetEndPoints();
}

public void FlushDatabase(int? db = null)
{
    var endPoints = GetEndPoints();
    foreach (var endPoint in endPoints)
    {
        GetServer(endPoint).FlushDatabase(db ?? -1);
    }
}
```

---

## 🔍 Cache Keys and Patterns

### Common Cache Key Patterns

#### Products
```
product_{id}                    // Single product details
products_{categoryId}           // Products in category
products_popular                // Popular products
product_categories              // All categories
```

#### Settings
```
setting_general                 // General settings
setting_catalog                 // Catalog settings
setting_order                   // Order settings
setting_{key}                   // Specific setting
```

#### Localization
```
language_{id}                   // Language details
languages                       // All languages
localized_property_{entityId}   // Localized data
```

#### Permissions
```
permission_{id}                 // Permission details
permissions                     // All permissions
role_permissions_{roleId}       // Role permissions
```

#### URLs
```
url_{slug}                      // URL record lookup
urls_product_{id}               // Product URLs
```

### Cache Invalidation Patterns

```csharp
// Clear specific product cache
_cacheManager.Remove("product_123");

// Clear all products in category
_cacheManager.RemoveByPattern("products_5");

// Clear all product-related cache
_cacheManager.RemoveByPattern("product");

// Clear all cache
_cacheManager.Clear();
```

---

## ⚙️ Cache TTL Configuration

### Recommended TTL Values

| Entity | TTL (Minutes) | Reason |
|--------|---------------|--------|
| Products | 120 | Updated infrequently |
| Categories | 120 | Stable data |
| Settings | 120 | Rarely changed |
| Permissions | 60 | Changed periodically |
| Languages | 180 | Very stable |
| URLs | 60 | Can change with updates |
| Localization | 60 | Updated with translations |

### Customizing TTL

**In Service Layer**:
```csharp
public class ProductService
{
    public virtual Product GetProductById(int productId)
    {
        string key = string.Format("product_{0}", productId);
        
        return _cacheManager.Get(key, () =>
        {
            return _repository.GetById(productId);
        }, 120); // 120 minute TTL
    }
}
```

**Global TTL Adjustment**:
```csharp
// Shorter TTL for more frequent updates
const int cacheTTL = 60; // 1 hour

// Longer TTL for stable data
const int cacheTTL = 240; // 4 hours
```

---

## 🚀 Redis Deployment

### Local Development

```bash
# Install Redis
# Windows: https://github.com/microsoftarchive/redis/releases
# Linux: sudo apt-get install redis-server
# macOS: brew install redis

# Start Redis
redis-server

# Test connection
redis-cli ping
# Should return: PONG
```

### Configuration

**appsettings.json**:
```json
{
  "NopConfig": {
    "RedisCaching": {
      "Enabled": true,
      "ConnectionString": "localhost:6379"
    }
  }
}
```

### Docker Deployment

```dockerfile
# docker-compose.yml
services:
  redis:
    image: redis:7-alpine
    ports:
      - "6379:6379"
    volumes:
      - redis_data:/data
    
  app:
    image: nopcommerce:latest
    environment:
      - NopConfig__RedisCaching__Enabled=true
      - NopConfig__RedisCaching__ConnectionString=redis:6379
    depends_on:
      - redis

volumes:
  redis_data:
```

### Cloud Deployments

**Azure Cache for Redis**:
```json
{
  "ConnectionString": "server.redis.cache.windows.net:6379,password=xyz,ssl=true"
}
```

**AWS ElastiCache**:
```json
{
  "ConnectionString": "redis-cluster.abc123.ng.0001.use2.cache.amazonaws.com:6379"
}
```

---

## 📊 Monitoring and Diagnostics

### Redis CLI Commands

```bash
# Test connection
redis-cli ping

# Check memory usage
redis-cli info memory

# Get cache size
redis-cli dbsize

# List all keys
redis-cli keys "*"

# View specific key
redis-cli get "product_123"

# Delete specific key
redis-cli del "product_123"

# Delete pattern
redis-cli eval "return redis.call('del', unpack(redis.call('keys', ARGV[1])))" 0 "product_*"

# Monitor operations in real-time
redis-cli monitor

# Check connection stats
redis-cli info stats
```

### Application Logging

**Enable Cache Logging**:
```csharp
builder.Logging.AddDebug();
builder.Logging.AddConsole();

// Look for these log messages:
// - "Redis cache enabled"
// - "Cache hit: {key}"
// - "Cache miss: {key}"
// - "Cache invalidated: {key}"
```

### Performance Monitoring

**Windows Performance Monitor**:
1. Open Performance Monitor
2. Add Counter → Select Process → Select application
3. Monitor:
   - Private Bytes (memory usage)
   - % Processor Time (CPU usage)
   - Handle Count (resource leaks)

---

## 🔐 Security Considerations

### Redis Security

1. **Network Access**: Restrict Redis to trusted networks
2. **Password**: Use strong password in production
3. **SSL/TLS**: Enable encryption for remote Redis
4. **Firewall**: Allow only necessary ports

**Secure Configuration**:
```json
{
  "ConnectionString": "redis.example.com:6380,password=StrongPassword123!,ssl=true"
}
```

### Session Security

```csharp
builder.Services.AddSession(options =>
{
    options.Cookie.HttpOnly = true;          // Prevent JS access
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always; // HTTPS only
    options.Cookie.SameSite = SameSiteMode.Strict;           // CSRF protection
    options.IdleTimeout = TimeSpan.FromMinutes(20);          // Reasonable timeout
});
```

---

## 🐛 Troubleshooting

### Issue: Cache not working

**Check**:
1. Verify cache TTL > 0
2. Check memory limits
3. Review logs for errors
4. Verify service injection

### Issue: Redis connection failing

**Check**:
```bash
redis-cli ping
redis-cli --help
redis-cli info server
```

### Issue: Stale data in cache

**Fix**:
1. Lower cache TTL
2. Implement proper cache invalidation
3. Add manual cache clearing on updates
4. Monitor Redis expiration

### Issue: Memory leaks

**Check**:
1. Review cached object sizes
2. Verify TTL expiration
3. Check for circular references
4. Monitor GC behavior

---

## 📚 Related Files

- `Program.cs` - Application startup and configuration
- `DependencyRegistrar.cs` - Dependency injection setup
- `MemoryCacheManager.cs` - In-memory cache implementation
- `RedisCacheManager.cs` - Redis cache implementation
- `PerRequestCacheManager.cs` - Per-request cache implementation
- `RedisConnectionWrapper.cs` - Redis connection management
- `appsettings.json` - Configuration file
- `web.config` - IIS configuration (if applicable)

