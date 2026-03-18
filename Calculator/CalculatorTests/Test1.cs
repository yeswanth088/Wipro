using Microsoft.VisualStudio.TestTools.UnitTesting;
using Calculator;
using System;

namespace CalculatorTests
{
    [TestClass]
    public class CalculatorUnitTests
    {
        private Calc c = new Calc();

        [TestMethod]
        public void Add_Sum()
        {
            Assert.AreEqual(5, c.Add(2, 3));
        }

        [TestMethod]
        public void Divide_ByZero_ShouldThrowException()
        {
            try
            {
                c.Divide(5, 0);
                Assert.Fail("Expected DivideByZeroException was not thrown.");
            }
            catch (DivideByZeroException)
            {

                Assert.IsTrue(true);
            }
            catch (Exception ex)
            {
                Assert.Fail($"Unexpected exception type: {ex.GetType().Name}");
            }
        }
    }
}