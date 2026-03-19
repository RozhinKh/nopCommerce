using System;
using System.Collections.Generic;
using System.IO;
using Moq;
using Nop.Core;
using Nop.Core.Domain.Catalog;
using Nop.Core.Domain.Common;
using Nop.Core.Domain.Customers;
using Nop.Core.Domain.Directory;
using Nop.Core.Domain.Orders;
using Nop.Core.Domain.Payments;
using Nop.Core.Domain.Shipping;
using Nop.Core.Domain.Tax;
using Nop.Services.Catalog;
using Nop.Services.Common;
using Nop.Services.Customers;
using Nop.Services.Directory;
using Nop.Services.ExportImport;
using Nop.Services.Media;
using Nop.Services.Messages;
using Nop.Services.Shipping.Date;
using Nop.Services.Stores;
using Nop.Services.Tax;
using Nop.Services.Vendors;
using NUnit.Framework;

namespace Nop.Services.Tests.ExportImport
{
    [TestFixture]
    public class ExportManagerTests : ServiceTest
    {
        private Mock<ICategoryService> _categoryServiceMock;
        private Mock<IManufacturerService> _manufacturerServiceMock;
        private Mock<ICustomerService> _customerServiceMock;
        private Mock<IProductAttributeService> _productAttributeServiceMock;
        private Mock<IPictureService> _pictureServiceMock;
        private Mock<INewsLetterSubscriptionService> _newsLetterSubscriptionServiceMock;
        private IExportManager _exportManager;
        private Mock<IStoreService> _storeServiceMock;
        private ProductEditorSettings _productEditorSettings;
        private Mock<IWorkContext> _workContextMock;
        private Mock<IVendorService> _vendorServiceMock;
        private Mock<IProductTemplateService> _productTemplateServiceMock;
        private Mock<IDateRangeService> _dateRangeServiceMock;
        private Mock<ITaxCategoryService> _taxCategoryServiceMock;
        private Mock<IMeasureService> _measureServiceMock;
        private CatalogSettings _catalogSettings;
        private Mock<IGenericAttributeService> _genericAttributeServiceMock;
        private Mock<ICustomerAttributeFormatter> _customerAttributeFormatterMock;
        private OrderSettings _orderSettings;

        [SetUp]
        public new void SetUp()
        {
            _storeServiceMock = new Mock<IStoreService>();
            _categoryServiceMock = new Mock<ICategoryService>();
            _manufacturerServiceMock = new Mock<IManufacturerService>();
            _customerServiceMock = new Mock<ICustomerService>();
            _productAttributeServiceMock = new Mock<IProductAttributeService>();
            _pictureServiceMock = new Mock<IPictureService>();
            _newsLetterSubscriptionServiceMock = new Mock<INewsLetterSubscriptionService>();
            _productEditorSettings = new ProductEditorSettings();
            _workContextMock = new Mock<IWorkContext>();
            _vendorServiceMock = new Mock<IVendorService>();
            _productTemplateServiceMock = new Mock<IProductTemplateService>();
            _dateRangeServiceMock = new Mock<IDateRangeService>();
            _taxCategoryServiceMock = new Mock<ITaxCategoryService>();
            _measureServiceMock = new Mock<IMeasureService>();
            _catalogSettings = new CatalogSettings();
            _genericAttributeServiceMock = new Mock<IGenericAttributeService>();
            _customerAttributeFormatterMock = new Mock<ICustomerAttributeFormatter>();
            _orderSettings = new OrderSettings();


            _exportManager = new ExportManager(_categoryServiceMock.Object,
                _manufacturerServiceMock.Object, _customerServiceMock.Object, _productAttributeServiceMock.Object,
                _pictureServiceMock.Object, _newsLetterSubscriptionServiceMock.Object,
                _storeServiceMock.Object, _workContextMock.Object, _productEditorSettings,
                _vendorServiceMock.Object, _productTemplateServiceMock.Object, _dateRangeServiceMock.Object,
                _taxCategoryServiceMock.Object, _measureServiceMock.Object, _catalogSettings,
                _genericAttributeServiceMock.Object, _customerAttributeFormatterMock.Object, _orderSettings);
        }

