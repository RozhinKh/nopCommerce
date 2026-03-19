using System;
using System.Globalization;
using Xunit;

namespace Nop.Web.MVC.Tests.Framework
{
    /// <summary>
    /// Tests for locale-specific formatting (dates, numbers, currency)
    /// </summary>
    public class LocaleFormattingTests
    {
        /// <summary>
        /// Test that date formatting respects en-US culture (MM/dd/yyyy)
        /// </summary>
        [Fact]
        public void DateFormatting_EnUS_UsesCorrectFormat()
        {
            // Arrange
            var culture = new CultureInfo("en-US");
            var date = new DateTime(2024, 12, 25); // Christmas 2024

            // Act
            var formatted = date.ToString("d", culture); // Short date format

            // Assert
            Assert.Equal("12/25/2024", formatted);
        }

        /// <summary>
        /// Test that date formatting respects de-DE culture (dd.MM.yyyy)
        /// </summary>
        [Fact]
        public void DateFormatting_DeDE_UsesCorrectFormat()
        {
            // Arrange
            var culture = new CultureInfo("de-DE");
            var date = new DateTime(2024, 12, 25); // Christmas 2024

            // Act
            var formatted = date.ToString("d", culture); // Short date format

            // Assert
            Assert.Equal("25.12.2024", formatted);
        }

        /// <summary>
        /// Test that date formatting respects fr-FR culture (dd/MM/yyyy)
        /// </summary>
        [Fact]
        public void DateFormatting_FrFR_UsesCorrectFormat()
        {
            // Arrange
            var culture = new CultureInfo("fr-FR");
            var date = new DateTime(2024, 12, 25);

            // Act
            var formatted = date.ToString("d", culture);

            // Assert
            Assert.Equal("25/12/2024", formatted);
        }

        /// <summary>
        /// Test that number formatting respects en-US culture (comma thousand separator, dot decimal)
        /// </summary>
        [Fact]
        public void NumberFormatting_EnUS_UsesCorrectSeparators()
        {
            // Arrange
            var culture = new CultureInfo("en-US");
            var number = 1000.50m;

            // Act
            var formatted = number.ToString("N2", culture);

            // Assert
            Assert.Equal("1,000.50", formatted);
        }

        /// <summary>
        /// Test that number formatting respects de-DE culture (period thousand separator, comma decimal)
        /// </summary>
        [Fact]
        public void NumberFormatting_DeDE_UsesCorrectSeparators()
        {
            // Arrange
            var culture = new CultureInfo("de-DE");
            var number = 1000.50m;

            // Act
            var formatted = number.ToString("N2", culture);

            // Assert
            Assert.Equal("1.000,50", formatted);
        }

        /// <summary>
        /// Test that number formatting respects fr-FR culture (space thousand separator, comma decimal)
        /// </summary>
        [Fact]
        public void NumberFormatting_FrFR_UsesCorrectSeparators()
        {
            // Arrange
            var culture = new CultureInfo("fr-FR");
            var number = 1000.50m;

            // Act
            var formatted = number.ToString("N2", culture);

            // Assert
            // French uses non-breaking space as thousand separator
            Assert.Contains("1", formatted);
            Assert.Contains("000", formatted);
            Assert.Contains(",50", formatted);
        }

        /// <summary>
        /// Test that currency formatting respects en-US culture ($1,000.50)
        /// </summary>
        [Fact]
        public void CurrencyFormatting_EnUS_UsesCorrectFormat()
        {
            // Arrange
            var culture = new CultureInfo("en-US");
            var amount = 1000.50m;

            // Act
            var formatted = amount.ToString("C", culture);

            // Assert
            Assert.Equal("$1,000.50", formatted);
        }

        /// <summary>
        /// Test that currency formatting respects de-DE culture (1.000,50 €)
        /// </summary>
        [Fact]
        public void CurrencyFormatting_DeDE_UsesCorrectFormat()
        {
            // Arrange
            var culture = new CultureInfo("de-DE");
            var amount = 1000.50m;

            // Act
            var formatted = amount.ToString("C", culture);

            // Assert
            Assert.Equal("1.000,50 €", formatted);
        }

        /// <summary>
        /// Test that currency formatting respects fr-FR culture
        /// </summary>
        [Fact]
        public void CurrencyFormatting_FrFR_UsesCorrectFormat()
        {
            // Arrange
            var culture = new CultureInfo("fr-FR");
            var amount = 1000.50m;

            // Act
            var formatted = amount.ToString("C", culture);

            // Assert
            // French uses euro symbol after the amount
            Assert.Contains("1", formatted);
            Assert.Contains("000", formatted);
            Assert.Contains(",50", formatted);
            Assert.Contains("€", formatted);
        }

