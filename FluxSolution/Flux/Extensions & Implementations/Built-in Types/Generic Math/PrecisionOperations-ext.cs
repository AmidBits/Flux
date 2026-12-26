namespace Flux
{
  public static partial class FloatingPoint
  {
    public const int DefaultMaxUlps = 11;
    public const double DefaultToleranceFactor = 11.0;

    extension<TFloat>(TFloat)
      where TFloat : System.Numerics.IFloatingPoint<TFloat>
    {
      #region EffectiveTolerance

      /// <summary>
      /// <para>Computes an effective tolerance for a floating-point value by returning the larger of a scaled machine epsilon and a scaled unit-in-the-last-place (ULP).</para>
      /// </summary>
      /// <remarks>Throws ArgumentOutOfRangeException if toleranceFactor is less than or equal to zero. Uses <c>RelativeEpsilon()</c> as a minimum precision bound and <c>Number.Ulp(scale)</c> as the local spacing measure.</remarks>
      /// <param name="scale">The floating-point value for which to compute the tolerance.</param>
      /// <param name="toleranceFactor">Factor used to scale both relative epsilon and ULP; must be >= 0.</param>
      /// <returns>The maximum of toleranceFactor * RelativeEpsilon() and toleranceFactor * Ulp(value) where toleranceFactor > 0.</returns>
      public static TFloat EffectiveTolerance(TFloat scale, TFloat toleranceFactor)
      {
        System.ArgumentOutOfRangeException.ThrowIfNegativeOrZero(toleranceFactor);

        var minimumPrecision = RelativeEpsilon<TFloat>();
        var localSpacing = Number.Ulp(scale);

        return toleranceFactor * TFloat.Max(minimumPrecision, localSpacing);
      }

      #endregion

      #region IsNearInteger

      /// <summary>
      /// <para>Check if a <typeparamref name="TFloat"/> value is near an integer within one unit in the last place (ULP).</para>
      /// </summary>
      /// <param name="value"></param>
      /// <param name="nearestInteger"></param>
      /// <returns></returns>
      public static bool IsNearInteger(TFloat value, out TFloat nearestInteger, int maxUlps = DefaultMaxUlps)
      {
        nearestInteger = RoundToInteger(value).RoundedInteger;

        return Number.IsWithinUlps(value, nearestInteger, maxUlps);
      }

      #endregion

      #region IsNearZero

      /// <summary>
      /// <para>Returns true when the absolute value of value is less than or equal to toleranceFactor multiplied by FloatingPoint.RelativeEpsilon<TFloat>().</para>
      /// </summary>
      /// <remarks>Uses a tolerance based on the floating-point type's relative epsilon. For scale-dependent comparisons or domain-specific thresholds, use an appropriate absolute or scaled tolerance.</remarks>
      /// <param name="value">Value to test for nearness to zero.</param>
      /// <param name="toleranceFactor">Multiplicative factor applied to FloatingPoint.RelativeEpsilon<TFloat>() to form the tolerance; expected to be non-negative.</param>
      /// <returns>True if the absolute value of value is less than or equal to toleranceFactor multiplied by FloatingPoint.RelativeEpsilon<TFloat>(); otherwise, false.</returns>
      public static bool IsNearZero(TFloat value, TFloat toleranceFactor)
        => TFloat.Abs(value) <= toleranceFactor * RelativeEpsilon<TFloat>();

      /// <summary>
      /// <para>Returns true when the absolute value of value is less than or equal to DefaultToleranceFactor multiplied by FloatingPoint.RelativeEpsilon<TFloat>().</para>
      /// </summary>
      /// <remarks>Uses a tolerance based on the floating-point type's relative epsilon. For scale-dependent comparisons or domain-specific thresholds, use an appropriate absolute or scaled tolerance.</remarks>
      /// <param name="value">Value to test for nearness to zero.</param>
      /// <returns>True if the absolute value of value is less than or equal to DefaultToleranceFactor multiplied by FloatingPoint.RelativeEpsilon<TFloat>(); otherwise, false.</returns>
      public static bool IsNearZero(TFloat value) => IsNearZero(value, TFloat.CreateChecked(DefaultToleranceFactor));

      #endregion

      #region IsWithinPrecision

      /// <summary>
      /// <para>Determines whether value is within a scale-dependent tolerance of target.</para>
      /// </summary>
      /// <remarks>Tolerance is computed as EffectiveTolerance(Max(|value|, |target|), toleranceFactor) and applied to the absolute difference between the values.</remarks>
      /// <param name="value">Value to compare with the target.</param>
      /// <param name="target">Target value for comparison.</param>
      /// <param name="toleranceFactor">Relative factor used to compute an effective tolerance based on the larger magnitude of value and target.</param>
      /// <returns>True if the absolute difference between value and target is less than or equal to the computed tolerance; otherwise, false.</returns>
      public static bool IsWithinPrecision(TFloat value, TFloat target, TFloat toleranceFactor)
      {
        var scale = TFloat.Max(TFloat.Abs(value), TFloat.Abs(target));

        var tolerance = EffectiveTolerance(scale, toleranceFactor);

        return TFloat.Abs(value - target) <= tolerance;
      }

      /// <summary>
      /// <para>Determines whether value is within a scale-dependent tolerance of target.</para>
      /// </summary>
      /// <remarks>Tolerance is computed as EffectiveTolerance(Max(|value|, |target|), DefaultToleranceFactor) and applied to the absolute difference between the values.</remarks>
      /// <param name="value">Value to compare with the target.</param>
      /// <param name="target">Target value for comparison.</param>
      /// <returns>True if the absolute difference between value and target is less than or equal to the computed tolerance; otherwise, false.</returns>
      public static bool IsWithinPrecision(TFloat value, TFloat target) => IsWithinPrecision(value, target, TFloat.CreateChecked(DefaultToleranceFactor));

      #endregion

      #region RelativeEpsilon

      public static TFloat RelativeEpsilon()
        => (typeof(TFloat) == typeof(decimal))
        ? TFloat.CreateChecked(1e-28m)
        : (typeof(TFloat) == typeof(double) || (typeof(TFloat) == typeof(System.Runtime.InteropServices.NFloat) && System.Runtime.InteropServices.NFloat.Size == 8))
        ? TFloat.CreateChecked(2.220446049250313e-16)
        : (typeof(TFloat) == typeof(float) || (typeof(TFloat) == typeof(System.Runtime.InteropServices.NFloat) && System.Runtime.InteropServices.NFloat.Size == 4))
        ? TFloat.CreateChecked(1.1920929e-7f)
        : (typeof(TFloat) == typeof(System.Half))
        ? TFloat.CreateChecked((System.Half)0.0009765625)
        : throw new System.NotImplementedException(typeof(TFloat).Name);

      #endregion

      #region SnapNearInteger/Try

      /// <summary>
      /// <para>Snap a <typeparamref name="TFloat"/> value to the nearest integer if it is within one ULP of that integer.</para>
      /// </summary>
      /// <param name="value"></param>
      /// <returns></returns>
      public static TFloat SnapNearInteger(TFloat value, int maxUlps = DefaultMaxUlps)
        => IsNearInteger(value, out var nearestInteger, maxUlps) ? nearestInteger : value;

      public static bool TrySnapNearInteger(TFloat value, out TFloat nearestInteger, int maxUlps = DefaultMaxUlps)
      {
        var isNearInteger = IsNearInteger(value, out nearestInteger, maxUlps);

        if (!isNearInteger)
          nearestInteger = value;

        return isNearInteger;
      }

      #endregion

      #region SnapNearZero/Try

      public static TFloat SnapNearZero(TFloat value, TFloat toleranceFactor)
        => IsNearZero(value, toleranceFactor) ? TFloat.Zero : value;

      public static TFloat SnapNearZero(TFloat value) => SnapNearZero(value, TFloat.CreateChecked(DefaultToleranceFactor));

      public static bool TrySnapNearZero(TFloat value, out TFloat result, TFloat toleranceFactor)
      {
        var isNearZero = IsNearZero(value, toleranceFactor);

        result = isNearZero ? TFloat.Zero : value;

        return isNearZero;
      }

      public static bool TrySnapNearZero(TFloat value, out TFloat result) => TrySnapNearZero(value, out result, TFloat.CreateChecked(DefaultToleranceFactor));

      #endregion
    }
  }

  public static partial class Number
  {
    public const int DefaultMaxUlps = 11;

    extension<TNumber>(TNumber)
      where TNumber : System.Numerics.INumber<TNumber>
    {
      #region IsNearMultiple

      /// <summary>
      /// <para></para>
      /// </summary>
      /// <param name="value"></param>
      /// <param name="baseValue"></param>
      /// <param name="nearestMultiple"></param>
      /// <returns></returns>
      public static bool IsNearMultiple(TNumber value, TNumber baseValue, out TNumber nearestMultiple, int maxUlps = DefaultMaxUlps)
      {
        nearestMultiple = IntegerDivRemNearest(value, baseValue).Quotient * baseValue;

        return IsWithinUlps(value, nearestMultiple, maxUlps);
      }

      #endregion

      #region IsWithinSignificantDigits

      /// <summary>
      /// <para>Perform an equality test involving the most (integer part) or the least (fraction part) <typeparamref name="TSignificantDigits"/> using the specified <paramref name="radix"/>.</para>
      /// <para>Negative means most <paramref name="significantDigits"/> tolerance on the fraction part.</para>
      /// <para>Positive means least <paramref name="significantDigits"/> tolerance on the integer part.</para>
      /// <para><see href="https://stackoverflow.com/questions/9180385/is-this-value-valid-float-comparison-that-accounts-for-value-set-number-of-decimal-place"/></para>
      /// </summary>
      /// <typeparam name="TSignificantDigits"></typeparam>
      /// <typeparam name="TRadix"></typeparam>
      /// <param name="value">The value of interest.</param>
      /// <param name="other">The value to compare to.</param>
      /// <param name="significantDigits">The number of significant digits considered for equality. A negative value for most significant digits on the right side (fraction part). A positive value for least significant digits on the left side (integer part).</param>
      /// <param name="radix">&gt; 2</param>
      /// <remarks>
      /// <para><see langword="true"/> = EqualsWithin(1000.02, 1000.015, -2, 10); // The difference of abs(<paramref name="value"/> - <paramref name="other"/>) is less than or equal to <paramref name="significantDigits"/> in <paramref name="radix"/>, i.e. 0.01 for radix 10.</para>
      /// <para><see langword="true"/> = EqualsWithin(1334.261, 1235.272, 2, 10); // The difference of abs(<paramref name="value"/> - <paramref name="other"/>) is less than or equal to negative <paramref name="significantDigits"/> in <paramref name="radix"/>, i.e. 100 for radix 10.</para>
      /// </remarks>
      /// <returns></returns>
      public static bool IsWithinSignificantDigits<TSignificantDigits, TRadix>(TNumber value, TNumber other, TSignificantDigits significantDigits, TRadix radix, DirectedRoundingMode mode)
        where TSignificantDigits : System.Numerics.IBinaryInteger<TSignificantDigits>
        where TRadix : System.Numerics.IBinaryInteger<TRadix>
      {
        var scale = double.Pow(double.CreateChecked(radix), double.CreateChecked(significantDigits));

        var a = FloatingPoint.RoundToInteger(double.CreateChecked(value) / scale, mode).RoundedInteger;
        var b = FloatingPoint.RoundToInteger(double.CreateChecked(other) / scale, mode).RoundedInteger;

        return a == b;
      }

      /// <summary>
      /// <para>Determines whether two numbers are equal within a specified number of significant digits using the given radix and rounding rule.</para>
      /// </summary>
      /// <typeparam name="TSignificantDigits">The type representing the number of significant digits.</typeparam>
      /// <typeparam name="TRadix">The type representing the numeric base (radix).</typeparam>
      /// <param name="value">The first number to compare.</param>
      /// <param name="other">The second number to compare.</param>
      /// <param name="significantDigits">The number of significant digits to consider.</param>
      /// <param name="radix">The numeric base used for scaling.</param>
      /// <param name="rule">The rounding rule to apply when comparing values.</param>
      /// <returns>true if the numbers are equal within the specified significant digits; otherwise, false.</returns>
      public static bool IsWithinSignificantDigits<TSignificantDigits, TRadix>(TNumber value, TNumber other, TSignificantDigits significantDigits, TRadix radix, NearestRoundingRule rule)
        where TSignificantDigits : System.Numerics.IBinaryInteger<TSignificantDigits>
        where TRadix : System.Numerics.IBinaryInteger<TRadix>
      {
        var scale = double.Pow(double.CreateChecked(radix), double.CreateChecked(significantDigits));

        var a = FloatingPoint.RoundToInteger(double.CreateChecked(value) / scale, rule).RoundedInteger;
        var b = FloatingPoint.RoundToInteger(double.CreateChecked(other) / scale, rule).RoundedInteger;

        return a == b;
      }

      #endregion

      #region IsWithinTolerance

      /// <summary>
      /// <para>Compares two values using a hybrid absolute and relative tolerance.</para>
      /// <para>The comparison uses: tolerance * (1 + max(|value|, |other|))</para>
      /// <para>This provides a minimum absolute tolerance near zero while automatically scaling for larger magnitudes.</para>
      /// </summary>
      /// <typeparam name="TTolerance"></typeparam>
      /// <param name="value">The value of interest.</param>
      /// <param name="other">The value to compare to.</param>
      /// <param name="tolerance">E.g. 1e-10.</param>
      /// <returns></returns>
      public static bool IsWithinTolerance<TTolerance>(TNumber value, TNumber other, TTolerance tolerance)
        where TTolerance : System.Numerics.IFloatingPoint<TTolerance>
      {
        if (value == other)
          return true;

        if (TNumber.IsNaN(value) || TNumber.IsNaN(other))
          return false;

        if (TNumber.IsInfinity(value) || TNumber.IsInfinity(other))
          return value == other;

        var difference = TTolerance.CreateChecked(TNumber.Abs(value - other));
        var comparison = tolerance * (TTolerance.One + TTolerance.CreateChecked(TNumber.Abs(TNumber.MaxMagnitude(value, other))));

        return difference <= comparison;
      }

      #endregion

      #region IsWithinUlps

      /// <summary>
      /// <para>Determines whether two numeric values differ by no more than a specified number of ULPs (units in the last place).</para>
      /// </summary>
      /// <remarks>
      /// <i>ULP is the spacing between adjacent representable values at the specified value:</i>
      /// <list type=">">
      /// <item>For integral types, the ULP is always 1.</item>
      /// <item>For <see cref="decimal"/>, the ULP depends on the value's scale.</item>
      /// <item>For IEEE 754 binary floating-point types (e.g. <see langword="double"/>) the ULP corresponds to the traditional "Unit in the Last Place" definition.</item>
      /// </list>
      /// </remarks>
      /// <param name="left">The first value to compare.</param>
      /// <param name="right">The second value to compare.</param>
      /// <param name="maxUlps">The maximum allowed difference measured in units in the last place (ULPs).</param>
      /// <returns>true if the ULP distance between left and right is less than or equal to maxUlps; otherwise false.</returns>
      public static bool IsWithinUlps(TNumber left, TNumber right, int maxUlps = 1)
        => UlpDistance(left, right) <= maxUlps;

      #endregion

      #region SnapNearMultiple/Try

      public static TNumber SnapNearMultiple(TNumber value, TNumber baseValue, int maxUlps = DefaultMaxUlps)
        => IsNearMultiple(value, baseValue, out var nearestMultiple, maxUlps) ? nearestMultiple : value;

      public static bool TrySnapNearMultiple(TNumber value, TNumber baseValue, out TNumber nearestMultiple, int maxUlps = DefaultMaxUlps)
      {
        var isNearMultiple = IsNearMultiple(value, baseValue, out nearestMultiple, maxUlps);

        if (!isNearMultiple)
          nearestMultiple = value;

        return isNearMultiple;
      }

      #endregion

      #region Ulp/TryGet

      /// <summary>
      /// <para></para>
      /// </summary>
      /// <remarks>
      /// <i>ULP is the spacing between adjacent representable values at the specified value:</i>
      /// <list type=">">
      /// <item>For integral types, the ULP is always 1.</item>
      /// <item>For <see cref="decimal"/>, the ULP depends on the value's scale.</item>
      /// <item>For IEEE 754 binary floating-point types (e.g. <see langword="double"/>) the ULP corresponds to the traditional "Unit in the Last Place" definition.</item>
      /// </list>
      /// </remarks>
      /// <param name="value"></param>
      /// <returns></returns>
      /// <exception cref="System.ArithmeticException"></exception>
      /// <exception cref="System.NotImplementedException"></exception>
      public static TNumber Ulp(TNumber value)
      {
        if (NumericTypeInfo<TNumber>.IsSystemDecimal)
          return TNumber.CreateChecked(DecimalExtensions.Ulp(decimal.CreateChecked(value)));
        else if (NumericTypeInfo<TNumber>.IsIeeeBinary64)
          return TNumber.CreateChecked(FloatingPointIeee754.Ulp(double.CreateChecked(value)));
        else if (NumericTypeInfo<TNumber>.IsIeeeBinary32)
          return TNumber.CreateChecked(FloatingPointIeee754.Ulp(float.CreateChecked(value)));
        else if (NumericTypeInfo<TNumber>.IsSystemHalf)
          return TNumber.CreateChecked(FloatingPointIeee754.Ulp(System.Half.CreateChecked(value)));
        else if (NumericTypeInfo<TNumber>.IsSystemNumericsBFloat16)
          return TNumber.CreateChecked(FloatingPointIeee754.Ulp(System.Numerics.BFloat16.CreateChecked(value)));
        else if (NumericTypeInfo<TNumber>.IsSystemNumericsDecimal32)
          return TNumber.CreateChecked(FloatingPointIeee754.Ulp(System.Numerics.Decimal32.CreateChecked(value)));
        else if (NumericTypeInfo<TNumber>.IsSystemNumericsDecimal64)
          return TNumber.CreateChecked(FloatingPointIeee754.Ulp(System.Numerics.Decimal64.CreateChecked(value)));
        else if (NumericTypeInfo<TNumber>.IsSystemNumericsDecimal128)
          return TNumber.CreateChecked(FloatingPointIeee754.Ulp(System.Numerics.Decimal128.CreateChecked(value)));
        else if (NumericTypeInfo<TNumber>.ImplementsIBinaryInteger)
          return TNumber.One;
        else
          throw new System.NotImplementedException(typeof(TNumber).Name);
      }

      /// <summary>
      /// <para></para>
      /// </summary>
      /// <remarks>
      /// <i>ULP is the spacing between adjacent representable values at the specified value:</i>
      /// <list type=">">
      /// <item>For integral types, the ULP is always 1.</item>
      /// <item>For <see cref="decimal"/>, the ULP depends on the value's scale.</item>
      /// <item>For IEEE 754 binary floating-point types (e.g. <see langword="double"/>) the ULP corresponds to the traditional "Unit in the Last Place" definition.</item>
      /// </list>
      /// </remarks>
      /// <param name="value"></param>
      /// <param name="ulp"></param>
      /// <returns></returns>
      public static bool TryGetUlp(TNumber value, out TNumber ulp)
      {
        ulp = Ulp(value);

        return TNumber.IsFinite(ulp);
      }

      #endregion

      //#region UlpDecrement

      ///// <summary>
      ///// <para>Increments a value by <paramref name="count"/> ULPs.</para>
      ///// </summary>
      ///// <remarks>
      ///// <i>ULP is the spacing between adjacent representable values at the specified value:</i>
      ///// <list type=">">
      ///// <item>For integral types, the ULP is always 1.</item>
      ///// <item>For <see cref="decimal"/>, the ULP depends on the value's scale.</item>
      ///// <item>For IEEE 754 binary floating-point types (e.g. <see langword="double"/>) the ULP corresponds to the traditional "Unit in the Last Place" definition.</item>
      ///// </list>
      ///// </remarks>
      ///// <param name="value"></param>
      ///// <param name="count"></param>
      ///// <returns></returns>
      ///// <exception cref="System.NotImplementedException"></exception>
      //public static TNumber UlpDecrement(TNumber value, long count)
      //{
      //  System.ArgumentOutOfRangeException.ThrowIfNegativeOrZero(count);

      //  checked
      //  {
      //    if (NumericTypeInfo<TNumber>.IsSystemDecimal)
      //      return TNumber.CreateChecked(DecimalExtensions.UlpOffset(decimal.CreateChecked(value), -count));
      //    else if (NumericTypeInfo<TNumber>.IsIeeeBinary64)
      //      return TNumber.CreateChecked(BinaryFloatingPointIeee754.UlpOffset(double.CreateChecked(value), -count));
      //    else if (NumericTypeInfo<TNumber>.IsIeeeBinary32)
      //      return TNumber.CreateChecked(BinaryFloatingPointIeee754.UlpOffset(float.CreateChecked(value), -count));
      //    else if (NumericTypeInfo<TNumber>.IsSystemHalf)
      //      return TNumber.CreateChecked(BinaryFloatingPointIeee754.UlpOffset(System.Half.CreateChecked(value), -count));
      //    else if (NumericTypeInfo<TNumber>.IsSystemNumericsDecimal128)
      //      return TNumber.CreateChecked(DecimalFloatingPointIeee754.UlpOffset(System.Numerics.Decimal128.CreateChecked(value), -count));
      //    else if (NumericTypeInfo<TNumber>.IsSystemNumericsDecimal64)
      //      return TNumber.CreateChecked(DecimalFloatingPointIeee754.UlpOffset(System.Numerics.Decimal64.CreateChecked(value), -count));
      //    else if (NumericTypeInfo<TNumber>.IsSystemNumericsDecimal32)
      //      return TNumber.CreateChecked(DecimalFloatingPointIeee754.UlpOffset(System.Numerics.Decimal32.CreateChecked(value), -count));
      //    else if (NumericTypeInfo<TNumber>.ImplementsIBinaryInteger) // Is integer, decrement by ulps.
      //      return value - TNumber.CreateChecked(count);
      //    else
      //      throw new System.NotImplementedException(typeof(TNumber).Name);
      //  }
      //}

      //#endregion

      #region UlpDistance

      /// <summary>
      /// <para>Returns the distance between two values measured in units of adjacent representable values.</para>
      /// <list type="bullet">
      /// <item>For integer types, the result is the absolute difference between the values.</item>
      /// <item>For decimal, the result is measured as the distance between normalized significands after aligning scales.</item>
      /// <item>For IEEE floating-point types, the result is measured in ULPs (Units in the Last Place).</item>
      /// </list>
      /// </summary>
      /// <remarks>
      /// <i>ULP is the spacing between adjacent representable values at the specified value:</i>
      /// <list type="bullet">
      /// <item>For integral types, the ULP is always 1.</item>
      /// <item>For <see cref="decimal"/>, the ULP depends on the value's scale.</item>
      /// <item>For IEEE 754 binary floating-point types (e.g. <see langword="double"/>) the ULP corresponds to the traditional "Unit in the Last Place" definition.</item>
      /// </list>
      /// </remarks>
      /// <param name="left"></param>
      /// <param name="right"></param>
      /// <returns></returns>
      /// <exception cref="System.ArithmeticException"></exception>
      /// <exception cref="System.NotImplementedException"></exception>
      public static System.Numerics.BigInteger UlpDistance(TNumber left, TNumber right)
      {
        if (TNumber.IsNaN(left)) throw new System.ArgumentOutOfRangeException(nameof(left));
        if (TNumber.IsNaN(right)) throw new System.ArgumentOutOfRangeException(nameof(right));

        if (left == right)
          return System.Numerics.BigInteger.Zero;

        if (NumericTypeInfo<TNumber>.IsSystemDecimal)
          return decimal.UlpDistance(decimal.CreateChecked(left), decimal.CreateChecked(right));
        else if (NumericTypeInfo<TNumber>.IsIeeeBinary64)
          return BinaryFloatingPointIeee754.UlpDistance(double.CreateChecked(left), double.CreateChecked(right));
        else if (NumericTypeInfo<TNumber>.IsIeeeBinary32)
          return BinaryFloatingPointIeee754.UlpDistance(float.CreateChecked(left), float.CreateChecked(right));
        else if (NumericTypeInfo<TNumber>.IsSystemHalf)
          return BinaryFloatingPointIeee754.UlpDistance(System.Half.CreateChecked(left), System.Half.CreateChecked(right));
        else if (NumericTypeInfo<TNumber>.IsSystemNumericsDecimal128)
          return DecimalFloatingPointIeee754.UlpDistance(System.Numerics.Decimal128.CreateChecked(left), System.Numerics.Decimal128.CreateChecked(right));
        else if (NumericTypeInfo<TNumber>.IsSystemNumericsDecimal64)
          return DecimalFloatingPointIeee754.UlpDistance(System.Numerics.Decimal64.CreateChecked(left), System.Numerics.Decimal64.CreateChecked(right));
        else if (NumericTypeInfo<TNumber>.IsSystemNumericsDecimal32)
          return DecimalFloatingPointIeee754.UlpDistance(System.Numerics.Decimal32.CreateChecked(left), System.Numerics.Decimal32.CreateChecked(right));
        else if (NumericTypeInfo<TNumber>.ImplementsIBinaryInteger)
          return System.Numerics.BigInteger.Abs(System.Numerics.BigInteger.CreateChecked(left) - System.Numerics.BigInteger.CreateChecked(right));
        else
          throw new System.NotImplementedException(typeof(TNumber).Name);
      }

      #endregion

      //#region UlpIncrement

      ///// <summary>
      ///// <para>Increments a value by <paramref name="count"/> ULPs.</para>
      ///// </summary>
      ///// <remarks>
      ///// <i>ULP is the spacing between adjacent representable values at the specified value:</i>
      ///// <list type=">">
      ///// <item>For integral types, the ULP is always 1.</item>
      ///// <item>For <see cref="decimal"/>, the ULP depends on the value's scale.</item>
      ///// <item>For IEEE 754 binary floating-point types (e.g. <see langword="double"/>) the ULP corresponds to the traditional "Unit in the Last Place" definition.</item>
      ///// </list>
      ///// </remarks>
      ///// <param name="value"></param>
      ///// <param name="count"></param>
      ///// <returns></returns>
      ///// <exception cref="System.NotImplementedException"></exception>
      //public static TNumber UlpIncrement(TNumber value, long count)
      //{
      //  System.ArgumentOutOfRangeException.ThrowIfNegativeOrZero(count);

      //  if (NumericTypeInfo<TNumber>.IsSystemDecimal) // Increment by ulps * ULP(value).
      //    return TNumber.CreateChecked(DecimalExtensions.UlpOffset(decimal.CreateChecked(value), count));
      //  else if (NumericTypeInfo<TNumber>.IsIeeeBinary64)
      //    return TNumber.CreateChecked(BinaryFloatingPointIeee754.UlpOffset(double.CreateChecked(value), count));
      //  else if (NumericTypeInfo<TNumber>.IsIeeeBinary32)
      //    return TNumber.CreateChecked(BinaryFloatingPointIeee754.UlpOffset(float.CreateChecked(value), count));
      //  else if (NumericTypeInfo<TNumber>.IsSystemHalf)
      //    return TNumber.CreateChecked(BinaryFloatingPointIeee754.UlpOffset(System.Half.CreateChecked(value), count));
      //  else if (NumericTypeInfo<TNumber>.IsSystemNumericsDecimal128)
      //    return TNumber.CreateChecked(DecimalFloatingPointIeee754.UlpOffset(System.Numerics.Decimal128.CreateChecked(value), count));
      //  else if (NumericTypeInfo<TNumber>.IsSystemNumericsDecimal64)
      //    return TNumber.CreateChecked(DecimalFloatingPointIeee754.UlpOffset(System.Numerics.Decimal64.CreateChecked(value), count));
      //  else if (NumericTypeInfo<TNumber>.IsSystemNumericsDecimal32)
      //    return TNumber.CreateChecked(DecimalFloatingPointIeee754.UlpOffset(System.Numerics.Decimal32.CreateChecked(value), count));
      //  else if (NumericTypeInfo<TNumber>.ImplementsIBinaryInteger) // Is integer, increment by ulps.
      //    return value + TNumber.CreateChecked(count);
      //  else
      //    throw new System.NotImplementedException(typeof(TNumber).Name);
      //}

      //#endregion

      #region UlpOffset

      public static TNumber UlpOffset(TNumber value, long count)
      {
        if (NumericTypeInfo<TNumber>.IsSystemDecimal) // Increment by ulps * ULP(value).
          return TNumber.CreateChecked(DecimalExtensions.UlpOffset(decimal.CreateChecked(value), count));
        else if (NumericTypeInfo<TNumber>.IsIeeeBinary64)
          return TNumber.CreateChecked(BinaryFloatingPointIeee754.UlpOffset(double.CreateChecked(value), count));
        else if (NumericTypeInfo<TNumber>.IsIeeeBinary32)
          return TNumber.CreateChecked(BinaryFloatingPointIeee754.UlpOffset(float.CreateChecked(value), count));
        else if (NumericTypeInfo<TNumber>.IsSystemHalf)
          return TNumber.CreateChecked(BinaryFloatingPointIeee754.UlpOffset(System.Half.CreateChecked(value), count));
        else if (NumericTypeInfo<TNumber>.IsSystemNumericsDecimal128)
          return TNumber.CreateChecked(DecimalFloatingPointIeee754.UlpOffset(System.Numerics.Decimal128.CreateChecked(value), count));
        else if (NumericTypeInfo<TNumber>.IsSystemNumericsDecimal64)
          return TNumber.CreateChecked(DecimalFloatingPointIeee754.UlpOffset(System.Numerics.Decimal64.CreateChecked(value), count));
        else if (NumericTypeInfo<TNumber>.IsSystemNumericsDecimal32)
          return TNumber.CreateChecked(DecimalFloatingPointIeee754.UlpOffset(System.Numerics.Decimal32.CreateChecked(value), count));
        else if (NumericTypeInfo<TNumber>.ImplementsIBinaryInteger) // Is integer, increment by ulps.
          return checked(count >= 0 ? value + TNumber.CreateChecked(count) : value - TNumber.CreateChecked(count));
        else
          throw new System.NotImplementedException(typeof(TNumber).Name);
      }

      #endregion
    }
  }
}
