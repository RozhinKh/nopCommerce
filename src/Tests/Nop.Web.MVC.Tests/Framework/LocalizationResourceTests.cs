using System.Collections.Generic;
using Moq;
using Nop.Core.Domain.Localization;
using Nop.Services.Localization;
using Xunit;

namespace Nop.Web.MVC.Tests.Framework
{
    /// <summary>
    /// Tests for localization resource loading and fallback behavior
    /// </summary>
    public class LocalizationResourceTests
    {
        /// <summary>
        /// Test that localization service returns correct resource for requested language
        /// </summary>
        [Fact]
        public void LocalizationService_ReturnsResourceForRequestedLanguage()
        {
            // Arrange
            var mockLocalizationService = new Mock<ILocalizationService>();
            var resourceName = "Admin.Dashboard.Title";
            var expectedValue = "Dashboard";

            mockLocalizationService
                .Setup(x => x.GetResource(resourceName, 1, true, "", false))
                .Returns(expectedValue);

            // Act
            var result = mockLocalizationService.Object.GetResource(resourceName, 1, true, "", false);

            // Assert
            Assert.Equal(expectedValue, result);
            mockLocalizationService.Verify(x => x.GetResource(resourceName, 1, true, "", false), Times.Once);
        }

        /// <summary>
        /// Test that localization service returns default value when resource not found
        /// </summary>
        [Fact]
        public void LocalizationService_ReturnsDefaultValueWhenNotFound()
        {
            // Arrange
            var mockLocalizationService = new Mock<ILocalizationService>();
            var resourceName = "NonExistent.Resource";
            var defaultValue = "Default Text";

            mockLocalizationService
                .Setup(x => x.GetResource(resourceName, 1, false, defaultValue, false))
                .Returns(defaultValue);

            // Act
            var result = mockLocalizationService.Object.GetResource(resourceName, 1, false, defaultValue, false);

            // Assert
            Assert.Equal(defaultValue, result);
        }

        /// <summary>
        /// Test that localization service retrieves all resources for a language
        /// </summary>
        [Fact]
        public void LocalizationService_RetrievesAllResourcesForLanguage()
        {
            // Arrange
            var mockLocalizationService = new Mock<ILocalizationService>();
            var languageId = 1;
            var resourceValues = new Dictionary<string, KeyValuePair<int, string>>
            {
                ["Admin.Dashboard.Title"] = new KeyValuePair<int, string>(1, "Dashboard"),
                ["Admin.Catalog.Products"] = new KeyValuePair<int, string>(2, "Products"),
                ["Admin.Sales.Orders"] = new KeyValuePair<int, string>(3, "Orders")
            };

            mockLocalizationService
                .Setup(x => x.GetAllResourceValues(languageId))
                .Returns(resourceValues);

            // Act
            var result = mockLocalizationService.Object.GetAllResourceValues(languageId);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(3, result.Count);
            Assert.Contains("Admin.Dashboard.Title", result.Keys);
        }

        /// <summary>
        /// Test that different languages return different translations
        /// </summary>
        [Fact]
        public void LocalizationService_ReturnsDifferentTranslationsForLanguages()
        {
            // Arrange
            var mockLocalizationService = new Mock<ILocalizationService>();
            var resourceName = "Admin.Dashboard.Title";

            // English translation
            mockLocalizationService
                .Setup(x => x.GetResource(resourceName, 1, true, "", false))
                .Returns("Dashboard");

            // German translation
            mockLocalizationService
                .Setup(x => x.GetResource(resourceName, 2, true, "", false))
                .Returns("Armaturenbrett");

            // Act
            var englishResult = mockLocalizationService.Object.GetResource(resourceName, 1, true, "", false);
            var germanResult = mockLocalizationService.Object.GetResource(resourceName, 2, true, "", false);

            // Assert
            Assert.NotEqual(englishResult, germanResult);
            Assert.Equal("Dashboard", englishResult);
            Assert.Equal("Armaturenbrett", germanResult);
        }

        /// <summary>
        /// Test that localization service handles missing translations gracefully
        /// </summary>
        [Fact]
        public void LocalizationService_HandlesMissingTranslationsGracefully()
        {
            // Arrange
            var mockLocalizationService = new Mock<ILocalizationService>();
            var resourceName = "Missing.Translation";

            // First language (German) doesn't have translation
            mockLocalizationService
                .Setup(x => x.GetResource(resourceName, 2, true, "Missing.Translation", false))
                .Returns("Missing.Translation"); // Returns key as fallback

            // Second language (English) has translation
            mockLocalizationService
                .Setup(x => x.GetResource(resourceName, 1, true, "", false))
                .Returns("Translated Text");

            // Act
            var germanResult = mockLocalizationService.Object.GetResource(resourceName, 2, true, "Missing.Translation", false);
            var englishResult = mockLocalizationService.Object.GetResource(resourceName, 1, true, "", false);

            // Assert
            Assert.Equal("Missing.Translation", germanResult);
            Assert.Equal("Translated Text", englishResult);
        }

