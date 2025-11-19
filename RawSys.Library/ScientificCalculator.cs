namespace RawSys.Library
{
  using System;

  public enum AngleUnit
  {
    Radians,
    Degrees,
  }

  public sealed class ScientificCalculator
  {
    private const double AngleConversionFactor = Math.PI / 180.0;

    public double Add(double augend, double addend) => augend + addend;

    public double Subtract(double minuend, double subtrahend) => minuend - subtrahend;

    public double Multiply(double multiplicand, double multiplier) => multiplicand * multiplier;

    public double Divide(double dividend, double divisor)
    {
      if (Math.Abs(divisor) <= double.Epsilon)
      {
        throw new DivideByZeroException("Cannot divide by zero.");
      }

      return dividend / divisor;
    }

    public double Power(double @base, double exponent) => Math.Pow(@base, exponent);

    public double SquareRoot(double value)
    {
      if (value < 0)
      {
        throw new ArgumentOutOfRangeException(nameof(value), "Square root input must be non-negative.");
      }

      return Math.Sqrt(value);
    }

    public double Log(double value, double newBase = Math.E)
    {
      if (value <= 0)
      {
        throw new ArgumentOutOfRangeException(nameof(value), "Logarithm input must be positive.");
      }

      if (newBase <= 0 || Math.Abs(newBase - 1.0) <= double.Epsilon)
      {
        throw new ArgumentOutOfRangeException(nameof(newBase), "Logarithm base must be positive and not equal to 1.");
      }

      return Math.Log(value, newBase);
    }

    public double Sin(double angle, AngleUnit unit = AngleUnit.Radians) => Math.Sin(ToRadians(angle, unit));

    public double Cos(double angle, AngleUnit unit = AngleUnit.Radians) => Math.Cos(ToRadians(angle, unit));

    public double Tan(double angle, AngleUnit unit = AngleUnit.Radians) => Math.Tan(ToRadians(angle, unit));

    private static double ToRadians(double angle, AngleUnit unit)
    {
      return unit == AngleUnit.Radians ? angle : angle * AngleConversionFactor;
    }
  }
}
