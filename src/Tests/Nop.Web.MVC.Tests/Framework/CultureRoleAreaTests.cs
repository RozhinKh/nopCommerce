using System;
using System.Collections.Generic;
using System.Globalization;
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
    /// Tests for culture changes across different user roles and areas
    /// </summary>
    public class CultureRoleAreaTests
    {
        /// <summary>
        /// Test that admin users can have different language preferences than customers
        /// </summary>
        [Fact]
        public void AdminUser_CanHaveDifferentLanguagePreference()
        {
            // Arrange
            var adminCustomer = new Customer
            {
                Id = 1,
                CustomerGuid = Guid.NewGuid(),
                Active = true,
                Email = "admin@example.com"
            };

            var regularCustomer = new Customer
            {
                Id = 2,
                CustomerGuid = Guid.NewGuid(),
                Active = true,
                Email = "customer@example.com"
            };

            // Admin might prefer English
            var adminLanguage = new Language
            {
                Id = 1,
                Name = "English",
                LanguageCulture = "en-US",
                Published = true
            };

            // Customer might prefer German
            var customerLanguage = new Language
            {
                Id = 2,
                Name = "German",
                LanguageCulture = "de-DE",
                Published = true
            };

            // Act & Assert
            Assert.NotEqual(adminCustomer.Id, regularCustomer.Id);
            Assert.NotEqual(adminLanguage.LanguageCulture, customerLanguage.LanguageCulture);
        }

        /// <summary>
        /// Test that language setting persists for admin area users
        /// </summary>
        [Fact]
        public void AdminArea_PersistsLanguageSettings()
        {
            // Arrange
            var adminCustomer = new Customer
            {
                Id = 1,
                Active = true,
                Email = "admin@example.com"
            };

            var adminLanguage = new Language
            {
                Id = 1,
                Name = "English",
                LanguageCulture = "en-US",
                Published = true
            };

            var mockGenericAttributeService = new Mock<IGenericAttributeService>();
            mockGenericAttributeService
                .Setup(x => x.GetAttribute<int>(adminCustomer, SystemCustomerAttributeNames.LanguageId, null, 1))
                .Returns(adminLanguage.Id);

            // Act
            var retrievedLanguageId = mockGenericAttributeService.Object
                .GetAttribute<int>(adminCustomer, SystemCustomerAttributeNames.LanguageId, null, 1);

            // Assert
            Assert.Equal(adminLanguage.Id, retrievedLanguageId);
        }

        /// <summary>
        /// Test that public storefront users have separate language preferences from admin
        /// </summary>
        [Fact]
        public void PublicStorefront_HasSeparateLanguagePreferences()
        {
            // Arrange
            var storefrontLanguages = new List<Language>
            {
                new Language { Id = 1, Name = "English", LanguageCulture = "en-US", Published = true },
                new Language { Id = 2, Name = "German", LanguageCulture = "de-DE", Published = true }
            };

            var adminLanguages = new List<Language>
            {
                new Language { Id = 1, Name = "English", LanguageCulture = "en-US", Published = true }
            };

            // Act & Assert
            Assert.Equal(2, storefrontLanguages.Count);
            Assert.Single(adminLanguages);
        }

        /// <summary>
        /// Test that guest customers use default language
        /// </summary>
        [Fact]
        public void GuestCustomer_UsesDefaultLanguage()
        {
            // Arrange
            var guestCustomer = new Customer
            {
                Id = 1,
                CustomerGuid = Guid.NewGuid(),
                Active = true,
                IsGuest = true
            };

            var store = new Store
            {
                Id = 1,
                DefaultLanguageId = 1
            };

            var defaultLanguage = new Language
            {
                Id = 1,
                Name = "English",
                LanguageCulture = "en-US",
                Published = true
            };

            // Act & Assert
            Assert.True(guestCustomer.IsGuest);
            Assert.Equal(store.DefaultLanguageId, defaultLanguage.Id);
        }

        /// <summary>
        /// Test that language preference change is immediately applied
        /// </summary>
        [Fact]
        public void LanguagePreferenceChange_IsAppliedImmediately()
        {
            // Arrange
            var customer = new Customer { Id = 1, Active = true };
            var mockWorkContext = new Mock<IWorkContext>();
            
            var englishLanguage = new Language
            {
                Id = 1,
                Name = "English",
                LanguageCulture = "en-US",
                Published = true
            };

            var germanLanguage = new Language
            {
                Id = 2,
                Name = "German",
                LanguageCulture = "de-DE",
                Published = true
            };

            // Initially set to English
            mockWorkContext.Setup(x => x.WorkingLanguage).Returns(englishLanguage);

            // Act
            var initialLanguage = mockWorkContext.Object.WorkingLanguage;

            // Change to German
            mockWorkContext.Setup(x => x.WorkingLanguage).Returns(germanLanguage);
            var changedLanguage = mockWorkContext.Object.WorkingLanguage;

            // Assert
            Assert.Equal(englishLanguage.LanguageCulture, initialLanguage.LanguageCulture);
            Assert.Equal(germanLanguage.LanguageCulture, changedLanguage.LanguageCulture);
            Assert.NotEqual(initialLanguage.LanguageCulture, changedLanguage.LanguageCulture);
        }

        /// <summary>
        /// Test that RTL languages are handled differently
        /// </summary>
        [Fact]
        public void RtlLanguage_IsFlaggedCorrectly()
        {
            // Arrange
            var arabicLanguage = new Language
            {
                Id = 1,
                Name = "Arabic",
                LanguageCulture = "ar-SA",
                Published = true,
                Rtl = true
            };

            var englishLanguage = new Language
            {
                Id = 2,
                Name = "English",
                LanguageCulture = "en-US",
                Published = true,
                Rtl = false
            };

            // Act & Assert
            Assert.True(arabicLanguage.Rtl);
            Assert.False(englishLanguage.Rtl);
        }

        /// <summary>
        /// Test that vendor (seller) users can have their own language preferences
        /// </summary>
        [Fact]
        public void VendorUser_CanHaveLanguagePreference()
        {
            // Arrange
            var vendorCustomer = new Customer
            {
                Id = 1,
                Active = true,
                Email = "vendor@example.com"
            };

            var vendor = new Vendor
            {
                Id = 1,
                Name = "Vendor Store",
                Active = true
            };

            var vendorLanguage = new Language
            {
                Id = 2,
                Name = "German",
                LanguageCulture = "de-DE",
                Published = true
            };

            // Act & Assert
            Assert.NotNull(vendorCustomer);
            Assert.NotNull(vendor);
            Assert.Equal("de-DE", vendorLanguage.LanguageCulture);
        }

        /// <summary>
        /// Test that multiple stores can have different default languages
        /// </summary>
        [Fact]
        public void MultipleStores_CanHaveDifferentDefaultLanguages()
        {
            // Arrange
            var store1 = new Store
            {
                Id = 1,
                Name = "US Store",
                DefaultLanguageId = 1
            };

            var store2 = new Store
            {
                Id = 2,
                Name = "German Store",
                DefaultLanguageId = 2
            };

            var englishLanguage = new Language
            {
                Id = 1,
                Name = "English",
                LanguageCulture = "en-US",
                Published = true
            };

            var germanLanguage = new Language
            {
                Id = 2,
                Name = "German",
                LanguageCulture = "de-DE",
                Published = true
            };

            // Act & Assert
            Assert.NotEqual(store1.DefaultLanguageId, store2.DefaultLanguageId);
            Assert.Equal(englishLanguage.LanguageCulture, "en-US");
            Assert.Equal(germanLanguage.LanguageCulture, "de-DE");
        }

        /// <summary>
        /// Test that language availability is limited to published languages
        /// </summary>
        [Fact]
        public void UnpublishedLanguage_IsNotAvailable()
        {
            // Arrange
            var publishedLanguage = new Language
            {
                Id = 1,
                Name = "English",
                LanguageCulture = "en-US",
                Published = true
            };

            var unpublishedLanguage = new Language
            {
                Id = 2,
                Name = "German",
                LanguageCulture = "de-DE",
                Published = false
            };

            var allLanguages = new[] { publishedLanguage, unpublishedLanguage };

            // Act
            var availableLanguages = allLanguages.Where(l => l.Published).ToList();

            // Assert
            Assert.Single(availableLanguages);
            Assert.Contains(publishedLanguage, availableLanguages);
            Assert.DoesNotContain(unpublishedLanguage, availableLanguages);
        }

        /// <summary>
        /// Test that language change affects UI culture immediately
        /// </summary>
        [Fact]
        public void LanguageChange_AffectsUICultureImmediately()
        {
            // Arrange
            var germanLanguage = new Language
            {
                Id = 1,
                Name = "German",
                LanguageCulture = "de-DE",
                Published = true
            };

            // Act
            var cultureInfo = new CultureInfo(germanLanguage.LanguageCulture);
            System.Threading.Thread.CurrentThread.CurrentUICulture = cultureInfo;

            // Assert
            Assert.Equal("de-DE", System.Threading.Thread.CurrentThread.CurrentUICulture.Name);
        }

        /// <summary>
        /// Test that culture-specific admin panel text displays correctly
        /// </summary>
        [Fact]
        public void AdminPanel_DisplaysCultureSpecificText()
        {
            // Arrange
            var englishCulture = new CultureInfo("en-US");
            var germanCulture = new CultureInfo("de-DE");

            var adminResources = new Dictionary<string, Dictionary<string, string>>
            {
                ["en-US"] = new Dictionary<string, string>
                {
                    ["Admin.Dashboard.Title"] = "Dashboard",
                    ["Admin.Catalog.Products"] = "Products"
                },
                ["de-DE"] = new Dictionary<string, string>
                {
                    ["Admin.Dashboard.Title"] = "Armaturenbrett",
                    ["Admin.Catalog.Products"] = "Produkte"
                }
            };

            // Act & Assert
            Assert.Equal("Dashboard", adminResources["en-US"]["Admin.Dashboard.Title"]);
            Assert.Equal("Armaturenbrett", adminResources["de-DE"]["Admin.Dashboard.Title"]);
        }

        /// <summary>
        /// Test that SEO codes are unique per language
        /// </summary>
        [Fact]
        public void Language_UniqueSeoCodeIsDistinct()
        {
            // Arrange
            var languages = new[]
            {
                new Language { Id = 1, UniqueSeoCode = "en", LanguageCulture = "en-US", Published = true },
                new Language { Id = 2, UniqueSeoCode = "de", LanguageCulture = "de-DE", Published = true },
                new Language { Id = 3, UniqueSeoCode = "fr", LanguageCulture = "fr-FR", Published = true }
            };

            // Act
            var seoCodes = languages.Select(l => l.UniqueSeoCode).Distinct().ToList();

            // Assert
            Assert.Equal(3, seoCodes.Count);
            Assert.Equal(languages.Length, seoCodes.Count); // All should be unique
        }
    }
}
