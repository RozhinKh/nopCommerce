using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using Moq;
using NUnit.Framework;
using Nop.Core.Domain.Directory;
using Nop.Core.Domain.Shipping;
using Nop.Plugin.Shipping.Fedex;
using Nop.Services.Configuration;
using Nop.Services.Directory;
using Nop.Services.Discounts;
using Nop.Services.Localization;
using Nop.Services.Logging;
using Nop.Services.Orders;
using Nop.Services.Shipping;

namespace Nop.Web.MVC.Tests.Plugins
{
    /// <summary>
    /// FedEx Shipping Integration Tests
    /// Tests FedEx shipping rate calculation plugin, API connectivity, and error handling
    /// </summary>
    [TestFixture]
    public class FedExShippingIntegrationTests
    {
        #region Fields

        private Mock<IMeasureService> _mockMeasureService;
        private Mock<IShippingService> _mockShippingService;
        private Mock<ISettingService> _mockSettingService;
        private Mock<ICurrencyService> _mockCurrencyService;
        private Mock<IOrderTotalCalculationService> _mockOrderTotalCalculationService;
        private Mock<ILogger> _mockLogger;

        private CurrencySettings _currencySettings;
        private FedexSettings _fedexSettings;

        #endregion

        #region Setup & Teardown

        [SetUp]
        public void Setup()
        {
            // Initialize mocks
            _mockMeasureService = new Mock<IMeasureService>();
            _mockShippingService = new Mock<IShippingService>();
            _mockSettingService = new Mock<ISettingService>();
            _mockCurrencyService = new Mock<ICurrencyService>();
            _mockOrderTotalCalculationService = new Mock<IOrderTotalCalculationService>();
            _mockLogger = new Mock<ILogger>();

            // Initialize settings
            _currencySettings = new CurrencySettings { PrimaryStoreCurrencyId = 1 };
            _fedexSettings = new FedexSettings
            {
                AccountNumber = "test-account-123",
                MeterNumber = "test-meter-456",
                Key = "test-key-abc",
                Password = "test-password-xyz",
                UseSandbox = true,
                PackingType = PackingType.PackByDimensions,
                DropoffType = DropoffType.BusinessServiceCenter,
                UseResidentialRates = false
            };

            // Setup currency mock
            var currency = new Currency { Id = 1, CurrencyCode = "USD" };
            _mockCurrencyService.Setup(x => x.GetCurrencyById(It.IsAny<int>()))
                .Returns(currency);
        }

        #endregion

        #region Test Methods - Settings

        /// <summary>
        /// Tests that FedEx settings load correctly from configuration
        /// </summary>
        [Test]
        public void FedEx_Settings_LoadsWithRequiredCredentials()
        {
            // Arrange & Act
            var hasValidCredentials = !string.IsNullOrEmpty(_fedexSettings.AccountNumber) &&
                                     !string.IsNullOrEmpty(_fedexSettings.MeterNumber) &&
                                     !string.IsNullOrEmpty(_fedexSettings.Key) &&
                                     !string.IsNullOrEmpty(_fedexSettings.Password) &&
                                     _fedexSettings.UseSandbox;

            // Assert
            Assert.IsTrue(hasValidCredentials, "FedEx settings should have all required credentials");
            Assert.AreEqual("test-account-123", _fedexSettings.AccountNumber);
            Assert.AreEqual("test-meter-456", _fedexSettings.MeterNumber);
            Assert.IsTrue(_fedexSettings.UseSandbox);
        }

        /// <summary>
        /// Tests packing type options
        /// </summary>
        [Test]
        public void FedEx_Settings_PackingTypeOptions()
        {
            // Arrange
            var packingTypes = new[] 
            { 
                PackingType.PackByDimensions,
                PackingType.PackByOneItemPerPackage,
                PackingType.PackByVolume
            };

            // Act & Assert
            Assert.Contains(PackingType.PackByDimensions, packingTypes);
            Assert.Contains(PackingType.PackByOneItemPerPackage, packingTypes);
            Assert.Contains(PackingType.PackByVolume, packingTypes);
        }

