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
using Nop.Data;
using Nop.Services.Catalog;
using Nop.Services.Directory;
using Nop.Services.Events;
using Nop.Services.Localization;
using Nop.Services.Media;
using Nop.Services.Tax;
using Nop.Tests;
using NUnit.Framework;

namespace Nop.Services.Tests.Catalog
{
    [TestFixture]
    public class ProductAttributeParserTests : ServiceTest
    {
        private Mock<IRepository<ProductAttribute>> _productAttributeRepoMock;
        private Mock<IRepository<ProductAttributeMapping>> _productAttributeMappingRepoMock;
        private Mock<IRepository<ProductAttributeCombination>> _productAttributeCombinationRepoMock;
        private Mock<IRepository<ProductAttributeValue>> _productAttributeValueRepoMock;
        private Mock<IRepository<PredefinedProductAttributeValue>> _predefinedProductAttributeValueRepoMock;
        private IProductAttributeService _productAttributeService;
        private IProductAttributeParser _productAttributeParser;
        private Mock<IDbContext> _contextMock;
        private Mock<IEventPublisher> _eventPublisherMock;

        private Mock<IWorkContext> _workContextMock;
        private Mock<ICurrencyService> _currencyServiceMock;
        private Mock<ILocalizationService> _localizationServiceMock;
        private Mock<ITaxService> _taxServiceMock;
        private Mock<IPriceFormatter> _priceFormatterMock;
        private Mock<IPriceCalculationService> _priceCalculationServiceMock;
        private Mock<IDownloadService> _downloadServiceMock;
        private Mock<IWebHelper> _webHelperMock;
        private ShoppingCartSettings _shoppingCartSettings;
        private IProductAttributeFormatter _productAttributeFormatter;

        private ProductAttribute pa1, pa2, pa3, pa4;
        private ProductAttributeMapping pam1_1, pam2_1, pam3_1, pam4_1;
        private ProductAttributeValue pav1_1, pav1_2, pav2_1, pav2_2, pav4_1;

