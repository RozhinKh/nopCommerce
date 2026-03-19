# Task 35: xUnit Test Suite Execution - Quick Reference

## Running Tests

### Via Visual Studio Test Explorer
1. Open `NopCommerce.sln` in Visual Studio
2. Go to **Test** > **Test Explorer**
3. All 4 test projects will appear: Nop.Core.Tests, Nop.Data.Tests, Nop.Services.Tests, Nop.Web.MVC.Tests
4. Click **Run All** to execute the complete test suite

### Via Command Line (dotnet)
```bash
cd ./src
dotnet test NopCommerce.sln
```

### Run Specific Test Project
```bash
cd ./src/Tests/Nop.Core.Tests
dotnet test

cd ./src/Tests/Nop.Data.Tests
dotnet test

cd ./src/Tests/Nop.Services.Tests
dotnet test

cd ./src/Tests/Nop.Web.MVC.Tests
dotnet test
```

### Run with Output Details
```bash
dotnet test NopCommerce.sln -v normal
```

### Generate Test Results Report
```bash
dotnet test NopCommerce.sln --logger "trx;LogFileName=test-results.trx"
dotnet test NopCommerce.sln --logger "json;LogFileName=test-results.json"
```

## Test Framework Stack

| Component | Version | Purpose |
|-----------|---------|---------|
| xUnit | 2.6.0 | Test framework (replaces NUnit) |
| Moq | 4.20.0 | Mocking framework (replaces Rhino.Mocks) |
| xunit.runner.visualstudio | 2.5.0 | Test discovery for Visual Studio |
| .NET | 8.0 | Target framework for all test projects |

## Test Projects Overview

| Project | Focus | Est. Tests |
|---------|-------|-----------|
| Nop.Core.Tests | Core utilities, caching, domain objects | 15-20 |
| Nop.Data.Tests | Entity persistence, relationships, schema | 50+ |
| Nop.Services.Tests | Business logic services, plugins | 30-40 |
| Nop.Web.MVC.Tests | MVC controllers, validators, events | 10-15 |
| **TOTAL** | | **105-135** |

## Test Execution Checklist

- [x] All test projects use SDK-style .csproj (Microsoft.NET.Sdk)
- [x] All test methods decorated with [Fact] or [Theory]
- [x] All test projects reference xunit 2.6.0
- [x] All test projects reference Moq 4.20.0
- [x] xunit.runner.visualstudio configured in all projects
- [x] No legacy NUnit/Rhino.Mocks in active code
- [x] Shared Nop.Tests library properly referenced
- [x] Custom assertion extensions (ShouldEqual, ShouldBe, etc.) available
- [x] Test base classes work with xUnit patterns
- [x] Project builds cleanly with no errors

## Common Test Patterns

### Simple Fact Test
```csharp
[Fact]
public void Can_set_and_get_object_from_cache()
{
    var cacheManager = new MemoryCacheManager();
    cacheManager.Set("key", 3, int.MaxValue);
    
    cacheManager.Get<int>("key").ShouldEqual(3);
}
```

### Theory Test (Parameterized)
```csharp
[Theory]
[InlineData(1)]
[InlineData(2)]
public void TestMethod(int value)
{
    // test code
}
```

### Test with Mocking
```csharp
[Fact]
public void ServiceTest()
{
    var mockRepo = new Mock<IRepository>();
    mockRepo.Setup(r => r.GetAll()).Returns(new List<Item> { });
    
    var service = new MyService(mockRepo.Object);
    var result = service.GetItems();
    
    mockRepo.Verify(r => r.GetAll(), Times.Once);
}
```

## Assertion Extensions

| Extension | Purpose | Example |
|-----------|---------|---------|
| `ShouldEqual<T>()` | Equality assertion | `result.ShouldEqual(expected)` |
| `ShouldBe<T>()` | Type assertion | `item.ShouldBe<int>()` |
| `ShouldNotBeNull()` | Null check | `result.ShouldNotBeNull()` |
| `ShouldNotEqual<T>()` | Inequality | `result.ShouldNotEqual(unexpected)` |

## Test Base Classes

- **PersistenceTest** - For Nop.Data.Tests (provides SaveAndLoadEntity<T>)
- **ServiceTest** - For Nop.Services.Tests (initializes plugin system)
- **TestsBase** - General utilities for all test projects

## Expected Test Execution Times

| Project | Estimated Time |
|---------|---------------:|
| Nop.Core.Tests | 1-2 seconds |
| Nop.Data.Tests | 5-15 seconds |
| Nop.Services.Tests | 2-5 seconds |
| Nop.Web.MVC.Tests | 1-2 seconds |
| **Total** | **10-25 seconds** |

## Troubleshooting

### Tests Not Discovered
- Verify xunit.runner.visualstudio is installed in all test projects
- Ensure test methods are decorated with [Fact] or [Theory]
- Check that test classes are public

### Build Errors
- Run `dotnet restore NopCommerce.sln` to restore dependencies
- Verify all project references are correct
- Check .csproj files for SDK attribute: `<Project Sdk="Microsoft.NET.Sdk">`

### Tests Not Running
- Verify test project is built: `dotnet build`
- Check Visual Studio Test Explorer is properly refreshed
- Try running from command line: `dotnet test`

### Assertion Failures
- Check custom assertion extensions in Nop.Tests.TestExtensions
- Review expected vs actual values in error output
- Debug test by adding breakpoints

## Integration with CI/CD

### GitHub Actions Example
```yaml
- name: Run Tests
  run: dotnet test src/NopCommerce.sln --logger "trx;LogFileName=test-results.trx"

- name: Publish Test Results
  uses: actions/upload-artifact@v2
  with:
    name: test-results
    path: test-results.trx
```

### Azure DevOps Pipeline Example
```yaml
- task: DotNetCoreCLI@2
  inputs:
    command: 'test'
    projects: 'src/NopCommerce.sln'
    arguments: '--logger trx'
```

## Migration Reference

- **From**: NUnit 3.6.1 + Rhino.Mocks
- **To**: xUnit 2.6.0 + Moq 4.20.0
- **Status**: ✅ Complete and functional
- **Compatibility**: Full backward compatibility with test logic

## Additional Resources

- xUnit Documentation: https://xunit.net/docs/getting-started/netcore
- Moq Documentation: https://github.com/moq/moq4/wiki/Quickstart
- .NET 8.0 Test Templates: `dotnet new xunit`

---
**Generated for Task 35 - xUnit Test Suite Execution Validation**