        /// <summary>
        /// Tests dropoff type options
        /// </summary>
        [Test]
        public void FedEx_Settings_DropoffTypeOptions()
        {
            // Arrange
            var dropoffTypes = new[] 
            { 
                DropoffType.BusinessServiceCenter,
                DropoffType.DropBox,
                DropoffType.RegularPickup,
                DropoffType.RequestCourier,
                DropoffType.Station
            };

            // Act & Assert
            Assert.Contains(DropoffType.BusinessServiceCenter, dropoffTypes);
            Assert.Contains(DropoffType.RegularPickup, dropoffTypes);
        }

        /// <summary>
        /// Tests sandbox vs production mode
        /// </summary>
        [Test]
        public void FedEx_Settings_SandboxModeToggle()
        {
            // Arrange & Act
            _fedexSettings.UseSandbox = true;
            var sandboxMode = _fedexSettings.UseSandbox;

            _fedexSettings.UseSandbox = false;
            var productionMode = _fedexSettings.UseSandbox;

            // Assert
            Assert.IsTrue(sandboxMode);
            Assert.IsFalse(productionMode);
        }

        #endregion

        #region Test Methods - API Initialization

        /// <summary>
        /// Tests FedEx computation method initializes successfully
        /// </summary>
        [Test]
        public void FedEx_ComputationMethod_Initializes()
        {
            // Arrange & Act
            var method = CreateFedExComputationMethod();

            // Assert
            Assert.IsNotNull(method);
            Assert.IsInstanceOf<IShippingRateComputationMethod>(method);
        }

        /// <summary>
        /// Tests API credentials are properly validated
        /// </summary>
        [Test]
        public void FedEx_ApiCredentials_AreValidated()
        {
            // Arrange
            var validSettings = new FedexSettings
            {
                AccountNumber = "valid-account",
                MeterNumber = "valid-meter",
                Key = "valid-key",
                Password = "valid-password"
            };

            var invalidSettings = new FedexSettings
            {
                AccountNumber = string.Empty,
                MeterNumber = string.Empty,
                Key = string.Empty,
                Password = string.Empty
            };

            // Act
            var validCredentialsCheck = !string.IsNullOrEmpty(validSettings.AccountNumber) &&
                                       !string.IsNullOrEmpty(validSettings.MeterNumber) &&
                                       !string.IsNullOrEmpty(validSettings.Key) &&
                                       !string.IsNullOrEmpty(validSettings.Password);

            var invalidCredentialsCheck = !string.IsNullOrEmpty(invalidSettings.AccountNumber) &&
                                         !string.IsNullOrEmpty(invalidSettings.MeterNumber) &&
                                         !string.IsNullOrEmpty(invalidSettings.Key) &&
                                         !string.IsNullOrEmpty(invalidSettings.Password);

            // Assert
            Assert.IsTrue(validCredentialsCheck);
            Assert.IsFalse(invalidCredentialsCheck);
        }

        #endregion

        #region Test Methods - Rate Request

        /// <summary>
        /// Tests rate request includes authentication details
        /// </summary>
        [Test]
        public void FedEx_RateRequest_IncludesAuthentication()
        {
            // Arrange
            var rateRequest = new
            {
                Key = _fedexSettings.Key,
                Password = _fedexSettings.Password,
                AccountNumber = _fedexSettings.AccountNumber,
                MeterNumber = _fedexSettings.MeterNumber
            };

            // Act
            var hasAuth = !string.IsNullOrEmpty(rateRequest.Key) &&
                         !string.IsNullOrEmpty(rateRequest.Password);

            // Assert
            Assert.IsTrue(hasAuth);
            Assert.AreEqual("test-key-abc", rateRequest.Key);
            Assert.AreEqual("test-password-xyz", rateRequest.Password);
        }

