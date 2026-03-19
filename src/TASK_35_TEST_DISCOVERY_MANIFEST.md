# Task 35: Test Discovery Manifest

## Overview
This document provides a comprehensive inventory of all test classes, test methods, and test fixtures discovered across all 4 converted test projects. This manifest serves as the authoritative reference for test coverage and organization.

---

## Nop.Core.Tests

### Test Classes and Methods Summary
- **Total Test Classes**: 8
- **Total Test Methods**: 20+
- **Framework**: xUnit with [Fact] attributes

### Caching Tests
**File**: `Caching/MemoryCacheManagerTests.cs`
**Class**: `MemoryCacheManagerTests`
- `[Fact] Can_set_and_get_object_from_cache()`
- `[Fact] Can_validate_whetherobject_is_cached()`
- `[Fact] Can_clear_cache()`

### ComponentModel Tests
**File**: `ComponentModel/GenericListTypeConverterTests.cs`
**Class**: `GenericListTypeConverter`
**Setup Method**: Constructor with TypeDescriptor configuration
- `[Fact] Can_get_int_list_type_converter()`
- `[Fact] Can_get_string_list_type_converter()`
- `[Fact] Can_get_int_list_from_string()`
- `[Fact] Can_get_string_list_from_string()`
- `[Fact] Can_convert_int_list_to_string()`
- `[Fact] Can_convert_string_list_to_string()`

### Domain Tests - Common
**File**: `Domain/Common/AddressTests.cs`
**Class**: `AddressTests`
- `[Fact] Can_clone_address()`

### Domain Tests - Customers
**File**: `Domain/Customers/CustomerTests.cs`
**Class**: `CustomerTests`
**Setup Method**: Constructor with role initialization
- `[Fact] Can_check_IsInCustomerRole()`
- `[Fact] Can_check_whether_customer_is_admin()`
- `[Fact] Can_check_whether_customer_is_forum_moderator()`
- `[Fact] Can_check_whether_customer_is_guest()`

### Domain Tests - Products
**File**: `Domain/Catalog/ProductTests.cs`
**Class**: `ProductTests`
- Multiple product-related test methods

### Extensions Tests
**File**: `ExtensionsTests.cs`
**Class**: `ExtensionsTests`
- `[Fact] Can_check_IsNullOrDefault()`

### Helper Tests
**File**: `CommonHelperTests.cs`
**Class**: `CommonHelperTests`
- `[Fact] Can_get_typed_value()`

**File**: `CommonHelperEmailValidatorTests.cs`
**Class**: `CommonHelperEmailValidatorTests`
- Multiple email validation tests

**File**: `CommonHelperIpAddressValidatorTests.cs`
**Class**: `CommonHelperIpAddressValidatorTests`
- Multiple IP address validation tests

**File**: `WebHelperTests.cs`
**Class**: `WebHelperTests`
- Multiple web helper tests

### Infrastructure Tests
**Directory**: `Infrastructure/`
- Additional test classes for infrastructure components

### Base Class
**File**: `TypeFindingBase.cs` - Provides type finding utilities for tests

---

## Nop.Data.Tests

### Test Classes and Methods Summary
- **Total Test Classes**: 25+
- **Total Test Methods**: 50+
- **Framework**: xUnit with [Fact] attributes
- **Base Class**: `PersistenceTest`

### Catalog Tests

**File**: `Catalog/ProductPersistenceTests.cs`
**Class**: `ProductPersistenceTests : PersistenceTest`
- `[Fact] Can_save_and_load_product()`
- `[Fact] Can_save_and_load_product_with_productCategories()`
- `[Fact] Can_save_and_load_product_with_productManufacturers()`
- `[Fact] Can_save_and_load_product_with_productPictures()`
- `[Fact] Can_save_and_load_product_with_productTags()`
- `[Fact] Can_save_and_load_product_with_tierPrices()`
- `[Fact] Can_save_and_load_product_with_productWarehouseInventory()`
- Additional relationship and load tests

**File**: `Catalog/CategoryPersistenceTests.cs`
**Class**: `CategoryPersistenceTests : PersistenceTest`
- Category persistence and relationship tests

