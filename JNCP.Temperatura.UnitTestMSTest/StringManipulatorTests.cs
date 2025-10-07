using Microsoft.VisualStudio.TestTools.UnitTesting;
using JNCP.StringManipulator.UnitTestxUnit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;
using Assert = Microsoft.VisualStudio.TestTools.UnitTesting.Assert;

namespace JNCP.StringManipulator.UnitTestxUnit.Tests
{
    [TestClass()]
    public class StringManipulatorTests
    {
        [Fact]
        public void ReverseString_NormalString_ReturnsReversed()
        {
            // Arrange
            StringManipulator manipulator = new StringManipulator();

            // Act
            string result = manipulator.ReverseString("hello");

            // Assert
            Assert.AreEqual("olleh", result);
        }

        [Fact]
        public void ReverseString_EmptyString_ReturnsEmpty()
        {
            // Arrange
            StringManipulator manipulator = new StringManipulator();

            // Act
            string result = manipulator.ReverseString("");

            // Assert
            Assert.AreEqual("", result);
        }

        [Fact]
        public void ReverseString_WithSpaces_ReturnsReversedWithSpaces()
        {
            // Arrange
            StringManipulator manipulator = new StringManipulator();

            // Act
            string result = manipulator.ReverseString("hello world");

            // Assert
            Assert.AreEqual("dlrow olleh", result);
        }

        [Fact]
        public void RemoveSpaces_StringWithSpaces_ReturnsWithoutSpaces()
        {
            // Arrange
            StringManipulator manipulator = new StringManipulator();

            // Act
            string result = manipulator.RemoveSpaces("hello world test");

            // Assert
            Assert.AreEqual("helloworldtest", result);
        }

        [Fact]
        public void RemoveSpaces_StringWithoutSpaces_ReturnsSameString()
        {
            // Arrange
            StringManipulator manipulator = new StringManipulator();

            // Act
            string result = manipulator.RemoveSpaces("hello");

            // Assert
            Assert.AreEqual("hello", result);
        }

        [Fact]
        public void RemoveSpaces_EmptyString_ReturnsEmpty()
        {
            // Arrange
            StringManipulator manipulator = new StringManipulator();

            // Act
            string result = manipulator.RemoveSpaces("");

            // Assert
            Assert.AreEqual("", result);
        }

        [Fact]
        public void RemoveSpaces_OnlySpaces_ReturnsEmpty()
        {
            // Arrange
            StringManipulator manipulator = new StringManipulator();

            // Act
            string result = manipulator.RemoveSpaces("   ");

            // Assert
            Assert.AreEqual("", result);
        }
    }
}