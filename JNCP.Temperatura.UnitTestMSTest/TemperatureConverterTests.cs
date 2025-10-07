using Microsoft.VisualStudio.TestTools.UnitTesting;
using JNCP.Temperatura;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JNCP.Temperatura.Tests
{
    [TestClass()]
    public class TemperatureConverterTests
    {
        [TestMethod()]
        public void CelsiusToFahrenheit_ZeroCelsius_Returns32Fahrenheit()
        {
            //Arrage
            TemperatureConverter converter = new TemperatureConverter();

            //Act
            double result = converter.CelsiusToFahrenheit(0);

            //Assert
            Assert.AreEqual(32, result);
        }

        [TestMethod()]
        public void CelsiusToFahrenheit_100Celsius_Returns212Fahrenheit()
        {
            //Arrage
            TemperatureConverter converter = new TemperatureConverter();

            //Act
            double result = converter.CelsiusToFahrenheit(100);

            //Assert
            Assert.AreEqual(212, result);
        }
        public void FahrenheitToCelsius_32Fahrenheit_Returns0Celsius()
        {
            // Arrange
            TemperatureConverter converter = new TemperatureConverter();

            // Act
            double result = converter.FahrenheitToCelsius(32);

            // Assert
            Assert.AreEqual(0, result);
        }
        [TestMethod]
        public void FahrenheitToCelsius_212Fahrenheit_Returns100Celsius()
        {
            // Arrange
            TemperatureConverter converter = new TemperatureConverter();

            // Act
            double result = converter.FahrenheitToCelsius(212);

            // Assert
            Assert.AreEqual(100, result);
        }
        [TestMethod]
        public void CelsiusToFahrenheit_Negative40_ReturnsSameValue()
        {
            // Arrange
            TemperatureConverter converter = new TemperatureConverter();

            // Act
            double celsius = -40;
            double fahrenheit = converter.CelsiusToFahrenheit(celsius);
            double backToCelsius = converter.FahrenheitToCelsius(fahrenheit);

            // Assert
            Assert.AreEqual(celsius, backToCelsius, 0.001);
        }
    }
}