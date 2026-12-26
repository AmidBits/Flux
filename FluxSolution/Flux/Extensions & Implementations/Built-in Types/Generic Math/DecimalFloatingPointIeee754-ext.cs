namespace Flux
{
  public static partial class DecimalFloatingPointIeee754
  {
    [CLSCompliant(false)]
    internal static System.UInt128 UlpDistance<TDecimalN>(TDecimalN left, TDecimalN right)
      where TDecimalN : System.Numerics.IDecimalFloatingPointIeee754<TDecimalN>
    {
      if (TDecimalN.IsInfinity(left) || TDecimalN.IsInfinity(right))
        return left == right ? System.UInt128.Zero : System.UInt128.MaxValue;

      if (TDecimalN.IsNaN(left) || TDecimalN.IsNaN(right))
        return System.UInt128.Zero;

      if (left == right)
        return System.UInt128.Zero;

      var (ls, le, lc) = DecomposeDecimal(left);
      var (rs, re, rc) = DecomposeDecimal(right);

      var targetExponent = int.Min(le, re);

      var leftCoefficient = System.Numerics.BigInteger.CreateChecked(lc);
      var rightCoefficient = System.Numerics.BigInteger.CreateChecked(rc);

      if (le != targetExponent)
        leftCoefficient *= System.Numerics.BigInteger.Pow(10, le - targetExponent);

      if (re != targetExponent)
        rightCoefficient *= System.Numerics.BigInteger.Pow(10, re - targetExponent);

      var l = ls > 0 ? leftCoefficient : -leftCoefficient;
      var r = rs > 0 ? rightCoefficient : -rightCoefficient;

      return System.UInt128.CreateChecked(System.Numerics.BigInteger.Abs(l - r));
    }

    [CLSCompliant(false)]
    internal static TDecimalN UlpOffset<TDecimalN>(TDecimalN value, long count)
      where TDecimalN : System.Numerics.IDecimalFloatingPointIeee754<TDecimalN>
    {
      var (sign, exponent, coefficient) = DecomposeDecimal(value);

      var digits = (coefficient == 0)
          ? 1
          : (int)System.UInt128.Log10(coefficient) + 1;

      var shift = GetPrecision<TDecimalN>() - digits;

      coefficient *= UInt128.Pow10(System.UInt128.CreateChecked(shift));

      exponent -= shift;

      var ordered = (sign > 0)
          ? System.Numerics.BigInteger.CreateChecked(coefficient)
          : -System.Numerics.BigInteger.CreateChecked(coefficient);

      ordered += count;

      sign = ordered.Sign < 0 ? -1 : 1;

      coefficient = System.UInt128.CreateChecked(System.Numerics.BigInteger.Abs(ordered));

      return ComposeDecimal<TDecimalN>(sign, exponent, coefficient);
    }

    extension<TDecimalN>(TDecimalN)
      where TDecimalN : System.Numerics.IDecimalFloatingPointIeee754<TDecimalN>
    {
      [System.CLSCompliant(false)]
      public static TDecimalN ComposeDecimal(int sign, int exponent, System.UInt128 coefficient)
      {
        if (sign is not (-1 or 1)) throw new System.ArgumentOutOfRangeException(nameof(sign));

        var value = TDecimalN.ScaleB(TDecimalN.CreateChecked(coefficient), exponent);

        return sign < 0 ? -value : value;
      }

      [System.CLSCompliant(false)]
      public static (int Sign, int Exponent, System.UInt128 Coefficient) DecomposeDecimal(TDecimalN value)
      {
        if (TDecimalN.IsNaN(value)) throw new System.NotSupportedException();

        if (TDecimalN.IsInfinity(value)) throw new System.NotFiniteNumberException();

        var exponent = TDecimalN.ILogB(TDecimalN.GetQuantum(value));

        var scaled = TDecimalN.ScaleB(value, -exponent);

        var coefficient = System.UInt128.CreateChecked(TDecimalN.Abs(scaled));

        return (TDecimalN.IsNegative(value) ? -1 : 1, exponent, coefficient);
      }

      public static int GetPrecision()
      {
        if (NumericTypeInfo<TDecimalN>.IsSystemNumericsDecimal128) return 34;
        else if (NumericTypeInfo<TDecimalN>.IsSystemNumericsDecimal64) return 16;
        else if (NumericTypeInfo<TDecimalN>.IsSystemNumericsDecimal32) return 7;
        else throw new System.NotSupportedException();
      }

      //public static TDecimalN Ulp(TDecimalN value)
      //{
      //  if (TDecimalN.IsNaN(value))
      //    return TDecimalN.NaN;

      //  if (TDecimalN.IsInfinity(value))
      //    return TDecimalN.PositiveInfinity;

      //  return TDecimalN.BitIncrement(value) - value;
      //}

      //[System.CLSCompliant(false)]
      //public static TDecimalN UlpDecrement(TDecimalN value, ulong count)
      //{
      //  var (sign, exponent, coefficient) = DecomposeDecimal(value);

      //  var digits = UInt128.Log10(coefficient) + 1;

      //  var shift = GetPrecision<TDecimalN>() - (int)digits;

      //  coefficient *= System.UInt128.Pow10(System.UInt128.CreateChecked(shift));

      //  exponent -= shift;

      //  var ordered = sign > 0 ? System.Numerics.BigInteger.CreateChecked(coefficient) : -System.Numerics.BigInteger.CreateChecked(coefficient);

      //  ordered += count;

      //  sign = ordered.Sign < 0 ? -1 : 1;

      //  coefficient = UInt128.CreateChecked(System.Numerics.BigInteger.Abs(ordered));

      //  return ComposeDecimal<TDecimalN>(sign, exponent, coefficient);
      //}

      //[System.CLSCompliant(false)]
      //public static TDecimalN UlpIncrement(TDecimalN value, ulong count)
      //{
      //  var (sign, exponent, coefficient) = DecomposeDecimal(value);

      //  var digits = (int)System.UInt128.Log10(coefficient) + 1;

      //  var shift = GetPrecision<TDecimalN>() - digits;

      //  coefficient *= System.UInt128.Pow10(System.UInt128.CreateChecked(shift));

      //  exponent -= shift;

      //  coefficient += count;

      //  return ComposeDecimal<TDecimalN>(sign, exponent, coefficient);
      //}
    }
  }
}