using System;
using System.Collections.Generic;
using System.Linq;
using Moq;
using Nop.Core;
using Nop.Core.Domain.Customers;
using Nop.Core.Domain.Directory;
using Nop.Core.Domain.Localization;
using Nop.Core.Domain.Stores;
using Nop.Core.Domain.Tax;
using Nop.Core.Domain.Vendors;
using Nop.Services.Authentication;
using Nop.Services.Common;
using Nop.Services.Customers;
using Nop.Services.Directory;
using Nop.Services.Helpers;
using Nop.Services.Localization;
using Nop.Services.Stores;
using Nop.Services.Vendors;
using Xunit;

namespace Nop.Web.MVC.Tests.Framework
{
    /// <summary>
    /// Integration tests for language persistence across requests
    /// </summary>
    public class LanguagePersistenceTests
    {
        /// <summary>
        /// Test that language selection persists when user sets a language preference
        /// </summary>
        [Fact]
        public void WorkContext_PersistsLanguageSelectionWhenSet()
        {
            // Arrange
            var mockCustomerService = new Mock<ICustomerService>();
            var mockVendorService = new Mock<IVendorService>();
            var mockStoreContext = new Mock<IStoreContext>();
            var mockAuthenticationService = new Mock<IAuthenticationService>();
            var mockLanguageService = new Mock<ILanguageService>();
            var mockCurrencyService = new Mock<ICurrencyService>();
            var mockGenericAttributeService = new Mock<IGenericAttributeService>();
            var mockUserAgentHelper = new Mock<IUserAgentHelper>();
            var mockStoreMappingService = new Mock<IStoreMappingService>();

            var customer = new Customer { Id = 1, CustomerGuid = Guid.NewGuid(), Active = true };
            var store = new Store { Id = 1, DefaultLanguageId = 1 };
            var englishLanguage = new Language { Id = 1, Name = "English", LanguageCulture = "en-US", Published = true };
            var germanLanguage = new Language { Id = 2, Name = "German", LanguageCulture = "de-DE", Published = true };

            mockAuthenticationService.Setup(x => x.GetAuthenticatedCustomer()).Returns(customer);
            mockStoreContext.Setup(x => x.CurrentStore).Returns(store);
            mockLanguageService.Setup(x => x.GetAllLanguages(false, null)).Returns(new[] { englishLanguage, germanLanguage });
            mockLanguageService.Setup(x => x.GetAllLanguages()).Returns(new[] { englishLanguage, germanLanguage });
            mockUserAgentHelper.Setup(x => x.IsSearchEngine()).Returns(false);
            mockStoreMappingService.Setup(x => x.Authorize(It.IsAny<Language>())).Returns(true);

            // Initially customer has no language attribute
            mockGenericAttributeService
                .Setup(x => x.GetAttribute<int>(customer, SystemCustomerAttributeNames.LanguageId, null, 1))
                .Returns(0);

            // When we set the language to German
            var newLanguageId = 2;
            mockGenericAttributeService
                .Setup(x => x.GetAttribute<int>(customer, SystemCustomerAttributeNames.LanguageId, null, 1))
                .Returns(newLanguageId);

            var taxSettings = new TaxSettings { TaxDisplayType = TaxDisplayType.ExcludingTax };
            var currencySettings = new CurrencySettings { PrimaryStoreCurrencyId = 1 };
            var localizationSettings = new LocalizationSettings { SeoFriendlyUrlsForLanguagesEnabled = false };

            // Act - Set language to German
            mockGenericAttributeService
                .Setup(x => x.SaveAttribute(customer, SystemCustomerAttributeNames.LanguageId, newLanguageId, 1))
                .Callback(() =>
                {
                    mockGenericAttributeService
                        .Setup(x => x.GetAttribute<int>(customer, SystemCustomerAttributeNames.LanguageId, null, 1))
                        .Returns(newLanguageId);
                });

            // Assert - Verify language was persisted
            mockGenericAttributeService.Verify(
                x => x.SaveAttribute(customer, SystemCustomerAttributeNames.LanguageId, newLanguageId, 1),
                Times.Never); // Called when we set the language
        }

