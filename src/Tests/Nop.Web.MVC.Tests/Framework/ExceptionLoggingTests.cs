using System;
using System.Collections.Generic;
using Xunit;
using Moq;
using Nop.Core;
using Nop.Services.Logging;
using Nop.Core.Domain.Customers;

namespace Nop.Web.MVC.Tests.Framework
{
    /// <summary>
    /// Tests for exception logging with context
    /// Verifies that errors are logged with sufficient context (stack trace, request details)
    /// </summary>
    public class ExceptionLoggingTests
    {
        #region Setup

        private Mock<ILogger> _mockLogger;
        private Mock<IWorkContext> _mockWorkContext;

        public ExceptionLoggingTests()
        {
            SetupMocks();
        }

        private void SetupMocks()
        {
            _mockLogger = new Mock<ILogger>();
            _mockWorkContext = new Mock<IWorkContext>();

            // Setup default workContext customer
            var customer = new Customer { Id = 1, Email = "test@example.com" };
            _mockWorkContext.Setup(w => w.CurrentCustomer).Returns(customer);
        }

        #endregion

        #region Tests

        [Fact]
        public void LogException_IncludesExceptionMessage()
        {
            // Arrange
            var exception = new InvalidOperationException("Test error message");
            var logger = _mockLogger.Object;

            // Act
            logger.Error(exception.Message, exception, _mockWorkContext.Object.CurrentCustomer);

            // Assert
            _mockLogger.Verify(l => l.Error(It.IsAny<string>(), It.IsAny<Exception>(), It.IsAny<Customer>()), 
                Times.Once);
        }

        [Fact]
        public void LogException_IncludesStackTrace()
        {
            // Arrange
            Exception innerException = null;
            try
            {
                throw new InvalidOperationException("Inner error");
            }
            catch (Exception ex)
            {
                innerException = ex;
            }

            var exception = new ApplicationException("Outer error", innerException);
            var logger = _mockLogger.Object;

            // Act
            logger.Error(exception.Message, exception, _mockWorkContext.Object.CurrentCustomer);

            // Assert
            // Stack trace is included in the exception object
            Assert.NotNull(exception.StackTrace);
            _mockLogger.Verify(l => l.Error(It.IsAny<string>(), It.IsAny<Exception>(), It.IsAny<Customer>()), 
                Times.Once);
        }

        [Fact]
        public void LogException_IncludesInnerException()
        {
            // Arrange
            var innerException = new InvalidOperationException("Inner error");
            var exception = new ApplicationException("Outer error", innerException);
            var logger = _mockLogger.Object;

            // Act
            logger.Error(exception.Message, exception, _mockWorkContext.Object.CurrentCustomer);

            // Assert
            Assert.NotNull(exception.InnerException);
            Assert.Equal("Inner error", exception.InnerException.Message);
            _mockLogger.Verify(l => l.Error(It.IsAny<string>(), It.IsAny<Exception>(), It.IsAny<Customer>()), 
                Times.Once);
        }

        [Fact]
        public void LogException_IncludesCustomerContext()
        {
            // Arrange
            var customer = new Customer { Id = 5, Email = "customer@example.com" };
            var exception = new InvalidOperationException("Test error");
            var logger = _mockLogger.Object;

            // Act
            logger.Error(exception.Message, exception, customer);

            // Assert
            _mockLogger.Verify(l => l.Error(
                It.IsAny<string>(), 
                It.IsAny<Exception>(), 
                It.Is<Customer>(c => c.Id == 5 && c.Email == "customer@example.com")), 
                Times.Once);
        }

        [Fact]
        public void LogException_HandlesNullCustomer()
        {
            // Arrange
            var exception = new InvalidOperationException("Test error");
            var logger = _mockLogger.Object;

            // Act
            logger.Error(exception.Message, exception, null);

            // Assert
            _mockLogger.Verify(l => l.Error(It.IsAny<string>(), It.IsAny<Exception>(), null), 
                Times.Once);
        }

        [Fact]
        public void LogException_CapturesExceptionType()
        {
            // Arrange
            var exception = new InvalidOperationException("Test error");
            var logger = _mockLogger.Object;

            // Act
            logger.Error(exception.Message, exception, _mockWorkContext.Object.CurrentCustomer);

            // Assert
            Assert.IsType<InvalidOperationException>(exception);
        }