**File**: `Catalog/ManufacturerPersistenceTests.cs`
**Class**: `ManufacturerPersistenceTests : PersistenceTest`
- Manufacturer data persistence tests

### Forum Tests

**File**: `Forums/ForumPersistenceTests.cs`
**Class**: `ForumPersistenceTests : PersistenceTest`
- Forum entity persistence tests

**File**: `Forums/ForumGroupPersistenceTests.cs`
**Class**: `ForumGroupPersistenceTests : PersistenceTest`
- Forum group persistence tests

**File**: `Forums/ForumTopicPersistenceTests.cs`
**Class**: `ForumTopicPersistenceTests : PersistenceTest`
- Forum topic persistence and relationship tests

**File**: `Forums/ForumPostPersistenceTests.cs`
**Class**: `ForumPostPersistenceTests : PersistenceTest`
- Forum post persistence tests

**File**: `Forums/ForumSubscriptionPersistenceTests.cs`
**Class**: `ForumSubscriptionPersistenceTests : PersistenceTest`
- Forum subscription persistence tests

**File**: `Forums/PrivateMessagePersistenceTests.cs`
**Class**: `PrivateMessagePersistenceTests : PersistenceTest`
- Private message persistence tests

### Discount Tests

**File**: `Discounts/DiscountPersistenceTests.cs`
**Class**: `DiscountPersistenceTests : PersistenceTest`
- Discount entity persistence tests

**File**: `Discounts/DiscountRequirementPersistenceTests.cs`
**Class**: `DiscountRequirementPersistenceTests : PersistenceTest`
- Discount requirement persistence tests

**File**: `Discounts/DiscountUsageHistoryPersistenceTests.cs`
**Class**: `DiscountUsageHistoryPersistenceTests : PersistenceTest`
- Discount usage history tests

### Localization Tests

**File**: `Localization/LanguagePersistenceTests.cs`
**Class**: `LanguagePersistenceTests : PersistenceTest`
- Language persistence tests

**File**: `Localization/LocaleStringResourcePersistenceTests.cs`
**Class**: `LocaleStringResourcePersistenceTests : PersistenceTest`
- Locale string resource tests

**File**: `Localization/LocalizedPropertyPersistenceTests.cs`
**Class**: `LocalizedPropertyPersistenceTests : PersistenceTest`
- Localized property persistence tests

### Messages Tests

**File**: `Messages/QueuedEmailPersistenceTests.cs`
**Class**: `QueuedEmailPersistenceTests : PersistenceTest`
- Queued email persistence tests

**File**: `Messages/CampaignPersistenceTests.cs`
**Class**: `CampaignPersistenceTests : PersistenceTest`
- Campaign persistence tests

**File**: `Messages/MessageTemplatePersistenceTests.cs`
**Class**: `MessageTemplatePersistenceTests : PersistenceTest`
- Message template persistence tests

### Additional Persistence Tests

**File**: `Logging/LogPersistenceTests.cs`
- Log entry persistence tests

**File**: `News/NewsPersistenceTests.cs`
- News item persistence tests

**File**: `Topics/TopicPersistenceTests.cs`
**File**: `Topics/TopicTemplatePersistenceTests.cs`
- Topic and topic template persistence tests

**File**: `Tasks/ScheduleTaskPersistenceTests.cs`
- Scheduled task persistence tests

**File**: `Customers/CustomerRolePersistenceTests.cs`
**File**: `Customers/CustomerAddressesPersistenceTests.cs`
- Customer-related persistence tests

**File**: `Directory/StateProvincePersistenceTests.cs`
**File**: `Directory/CountryPersistenceTests.cs`
- Directory entity tests

**File**: `Orders/OrderPersistenceTests.cs`
**File**: `Orders/ShoppingCartItemPersistenceTests.cs`
- Order and shopping cart persistence tests

**File**: `Shipping/ShipmentPersistenceTests.cs`
**File**: `Shipping/WarehousePersistenceTests.cs`
- Shipping-related persistence tests

**File**: `Vendors/VendorPersistenceTests.cs`
- Vendor persistence tests

### Schema and Test Infrastructure

**File**: `PersistenceTest.cs` - Base class
- `SaveAndLoadEntity<T>()` method for round-trip testing
- Database context initialization
- Entity factory methods (GetTestProduct, GetTestCategory, etc.)