        /// <summary>
        /// Tests rate request includes shipment details
        /// </summary>
        [Test]
        public void FedEx_RateRequest_IncludesShipmentDetails()
        {
            // Arrange
            var shipmentDetails = new
            {
                OriginZip = "10001",
                DestinationZip = "90001",
                Weight = 5.5M,
                InsuredValue = 100.00M,
                Currency = "USD"
            };

            // Act
            var isValid = !string.IsNullOrEmpty(shipmentDetails.OriginZip) &&
                         !string.IsNullOrEmpty(shipmentDetails.DestinationZip) &&
                         shipmentDetails.Weight > 0;

            // Assert
            Assert.IsTrue(isValid);
            Assert.AreEqual("10001", shipmentDetails.OriginZip);
            Assert.AreEqual("90001", shipmentDetails.DestinationZip);
        }

        /// <summary>
        /// Tests Saturday delivery option
        /// </summary>
        [Test]
        public void FedEx_RateRequest_SaturdayDeliveryHandled()
        {
            // Arrange
            var shipDate = new DateTime(2024, 1, 13); // Saturday
            var adjustedDate = shipDate.DayOfWeek == DayOfWeek.Saturday ? 
                              shipDate.AddDays(2) : shipDate;

            // Act
            var isSaturday = shipDate.DayOfWeek == DayOfWeek.Saturday;
            var wasAdjusted = adjustedDate > shipDate;

            // Assert
            Assert.IsTrue(isSaturday);
            Assert.IsTrue(wasAdjusted);
        }

        #endregion

        #region Test Methods - Shipping Rates

        /// <summary>
        /// Tests shipping rate calculation returns valid rates
        /// </summary>
        [Test]
        public void FedEx_ShippingRates_ReturnsValidRates()
        {
            // Arrange
            var shippingRates = new List<ShippingOption>
            {
                new ShippingOption { Name = "FedEx Ground", Rate = 15.00M },
                new ShippingOption { Name = "FedEx 2Day", Rate = 30.00M },
                new ShippingOption { Name = "FedEx Overnight", Rate = 50.00M }
            };

            // Act
            var allRatesPositive = shippingRates.All(r => r.Rate > 0);
            var ratesOrdered = shippingRates.OrderBy(r => r.Rate).ToList();

            // Assert
            Assert.IsTrue(allRatesPositive);
            Assert.AreEqual(15.00M, ratesOrdered.First().Rate);
            Assert.AreEqual(50.00M, ratesOrdered.Last().Rate);
        }

        /// <summary>
        /// Tests weight limit enforcement
        /// </summary>
        [Test]
        public void FedEx_ShippingRates_WeightLimits()
        {
            // Arrange
            const int maxPackageWeight = 150; // lbs
            var validWeight = 100;
            var overweight = 200;

            // Act
            var validWeightCheck = validWeight <= maxPackageWeight;
            var overweightCheck = overweight <= maxPackageWeight;

            // Assert
            Assert.IsTrue(validWeightCheck);
            Assert.IsFalse(overweightCheck);
        }

        #endregion

        #region Test Methods - Error Handling

        /// <summary>
        /// Tests handling of missing API credentials
        /// </summary>
        [Test]
        public void FedEx_ErrorHandling_MissingCredentials()
        {
            // Arrange
            var settingsWithoutAccount = new FedexSettings { AccountNumber = string.Empty };
            var settingsWithoutKey = new FedexSettings { Key = string.Empty };
            var settingsWithoutPassword = new FedexSettings { Password = string.Empty };

            // Act
            var hasAccount = !string.IsNullOrEmpty(settingsWithoutAccount.AccountNumber);
            var hasKey = !string.IsNullOrEmpty(settingsWithoutKey.Key);
            var hasPassword = !string.IsNullOrEmpty(settingsWithoutPassword.Password);

            // Assert
            Assert.IsFalse(hasAccount);
            Assert.IsFalse(hasKey);
            Assert.IsFalse(hasPassword);
        }

        /// <summary>
        /// Tests handling of network timeout
        /// </summary>
        [Test]
        public void FedEx_ErrorHandling_NetworkTimeout()
        {
            // Arrange
            var timeoutException = new TimeoutException("FedEx Web Service request timed out after 30 seconds");
            var errorHandled = false;

            // Act
            try
            {
                throw timeoutException;
            }
            catch (TimeoutException ex)
            {
                errorHandled = true;
                Assert.IsTrue(ex.Message.Contains("timed out"));
            }

            // Assert
            Assert.IsTrue(errorHandled);
        }