        /// <summary>
        /// Test that percentage formatting respects culture settings
        /// </summary>
        [Fact]
        public void PercentageFormatting_EnUS_UsesCorrectFormat()
        {
            // Arrange
            var culture = new CultureInfo("en-US");
            var percentage = 0.1550m;

            // Act
            var formatted = percentage.ToString("P2", culture);

            // Assert
            Assert.Equal("15.50%", formatted);
        }

        /// <summary>
        /// Test that percentage formatting respects de-DE culture
        /// </summary>
        [Fact]
        public void PercentageFormatting_DeDE_UsesCorrectFormat()
        {
            // Arrange
            var culture = new CultureInfo("de-DE");
            var percentage = 0.1550m;

            // Act
            var formatted = percentage.ToString("P2", culture);

            // Assert
            Assert.Equal("15,50%", formatted);
        }

        /// <summary>
        /// Test that time formatting respects en-US culture (24-hour format for most of world)
        /// </summary>
        [Fact]
        public void TimeFormatting_EnUS_UsesCorrectFormat()
        {
            // Arrange
            var culture = new CultureInfo("en-US");
            var time = new DateTime(2024, 1, 1, 14, 30, 45);

            // Act
            var formatted = time.ToString("t", culture); // Short time format

            // Assert
            // en-US typically uses 12-hour format with AM/PM
            Assert.Contains(":", formatted); // Should have time separators
        }

        /// <summary>
        /// Test that DateTime with different cultures produces different outputs
        /// </summary>
        [Fact]
        public void DateTime_DifferentCultures_ProduceDifferentOutputs()
        {
            // Arrange
            var dateTime = new DateTime(2024, 3, 15, 10, 30, 0);
            var enUs = new CultureInfo("en-US");
            var deDe = new CultureInfo("de-DE");

            // Act
            var enUsFormatted = dateTime.ToString("G", enUs);
            var deDeFormatted = dateTime.ToString("G", deDe);

            // Assert - Should produce different outputs
            Assert.NotEqual(enUsFormatted, deDeFormatted);
        }

        /// <summary>
        /// Test that invariant culture uses standard formatting
        /// </summary>
        [Fact]
        public void InvariantCulture_UsesStandardFormatting()
        {
            // Arrange
            var number = 1000.50m;

            // Act
            var formatted = number.ToString("N2", CultureInfo.InvariantCulture);

            // Assert
            Assert.Equal("1000.50", formatted);
        }

        /// <summary>
        /// Test that culture info correctly identifies decimal and thousand separators
        /// </summary>
        [Fact]
        public void CultureInfo_ProvidesCorrectSeparators()
        {
            // Arrange
            var enUs = new CultureInfo("en-US");
            var deDe = new CultureInfo("de-DE");

            // Act & Assert
            Assert.Equal(".", enUs.NumberFormat.NumberDecimalSeparator);
            Assert.Equal(",", enUs.NumberFormat.NumberGroupSeparator);

            Assert.Equal(",", deDe.NumberFormat.NumberDecimalSeparator);
            Assert.Equal(".", deDe.NumberFormat.NumberGroupSeparator);
        }

        /// <summary>
        /// Test that locale-specific formatting works with large numbers
        /// </summary>
        [Fact]
        public void NumberFormatting_LargeNumbers_RespectLocale()
        {
            // Arrange
            var enUs = new CultureInfo("en-US");
            var deDe = new CultureInfo("de-DE");
            var largeNumber = 1234567.89m;

            // Act
            var enUsFormatted = largeNumber.ToString("N2", enUs);
            var deDeFormatted = largeNumber.ToString("N2", deDe);

            // Assert
            Assert.Equal("1,234,567.89", enUsFormatted);
            Assert.Equal("1.234.567,89", deDeFormatted);
        }

        /// <summary>
        /// Test that currency formatting works with different currencies
        /// </summary>
        [Fact]
        public void CurrencyFormatting_ProducesLocalizedOutput()
        {
            // Arrange
            var amount = 42.50m;
            var enUs = new CultureInfo("en-US");
            var gbEn = new CultureInfo("en-GB");

            // Act
            var enUsFormatted = amount.ToString("C", enUs);
            var gbEnFormatted = amount.ToString("C", gbEn);

            // Assert
            // USD uses $ symbol, GBP uses £ symbol
            Assert.Contains("$", enUsFormatted);
            Assert.Contains("£", gbEnFormatted);
        }
    }
}
