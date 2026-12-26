namespace Flux
{
  public static partial class BinaryFloatingPointIeee754
  {
    [System.CLSCompliant(false)]
    internal static ulong UlpDistance<TFloat>(TFloat left, TFloat right)
      where TFloat : System.Numerics.IBinaryFloatingPointIeee754<TFloat>
    {
      if (TFloat.IsNaN(left) || TFloat.IsNaN(right))
        throw new System.ArithmeticException("NaN has no meaningful ULP distance.");

      if (left == right)
        return 0UL;

      if (NumericTypeInfo<TFloat>.IsIeeeBinary64)
        return ulong.AbsDifference(ToOrdered(double.CreateChecked(left)), ToOrdered(double.CreateChecked(right)));
      else if (NumericTypeInfo<TFloat>.IsIeeeBinary32)
        return ulong.AbsDifference(ToOrdered(float.CreateChecked(left)), ToOrdered(float.CreateChecked(right)));
      else if (typeof(TFloat) == typeof(System.Half))
        return ulong.AbsDifference(ToOrdered(System.Half.CreateChecked(left)), ToOrdered(System.Half.CreateChecked(right)));
      else throw new System.NotImplementedException(typeof(TFloat).Name);
    }

    internal static TFloat UlpOffset<TFloat>(TFloat value, long count)
      where TFloat : System.Numerics.IBinaryFloatingPointIeee754<TFloat>
    {
      var ordered = System.Int128.CreateChecked(ToOrdered(value));
      ordered += count;
      return FromOrdered<TFloat>(ulong.CreateChecked(ordered));
    }

    #region Binary (16/32/64) functions

    private const ulong HalfSignMask = 0x8000UL;
    private const ulong HalfValueMask = 0x7FFFUL;
    private const ulong SingleSignMask = 0x8000_0000UL;
    private const ulong SingleValueMask = 0x7FFF_FFFFUL;
    private const ulong DoubleSignMask = 0x8000_0000_0000_0000UL;
    private const ulong DoubleValueMask = 0x7FFF_FFFF_FFFF_FFFFUL;

    extension<TFloat>(TFloat)
      where TFloat : System.Numerics.IBinaryFloatingPointIeee754<TFloat>
    {
      [System.CLSCompliant(false)]
      public static (int Sign, long UnbiasedExponent, ulong FullSignificand, TFloat Significand, bool IsInfinity, bool IsNaN, bool IsNormal, bool IsSubnormal, bool IsZero) AnalyzeBinary(ulong binarySign, ulong binaryExponent, ulong binaryFraction, out TFloat recomputedValue)
      {
        var (_, exponentWidth, fractionWidth, _, _) = BinaryBits<TFloat>();

        var exponentBias = (1L << (exponentWidth - 1)) - 1;
        var exponentMax = (1UL << exponentWidth) - 1;

        var isInfinity = binaryExponent == exponentMax && binaryFraction == 0;
        var isNaN = binaryExponent == exponentMax && binaryFraction != 0;
        var isNormal = binaryExponent != 0 && binaryExponent != exponentMax;
        var isSubnormal = binaryExponent == 0 && binaryFraction != 0;
        var isZero = binaryExponent == 0 && binaryFraction == 0;

        long unbiasedExponent;
        ulong fullSignificand; // For IEEE algorithms.
        TFloat significand; // Human-readable normalized significand.

        if (binaryExponent == 0) // Zero or subnormal.
        {
          unbiasedExponent = 1 - exponentBias;
          fullSignificand = binaryFraction;
          significand = TFloat.CreateChecked(binaryFraction) / TFloat.Pow(TFloat.CreateChecked(2), TFloat.CreateChecked(fractionWidth));
        }
        else if (isInfinity || isNaN)
        {
          unbiasedExponent = long.MaxValue;
          fullSignificand = 0;
          significand = TFloat.NaN;
        }
        else // Normal value.
        {
          unbiasedExponent = (long)binaryExponent - exponentBias;
          fullSignificand = (1UL << fractionWidth) | binaryFraction;
          significand = TFloat.One + TFloat.CreateChecked(binaryFraction) / TFloat.Pow(TFloat.CreateChecked(2), TFloat.CreateChecked(fractionWidth));
        }

        var sign = binarySign == 0 ? 1 : -1;

        recomputedValue = isZero ? FromBinary<TFloat>(binarySign, 0, 0) // Ensure negative zero is preserved, because IEEE multiplication by zero loses the sign (in last calculation below).
          : isNaN ? TFloat.NaN // Preserve exact NaN.
          : isInfinity ? (sign > 0 ? TFloat.PositiveInfinity : TFloat.NegativeInfinity) // Preserve exact infinity value.
          : TFloat.CreateChecked(sign) * TFloat.CreateChecked(fullSignificand) * TFloat.Pow(TFloat.CreateChecked(2), TFloat.CreateChecked(unbiasedExponent - fractionWidth));

        return (sign, unbiasedExponent, fullSignificand, significand, isInfinity, isNaN, isNormal, isSubnormal, isZero);
      }

      public static (int SignBit, int ExponentBits, int FractionBits, int Precision, int ExponentBias) BinaryBits()
        => NumericTypeInfo<TFloat>.IsIeeeBinary64
        ? (1, 11, 52, 53, 1023)
        : NumericTypeInfo<TFloat>.IsIeeeBinary32
        ? (1, 8, 23, 24, 127)
        : typeof(TFloat) == typeof(System.Half)
        ? (1, 5, 10, 11, 15)
        : throw new System.NotImplementedException();

      [System.CLSCompliant(false)]
      public static TFloat ComposeBinary(int sign, int exponent, System.UInt128 significand)
      {
        if (sign is not (-1 or 1)) throw new System.ArgumentOutOfRangeException(nameof(sign));

        var value = TFloat.ScaleB(TFloat.CreateChecked(significand), exponent);

        return sign < 0 ? -value : value;
      }

      [System.CLSCompliant(false)]
      public static (int Sign, int Exponent, System.UInt128 Significand) DecomposeBinary(TFloat value)
      {
        if (TFloat.IsNaN(value)) throw new System.NotSupportedException();
        if (TFloat.IsInfinity(value)) throw new System.NotFiniteNumberException();

        if (value == TFloat.Zero)
          return (TFloat.IsNegative(value) ? -1 : 1, 0, 0);

        var sign = TFloat.IsNegative(value) ? -1 : 1;

        var abs = TFloat.Abs(value);

        var exponent = TFloat.ILogB(abs);

        var precision = BinaryBits<TFloat>().Precision;

        var significand = System.UInt128.CreateChecked(TFloat.ScaleB(abs, precision - 1 - exponent));

        exponent -= precision - 1;

        var tz = int.CreateChecked(System.UInt128.TrailingZeroCount(significand));

        significand >>= tz;
        exponent += tz;

        return (sign, exponent, significand);
      }

      [System.CLSCompliant(false)]
      public static TFloat FromBinary(ulong binarySign, ulong binaryExponent, ulong binaryFraction)
      {
        var (_, exponentWidth, fractionWidth, _, _) = BinaryBits<TFloat>();

        var bits =
          (binarySign << (exponentWidth + fractionWidth)) |
          (binaryExponent << fractionWidth) |
          binaryFraction;

        return FromBits<TFloat>(bits);
      }

      [System.CLSCompliant(false)]
      public static TFloat FromBits(ulong bits)
        => NumericTypeInfo<TFloat>.IsIeeeBinary64
        ? TFloat.CreateChecked(System.BitConverter.UInt64BitsToDouble(bits))
        : NumericTypeInfo<TFloat>.IsIeeeBinary32
        ? TFloat.CreateChecked(System.BitConverter.UInt32BitsToSingle((uint)bits))
        : (typeof(TFloat) == typeof(System.Half))
        ? TFloat.CreateChecked(System.BitConverter.UInt16BitsToHalf((ushort)bits))
        : throw new System.NotImplementedException();

      [System.CLSCompliant(false)]
      public static TFloat FromOrdered(ulong ordered)
      {
        if (NumericTypeInfo<TFloat>.IsIeeeBinary64)
        {
          var bits = ordered < DoubleSignMask ? ~ordered : ordered & DoubleValueMask;
          return TFloat.CreateChecked(System.BitConverter.UInt64BitsToDouble(bits));
        }
        else if (NumericTypeInfo<TFloat>.IsIeeeBinary32)
        {
          var bits = ordered < SingleSignMask ? ~(uint)ordered : (uint)(ordered & SingleValueMask);
          return TFloat.CreateChecked(System.BitConverter.UInt32BitsToSingle(bits));
        }
        else if (typeof(TFloat) == typeof(System.Half))
        {
          var bits = ordered < HalfSignMask ? (ushort)~ordered : (ushort)(ordered & HalfValueMask);
          return TFloat.CreateChecked(System.BitConverter.UInt16BitsToHalf(bits));
        }
        else throw new System.NotImplementedException(typeof(TFloat).Name);
      }

      [System.CLSCompliant(false)]
      public static (ulong BinarySign, ulong BinaryExponent, ulong BinaryFraction) ToBinary(TFloat value)
      {
        var bits = ToBits(value);

        var (_, exponentWidth, fractionWidth, _, _) = BinaryBits<TFloat>();

        var sign = (bits >>> (fractionWidth + exponentWidth)) & 1;
        var exponent = (bits >>> fractionWidth) & ((1UL << exponentWidth) - 1);
        var fraction = bits & ((1UL << fractionWidth) - 1);

        return (sign, exponent, fraction);
      }

      [System.CLSCompliant(false)]
      public static ulong ToBits(TFloat value)
        => NumericTypeInfo<TFloat>.IsIeeeBinary64
        ? System.BitConverter.DoubleToUInt64Bits(double.CreateChecked(value))
        : NumericTypeInfo<TFloat>.IsIeeeBinary32
        ? System.BitConverter.SingleToUInt32Bits(float.CreateChecked(value))
        : (typeof(TFloat) == typeof(System.Half))
        ? System.BitConverter.HalfToUInt16Bits(System.Half.CreateChecked(value))
        : throw new System.NotImplementedException();

      [System.CLSCompliant(false)]
      public static ulong ToOrdered(TFloat value)
      {
        var bits = ToBits(value);

        if (NumericTypeInfo<TFloat>.IsIeeeBinary64)
          return (bits & DoubleSignMask) != 0 ? ~bits & (DoubleSignMask | DoubleValueMask) : bits | DoubleSignMask;
        else if (NumericTypeInfo<TFloat>.IsIeeeBinary32)
          return (bits & SingleSignMask) != 0 ? ~bits & (SingleSignMask | SingleValueMask) : bits | SingleSignMask;
        else if (typeof(TFloat) == typeof(System.Half))
          return (bits & HalfSignMask) != 0 ? ~bits & (HalfSignMask | HalfValueMask) : bits | HalfSignMask;
        else throw new System.NotImplementedException();
      }
    }

    #endregion
  }
}
