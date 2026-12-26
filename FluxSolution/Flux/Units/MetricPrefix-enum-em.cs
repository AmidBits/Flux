namespace Flux
{
  public static partial class UnitsExtensions
  {
    extension(Units.MetricPrefix source)
    {
      public double ComputeConversionFactor(Units.MetricPrefix target)
        => double.Pow(10, (double)source) / double.Pow(10, (double)target);

      /// <summary>
      /// <para></para>
      /// </summary>
      /// <param name="source"></param>
      /// <param name="target"></param>
      /// <param name="dimensions"></param>
      /// <returns></returns>
      public double ComputeConversionFactor(Units.MetricPrefix target, int dimensions = 1)
      {
        System.ArgumentOutOfRangeException.ThrowIfNegativeOrZero(dimensions);

        var multiplier = double.Pow(10, (int)source - (int)target); // Must use double, not BigInteger, because the exponent can be negative.

        if (dimensions > 1)
          multiplier = double.Pow(multiplier, dimensions);

        return multiplier;
      }

      /// <summary>
      /// <para>Convert <paramref name="value"/> from <paramref name="source"/> prefix to <paramref name="target"/> prefix with a choice of <paramref name="dimensions"/> (1 is default, 2 for squares and 3 for cubes).</para>
      /// </summary>
      /// <param name="source"></param>
      /// <param name="value"></param>
      /// <param name="target"></param>
      /// <param name="dimensions"></param>
      /// <returns></returns>
      public T ConvertValue<T>(T value, Units.MetricPrefix target, int dimensions = 1)
        where T : System.Numerics.INumber<T>
        => value * T.CreateChecked(ComputeConversionFactor(source, target, dimensions));

      public System.Runtime.Intrinsics.Vector256<double> ConvertVector(System.Runtime.Intrinsics.Vector256<double> vector, Units.MetricPrefix target, int dimensions = 1)
        => vector * double.CreateChecked(ComputeConversionFactor(source, target, dimensions));

      //public  T ConvertTo<T>(T value, Units.MetricPrefix target)
      //  where T : System.Numerics.INumber<T>, System.Numerics.IPowerFunctions<T>
      //  => value * T.Pow(T.CreateChecked(10), T.CreateChecked((int)source) - T.CreateChecked((int)target));

      /// <summary>
      /// <para>Gets the name of a <see cref="Units.MetricPrefix"/> by means of the [enum-constant].ToString() method.</para>
      /// </summary>
      /// <remarks>The <see cref="Units.MetricPrefix.Unprefixed"/> is an exception and returns <see cref="string.Empty"/>.</remarks>
      /// <param name="source"></param>
      /// <returns></returns>
      public string GetMetricPrefixName()
        => source != Units.MetricPrefix.Unprefixed ? source.ToString() : string.Empty;

      /// <summary>
      /// <para>Gets the standardized symbol of a <see cref="Units.MetricPrefix"/>.</para>
      /// </summary>
      /// <param name="source"></param>
      /// <param name="preferUnicode">When true, use Unicode codepoints when available, otherwise regular letters are used.</param>
      /// <returns></returns>
      public string GetMetricPrefixSymbol(bool preferUnicode = false)
        => source switch
        {
          Units.MetricPrefix.Unprefixed => string.Empty,
          Units.MetricPrefix.Quetta => "Q",
          Units.MetricPrefix.Ronna => "R",
          Units.MetricPrefix.Yotta => "Y",
          Units.MetricPrefix.Zetta => "Z",
          Units.MetricPrefix.Exa => "E",
          Units.MetricPrefix.Peta => "P",
          Units.MetricPrefix.Tera => "T",
          Units.MetricPrefix.Giga => "G",
          Units.MetricPrefix.Mega => "M",
          Units.MetricPrefix.Kilo => "k",
          Units.MetricPrefix.Hecto => "h",
          Units.MetricPrefix.Deca => preferUnicode ? "\u3372" : "da",
          Units.MetricPrefix.Deci => "d",
          Units.MetricPrefix.Centi => "c",
          Units.MetricPrefix.Milli => "m",
          Units.MetricPrefix.Micro => preferUnicode ? "\u03BC" : "µ",
          Units.MetricPrefix.Nano => "n",
          Units.MetricPrefix.Pico => "p",
          Units.MetricPrefix.Femto => "f",
          Units.MetricPrefix.Atto => "a",
          Units.MetricPrefix.Zepto => "z",
          Units.MetricPrefix.Yocto => "y",
          Units.MetricPrefix.Ronto => "r",
          Units.MetricPrefix.Quecto => "q",
          _ => string.Empty,
        };

      /// <summary>
      /// <para>Gets the numerical value of a <see cref="Units.MetricPrefix"/>.</para>
      /// </summary>
      /// <param name="source"></param>
      /// <returns></returns>
      public System.Numerics.BigInteger GetMetricPrefixValue()
        => BinaryInteger.Pow10((int)source);

      /// <summary>
      /// <para>Find the infimum (the largest that is less than) and supremum (the smallest that is greater than) prefixes with adjusted value of the specified <paramref name="source"/> prefix and <paramref name="value"/>.</para>
      /// </summary>
      /// <param name="source"></param>
      /// <param name="value"></param>
      /// <returns></returns>
      public (T OriginalValue, Units.MetricPrefix OriginalPrefix, T InfimumValue, Units.MetricPrefix InfimumPrefix, T SupremumValue, Units.MetricPrefix SupremumPrefix, T UnprefixedValue) InfimumSupremum<T>(T value, bool strict)
        where T : System.Numerics.INumber<T>, System.Numerics.IPowerFunctions<T>
      {
        var (infimumItem, _, _, supremumItem, _, _) = System.Enum.InfimumSupremum(source, strict);

        var iValue = source.ConvertValue(value, infimumItem);
        var sValue = source.ConvertValue(value, supremumItem);

        var unprefixedValue = ConvertValue(source, value, Units.MetricPrefix.Unprefixed);

        return (value, source, iValue, infimumItem, sValue, supremumItem, unprefixedValue);
      }

      /// <summary>
      /// <para>Gets a short-scale string if available, otherwise <see cref="string.Empty"/>.</para>
      /// </summary>
      /// <param name="source"></param>
      /// <returns></returns>
      public string ToShortScaleWord()
        => NumeralComposition.GetNumeral(source.GetMetricPrefixValue(), NumeralComposition.NumeralScale.ShortScale);

      /// <summary>
      /// <para>Gets a long-scale string if available, otherwise <see cref="string.Empty"/>.</para>
      /// </summary>
      /// <param name="source"></param>
      /// <returns></returns>
      public string ToLongScaleWord()
        => NumeralComposition.GetNumeral(source.GetMetricPrefixValue(), NumeralComposition.NumeralScale.LongScale);
    }
  }
}
