using System;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Moq;
using Nop.Core;
using Nop.Core.Domain.Localization;
using Nop.Services.Localization;
using Nop.Web.Infrastructure;
using Xunit;

namespace Nop.Web.MVC.Tests.Framework
{
    /// <summary>
    /// Tests for CultureMiddleware
    /// </summary>
    public class CultureMiddlewareTests
    {
        /// <summary>
        /// Test that middleware sets Thread.CurrentThread.CurrentCulture when working language is available
        /// </summary>
        [Fact]
        public async Task Middleware_SetsCultureFromWorkingLanguage()
        {
            // Arrange
            var mockLogger = new Mock<ILogger<CultureMiddleware>>();
            var mockWorkContext = new Mock<IWorkContext>();
            var mockLanguageService = new Mock<ILanguageService>();

            var englishLanguage = new Language
            {
                Id = 1,
                Name = "English",
                LanguageCulture = "en-US",
                Published = true
            };

            mockWorkContext.Setup(x => x.WorkingLanguage).Returns(englishLanguage);

            var context = new DefaultHttpContext();
            var middlewareCalled = false;

            RequestDelegate next = async (ctx) =>
            {
                middlewareCalled = true;
                await Task.CompletedTask;
            };

            var middleware = new CultureMiddleware(next, mockLogger.Object);

            // Act
            await middleware.InvokeAsync(context, mockWorkContext.Object, mockLanguageService.Object);

            // Assert
            Assert.True(middlewareCalled, "Next middleware should be called");
            Assert.Equal("en-US", Thread.CurrentThread.CurrentCulture.Name);
            Assert.Equal("en-US", Thread.CurrentThread.CurrentUICulture.Name);
        }

        /// <summary>
        /// Test that middleware sets different culture for different language
        /// </summary>
        [Fact]
        public async Task Middleware_SetsDifferentCultureForDifferentLanguage()
        {
            // Arrange
            var mockLogger = new Mock<ILogger<CultureMiddleware>>();
            var mockWorkContext = new Mock<IWorkContext>();
            var mockLanguageService = new Mock<ILanguageService>();

            var germanLanguage = new Language
            {
                Id = 2,
                Name = "German",
                LanguageCulture = "de-DE",
                Published = true
            };

            mockWorkContext.Setup(x => x.WorkingLanguage).Returns(germanLanguage);

            var context = new DefaultHttpContext();
            var middlewareCalled = false;

            RequestDelegate next = async (ctx) =>
            {
                middlewareCalled = true;
                await Task.CompletedTask;
            };

            var middleware = new CultureMiddleware(next, mockLogger.Object);

            // Act
            await middleware.InvokeAsync(context, mockWorkContext.Object, mockLanguageService.Object);

            // Assert
            Assert.True(middlewareCalled, "Next middleware should be called");
            Assert.Equal("de-DE", Thread.CurrentThread.CurrentCulture.Name);
            Assert.Equal("de-DE", Thread.CurrentThread.CurrentUICulture.Name);
        }

        /// <summary>
        /// Test that middleware uses invariant culture when working language is null
        /// </summary>
        [Fact]
        public async Task Middleware_UsesInvariantCultureWhenLanguageIsNull()
        {
            // Arrange
            var mockLogger = new Mock<ILogger<CultureMiddleware>>();
            var mockWorkContext = new Mock<IWorkContext>();
            var mockLanguageService = new Mock<ILanguageService>();

            mockWorkContext.Setup(x => x.WorkingLanguage).Returns((Language)null);

            var context = new DefaultHttpContext();
            var middlewareCalled = false;

            RequestDelegate next = async (ctx) =>
            {
                middlewareCalled = true;
                await Task.CompletedTask;
            };

            var middleware = new CultureMiddleware(next, mockLogger.Object);

            // Act
            await middleware.InvokeAsync(context, mockWorkContext.Object, mockLanguageService.Object);

            // Assert
            Assert.True(middlewareCalled, "Next middleware should be called");
            Assert.Equal(CultureInfo.InvariantCulture, Thread.CurrentThread.CurrentCulture);
            Assert.Equal(CultureInfo.InvariantCulture, Thread.CurrentThread.CurrentUICulture);
        }

