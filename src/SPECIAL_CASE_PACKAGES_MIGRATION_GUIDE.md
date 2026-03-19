# Special-Case Packages: Migration Guide for Developers

**Quick Reference for .NET 8 nopCommerce Development**

This guide helps developers understand and work with the special-case NuGet packages that were migrated or replaced during the .NET 8 upgrade.

---

## 1. Entity Framework Core (Previously EF6)

### What Changed?
**Old:** EntityFramework 6.1.3 with separate provider packages  
**New:** Microsoft.EntityFrameworkCore 8.0.0 with EF Core provider

### Before & After Code Examples

#### Creating a DbContext

**OLD (EF6):**
```csharp
public class NopObjectContext : DbContext
{
    public NopObjectContext() : base("DefaultConnection") { }
    
    public DbSet<Product> Products { get; set; }
    
    protected override void OnModelCreating(DbModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        // Fluent configuration here
    }
}
```

**NEW (EF Core):**
```csharp
public class NopDbContext : DbContext
{
    public NopDbContext(DbContextOptions<NopDbContext> options) : base(options) { }
    
    public DbSet<Product> Products { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        // Fluent configuration here (syntax slightly different)
    }
}

// In Program.cs:
builder.Services.AddDbContext<NopDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
```

#### Querying Data

**OLD (EF6):**
```csharp
using (var db = new NopObjectContext())
{
    var products = db.Products.Where(p => p.Active).ToList();
    var product = db.Products.Include(p => p.Category).FirstOrDefault(p => p.Id == id);
}
```

**NEW (EF Core):**
```csharp
// Injected DbContext via DI
public class ProductService
{
    private readonly NopDbContext _context;
    
    public ProductService(NopDbContext context) => _context = context;
    
    public async Task<List<Product>> GetActiveProductsAsync()
    {
        return await _context.Products.Where(p => p.Active).ToListAsync();
    }
    
    public async Task<Product> GetProductWithCategoryAsync(int id)
    {
        return await _context.Products
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.Id == id);
    }
}
```

#### Saving Data

**OLD (EF6):**
```csharp
using (var db = new NopObjectContext())
{
    db.Products.Add(product);
    db.SaveChanges();
}
```

**NEW (EF Core):**
```csharp
public async Task AddProductAsync(Product product)
{
    _context.Products.Add(product);
    await _context.SaveChangesAsync();
}
```

### Key Points for Developers

✅ **DO:**
- Use `async/await` patterns for all database operations
- Use `Include()` for eager loading relations (lazy loading requires explicit configuration)
- Inject `DbContext` via dependency injection
- Use `ToListAsync()` instead of `ToList()`
- Use `SaveChangesAsync()` instead of `SaveChanges()`

❌ **DON'T:**
- Use `.ToList().Where()` - this breaks EF Core (LINQ must be evaluated server-side)
- Create DbContext instances manually - use DI
- Use synchronous `SaveChanges()` in async methods
- Forget to add `using Microsoft.EntityFrameworkCore;`

### Testing with EF Core

```csharp
// Using in-memory database for tests
var options = new DbContextOptionsBuilder<NopDbContext>()
    .UseInMemoryDatabase("testDb")
    .Options;

var context = new NopDbContext(options);

// OR using SQLite for more realistic testing
var options = new DbContextOptionsBuilder<NopDbContext>()
    .UseSqlite("DataSource=:memory:")
    .Options;
```

---

## 2. Redis Packages (StackExchange.Redis)

### What Changed?
**Old:** StackExchange.Redis.StrongName 1.2.1  
**New:** StackExchange.Redis 2.8.0

### The Good News: No Code Changes Needed!

The API is 99% compatible. Your existing Redis code will work with minimal to no changes.

#### Before & After Examples

**OLD (1.2.1):**
```csharp
var options = ConfigurationOptions.Parse("localhost:6379");
var connection = ConnectionMultiplexer.Connect(options);
var db = connection.GetDatabase();

string value = db.StringGet("mykey");
db.StringSet("mykey", "myvalue");
```