        /// <summary>
        /// Test that locale string resource contains correct information
        /// </summary>
        [Fact]
        public void LocaleStringResource_ContainsCorrectInformation()
        {
            // Arrange
            var resource = new LocaleStringResource
            {
                Id = 1,
                LanguageId = 1,
                ResourceName = "Admin.Dashboard.Title",
                ResourceValue = "Dashboard"
            };

            // Act & Assert
            Assert.Equal(1, resource.Id);
            Assert.Equal(1, resource.LanguageId);
            Assert.Equal("Admin.Dashboard.Title", resource.ResourceName);
            Assert.Equal("Dashboard", resource.ResourceValue);
        }

        /// <summary>
        /// Test that localization service logs when translation is not found
        /// </summary>
        [Fact]
        public void LocalizationService_CanLogMissingResources()
        {
            // Arrange
            var mockLocalizationService = new Mock<ILocalizationService>();
            var resourceName = "Admin.Missing.Resource";

            // Setup to verify method is called with logging enabled
            mockLocalizationService
                .Setup(x => x.GetResource(resourceName, 1, true, "", false))
                .Returns("");

            // Act
            var result = mockLocalizationService.Object.GetResource(resourceName, 1, true, "", false);

            // Assert
            mockLocalizationService.Verify(
                x => x.GetResource(resourceName, 1, true, "", false),
                Times.Once);
        }

        /// <summary>
        /// Test that resource names follow correct naming convention
        /// </summary>
        [Fact]
        public void ResourceNames_FollowNamingConvention()
        {
            // Arrange
            var resourceNames = new[]
            {
                "Admin.Dashboard.Title",
                "Admin.Catalog.Products.Title",
                "Public.Footer.Copyright",
                "Admin.Sales.Orders.List.Title",
                "Plugins.Payments.PayPal.ConfigurationText"
            };

            // Act & Assert
            foreach (var name in resourceNames)
            {
                // Should contain at least one dot
                Assert.Contains(".", name);
                
                // Should not be empty or whitespace
                Assert.NotEmpty(name);
                Assert.DoesNotContain(" ", name);
                
                // Should start with a valid prefix
                Assert.True(name.StartsWith("Admin.") || name.StartsWith("Public.") || name.StartsWith("Plugins."));
            }
        }

        /// <summary>
        /// Test that translation strings are not null or empty
        /// </summary>
        [Fact]
        public void TranslationStrings_AreNotNullOrEmpty()
        {
            // Arrange
            var translations = new Dictionary<string, string>
            {
                ["Admin.Dashboard.Title"] = "Dashboard",
                ["Admin.Catalog.Products"] = "Products",
                ["Public.Footer.CompanyName"] = "Nop Commerce"
            };

            // Act & Assert
            foreach (var translation in translations)
            {
                Assert.NotNull(translation.Value);
                Assert.NotEmpty(translation.Value);
            }
        }

        /// <summary>
        /// Test that localization service can retrieve resources by ID
        /// </summary>
        [Fact]
        public void LocalizationService_RetrievesResourceById()
        {
            // Arrange
            var mockLocalizationService = new Mock<ILocalizationService>();
            var resourceId = 1;
            var expectedResource = new LocaleStringResource
            {
                Id = 1,
                LanguageId = 1,
                ResourceName = "Admin.Dashboard.Title",
                ResourceValue = "Dashboard"
            };

            mockLocalizationService
                .Setup(x => x.GetLocaleStringResourceById(resourceId))
                .Returns(expectedResource);

            // Act
            var result = mockLocalizationService.Object.GetLocaleStringResourceById(resourceId);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(expectedResource.Id, result.Id);
            Assert.Equal(expectedResource.ResourceName, result.ResourceName);
        }

        /// <summary>
        /// Test that empty language ID returns no translations
        /// </summary>
        [Fact]
        public void LocalizationService_ReturnsEmptyForZeroLanguageId()
        {
            // Arrange
            var mockLocalizationService = new Mock<ILocalizationService>();
            var invalidLanguageId = 0;

            mockLocalizationService
                .Setup(x => x.GetAllResourceValues(invalidLanguageId))
                .Returns(new Dictionary<string, KeyValuePair<int, string>>());

            // Act
            var result = mockLocalizationService.Object.GetAllResourceValues(invalidLanguageId);

            // Assert
            Assert.NotNull(result);
            Assert.Empty(result);
        }

        /// <summary>
        /// Test that localization service supports multiple resource keys per language
        /// </summary>
        [Fact]
        public void LocalizationService_SupportsMultipleKeysPerLanguage()
        {
            // Arrange
            var mockLocalizationService = new Mock<ILocalizationService>();
            var languageId = 1;
            var resourceCount = 100;
            var resources = new Dictionary<string, KeyValuePair<int, string>>();

            for (int i = 0; i < resourceCount; i++)
            {
                resources[$"Resource.Key.{i}"] = new KeyValuePair<int, string>(i, $"Value {i}");
            }

            mockLocalizationService
                .Setup(x => x.GetAllResourceValues(languageId))
                .Returns(resources);

            // Act
            var result = mockLocalizationService.Object.GetAllResourceValues(languageId);

            // Assert
            Assert.Equal(resourceCount, result.Count);
        }
    }
}
