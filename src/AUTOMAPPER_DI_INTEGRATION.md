# AutoMapper Dependency Injection Integration

## Overview

AutoMapper is integrated into the nopCommerce application with full support for dependency injection. The application discovers `IMapperConfiguration` implementations at startup and registers AutoMapper in the Autofac DI container.

## How It Works

### 1. Profile Discovery (Program.cs)

During application startup in `Program.cs`, the `ConfigureAutoMapper` method:
- Discovers all `IMapperConfiguration` implementations in loaded assemblies (core + plugins)
- Instantiates each configuration class
- Collects all configuration actions and sorts them by Order
- Registers the configurations with both:
  - **Static Access**: `AutoMapperConfiguration.Init()` for backward compatibility
  - **DI Container**: Registers `IMapper` as a singleton in Autofac

### 2. Supported Registration Methods

#### Method 1: IMapperConfiguration Interface (Recommended for nopCommerce)

Create a class implementing `IMapperConfiguration` in your assembly:

```csharp
using AutoMapper;
using Nop.Core.Infrastructure.Mapper;

namespace MyNamespace
{
    public class MyMapperConfiguration : IMapperConfiguration
    {
        public Action<IMapperConfigurationExpression> GetConfiguration()
        {
            Action<IMapperConfigurationExpression> action = cfg =>
            {
                // Register your mappings here
                cfg.CreateMap<SourceClass, DestinationClass>();
                // ... more mappings
            };
            return action;
        }

        public int Order
        {
            get { return 100; } // Lower order = executed first
        }
    }
}
```

**Advantages:**
- Works with nopCommerce's plugin architecture
- Supports ordering via `Order` property
- Automatic discovery and registration

#### Method 2: Dependency Injection (Modern Approach)

Inject `IMapper` directly into services, controllers, or other classes:

```csharp
using AutoMapper;

public class MyService
{
    private readonly IMapper _mapper;

    public MyService(IMapper mapper)
    {
        _mapper = mapper;
    }

    public void MapEntities()
    {
        var source = new SourceEntity { Id = 1, Name = "Test" };
        var destination = _mapper.Map<DestinationModel>(source);
    }
}
```

#### Method 3: Static Access (Backward Compatibility)

Existing code using static access will continue to work:

```csharp
using Nop.Core.Infrastructure.Mapper;

// Old code - still works
var destination = AutoMapperConfiguration.Mapper.Map<SourceEntity, DestinationModel>(source);
```

**Note:** This is deprecated. New code should use dependency injection instead.

## Startup Flow

1. **ConfigureServices** in Program.cs calls:
   - `RegisterCoreServices()` - registers the TypeFinder
   - `RegisterDependencies()` - loads plugin assemblies
   - `ConfigureAutoMapper()` - discovers and registers mapper configurations

2. **ConfigureAutoMapper** process:
   - Finds all `IMapperConfiguration` implementations
   - Retrieves configuration actions from each
   - Initializes static `AutoMapperConfiguration` for backward compatibility
   - Registers `MapperConfiguration` and `IMapper` in the Autofac container

3. **IMapper Resolution** at runtime:
   - Services request `IMapper` via constructor injection
   - Autofac provides the singleton instance registered during startup

## Example: Adding a Plugin Mapper Configuration

If you're developing a plugin with custom mappings:

```csharp
// File: Nop.Plugin.MyPlugin/Infrastructure/Mapper/MyPluginMapperConfiguration.cs

using System;
using AutoMapper;
using Nop.Core.Infrastructure.Mapper;
using Nop.Plugin.MyPlugin.Domain;
using Nop.Plugin.MyPlugin.Models;

namespace Nop.Plugin.MyPlugin.Infrastructure.Mapper
{
    public class MyPluginMapperConfiguration : IMapperConfiguration
    {
        public Action<IMapperConfigurationExpression> GetConfiguration()
        {
            return cfg =>
            {
                cfg.CreateMap<MyEntity, MyModel>()
                    .ForMember(d => d.CustomProperty, opt => opt.MapFrom(s => s.SourceProperty));
                
                cfg.CreateMap<MyModel, MyEntity>()
                    .ForMember(d => d.SourceProperty, opt => opt.MapFrom(s => s.CustomProperty));
            };
        }

        public int Order => 0;
    }
}
```

The plugin's mapper configuration will be automatically discovered and registered alongside core and other plugin configurations.

## Configuration Order

Mapper configurations are executed in ascending order of their `Order` property:

- `Order = 0`: Highest priority (runs first)
- `Order = 10`: Medium priority
- `Order = 100`: Lower priority (runs last)

nopCommerce core configuration uses `Order = 0`, so custom configurations should use values > 0 to ensure core mappings are registered first.

## Debugging

Enable debug output to see the mapper discovery and registration process:

In Visual Studio, check the Debug Output window (Debug → Windows → Output) during application startup to see:
- "Discovering AutoMapper configurations..."
- Number of implementations found
- Each configuration being registered
- "Static AutoMapperConfiguration initialized"
- "AutoMapper configured successfully"

## Requirements

- **AutoMapper NuGet Package**: Already referenced in Nop.Core
- **Autofac Extension**: AutoMapper support is built into Autofac.Extensions.DependencyInjection
- **Platform**: ASP.NET Core (using modern DI pattern)

## Migration Guide

### From Static Access to DI

**Before (deprecated):**
```csharp
public class MyClass
{
    public void DoSomething()
    {
        var result = AutoMapperConfiguration.Mapper.Map<Source, Dest>(source);
    }
}
```

**After (recommended):**
```csharp
public class MyClass
{
    private readonly IMapper _mapper;
    
    public MyClass(IMapper mapper)
    {
        _mapper = mapper;
    }
    
    public void DoSomething()
    {
        var result = _mapper.Map<Source, Dest>(source);
    }
}
```

## Troubleshooting

### IMapper Not Found
If you get "Unable to resolve IMapper":
1. Ensure your `IMapperConfiguration` is in an assembly that's loaded
2. Check that plugins are loaded from Plugins/Bin directory
3. Verify `ConfigureAutoMapper` is called in ConfigureServices

### Mappings Not Found
If you get "Missing map configuration":
1. Verify your `IMapperConfiguration.GetConfiguration()` registers the mapping
2. Check the Order property isn't preventing your config from running
3. Enable debug output to confirm your configuration was discovered

### Static Access Fails
If `AutoMapperConfiguration.Mapper` throws "not initialized":
1. Ensure you're using it after application startup
2. Check that `ConfigureAutoMapper.Init()` was called
3. Use dependency injection instead for new code