        /// <summary>
        /// Test that middleware handles invalid culture codes gracefully
        /// </summary>
        [Fact]
        public async Task Middleware_HandlesInvalidCultureGracefully()
        {
            // Arrange
            var mockLogger = new Mock<ILogger<CultureMiddleware>>();
            var mockWorkContext = new Mock<IWorkContext>();
            var mockLanguageService = new Mock<ILanguageService>();

            var invalidLanguage = new Language
            {
                Id = 3,
                Name = "Invalid",
                LanguageCulture = "xx-XX", // Invalid culture code
                Published = true
            };

            mockWorkContext.Setup(x => x.WorkingLanguage).Returns(invalidLanguage);

            var context = new DefaultHttpContext();
            var middlewareCalled = false;

            RequestDelegate next = async (ctx) =>
            {
                middlewareCalled = true;
                await Task.CompletedTask;
            };

            var middleware = new CultureMiddleware(next, mockLogger.Object);

            // Act - Should not throw
            await middleware.InvokeAsync(context, mockWorkContext.Object, mockLanguageService.Object);

            // Assert
            Assert.True(middlewareCalled, "Next middleware should be called");
            // Should fall back to invariant culture
            Assert.Equal(CultureInfo.InvariantCulture, Thread.CurrentThread.CurrentCulture);
        }

        /// <summary>
        /// Test that middleware continues even if work context throws exception
        /// </summary>
        [Fact]
        public async Task Middleware_ContinuesWhenWorkContextThrowsException()
        {
            // Arrange
            var mockLogger = new Mock<ILogger<CultureMiddleware>>();
            var mockWorkContext = new Mock<IWorkContext>();
            var mockLanguageService = new Mock<ILanguageService>();

            mockWorkContext.Setup(x => x.WorkingLanguage)
                .Throws(new InvalidOperationException("Work context error"));

            var context = new DefaultHttpContext();
            var middlewareCalled = false;

            RequestDelegate next = async (ctx) =>
            {
                middlewareCalled = true;
                await Task.CompletedTask;
            };

            var middleware = new CultureMiddleware(next, mockLogger.Object);

            // Act - Should not throw
            await middleware.InvokeAsync(context, mockWorkContext.Object, mockLanguageService.Object);

            // Assert
            Assert.True(middlewareCalled, "Next middleware should be called despite exception");
        }

        /// <summary>
        /// Test that middleware sets both CurrentCulture and CurrentUICulture
        /// </summary>
        [Fact]
        public async Task Middleware_SetsCurrentUICultureAsWell()
        {
            // Arrange
            var mockLogger = new Mock<ILogger<CultureMiddleware>>();
            var mockWorkContext = new Mock<IWorkContext>();
            var mockLanguageService = new Mock<ILanguageService>();

            var frenchLanguage = new Language
            {
                Id = 4,
                Name = "French",
                LanguageCulture = "fr-FR",
                Published = true
            };

            mockWorkContext.Setup(x => x.WorkingLanguage).Returns(frenchLanguage);

            var context = new DefaultHttpContext();

            RequestDelegate next = async (ctx) =>
            {
                // Verify culture was set before next middleware runs
                Assert.Equal("fr-FR", Thread.CurrentThread.CurrentCulture.Name);
                Assert.Equal("fr-FR", Thread.CurrentThread.CurrentUICulture.Name);
                await Task.CompletedTask;
            };

            var middleware = new CultureMiddleware(next, mockLogger.Object);

            // Act
            await middleware.InvokeAsync(context, mockWorkContext.Object, mockLanguageService.Object);

            // Assert - verification done in next middleware above
            Assert.Equal("fr-FR", Thread.CurrentThread.CurrentCulture.Name);
            Assert.Equal("fr-FR", Thread.CurrentThread.CurrentUICulture.Name);
        }

        /// <summary>
        /// Test that middleware handles empty language culture string
        /// </summary>
        [Fact]
        public async Task Middleware_HandlesEmptyLanguageCultureString()
        {
            // Arrange
            var mockLogger = new Mock<ILogger<CultureMiddleware>>();
            var mockWorkContext = new Mock<IWorkContext>();
            var mockLanguageService = new Mock<ILanguageService>();

            var emptyLanguage = new Language
            {
                Id = 5,
                Name = "Empty",
                LanguageCulture = "", // Empty culture
                Published = true
            };

            mockWorkContext.Setup(x => x.WorkingLanguage).Returns(emptyLanguage);

            var context = new DefaultHttpContext();
            var middlewareCalled = false;

            RequestDelegate next = async (ctx) =>
            {
                middlewareCalled = true;
                await Task.CompletedTask;
            };

            var middleware = new CultureMiddleware(next, mockLogger.Object);

            // Act
            await middleware.InvokeAsync(context, mockWorkContext.Object, mockLanguageService.Object);

            // Assert
            Assert.True(middlewareCalled, "Next middleware should be called");
            // Should fall back to invariant culture
            Assert.Equal(CultureInfo.InvariantCulture, Thread.CurrentThread.CurrentCulture);
        }
    }
}