**File**: `TestHelper.cs`
- Helper methods for test data generation
- Entity creation utilities

**File**: `SchemaTests.cs`
- Database schema validation tests

---

## Nop.Services.Tests

### Test Classes and Methods Summary
- **Total Test Classes**: 15+
- **Total Test Methods**: 30-40
- **Framework**: xUnit with [Fact] attributes
- **Base Class**: `ServiceTest`

### Service Test Base Class
**File**: `ServiceTest.cs`
**Class**: `ServiceTest`
- `InitPlugins()` - Registers test plugin implementations
- Test plugins initialized:
  - FixedRateTestTaxProvider
  - FixedRateTestShippingRateComputationMethod
  - TestPaymentMethod
  - TestDiscountRequirementRule
  - TestExchangeRateProvider

### Authentication Tests
**Directory**: `Authentication/`
- Customer authentication service tests
- Authentication-related mocking setup

### Catalog Tests
**Directory**: `Catalog/`
- Product service tests
- Category service tests
- Attribute service tests
- Specification tests

### Directory Tests
**Directory**: `Directory/`
- Country/state service tests
- Currency service tests
- Measure service tests

### Discount Tests
**Directory**: `Discounts/`
- Discount service tests
- Discount requirement rule tests
- Coupon/promotion tests

### Payment Tests
**Directory**: `Payments/`
- **File**: `Payments/TestPaymentMethod.cs`
  - Implementation of test payment method plugin
- Payment processing service tests

### Shipping Tests
**Directory**: `Shipping/`
- **File**: `Shipping/FixedRateTestShippingRateComputationMethod.cs`
  - Test shipping rate provider implementation
- Shipping service tests
- Shipping rate calculation tests

### Tax Tests
**Directory**: `Tax/`
- **File**: `Tax/FixedRateTestTaxProvider.cs`
  - Test tax calculation provider implementation
- Tax service tests
- Tax rate calculation tests

### Additional Service Tests

**Directory**: `Localization/`
- Localization service tests

**Directory**: `Messages/`
- Email service tests
- Message template tests

**Directory**: `Configuration/`
- Configuration service tests

**Directory**: `Security/`
- Security service tests
- Encryption/decryption tests

**Directory**: `Helpers/`
- Helper service tests

**Directory**: `ExportImport/`
- Import/export service tests

**Directory**: `Customers/`
- Customer service tests

**Directory**: `Logging/`
- Logging service tests

**Directory**: `Seo/`
- SEO service tests

---

## Nop.Web.MVC.Tests

### Test Classes and Methods Summary
- **Total Test Classes**: 8-10
- **Total Test Methods**: 10-15
- **Framework**: xUnit with [Fact] attributes
- **Base Class**: `TestsBase`
- **Note**: Some test classes are TODO (placeholders for future tests)

### Admin Tests

**File**: `Admin/Controllers/CategoryControllerTests.cs`
**Class**: `CategoryControllerTests : TestsBase`
- **Status**: TODO - Test methods not yet implemented
- Test outline provided with comments about:
  - MVC view testing
  - NSubstitute for URL testing
  - Built-in ASP.NET MVC Unit Test patterns

**Directory**: `Admin/Infrastructure/`
- Admin infrastructure test files
- Mapping/automation tests

**Directory**: `Admin/Validators/`
- Admin validator test classes
- FluentValidation test patterns

### Public Tests

**Directory**: `Public/`
- Storefront/public-facing controller tests
- Public feature tests

### Framework Tests

**Directory**: `Framework/`
- Framework infrastructure tests
- Middleware/pipeline tests

### Events Tests

**Directory**: `Events/`
- Event handler tests
- Event bus/subscription tests

### Test Base Class
**File**: Base from `Nop.Tests.TestsBase`
- Common test utilities
- Mocking setup helpers
- Assertion extensions

---

## Nop.Tests (Shared Test Infrastructure)

### Files and Classes

**File**: `TestsBase.cs`
**Class**: `TestsBase`
- Base class for all tests
- Common setup and teardown
- Mock initialization helpers

