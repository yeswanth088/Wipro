using System;
using Calculator_a1;

using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace CalculatorTests
{
    [TestClass]
    public class CalculatorUnitTests
    {
        Calculator calc = new Calculator();

        [TestMethod]
        public void Add_ShouldReturnSum()
        {
            double result = calc.Add(5, 3);
            Assert.AreEqual(8, result);
        }

        [TestMethod]
        public void Subtract_ShouldReturnDifference()
        {
            double result = calc.Subtract(10, 4);
            Assert.AreEqual(6, result);
        }

        [TestMethod]
        public void Multiply_ShouldReturnProduct()
        {
            double result = calc.Multiply(2, 3);
            Assert.AreEqual(6, result);
        }

        [TestMethod]
        public void Divide_ShouldReturnQuotient()
        {
            double result = calc.Divide(10, 2);
            Assert.AreEqual(5, result);
        }

        [TestMethod]
        public void Divide_ByZero_ShouldThrowException()
        {
            try
            {
                calc.Divide(10, 0);
                Assert.Fail("Expected DivideByZeroException was not thrown.");
            }
            catch (DivideByZeroException)
            {
                Assert.IsTrue(true); 
            }
            catch (Exception ex)
            {
                Assert.Fail("Unexpected exception: " + ex.GetType().Name);
            }
        }
    }
}