        [SetUp]
        public new void SetUp()
        {
            //color (dropdownlist)
            pa1 = new ProductAttribute
            {
                Id = 1,
                Name = "Color",
            };
            pam1_1 = new ProductAttributeMapping
            {
                Id = 11,
                ProductId = 1,
                TextPrompt = "Select color:",
                IsRequired = true,
                AttributeControlType = AttributeControlType.DropdownList,
                DisplayOrder = 1,
                ProductAttribute = pa1,
                ProductAttributeId = pa1.Id
            };
            pav1_1 = new ProductAttributeValue
            {
                Id = 11,
                Name = "Green",
                DisplayOrder = 1,
                ProductAttributeMapping = pam1_1,
                ProductAttributeMappingId = pam1_1.Id
            };
            pav1_2 = new ProductAttributeValue
            {
                Id = 12,
                Name = "Red",
                DisplayOrder = 2,
                ProductAttributeMapping = pam1_1,
                ProductAttributeMappingId = pam1_1.Id
            };
            pam1_1.ProductAttributeValues.Add(pav1_1);
            pam1_1.ProductAttributeValues.Add(pav1_2);

            //custom option (checkboxes)
            pa2 = new ProductAttribute
            {
                Id = 2,
                Name = "Some custom option",
            };
            pam2_1 = new ProductAttributeMapping
            {
                Id = 21,
                ProductId = 1,
                TextPrompt = "Select at least one option:",
                IsRequired = true,
                AttributeControlType = AttributeControlType.Checkboxes,
                DisplayOrder = 2,
                ProductAttribute = pa2,
                ProductAttributeId = pa2.Id
            };
            pav2_1 = new ProductAttributeValue
            {
                Id = 21,
                Name = "Option 1",
                DisplayOrder = 1,
                ProductAttributeMapping = pam2_1,
                ProductAttributeMappingId = pam2_1.Id
            };
            pav2_2 = new ProductAttributeValue
            {
                Id = 22,
                Name = "Option 2",
                DisplayOrder = 2,
                ProductAttributeMapping = pam2_1,
                ProductAttributeMappingId = pam2_1.Id
            };
            pam2_1.ProductAttributeValues.Add(pav2_1);
            pam2_1.ProductAttributeValues.Add(pav2_2);

            //custom text
            pa3 = new ProductAttribute
            {
                Id = 3,
                Name = "Custom text",
            };
            pam3_1 = new ProductAttributeMapping
            {
                Id = 31,
                ProductId = 1,
                TextPrompt = "Enter custom text:",
                IsRequired = true,
                AttributeControlType = AttributeControlType.TextBox,
                DisplayOrder = 1,
                ProductAttribute = pa1,
                ProductAttributeId = pa3.Id
            };

            //option radio
            pa4 = new ProductAttribute
            {
                Id = 4,
                Name = "Radio list",
            };
            pam4_1 = new ProductAttributeMapping
            {
                Id = 41,
                ProductId = 1,
                TextPrompt = "Select option and enter the quantity:",
                IsRequired = true,
                AttributeControlType = AttributeControlType.RadioList,
                DisplayOrder = 2,
                ProductAttribute = pa4,
                ProductAttributeId = pa4.Id
            };
            pav4_1 = new ProductAttributeValue
            {
                Id = 41,
                Name = "Option with quantity",
                DisplayOrder = 1,
                ProductAttributeMapping = pam4_1,
                ProductAttributeMappingId = pam4_1.Id
            };

            _productAttributeRepoMock = new Mock<IRepository<ProductAttribute>>();
            _productAttributeRepoMock.Setup(x => x.Table).Returns(new List<ProductAttribute> { pa1, pa2, pa3, pa4 }.AsQueryable());
            _productAttributeRepoMock.Setup(x => x.GetById(pa1.Id)).Returns(pa1);
            _productAttributeRepoMock.Setup(x => x.GetById(pa2.Id)).Returns(pa2);
            _productAttributeRepoMock.Setup(x => x.GetById(pa3.Id)).Returns(pa3);
            _productAttributeRepoMock.Setup(x => x.GetById(pa4.Id)).Returns(pa4);

            _productAttributeMappingRepoMock = new Mock<IRepository<ProductAttributeMapping>>();
            _productAttributeMappingRepoMock.Setup(x => x.Table).Returns(new List<ProductAttributeMapping> { pam1_1, pam2_1, pam3_1, pam4_1 }.AsQueryable());
            _productAttributeMappingRepoMock.Setup(x => x.GetById(pam1_1.Id)).Returns(pam1_1);
            _productAttributeMappingRepoMock.Setup(x => x.GetById(pam2_1.Id)).Returns(pam2_1);
            _productAttributeMappingRepoMock.Setup(x => x.GetById(pam3_1.Id)).Returns(pam3_1);
            _productAttributeMappingRepoMock.Setup(x => x.GetById(pam4_1.Id)).Returns(pam4_1);

            _productAttributeCombinationRepoMock = new Mock<IRepository<ProductAttributeCombination>>();
            _productAttributeCombinationRepoMock.Setup(x => x.Table).Returns(new List<ProductAttributeCombination>().AsQueryable());

            _productAttributeValueRepoMock = new Mock<IRepository<ProductAttributeValue>>();
            _productAttributeValueRepoMock.Setup(x => x.Table).Returns(new List<ProductAttributeValue> { pav1_1, pav1_2, pav2_1, pav2_2, pav4_1 }.AsQueryable());
            _productAttributeValueRepoMock.Setup(x => x.GetById(pav1_1.Id)).Returns(pav1_1);
            _productAttributeValueRepoMock.Setup(x => x.GetById(pav1_2.Id)).Returns(pav1_2);
            _productAttributeValueRepoMock.Setup(x => x.GetById(pav2_1.Id)).Returns(pav2_1);
            _productAttributeValueRepoMock.Setup(x => x.GetById(pav2_2.Id)).Returns(pav2_2);
            _productAttributeValueRepoMock.Setup(x => x.GetById(pav4_1.Id)).Returns(pav4_1);

            _predefinedProductAttributeValueRepoMock = new Mock<IRepository<PredefinedProductAttributeValue>>();

            _eventPublisherMock = new Mock<IEventPublisher>();
            _eventPublisherMock.Setup(x => x.Publish(It.IsAny<object>()));

            var cacheManager = new NopNullCache();

            _productAttributeService = new ProductAttributeService(cacheManager,
                _productAttributeRepoMock.Object,
                _productAttributeMappingRepoMock.Object,
                _productAttributeCombinationRepoMock.Object,
                _productAttributeValueRepoMock.Object,
                _predefinedProductAttributeValueRepoMock.Object,
                _eventPublisherMock.Object);

            _contextMock = new Mock<IDbContext>();

            _productAttributeParser = new ProductAttributeParser(_contextMock.Object, _productAttributeService);

            _priceCalculationServiceMock = new Mock<IPriceCalculationService>();

            var workingLanguage = new Language();
            _workContextMock = new Mock<IWorkContext>();
            _workContextMock.Setup(x => x.WorkingLanguage).Returns(workingLanguage);
            _currencyServiceMock = new Mock<ICurrencyService>();
            _localizationServiceMock = new Mock<ILocalizationService>();
            _localizationServiceMock.Setup(x => x.GetResource("GiftCardAttribute.For.Virtual")).Returns("For: {0} <{1}>");
            _localizationServiceMock.Setup(x => x.GetResource("GiftCardAttribute.From.Virtual")).Returns("From: {0} <{1}>");
            _localizationServiceMock.Setup(x => x.GetResource("GiftCardAttribute.For.Physical")).Returns("For: {0}");
            _localizationServiceMock.Setup(x => x.GetResource("GiftCardAttribute.From.Physical")).Returns("From: {0}");
            _taxServiceMock = new Mock<ITaxService>();
            _priceFormatterMock = new Mock<IPriceFormatter>();
            _downloadServiceMock = new Mock<IDownloadService>();
            _webHelperMock = new Mock<IWebHelper>();
            _shoppingCartSettings = new ShoppingCartSettings();

            _productAttributeFormatter = new ProductAttributeFormatter(_workContextMock.Object,
                _productAttributeService,
                _productAttributeParser,
                _currencyServiceMock.Object,
                _localizationServiceMock.Object,
                _taxServiceMock.Object,
                _priceFormatterMock.Object,
                _downloadServiceMock.Object,
                _webHelperMock.Object,
                _priceCalculationServiceMock.Object,
                _shoppingCartSettings);
        }

        [Test]
        public void Can_add_and_parse_productAttributes()
        {
            // Test stub
        }
    }
}
