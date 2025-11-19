namespace RawSys.Tests
{
    using System;
    using RawSys.Library;
    using Xunit;

    public class ScientificCalculatorTests
    {
        private readonly ScientificCalculator calculator = new();

        [Fact]
        public void Add_ReturnsSum()
        {
            var result = calculator.Add(4.2, 5.8);
            Assert.Equal(10.0, result, precision: 10);
        }

        [Fact]
        public void Subtract_ReturnsDifference()
        {
            var result = calculator.Subtract(10, 4);
            Assert.Equal(6, result, precision: 10);
        }

        [Fact]
        public void Multiply_ReturnsProduct()
        {
            var result = calculator.Multiply(3, 2.5);
            Assert.Equal(7.5, result, precision: 10);
        }

        [Fact]
        public void Divide_ReturnsQuotient()
        {
            var result = calculator.Divide(9, 3);
            Assert.Equal(3, result, precision: 10);
        }

        [Fact]
        public void Divide_ByZero_Throws()
        {
            Assert.Throws<DivideByZeroException>(() => calculator.Divide(1, 0));
        }

        [Fact]
        public void SquareRoot_ReturnsPositiveRoot()
        {
            var result = calculator.SquareRoot(49);
            Assert.Equal(7, result, precision: 10);
        }

        [Fact]
        public void SquareRoot_NegativeInput_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => calculator.SquareRoot(-1));
        }

        [Fact]
        public void Power_RaisesToExponent()
        {
            var result = calculator.Power(2, 8);
            Assert.Equal(256, result, precision: 10);
        }

        [Fact]
        public void NaturalLog_ReturnsExpectedValue()
        {
            var result = calculator.Log(Math.E);
            Assert.Equal(1, result, precision: 10);
        }

        [Fact]
        public void Log_WithCustomBase_ReturnsExpectedValue()
        {
            var result = calculator.Log(100, 10);
            Assert.Equal(2, result, precision: 10);
        }

        [Fact]
        public void Log_InvalidBase_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => calculator.Log(2, 1));
        }

        [Fact]
        public void Sin_Degrees_ReturnsExpectedValue()
        {
            var result = calculator.Sin(90, AngleUnit.Degrees);
            Assert.Equal(1, result, precision: 10);
        }

        [Fact]
        public void Cos_Radians_ReturnsExpectedValue()
        {
            var result = calculator.Cos(Math.PI);
            Assert.Equal(-1, result, precision: 10);
        }

        [Fact]
        public void Tan_Degrees_ReturnsExpectedValue()
        {
            var result = calculator.Tan(45, AngleUnit.Degrees);
            Assert.Equal(1, result, precision: 10);
        }
    }
}