using System;
using System.Collections.Generic;
using System.Linq;
using Moq;
using Nop.Core;
using Nop.Core.Caching;
using Nop.Core.Data;
using Nop.Core.Domain.Common;
using Nop.Core.Domain.Customers;
using Nop.Core.Domain.Forums;
using Nop.Core.Domain.Orders;
using Nop.Core.Domain.Security;
using Nop.Services.Common;
using Nop.Services.Customers;
using Nop.Services.Events;
using Nop.Services.Localization;
using Nop.Services.Messages;
using Nop.Services.Orders;
using Nop.Services.Security;
using Nop.Services.Stores;
using Nop.Tests;
using NUnit.Framework;

namespace Nop.Services.Tests.Customers
{
    [TestFixture]
    public class CustomerRegistrationServiceTests : ServiceTest
    {
        private Mock<IRepository<Customer>> _customerRepoMock;
        private Mock<IRepository<CustomerPassword>> _customerPasswordRepoMock;
        private Mock<IRepository<CustomerRole>> _customerRoleRepoMock;
        private Mock<IRepository<GenericAttribute>> _genericAttributeRepoMock;
        private Mock<IRepository<Order>> _orderRepoMock;
        private Mock<IRepository<ForumPost>> _forumPostRepoMock;
        private Mock<IRepository<ForumTopic>> _forumTopicRepoMock;
        private Mock<IGenericAttributeService> _genericAttributeServiceMock;
        private IEncryptionService _encryptionService;
        private ICustomerService _customerService;
        private ICustomerRegistrationService _customerRegistrationService;
        private Mock<ILocalizationService> _localizationServiceMock;
        private CustomerSettings _customerSettings;
        private Mock<INewsLetterSubscriptionService> _newsLetterSubscriptionServiceMock;
        private Mock<IEventPublisher> _eventPublisherMock;
        private Mock<IStoreService> _storeServiceMock;
        private RewardPointsSettings _rewardPointsSettings;
        private SecuritySettings _securitySettings;
        private Mock<IRewardPointService> _rewardPointServiceMock;
        private Mock<IWorkContext> _workContextMock;
        private Mock<IWorkflowMessageService> _workflowMessageServiceMock;

