using System;
using System.Reflection;
using Xunit;

namespace Nop.Tests
{
    /// <summary>
    /// Contains exception assertions used for unit testing.
    /// </summary>
    public class ExceptionAssert
    {
        /// <summary>A method delegate that is invoked by <see cref="ExceptionAssert"/>.</summary>
        public delegate void ExceptionDelegate();

        /// <summary>Executes a method and asserts that the specified exception is thrown.</summary>
        /// <param name="exceptionType">The type of exception to expect.</param>
        /// <param name="method">The method to execute.</param>
        /// <returns>The thrown exception.</returns>
        public static Exception Throws(Type exceptionType, ExceptionDelegate method)
        {
            try
            {
                method.Invoke();
            }
            catch (Exception ex)
            {
                Assert.Equal(exceptionType, ex.GetType());
                return ex;
            }
            Assert.True(false, "Expected exception '" + exceptionType.FullName + "' wasn't thrown.");
            return null;
        }

        /// <summary>Executes a method and asserts that the specified exception is thrown.</summary>
        /// <typeparam name="T">The type of exception to expect.</typeparam>
        /// <param name="method">The method to execute.</param>
        /// <returns>The thrown exception.</returns>
        public static T Throws<T>(ExceptionDelegate method)
            where T : Exception
        {
            try
            {
                method.Invoke();
            }
            catch (TargetInvocationException ex)
            {
                Assert.IsType<T>(ex.InnerException);
            }
            catch (T ex)
            {
                return ex;
            }
            catch (Exception ex)
            {
                Assert.True(false, "Expected exception '" + typeof(T).FullName + "' but got exception '" + ex.GetType() + "'.");
                return null;
            }
            Assert.True(false, "Expected exception '" + typeof(T).FullName + "' wasn't thrown.");
            return null;
        }

        /// <summary>Executes a method and asserts that the specified exception is thrown.</summary>
        /// <typeparam name="T">The type of exception to expect.</typeparam>
        /// <param name="method">The method to execute.</param>
        /// <returns>The thrown exception.</returns>
        public static void InnerException<T>(ExceptionDelegate method)
            where T : Exception
        {
            try
            {
                method.Invoke();
            }
            catch (Exception ex)
            {
                TypeAssert.AreEqual(typeof(T), ex.InnerException);
                return;
            }
            Assert.True(false, "Expected exception '" + typeof(T).FullName + "' wasn't thrown.");
        }
    }

    public class ExceptionAssertTests
    {
        [Fact]
        public void PassesOnExceptionTrown()
        {
            ExceptionAssert.Throws(
                typeof(ArgumentException),
                delegate
                {
                    throw new ArgumentException("catch me");
                });
        }

        [Fact]
        public void ReturnsTheException()
        {
            Exception ex = ExceptionAssert.Throws(
                typeof(ArgumentException),
                delegate
                {
                    throw new ArgumentException("return me");
                });
            Assert.Equal("return me", ex.Message);
        }

        [Fact]
        public void PassesOnExceptionTrown_generic()
        {
            ExceptionAssert.Throws<ArgumentException>(
                delegate
                {
                    throw new ArgumentException("catch me");
                });
        }

        [Fact]
        public void ReturnsTheException_generic()
        {
            var ex = ExceptionAssert.Throws<ArgumentException>(
                delegate
                {
                    throw new ArgumentException("return me");
                });
            Assert.Equal("return me", ex.Message);
        }
    }
}