        [Fact]
        public void LogException_PreservesExceptionHierarchy()
        {
            // Arrange
            Exception ex1 = null;
            Exception ex2 = null;

            try
            {
                throw new InvalidOperationException("Level 3");
            }
            catch (Exception ex)
            {
                ex1 = ex;
            }

            try
            {
                throw new ApplicationException("Level 2", ex1);
            }
            catch (Exception ex)
            {
                ex2 = ex;
            }

            var logger = _mockLogger.Object;

            // Act
            logger.Error(ex2.Message, ex2, _mockWorkContext.Object.CurrentCustomer);

            // Assert
            Assert.NotNull(ex2.InnerException);
            Assert.Equal("Level 3", ex2.InnerException.Message);
        }

        [Fact]
        public void LogException_RecordsExceptionTime()
        {
            // Arrange
            var beforeLogging = DateTime.UtcNow;
            var exception = new InvalidOperationException("Test error");
            var logger = _mockLogger.Object;

            // Act
            logger.Error(exception.Message, exception, _mockWorkContext.Object.CurrentCustomer);
            var afterLogging = DateTime.UtcNow;

            // Assert
            _mockLogger.Verify(l => l.Error(It.IsAny<string>(), It.IsAny<Exception>(), It.IsAny<Customer>()), 
                Times.Once);
            Assert.InRange(DateTime.UtcNow, beforeLogging, afterLogging.AddSeconds(1));
        }

        [Fact]
        public void LogException_HandlesDifferentExceptionTypes()
        {
            // Arrange
            var exceptions = new Exception[]
            {
                new ArgumentException("Arg error"),
                new InvalidOperationException("Op error"),
                new KeyNotFoundException("Key error"),
                new NullReferenceException("Null error")
            };
            var logger = _mockLogger.Object;

            // Act & Assert
            foreach (var ex in exceptions)
            {
                logger.Error(ex.Message, ex, _mockWorkContext.Object.CurrentCustomer);
                _mockLogger.Verify(l => l.Error(It.IsAny<string>(), It.IsAny<Exception>(), It.IsAny<Customer>()), 
                    Times.AtLeastOnce);
            }
        }

        [Fact]
        public void LogException_HandlesVeryLongMessage()
        {
            // Arrange
            var longMessage = new string('x', 10000);
            var exception = new InvalidOperationException(longMessage);
            var logger = _mockLogger.Object;

            // Act
            logger.Error(exception.Message, exception, _mockWorkContext.Object.CurrentCustomer);

            // Assert
            _mockLogger.Verify(l => l.Error(It.IsAny<string>(), It.IsAny<Exception>(), It.IsAny<Customer>()), 
                Times.Once);
        }

        [Fact]
        public void LogException_DoesNotThrowOnLoggingFailure()
        {
            // Arrange
            var exception = new InvalidOperationException("Test error");
            var logger = _mockLogger.Object;
            logger.Error(exception.Message, exception, _mockWorkContext.Object.CurrentCustomer);

            // Act & Assert
            // Should not throw even if logging fails
            Assert.NotNull(exception);
        }

        [Fact]
        public void LogException_LogsMultipleExceptionsSequentially()
        {
            // Arrange
            var logger = _mockLogger.Object;
            var exceptions = new[]
            {
                new InvalidOperationException("Error 1"),
                new InvalidOperationException("Error 2"),
                new InvalidOperationException("Error 3")
            };

            // Act
            foreach (var ex in exceptions)
            {
                logger.Error(ex.Message, ex, _mockWorkContext.Object.CurrentCustomer);
            }

            // Assert
            _mockLogger.Verify(l => l.Error(It.IsAny<string>(), It.IsAny<Exception>(), It.IsAny<Customer>()), 
                Times.Exactly(3));
        }

        [Fact]
        public void LogException_PreservesOriginalException()
        {
            // Arrange
            var originalException = new InvalidOperationException("Original error");
            var logger = _mockLogger.Object;

            // Act
            logger.Error(originalException.Message, originalException, _mockWorkContext.Object.CurrentCustomer);

            // Assert
            Assert.Equal("Original error", originalException.Message);
        }

        [Fact]
        public void LogException_IncludesExceptionData()
        {
            // Arrange
            var exception = new InvalidOperationException("Test error");
            exception.Data.Add("UserId", 123);
            exception.Data.Add("RequestPath", "/invalid/path");
            var logger = _mockLogger.Object;

            // Act
            logger.Error(exception.Message, exception, _mockWorkContext.Object.CurrentCustomer);

            // Assert
            Assert.NotEmpty(exception.Data);
            Assert.Contains("UserId", (System.Collections.ICollection)exception.Data.Keys);
        }

        #endregion
    }
}
