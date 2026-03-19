using System.Collections.Generic;
using System.Linq;
using Moq;
using Nop.Core.Caching;
using Nop.Core.Data;
using Nop.Core.Domain.Localization;
using Nop.Services.Configuration;
using Nop.Services.Events;
using Nop.Services.Localization;
using Nop.Services.Stores;
using Nop.Tests;
using NUnit.Framework;

namespace Nop.Services.Tests.Localization
{
    [TestFixture]
    public class LanguageServiceTests : ServiceTest
    {
        private Mock<IRepository<Language>> _languageRepoMock;
        private Mock<IStoreMappingService> _storeMappingServiceMock;
        private ILanguageService _languageService;
        private Mock<ISettingService> _settingServiceMock;
        private Mock<IEventPublisher> _eventPublisherMock;
        private LocalizationSettings _localizationSettings;

        [SetUp]
        public new void SetUp()
        {
            _languageRepoMock = new Mock<IRepository<Language>>();
            var lang1 = new Language
            {
                Name = "English",
                LanguageCulture = "en-Us",
                FlagImageFileName = "us.png",
                Published = true,
                DisplayOrder = 1
            };
            var lang2 = new Language
            {
                Name = "Russian",
                LanguageCulture = "ru-Ru",
                FlagImageFileName = "ru.png",
                Published = true,
                DisplayOrder = 2
            };

            _languageRepoMock.Setup(x => x.Table).Returns(new List<Language> { lang1, lang2 }.AsQueryable());

            _storeMappingServiceMock = new Mock<IStoreMappingService>();

            var cacheManager = new NopNullCache();

            _settingServiceMock = new Mock<ISettingService>();

            _eventPublisherMock = new Mock<IEventPublisher>();
            _eventPublisherMock.Setup(x => x.Publish(It.IsAny<object>()));

            _localizationSettings = new LocalizationSettings();
            _languageService = new LanguageService(cacheManager, _languageRepoMock.Object, _storeMappingServiceMock.Object,
                _settingServiceMock.Object, _localizationSettings, _eventPublisherMock.Object);
        }

        [Test]
        public void Can_get_all_languages()
        {
            var languages = _languageService.GetAllLanguages();
            languages.ShouldNotBeNull();
            (languages.Any()).ShouldBeTrue();
        }
    }
}