**NEW (2.8.0) - EXACTLY THE SAME:**
```csharp
var options = ConfigurationOptions.Parse("localhost:6379");
var connection = ConnectionMultiplexer.Connect(options);
var db = connection.GetDatabase();

string value = db.StringGet("mykey");
db.StringSet("mykey", "myvalue");
```

#### Using Async (Recommended)

**Better approach in .NET 8:**
```csharp
public class RedisCache
{
    private readonly IConnectionMultiplexer _connection;
    
    public RedisCache(IConnectionMultiplexer connection)
    {
        _connection = connection;
    }
    
    public async Task<string> GetAsync(string key)
    {
        var db = _connection.GetDatabase();
        return (await db.StringGetAsync(key)).ToString();
    }
    
    public async Task SetAsync(string key, string value, TimeSpan? expiry = null)
    {
        var db = _connection.GetDatabase();
        await db.StringSetAsync(key, value, expiry);
    }
}

// In Program.cs
builder.Services.AddSingleton<IConnectionMultiplexer>(
    ConnectionMultiplexer.Connect("localhost:6379"));
builder.Services.AddScoped<IRedisCache, RedisCache>();
```

### Distributed Lock Example

**Using RedLock.net (same API):**
```csharp
public class DistributedLockService
{
    private readonly IConnectionMultiplexer _connection;
    
    public DistributedLockService(IConnectionMultiplexer connection)
    {
        _connection = connection;
    }
    
    public async Task<T> ExecuteWithLockAsync<T>(
        string lockKey, 
        Func<Task<T>> operation,
        TimeSpan lockTimeout)
    {
        var factory = new RedisLockFactory(_connection);
        
        using (var redisLock = factory.CreateLock(lockKey, lockTimeout))
        {
            if (redisLock.IsAcquired)
            {
                return await operation();
            }
            throw new InvalidOperationException("Failed to acquire lock");
        }
    }
}
```

### Session State with Redis

**OLD (.NET Framework approach - NOT USED):**
```csharp
// This was using Microsoft.Web.RedisSessionStateProvider
```

**NEW (ASP.NET Core approach):**
```csharp
// In Program.cs
builder.Services.AddStackExchangeRedisCache(options =>
{
    options.Configuration = builder.Configuration.GetConnectionString("Redis");
});

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

app.UseSession();

// In controller
public class HomeController : Controller
{
    public IActionResult Index()
    {
        var sessionData = HttpContext.Session.GetString("myKey");
        HttpContext.Session.SetString("myKey", "myValue");
        return View();
    }
}
```

### Key Points for Developers

✅ **DO:**
- Use async versions of methods (`GetAsync`, `SetAsync`)
- Inject `IConnectionMultiplexer` via DI
- Use distributed locks for critical sections
- Handle connection failures gracefully

