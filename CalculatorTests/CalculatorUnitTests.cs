using System;
using Xunit;
using CalculatorLib;

namespace CalculatorTests
{
    public class CalculatorUnitTests
    {
        private readonly Calculator _calc = new Calculator();

        [Fact]
        public void Add_Ints_ReturnsSum()
        {
            Assert.Equal(5, _calc.Add(2, 3));
        }

        [Fact]
        public void Add_Doubles_ReturnsSum()
        {
            Assert.Equal(5.5, _calc.Add(2.5, 3.0), 3);
        }

        [Fact]
        public void Add_Params_Empty_ReturnsZero()
        {
            Assert.Equal(0, _calc.Add());
        }

        [Fact]
        public void Add_Params_Multiple_ReturnsSum()
        {
            Assert.Equal(15, _calc.Add(1, 2, 3, 4, 5));
        }

        [Fact]
        public void Subtract_ReturnsDifference()
        {
            Assert.Equal(-1, _calc.Subtract(2, 3));
        }

        [Fact]
        public void Multiply_ReturnsProduct()
        {
            Assert.Equal(6.0, _calc.Multiply(2.0, 3.0), 3);
        }

        [Fact]
        public void Divide_ReturnsQuotient()
        {
            Assert.Equal(2.0, _calc.Divide(6.0, 3.0), 3);
        }

        [Fact]
        public void Divide_ByZero_Throws()
        {
            Assert.Throws<DivideByZeroException>(() => _calc.Divide(1.0, 0.0));
        }
    }
}