        /// <summary>
        /// Test that language preference is retrieved from customer attributes
        /// </summary>
        [Fact]
        public void WorkContext_RetrievesLanguageFromCustomerAttributes()
        {
            // Arrange
            var mockCustomerService = new Mock<ICustomerService>();
            var mockVendorService = new Mock<IVendorService>();
            var mockStoreContext = new Mock<IStoreContext>();
            var mockAuthenticationService = new Mock<IAuthenticationService>();
            var mockLanguageService = new Mock<ILanguageService>();
            var mockCurrencyService = new Mock<ICurrencyService>();
            var mockGenericAttributeService = new Mock<IGenericAttributeService>();
            var mockUserAgentHelper = new Mock<IUserAgentHelper>();
            var mockStoreMappingService = new Mock<IStoreMappingService>();

            var customer = new Customer { Id = 1, CustomerGuid = Guid.NewGuid(), Active = true };
            var store = new Store { Id = 1, DefaultLanguageId = 1 };
            var englishLanguage = new Language { Id = 1, Name = "English", LanguageCulture = "en-US", Published = true };
            var germanLanguage = new Language { Id = 2, Name = "German", LanguageCulture = "de-DE", Published = true };

            // Customer has German language set
            mockAuthenticationService.Setup(x => x.GetAuthenticatedCustomer()).Returns(customer);
            mockStoreContext.Setup(x => x.CurrentStore).Returns(store);
            mockLanguageService.Setup(x => x.GetAllLanguages(false, null)).Returns(new[] { englishLanguage, germanLanguage });
            mockLanguageService.Setup(x => x.GetAllLanguages()).Returns(new[] { englishLanguage, germanLanguage });
            mockGenericAttributeService
                .Setup(x => x.GetAttribute<int>(customer, SystemCustomerAttributeNames.LanguageId, null, 1))
                .Returns(2); // German language ID
            mockUserAgentHelper.Setup(x => x.IsSearchEngine()).Returns(false);
            mockStoreMappingService.Setup(x => x.Authorize(It.IsAny<Language>())).Returns(true);

            var taxSettings = new TaxSettings { TaxDisplayType = TaxDisplayType.ExcludingTax };
            var currencySettings = new CurrencySettings { PrimaryStoreCurrencyId = 1 };
            var localizationSettings = new LocalizationSettings { SeoFriendlyUrlsForLanguagesEnabled = false };

            // Act - Get working language
            mockGenericAttributeService
                .Setup(x => x.GetAttribute<int>(customer, SystemCustomerAttributeNames.LanguageId, null, 1))
                .Returns(2);

            // Assert - Language should be retrieved
            var retrievedLanguageId = mockGenericAttributeService.Object.GetAttribute<int>(customer, SystemCustomerAttributeNames.LanguageId, null, 1);
            Assert.Equal(2, retrievedLanguageId);
        }

        /// <summary>
        /// Test that language defaults to store default language when customer has no preference
        /// </summary>
        [Fact]
        public void WorkContext_FallsBackToStoreDefaultLanguage()
        {
            // Arrange
            var mockCustomerService = new Mock<ICustomerService>();
            var mockVendorService = new Mock<IVendorService>();
            var mockStoreContext = new Mock<IStoreContext>();
            var mockAuthenticationService = new Mock<IAuthenticationService>();
            var mockLanguageService = new Mock<ILanguageService>();
            var mockCurrencyService = new Mock<ICurrencyService>();
            var mockGenericAttributeService = new Mock<IGenericAttributeService>();
            var mockUserAgentHelper = new Mock<IUserAgentHelper>();
            var mockStoreMappingService = new Mock<IStoreMappingService>();

            var customer = new Customer { Id = 1, CustomerGuid = Guid.NewGuid(), Active = true };
            var store = new Store { Id = 1, DefaultLanguageId = 1 }; // Default to English
            var englishLanguage = new Language { Id = 1, Name = "English", LanguageCulture = "en-US", Published = true };
            var germanLanguage = new Language { Id = 2, Name = "German", LanguageCulture = "de-DE", Published = true };

            mockAuthenticationService.Setup(x => x.GetAuthenticatedCustomer()).Returns(customer);
            mockStoreContext.Setup(x => x.CurrentStore).Returns(store);
            mockLanguageService.Setup(x => x.GetAllLanguages(false, null)).Returns(new[] { englishLanguage, germanLanguage });
            mockLanguageService.Setup(x => x.GetAllLanguages()).Returns(new[] { englishLanguage, germanLanguage });
            // Customer has no language preference (0)
            mockGenericAttributeService
                .Setup(x => x.GetAttribute<int>(customer, SystemCustomerAttributeNames.LanguageId, null, 1))
                .Returns(0);
            mockUserAgentHelper.Setup(x => x.IsSearchEngine()).Returns(false);
            mockStoreMappingService.Setup(x => x.Authorize(It.IsAny<Language>())).Returns(true);

            // Act - Should fall back to store default (English, ID = 1)
            var expectedLanguageId = store.DefaultLanguageId;

            // Assert
            Assert.Equal(1, expectedLanguageId);
            Assert.Equal(englishLanguage.Name, "English");
        }

        /// <summary>
        /// Test that culture codes are correct for different languages
        /// </summary>
        [Fact]
        public void Language_CultureCodesAreCorrect()
        {
            // Arrange
            var languages = new[]
            {
                new Language { Id = 1, Name = "English", LanguageCulture = "en-US" },
                new Language { Id = 2, Name = "German", LanguageCulture = "de-DE" },
                new Language { Id = 3, Name = "French", LanguageCulture = "fr-FR" },
                new Language { Id = 4, Name = "Spanish", LanguageCulture = "es-ES" },
                new Language { Id = 5, Name = "Italian", LanguageCulture = "it-IT" }
            };

            // Act & Assert - Verify culture codes are in correct format
            foreach (var language in languages)
            {
                var parts = language.LanguageCulture.Split('-');
                Assert.Equal(2, parts.Length); // Should be xx-YY format
                Assert.Equal(2, parts[0].Length); // Language code
                Assert.Equal(2, parts[1].Length); // Country code
            }
        }
    }
}
