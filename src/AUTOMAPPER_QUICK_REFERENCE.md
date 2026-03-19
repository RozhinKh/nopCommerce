# AutoMapper Quick Reference Guide

## How to Use IMapper in Your Code

### Dependency Injection (Recommended)

```csharp
public class MyService
{
    private readonly IMapper _mapper;

    // Autofac injects IMapper automatically
    public MyService(IMapper mapper)
    {
        _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
    }

    public void DoSomething()
    {
        // Use the mapper
        var model = _mapper.Map<Entity, Model>(entity);
    }
}
```

### In Controllers

```csharp
public class MyController : Controller
{
    private readonly IMapper _mapper;

    public MyController(IMapper mapper)
    {
        _mapper = mapper;
    }

    public IActionResult Index()
    {
        var entity = /* get from database */;
        var model = _mapper.Map<Entity, Model>(entity);
        return View(model);
    }
}
```

### Static Access (Deprecated)

```csharp
// Old way - works but discouraged
var model = AutoMapperConfiguration.Mapper.Map<Entity, Model>(entity);
```

---

## How to Add Mapper Configuration in a Plugin

1. Create a new file in your plugin: `Infrastructure/Mapper/YourPluginMapperConfiguration.cs`

2. Implement `IMapperConfiguration`:

```csharp
using System;
using AutoMapper;
using Nop.Core.Infrastructure.Mapper;
using YourPlugin.Domain;
using YourPlugin.Models;

namespace YourPlugin.Infrastructure.Mapper
{
    public class YourPluginMapperConfiguration : IMapperConfiguration
    {
        public Action<IMapperConfigurationExpression> GetConfiguration()
        {
            return cfg =>
            {
                // Register your mappings here
                cfg.CreateMap<Product, ProductModel>();
                cfg.CreateMap<ProductModel, Product>();
            };
        }

        public int Order => 100; // Core uses 0, so use > 0 for plugins
    }
}
```

3. Done! The mapper will be automatically discovered and registered at startup.

---

## Mapping Examples

### Simple Mapping

```csharp
var source = new SourceEntity { Id = 1, Name = "Test" };
var destination = _mapper.Map<SourceEntity, DestinationModel>(source);
```

### Mapping with Custom Configuration

```csharp
cfg.CreateMap<Source, Destination>()
    .ForMember(d => d.DisplayName, opt => opt.MapFrom(s => s.Name))
    .ForMember(d => d.Extra, opt => opt.Ignore());
```

### Mapping to Existing Object

```csharp
var model = new DestinationModel { Id = 1 };
_mapper.Map(source, model); // Updates model with data from source
```

### Reverse Mapping

```csharp
cfg.CreateMap<Source, Destination>().ReverseMap();
// Now both Source->Destination AND Destination->Source work
```

---

## Troubleshooting

### IMapper Not Found

**Error**: "Unable to resolve service for type 'AutoMapper.IMapper'"

**Solution**: Make sure your class is registered in the DI container and accepts IMapper in its constructor.

### Mapping Configuration Not Found

**Error**: "Missing map configuration"

**Solution**: Ensure your `IMapperConfiguration.GetConfiguration()` registers the mapping.

### Static Access Fails

**Error**: "AutoMapper has not been initialized"

**Solution**: Only use static access after application startup. Use dependency injection instead.

---

## Configuration Discovery Order

The ConfigureAutoMapper() method:

1. ✅ Scans all loaded assemblies (core + plugins)
2. ✅ Finds all `IMapperConfiguration` implementations
3. ✅ Sorts by `Order` property (lower = first)
4. ✅ Calls `GetConfiguration()` on each
5. ✅ Applies all configuration actions
6. ✅ Registers with DI container

**Order values**:
- `Order = 0`: Core configuration (AdminMapperConfiguration)
- `Order = 1-99`: Reserved
- `Order = 100+`: Plugin configurations

---

## Key Files

| File | Purpose |
|------|---------|
| `Program.cs` (lines 308-386) | AutoMapper discovery and registration |
| `AutoMapperConfiguration.cs` | Static mapper initialization |
| `IMapperConfiguration.cs` | Interface for custom configurations |
| `AdminMapperConfiguration.cs` | Core admin area mappings |
| `AUTOMAPPER_DI_INTEGRATION.md` | Comprehensive guide |

---

## Debugging

### Check if Mapper is Registered

```csharp
// In any service with IMapper injected
var mapperType = _mapper.GetType();
System.Diagnostics.Debug.WriteLine($"Mapper type: {mapperType}");
```

### Enable Debug Output

Look in Visual Studio Debug Output window (Debug → Windows → Output) for:
- "Discovering AutoMapper configurations..."
- "Found X IMapperConfiguration implementations"
- "Registered mapper configuration: ..."
- "Static AutoMapperConfiguration initialized"
- "AutoMapper configured successfully"

### Test in Unit Tests

```csharp
[TestFixture]
public class MyMapperConfigurationTest
{
    [Test]
    public void Configuration_is_valid()
    {
        var config = new MyMapperConfiguration();
        var actions = new List<Action<IMapperConfigurationExpression>> 
        { 
            config.GetConfiguration() 
        };
        AutoMapperConfiguration.Init(actions);
        AutoMapperConfiguration.MapperConfiguration.AssertConfigurationIsValid();
    }
}
```

---

## Migration from Static to DI

### Before (Static)
```csharp
public class OldService
{
    public void DoMapping()
    {
        var result = AutoMapperConfiguration.Mapper.Map<Source, Dest>(item);
    }
}
```

### After (DI)
```csharp
public class NewService
{
    private readonly IMapper _mapper;
    
    public NewService(IMapper mapper)
    {
        _mapper = mapper;
    }
    
    public void DoMapping()
    {
        var result = _mapper.Map<Source, Dest>(item);
    }
}
```

---

## Common Errors & Solutions

| Error | Cause | Solution |
|-------|-------|----------|
| "Unable to resolve IMapper" | Service not registered in DI | Use constructor injection, don't try to manually resolve |
| "Missing map configuration" | Mapping not defined | Add mapping in GetConfiguration() |
| "AutoMapper not initialized" | Static access before startup | Use DI injection instead |
| "Configuration invalid" | Mapping error exists | Run test with AssertConfigurationIsValid() |

---

## Additional Resources

- See `AUTOMAPPER_DI_INTEGRATION.md` for complete guide
- See `MapperExample.cs` for code examples
- See `AdminMapperConfiguration.cs` for real implementation example
- See `AutoMapperConfigurationTest.cs` for unit test example