        [Test]
        public void Can_export_orders_xlsx()
        {
            var orders = new List<Order>
            {
                new Order
                {
                OrderGuid = Guid.NewGuid(),
                Customer = GetTestCustomer(),
                OrderStatus = OrderStatus.Complete,
                ShippingStatus = ShippingStatus.Shipped,
                PaymentStatus = PaymentStatus.Paid,
                PaymentMethodSystemName = "PaymentMethodSystemName1",
                CustomerCurrencyCode = "RUR",
                CurrencyRate = 1.1M,
                CustomerTaxDisplayType = TaxDisplayType.ExcludingTax,
                VatNumber = "123456789",
                OrderSubtotalInclTax = 2.1M,
                OrderSubtotalExclTax = 3.1M,
                OrderSubTotalDiscountInclTax = 4.1M,
                OrderSubTotalDiscountExclTax = 5.1M,
                OrderShippingInclTax = 6.1M,
                OrderShippingExclTax = 7.1M,
                PaymentMethodAdditionalFeeInclTax = 8.1M,
                PaymentMethodAdditionalFeeExclTax = 9.1M,
                TaxRates = "1,3,5,7",
                OrderTax = 10.1M,
                OrderDiscount = 11.1M,
                OrderTotal = 12.1M,
                RefundedAmount  = 13.1M,
                CheckoutAttributeDescription = "CheckoutAttributeDescription1",
                CheckoutAttributesXml = "CheckoutAttributesXml1",
                CustomerLanguageId = 14,
                AffiliateId= 15,
                CustomerIp="CustomerIp1",
                AllowStoringCreditCardNumber= true,
                CardType= "Visa",
                CardName = "John Smith",
                CardNumber = "4111111111111111",
                MaskedCreditCardNumber= "************1111",
                CardCvv2= "123",
                CardExpirationMonth= "12",
                CardExpirationYear = "2010",
                AuthorizationTransactionId = "AuthorizationTransactionId1",
                AuthorizationTransactionCode="AuthorizationTransactionCode1",
                AuthorizationTransactionResult="AuthorizationTransactionResult1",
                CaptureTransactionId= "CaptureTransactionId1",
                CaptureTransactionResult = "CaptureTransactionResult1",
                SubscriptionTransactionId = "SubscriptionTransactionId1",
                PaidDateUtc= new DateTime(2010, 01, 01),
                BillingAddress = GetTestBillingAddress(),
                ShippingAddress = GetTestShippingAddress(),
                ShippingMethod = "ShippingMethod1",
                ShippingRateComputationMethodSystemName="ShippingRateComputationMethodSystemName1",
                Deleted = false,
                CreatedOnUtc = new DateTime(2010, 01, 04)
            }
            };
            string fileName = Path.GetTempFileName();
        }

        protected Address GetTestBillingAddress()
        {
            return new Address
            {
                FirstName = "FirstName 1",
                LastName = "LastName 1",
                Email = "Email 1",
                Company = "Company 1",
                City = "City 1",
                Address1 = "Address1a",
                Address2 = "Address1a",
                ZipPostalCode = "ZipPostalCode 1",
                PhoneNumber = "PhoneNumber 1",
                FaxNumber = "FaxNumber 1",
                CreatedOnUtc = new DateTime(2010, 01, 01),
                Country = GetTestCountry()
            };
        }

        protected Address GetTestShippingAddress()
        {
            return new Address
            {
                FirstName = "FirstName 2",
                LastName = "LastName 2",
                Email = "Email 2",
                Company = "Company 2",
                City = "City 2",
                Address1 = "Address2a",
                Address2 = "Address2b",
                ZipPostalCode = "ZipPostalCode 2",
                PhoneNumber = "PhoneNumber 2",
                FaxNumber = "FaxNumber 2",
                CreatedOnUtc = new DateTime(2010, 01, 01),
                Country = GetTestCountry()
            };
        }

        protected Country GetTestCountry()
        {
            return new Country
            {
                Name = "United States",
                AllowsBilling = true,
                AllowsShipping = true,
                TwoLetterIsoCode = "US",
                ThreeLetterIsoCode = "USA",
                NumericIsoCode = 1,
                SubjectToVat = true,
                Published = true,
                DisplayOrder = 1
            };
        }

        protected Customer GetTestCustomer()
        {
            return new Customer
            {
                CustomerGuid = Guid.NewGuid(),
                AdminComment = "",
                Active = true,
                Deleted = false,
                CreatedOnUtc = new DateTime(2010, 01, 01),
                LastActivityDateUtc = new DateTime(2010, 01, 01)
            };
        }
    }
}