❌ **DON'T:**
- Use synchronous methods in async contexts
- Create multiple ConnectionMultiplexer instances (use DI singleton)
- Assume the old StrongName package is still available (it's not)

---

## 3. Azure Storage (WindowsAzure.Storage → Azure.Storage.Blobs)

### What Changed?
**Old:** WindowsAzure.Storage 8.1.1 (OBSOLETE)  
**New:** Azure.Storage.Blobs 12.18.0 (Modern Azure SDK)

### Important Code Changes Required!

This is NOT a drop-in replacement. Some code refactoring is needed.

#### Before & After Examples

**OLD (WindowsAzure.Storage):**
```csharp
public class BlobStorageService
{
    private readonly CloudBlobClient _blobClient;
    
    public BlobStorageService(string connectionString)
    {
        var account = CloudStorageAccount.Parse(connectionString);
        _blobClient = account.CreateCloudBlobClient();
    }
    
    public async Task<string> UploadAsync(string containerName, string blobName, Stream stream)
    {
        var container = _blobClient.GetContainerReference(containerName);
        var blob = container.GetBlockBlobReference(blobName);
        await blob.UploadFromStreamAsync(stream);
        return blob.Uri.ToString();
    }
    
    public async Task<Stream> DownloadAsync(string containerName, string blobName)
    {
        var container = _blobClient.GetContainerReference(containerName);
        var blob = container.GetBlockBlobReference(blobName);
        var stream = new MemoryStream();
        await blob.DownloadToStreamAsync(stream);
        stream.Seek(0, SeekOrigin.Begin);
        return stream;
    }
}
```

**NEW (Azure.Storage.Blobs):**
```csharp
public class BlobStorageService
{
    private readonly BlobServiceClient _blobServiceClient;
    
    public BlobStorageService(string connectionString)
    {
        _blobServiceClient = new BlobServiceClient(connectionString);
    }
    
    public async Task<string> UploadAsync(string containerName, string blobName, Stream stream)
    {
        var containerClient = _blobServiceClient.GetBlobContainerClient(containerName);
        var blobClient = containerClient.GetBlobClient(blobName);
        await blobClient.UploadAsync(stream, overwrite: true);
        return blobClient.Uri.ToString();
    }
    
    public async Task<Stream> DownloadAsync(string containerName, string blobName)
    {
        var containerClient = _blobServiceClient.GetBlobContainerClient(containerName);
        var blobClient = containerClient.GetBlobClient(blobName);
        BlobDownloadInfo download = await blobClient.DownloadAsync();
        return download.Content;
    }
}

// In Program.cs
builder.Services.AddScoped(sp =>
{
    var connectionString = sp.GetRequiredService<IConfiguration>()
        .GetConnectionString("AzureStorage");
    return new BlobStorageService(connectionString);
});
```

#### Listing Blobs

**OLD:**
```csharp
var container = _blobClient.GetContainerReference("mycontainer");
var blobs = await container.ListBlobsSegmentedAsync(null);
foreach (var item in blobs.Results)
{
    if (item is CloudBlockBlob blob)
    {
        Console.WriteLine($"Blob: {blob.Name} - {blob.Properties.Length}");
    }
}
```

**NEW:**
```csharp
var containerClient = _blobServiceClient.GetBlobContainerClient("mycontainer");
await foreach (BlobItem blobItem in containerClient.GetBlobsAsync())
{
    Console.WriteLine($"Blob: {blobItem.Name} - {blobItem.Properties.ContentLength}");
}
```

### Key Points for Developers

✅ **DO:**
- Use `BlobServiceClient` as entry point
- Use `BlobContainerClient` for container operations
- Use `BlobClient` for blob operations
- Use async/await patterns
- Use `await foreach` for enumerations
- Keep connection string or URI in configuration

❌ **DON'T:**
- Use old `CloudStorageAccount`, `CloudBlobClient` classes
- Assume old namespaces `Microsoft.WindowsAzure.Storage.*`
- Use synchronous methods
- Create multiple `BlobServiceClient` instances per request

---

## 4. OWIN Middleware (Removed - Use ASP.NET Core)

### What Changed?
**Old:** Microsoft.Owin.Host.SystemWeb and custom OWIN middleware  
**New:** ASP.NET Core built-in middleware system

### Before & After Examples

**OLD (OWIN Middleware):**
```csharp
public class CustomOwinMiddleware : OwinMiddleware
{
    public CustomOwinMiddleware(OwinMiddleware next) : base(next) { }
    
    public override async Task Invoke(IOwinContext context)
    {
        context.Response.Headers.Add("X-Custom-Header", new[] { "MyValue" });
        await Next.Invoke(context);
    }
}

// In Startup.cs
public class Startup
{
    public void Configuration(IAppBuilder app)
    {
        app.Use<CustomOwinMiddleware>();
        app.UseWebApi(new HttpConfiguration());
    }
}
```

**NEW (ASP.NET Core Middleware):**
```csharp
public class CustomMiddleware
{
    private readonly RequestDelegate _next;
    
    public CustomMiddleware(RequestDelegate next)
    {
        _next = next;
    }
    
    public async Task InvokeAsync(HttpContext context)
    {
        context.Response.Headers.Add("X-Custom-Header", "MyValue");
        await _next(context);
    }
}

// In Program.cs
app.UseMiddleware<CustomMiddleware>();
```

### Common Middleware Conversions

| OWIN Pattern | ASP.NET Core Equivalent |
|--------------|------------------------|
| `app.Use()` | `app.UseMiddleware<T>()` or inline |
| `OwinMiddleware` | `Middleware` class with `InvokeAsync` |
| `IOwinContext` | `HttpContext` |
| `IOwinRequest/Response` | `HttpRequest/Response` |
| Connection properties | `HttpContext.Items` |

### Key Points for Developers

✅ **DO:**
- Use `IMiddleware` interface or extension methods
- Register middleware in `Program.cs`
- Use `HttpContext` instead of `IOwinContext`
- Use native ASP.NET Core middleware packages

❌ **DON'T:**
- Use OWIN packages
- Use `OwinMiddleware` base class
- Use `IOwinContext`
- Use WebActivator or OWIN startup classes

---

## 5. SQL Server Compact (Removed)

### What Changed?
**Old:** SQL Server Compact 4.0 database engine  
**New:** Microsoft SQL Server Express (or LocalDB for development)

### Migration Steps

If you have existing SQL Compact databases:

1. **Backup your database** (essential!)
2. **Export data** (SQL Management Tools or third-party tools)
3. **Create new SQL Server Express database**
4. **Import data** into new database
5. **Update connection string** in `appsettings.json`
6. **Test thoroughly** before deployment

### Example Connection Strings

**Development (LocalDB):**
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=nopCommerce;Integrated Security=true;"
  }
}
```

**Production (SQL Server Express):**
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=sqlserver-host;Database=nopCommerce;User Id=sa;Password=YourPassword;TrustServerCertificate=true;"
  }
}
```

