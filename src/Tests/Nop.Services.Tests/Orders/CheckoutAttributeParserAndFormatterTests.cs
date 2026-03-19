using System.Collections.Generic;
using System.Linq;
using Moq;
using Nop.Core;
using Nop.Core.Caching;
using Nop.Core.Data;
using Nop.Core.Domain.Catalog;
using Nop.Core.Domain.Customers;
using Nop.Core.Domain.Localization;
using Nop.Core.Domain.Orders;
using Nop.Services.Catalog;
using Nop.Services.Directory;
using Nop.Services.Events;
using Nop.Services.Media;
using Nop.Services.Orders;
using Nop.Services.Stores;
using Nop.Services.Tax;
using Nop.Tests;
using NUnit.Framework;

namespace Nop.Services.Tests.Orders
{
    [TestFixture]
    public class CheckoutAttributeParserAndFormatterTests : ServiceTest
    {
        private Mock<IRepository<CheckoutAttribute>> _checkoutAttributeRepoMock;
        private Mock<IRepository<CheckoutAttributeValue>> _checkoutAttributeValueRepoMock;
        private Mock<IEventPublisher> _eventPublisherMock;
        private Mock<IStoreMappingService> _storeMappingServiceMock;
        private ICheckoutAttributeService _checkoutAttributeService;
        private ICheckoutAttributeParser _checkoutAttributeParser;
        private Mock<IWorkContext> _workContextMock;
        private Mock<ICurrencyService> _currencyServiceMock;
        private Mock<ITaxService> _taxServiceMock;
        private Mock<IPriceFormatter> _priceFormatterMock;
        private Mock<IDownloadService> _downloadServiceMock;
        private Mock<IWebHelper> _webHelperMock;
        private ICheckoutAttributeFormatter _checkoutAttributeFormatter;

        private CheckoutAttribute ca1, ca2, ca3;
        private CheckoutAttributeValue cav1_1, cav1_2, cav2_1, cav2_2;
        
        [SetUp]
        public new void SetUp()
        {
            //color (dropdownlist)
            ca1 = new CheckoutAttribute
            {
                Id = 1,
                Name= "Color",
                TextPrompt = "Select color:",
                IsRequired = true,
                AttributeControlType = AttributeControlType.DropdownList,
                DisplayOrder = 1,
            };
            cav1_1 = new CheckoutAttributeValue
            {
                Id = 11,
                Name = "Green",
                DisplayOrder = 1,
                CheckoutAttribute = ca1,
                CheckoutAttributeId = ca1.Id,
            };
            cav1_2 = new CheckoutAttributeValue
            {
                Id = 12,
                Name = "Red",
                DisplayOrder = 2,
                CheckoutAttribute = ca1,
                CheckoutAttributeId = ca1.Id,
            };
            ca1.CheckoutAttributeValues.Add(cav1_1);
            ca1.CheckoutAttributeValues.Add(cav1_2);

            //custom option (checkboxes)
            ca2 = new CheckoutAttribute
            {
                Id = 2,
                Name = "Custom option",
                TextPrompt = "Select custom option:",
                IsRequired = true,
                AttributeControlType = AttributeControlType.Checkboxes,
                DisplayOrder = 2,
            };
            cav2_1 = new CheckoutAttributeValue
            {
                Id = 21,
                Name = "Option 1",
                DisplayOrder = 1,
                CheckoutAttribute = ca2,
                CheckoutAttributeId = ca2.Id,
            };
            cav2_2 = new CheckoutAttributeValue
            {
                Id = 22,
                Name = "Option 2",
                DisplayOrder = 2,
                CheckoutAttribute = ca2,
                CheckoutAttributeId = ca2.Id,
            };
            ca2.CheckoutAttributeValues.Add(cav2_1);
            ca2.CheckoutAttributeValues.Add(cav2_2);

            //custom text
            ca3 = new CheckoutAttribute
            {
                Id = 3,
                Name = "Custom text",
                TextPrompt = "Enter custom text:",
                IsRequired = true,
                AttributeControlType = AttributeControlType.MultilineTextbox,
                DisplayOrder = 3,
            };

            _checkoutAttributeRepoMock = new Mock<IRepository<CheckoutAttribute>>();
            _checkoutAttributeRepoMock.Setup(x => x.Table).Returns(new List<CheckoutAttribute> { ca1, ca2, ca3 }.AsQueryable());
            _checkoutAttributeRepoMock.Setup(x => x.GetById(ca1.Id)).Returns(ca1);
            _checkoutAttributeRepoMock.Setup(x => x.GetById(ca2.Id)).Returns(ca2);
            _checkoutAttributeRepoMock.Setup(x => x.GetById(ca3.Id)).Returns(ca3);

            _checkoutAttributeValueRepoMock = new Mock<IRepository<CheckoutAttributeValue>>();
            _checkoutAttributeValueRepoMock.Setup(x => x.Table).Returns(new List<CheckoutAttributeValue> { cav1_1, cav1_2, cav2_1, cav2_2 }.AsQueryable());
            _checkoutAttributeValueRepoMock.Setup(x => x.GetById(cav1_1.Id)).Returns(cav1_1);
            _checkoutAttributeValueRepoMock.Setup(x => x.GetById(cav1_2.Id)).Returns(cav1_2);
            _checkoutAttributeValueRepoMock.Setup(x => x.GetById(cav2_1.Id)).Returns(cav2_1);
            _checkoutAttributeValueRepoMock.Setup(x => x.GetById(cav2_2.Id)).Returns(cav2_2);

            var cacheManager = new NopNullCache();

            _storeMappingServiceMock = new Mock<IStoreMappingService>();

            _eventPublisherMock = new Mock<IEventPublisher>();
            _eventPublisherMock.Setup(x => x.Publish(It.IsAny<object>()));

            _checkoutAttributeService = new CheckoutAttributeService(cacheManager,
                _checkoutAttributeRepoMock.Object,
                _checkoutAttributeValueRepoMock.Object,
                _storeMappingServiceMock.Object,
                _eventPublisherMock.Object);

            _checkoutAttributeParser = new CheckoutAttributeParser(_checkoutAttributeService);

            var workingLanguage = new Language();
            _workContextMock = new Mock<IWorkContext>();
            _workContextMock.Setup(x => x.WorkingLanguage).Returns(workingLanguage);
            _currencyServiceMock = new Mock<ICurrencyService>();
            _taxServiceMock = new Mock<ITaxService>();
            _priceFormatterMock = new Mock<IPriceFormatter>();
            _downloadServiceMock = new Mock<IDownloadService>();
            _webHelperMock = new Mock<IWebHelper>();

            _checkoutAttributeFormatter = new CheckoutAttributeFormatter(_workContextMock.Object,
                _checkoutAttributeService,
                _checkoutAttributeParser,
                _currencyServiceMock.Object,
                _taxServiceMock.Object,
                _priceFormatterMock.Object,
                _downloadServiceMock.Object,
                _webHelperMock.Object);
        }
        
        [Test]
        public void Can_add_and_parse_checkoutAttributes()
        {
            // Test stub
        }
    }
}