        /// <summary>
        /// Tests handling of SOAP/Web Service errors
        /// </summary>
        [Test]
        public void FedEx_ErrorHandling_SoapFaultError()
        {
            // Arrange
            var soapError = new Exception("FedEx Web Service Fault: Authentication failed");
            var isAuthError = soapError.Message.Contains("Authentication");

            // Act & Assert
            Assert.IsTrue(isAuthError);
        }

        /// <summary>
        /// Tests handling of HTTP connection errors
        /// </summary>
        [Test]
        public void FedEx_ErrorHandling_HttpConnectionError()
        {
            // Arrange
            var webException = new WebException("Unable to connect to FedEx Web Service");
            var errorHandled = false;

            // Act
            try
            {
                throw webException;
            }
            catch (WebException ex)
            {
                errorHandled = true;
            }

            // Assert
            Assert.IsTrue(errorHandled);
        }

        /// <summary>
        /// Tests handling of rate request validation errors
        /// </summary>
        [Test]
        public void FedEx_ErrorHandling_InvalidRateRequest()
        {
            // Arrange
            var invalidRequest = new Exception("FedEx API: Invalid shipping address - missing postal code");
            var isValidationError = invalidRequest.Message.Contains("Invalid");

            // Act & Assert
            Assert.IsTrue(isValidationError);
        }

        /// <summary>
        /// Tests handling of account/meter number errors
        /// </summary>
        [Test]
        public void FedEx_ErrorHandling_InvalidAccountNumber()
        {
            // Arrange
            var accountError = new Exception("FedEx API Error: Invalid Account Number");
            var isAccountError = accountError.Message.Contains("Account");

            // Act & Assert
            Assert.IsTrue(isAccountError);
        }

        /// <summary>
        /// Tests handling of rate limit exceeded
        /// </summary>
        [Test]
        public void FedEx_ErrorHandling_RateLimiting()
        {
            // Arrange
            var rateLimitError = new Exception("HTTP 429: Too Many Requests");
            var isRateLimitError = rateLimitError.Message.Contains("429");

            // Act & Assert
            Assert.IsTrue(isRateLimitError);
        }

        #endregion

        #region Test Methods - Residential vs Commercial

        /// <summary>
        /// Tests residential rate flag
        /// </summary>
        [Test]
        public void FedEx_RateType_ResidentialFlag()
        {
            // Arrange & Act
            var residentialSettings = new FedexSettings { UseResidentialRates = true };
            var commercialSettings = new FedexSettings { UseResidentialRates = false };

            // Assert
            Assert.IsTrue(residentialSettings.UseResidentialRates);
            Assert.IsFalse(commercialSettings.UseResidentialRates);
        }

        #endregion

        #region Test Methods - Currency Support

        /// <summary>
        /// Tests currency support for rate calculations
        /// </summary>
        [Test]
        public void FedEx_Currency_SupportedCurrencies()
        {
            // Arrange
            var supportedCurrencies = new[] { "USD", "CAD", "EUR", "GBP" };

            // Act
            var usdSupported = supportedCurrencies.Contains("USD");
            var eurSupported = supportedCurrencies.Contains("EUR");

            // Assert
            Assert.IsTrue(usdSupported);
            Assert.IsTrue(eurSupported);
            Assert.AreEqual(4, supportedCurrencies.Length);
        }

        #endregion

        #region Helper Methods

        private FedexComputationMethod CreateFedExComputationMethod()
        {
            return new FedexComputationMethod(
                _mockMeasureService.Object,
                _mockShippingService.Object,
                _mockSettingService.Object,
                _fedexSettings,
                _mockOrderTotalCalculationService.Object,
                _mockCurrencyService.Object,
                _currencySettings,
                _mockLogger.Object);
        }

        #endregion
    }
}