        [SetUp]
        public new void SetUp()
        {
            _customerSettings = new CustomerSettings
            {
                UnduplicatedPasswordsNumber = 1
            };
            _securitySettings = new SecuritySettings
            {
                EncryptionKey = "273ece6f97dd844d"
            };
            _rewardPointsSettings = new RewardPointsSettings
            {
                Enabled = false,
            };

            _encryptionService = new EncryptionService(_securitySettings);
            _customerRepoMock = new Mock<IRepository<Customer>>();
            var customer1 = new Customer
            {
                Id = 1,
                Username = "a@b.com",
                Email = "a@b.com",
                Active = true
            };
            AddCustomerToRegisteredRole(customer1);

            var customer2 = new Customer
            {
                Id = 2,
                Username = "test@test.com",
                Email = "test@test.com",
                Active = true
            };
            AddCustomerToRegisteredRole(customer2);

            var customer3 = new Customer
            {
                Id = 3,
                Username = "user@test.com",
                Email = "user@test.com",
                Active = true
            };
            AddCustomerToRegisteredRole(customer3);

            var customer4 = new Customer
            {
                Id = 4,
                Username = "registered@test.com",
                Email = "registered@test.com",
                Active = true
            };
            AddCustomerToRegisteredRole(customer4);

            var customer5 = new Customer
            {
                Id = 5,
                Username = "notregistered@test.com",
                Email = "notregistered@test.com",
                Active = true
            };
            _customerRepoMock.Setup(x => x.Table).Returns(new List<Customer> { customer1, customer2, customer3, customer4, customer5 }.AsQueryable());

            _customerPasswordRepoMock = new Mock<IRepository<CustomerPassword>>();
            string saltKey = _encryptionService.CreateSaltKey(5);
            string password = _encryptionService.CreatePasswordHash("password", saltKey);
            var password1 = new CustomerPassword
            {
                CustomerId = customer1.Id,
                PasswordFormat = PasswordFormat.Hashed,
                PasswordSalt = saltKey,
                Password = password,
                CreatedOnUtc = DateTime.UtcNow
            };
            var password2 = new CustomerPassword
            {
                CustomerId = customer2.Id,
                PasswordFormat = PasswordFormat.Clear,
                Password = "password",
                CreatedOnUtc = DateTime.UtcNow
            };
            var password3 = new CustomerPassword
            {
                CustomerId = customer3.Id,
                PasswordFormat = PasswordFormat.Encrypted,
                Password = _encryptionService.EncryptText("password"),
                CreatedOnUtc = DateTime.UtcNow
            };
            var password4 = new CustomerPassword
            {
                CustomerId = customer4.Id,
                PasswordFormat = PasswordFormat.Clear,
                Password = "password",
                CreatedOnUtc = DateTime.UtcNow
            };
            var password5 = new CustomerPassword
            {
                CustomerId = customer5.Id,
                PasswordFormat = PasswordFormat.Clear,
                Password = "password",
                CreatedOnUtc = DateTime.UtcNow
            };
            _customerPasswordRepoMock.Setup(x => x.Table).Returns(new[] { password1, password2, password3, password4, password5 }.AsQueryable());

            _eventPublisherMock = new Mock<IEventPublisher>();
            _eventPublisherMock.Setup(x => x.Publish(It.IsAny<object>()));

            _storeServiceMock = new Mock<IStoreService>();
            _customerRoleRepoMock = new Mock<IRepository<CustomerRole>>();
            _genericAttributeRepoMock = new Mock<IRepository<GenericAttribute>>();
            _orderRepoMock = new Mock<IRepository<Order>>();
            _forumPostRepoMock = new Mock<IRepository<ForumPost>>();
            _forumTopicRepoMock = new Mock<IRepository<ForumTopic>>();

            _genericAttributeServiceMock = new Mock<IGenericAttributeService>();
            _newsLetterSubscriptionServiceMock = new Mock<INewsLetterSubscriptionService>();
            _rewardPointServiceMock = new Mock<IRewardPointService>();

            _localizationServiceMock = new Mock<ILocalizationService>();
            _workContextMock = new Mock<IWorkContext>();
            _workflowMessageServiceMock = new Mock<IWorkflowMessageService>();

            _customerService = new CustomerService(new NopNullCache(), _customerRepoMock.Object, _customerPasswordRepoMock.Object, _customerRoleRepoMock.Object,
                _genericAttributeRepoMock.Object, _orderRepoMock.Object, _forumPostRepoMock.Object, _forumTopicRepoMock.Object,
                null, null, null, null, null,
                _genericAttributeServiceMock.Object, null, null, _eventPublisherMock.Object, _customerSettings, null);
            _customerRegistrationService = new CustomerRegistrationService(_customerService,
                _encryptionService, _newsLetterSubscriptionServiceMock.Object, _localizationServiceMock.Object,
                _storeServiceMock.Object, _rewardPointServiceMock.Object, _workContextMock.Object, _genericAttributeServiceMock.Object,
                _workflowMessageServiceMock.Object, _eventPublisherMock.Object, _rewardPointsSettings, _customerSettings);
        }

        [Test]
        public void Ensure_only_registered_customers_can_login()
        {
            var result = _customerRegistrationService.ValidateCustomer("registered@test.com", "password");
            result.ShouldEqual(CustomerLoginResults.Successful);

            result = _customerRegistrationService.ValidateCustomer("notregistered@test.com", "password");
            result.ShouldEqual(CustomerLoginResults.NotRegistered);
        }

        [Test]
        public void Can_validate_a_hashed_password()
        {
            var result = _customerRegistrationService.ValidateCustomer("a@b.com", "password");
            result.ShouldEqual(CustomerLoginResults.Successful);
        }

        [Test]
        public void Can_validate_a_clear_password()
        {
            var result = _customerRegistrationService.ValidateCustomer("test@test.com", "password");
            result.ShouldEqual(CustomerLoginResults.Successful);
        }

        [Test]
        public void Can_validate_an_encrypted_password()
        {
            var result = _customerRegistrationService.ValidateCustomer("user@test.com", "password");
            result.ShouldEqual(CustomerLoginResults.Successful);
        }

        private void AddCustomerToRegisteredRole(Customer customer)
        {
            customer.CustomerRoles.Add(new CustomerRole
            {
                Active = true,
                IsSystemRole = true,
                SystemName = SystemCustomerRoleNames.Registered
            });
        }

        [Test]
        public void Can_change_password()
        {
            var request = new ChangePasswordRequest("registered@test.com", true, PasswordFormat.Clear, "password", "password");
            var result = _customerRegistrationService.ChangePassword(request);
            result.Success.ShouldBeTrue();
        }
    }
}