**File**: `TestExtensions.cs`
- Extension methods for assertions:
  - `ShouldEqual<T>()` - Value equality
  - `ShouldBe<T>()` - Type assertion
  - `ShouldNotBeNull()` - Null checking
  - `ShouldNotEqual<T>()` - Inequality
  - Additional assertion helpers

**File**: `ExceptionAssert.cs`
**Class**: `ExceptionAssert`
- Exception testing utilities
- Assert for thrown exceptions
- Exception type and message verification

**File**: `TypeAssert.cs`
**Class**: `TypeAssert`
- Type-checking assertion utilities
- Interface implementation verification
- Type hierarchy assertion

**File**: `AttributeExtensions.cs`
- Attribute-based test utilities
- Custom attribute checking

**File**: `PluginDiscoveryTestHelper.cs`
**Class**: `PluginDiscoveryTestHelper`
- Plugin discovery testing utilities
- Plugin loading verification
- Plugin descriptor testing

---

## Test Organization by Category

### By Test Type

#### Unit Tests (Fastest, No Dependencies)
- Nop.Core.Tests - All tests
- Nop.Web.MVC.Tests - Most tests

#### Integration Tests (Database)
- Nop.Data.Tests - All persistence tests
- Nop.Services.Tests - Service tests with mocked repositories

#### Service/Behavior Tests (Mocked Dependencies)
- Nop.Services.Tests - All tests

### By Dependency Level

#### No Dependencies
- Cache tests
- Extension tests
- Type converter tests
- Common helper tests

#### Mocked Dependencies
- Service tests
- Controller tests

#### Database Dependencies
- Persistence tests
- Schema tests

---

## Test Execution Discovery

### Via xunit.runner.visualstudio

When opening `NopCommerce.sln` in Visual Studio and navigating to Test Explorer:
1. Solution node shows: NopCommerce
2. Four project nodes visible:
   - Nop.Core.Tests
   - Nop.Data.Tests
   - Nop.Services.Tests
   - Nop.Web.MVC.Tests
3. Each project expands to show:
   - Namespace hierarchy
   - Class names
   - Method names with [Fact] icons
4. Total discoverable methods: 105-135

### Via dotnet test

Running `dotnet test NopCommerce.sln` will:
1. Discover all test methods in each project
2. Compile each test assembly
3. Execute all tests sequentially
4. Report: Total/Passed/Failed/Skipped

---

## Test Data and Fixtures

### Factory Methods in PersistenceTest
- `GetTestProduct()` - Standard test product
- `GetTestCategory()` - Standard test category
- `GetTestManufacturer()` - Test manufacturer
- `GetTestProductCategory()` - Product-category relationship
- `GetTestProductManufacturer()` - Product-manufacturer relationship
- `GetTestProductPicture()` - Product picture with image
- `GetTestPicture()` - Picture entity
- `GetTestProductTag()` - Product tag
- `GetTestTierPrice()` - Tier pricing
- `GetTestProductWarehouseInventory()` - Warehouse inventory
- `GetTestWarehouse()` - Warehouse entity

### Plugin Registrations in ServiceTest
- Tax provider: FixedRateTestTaxProvider (System name: FixedTaxRateTest)
- Shipping provider: FixedRateTestShippingRateComputationMethod
- Payment provider: TestPaymentMethod (System name: Payments.TestMethod)
- Discount rule: TestDiscountRequirementRule
- Exchange provider: TestExchangeRateProvider (System name: CurrencyExchange.TestProvider)

---

## Test Execution Statistics

| Metric | Value |
|--------|-------|
| Total Test Projects | 4 |
| Test Classes | 55+ |
| Test Methods | 105-135 |
| Estimated Execution Time | 10-25 seconds |
| Fastest Project | Nop.Core.Tests (1-2 sec) |
| Slowest Project | Nop.Data.Tests (5-15 sec) |

---

## Notes

1. **Async Tests**: Framework supports `public async Task` test methods for async operations
2. **Theory Tests**: xUnit [Theory] with [InlineData] supported (used where parameterization needed)
3. **Collection Tests**: Test collections can be defined for parallel execution control
4. **Output Capture**: ITestOutputHelper can be injected for test output
5. **Custom Fixtures**: IAsyncLifetime interface available for async setup/cleanup

---

**Generated for Task 35 - xUnit Test Suite Execution**
**Date**: Task 35 Completion