### Why This Change?

| Factor | SQL Compact | SQL Server Express |
|--------|-------------|-------------------|
| .NET 8 Support | ❌ None | ✅ Full |
| Max DB Size | 4GB | 10GB |
| Performance | Limited | Better |
| Licensing | Free | Free |
| Tooling | Limited | Excellent |
| Long-term Support | ❌ No | ✅ Yes |

### Key Points for Developers

✅ **DO:**
- Use SQL Server Express for new projects
- Use LocalDB for development
- Test data migration thoroughly
- Update connection strings appropriately

❌ **DON'T:**
- Try to use old SQL Compact files directly
- Assume automatic schema migration
- Forget to backup before migration

---

## Troubleshooting

### "Package not found" errors
**Solution:** Clear NuGet cache and rebuild
```bash
dotnet nuget locals all --clear
dotnet restore
```

### EntityFramework "No DbContext configured"
**Solution:** Ensure DbContext is registered in Program.cs
```csharp
builder.Services.AddDbContext<NopDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
```

### Redis connection timeout
**Solution:** Verify Redis is running and connection string is correct
```bash
redis-cli ping  # Should return PONG
```

### Azure Storage 404 errors
**Solution:** Check container exists and blob names are correct
```csharp
var containerClient = _blobServiceClient.GetBlobContainerClient("containerName");
await containerClient.CreateIfNotExistsAsync();
```

---

## Summary Checklist

Before deploying to .NET 8:

- [ ] All EF6 code migrated to EF Core patterns
- [ ] All database operations use async/await
- [ ] Redis operations compatible with 2.8.0
- [ ] Azure Storage using new SDK (if applicable)
- [ ] All OWIN middleware converted to ASP.NET Core
- [ ] Connection strings updated for any database changes
- [ ] All unit tests passing with new packages
- [ ] Performance tested and validated
- [ ] Documentation updated for team

