namespace Flux.Units
{
  /// <summary>
  /// <para>Temperature. SI unit of Kelvin. This is a base quantity.</para>
  /// <para><see href="https://en.wikipedia.org/wiki/Temperature"/></para>
  /// </summary>
  public readonly record struct Temperature
    : System.IComparable, System.IComparable<Temperature>
    , System.IFormattable
    , ISiUnitValueQuantifiable<double, TemperatureUnit>
    , IUnitValueConvertible<double, TemperatureUnit>
  {
    private static FrozenDictionary<(TemperatureUnit From, TemperatureUnit To), System.Func<double, double>> Converters
      = new Dictionary<(TemperatureUnit, TemperatureUnit), System.Func<double, double>>
      {
        [(TemperatureUnit.Celsius, TemperatureUnit.Fahrenheit)] = CelsiusToFahrenheit,
        [(TemperatureUnit.Celsius, TemperatureUnit.Kelvin)] = CelsiusToKelvin,
        [(TemperatureUnit.Celsius, TemperatureUnit.Rankine)] = CelsiusToRankine,

        [(TemperatureUnit.Fahrenheit, TemperatureUnit.Celsius)] = FahrenheitToCelsius,
        [(TemperatureUnit.Fahrenheit, TemperatureUnit.Kelvin)] = FahrenheitToKelvin,
        [(TemperatureUnit.Fahrenheit, TemperatureUnit.Rankine)] = FahrenheitToRankine,

        [(TemperatureUnit.Kelvin, TemperatureUnit.Celsius)] = KelvinToCelsius,
        [(TemperatureUnit.Kelvin, TemperatureUnit.Fahrenheit)] = KelvinToFahrenheit,
        [(TemperatureUnit.Kelvin, TemperatureUnit.Rankine)] = KelvinToRankine,

        [(TemperatureUnit.Rankine, TemperatureUnit.Celsius)] = RankineToCelsius,
        [(TemperatureUnit.Rankine, TemperatureUnit.Fahrenheit)] = RankineToFahrenheit,
        [(TemperatureUnit.Rankine, TemperatureUnit.Kelvin)] = RankineToKelvin,
      }
      .ToFrozenDictionary();

    public static readonly System.Collections.Frozen.FrozenDictionary<TemperatureUnit, string[]> Symbols
      = new Dictionary<TemperatureUnit, string[]>
      {
        [TemperatureUnit.Kelvin] = ["K", "\u212A"],
        [TemperatureUnit.Celsius] = ["\u00B0C", "\u2103"],
        [TemperatureUnit.Fahrenheit] = ["\u00B0F", "\u2109"],
        [TemperatureUnit.Rankine] = ["\u00B0Ra"],
      }
      .ToFrozenDictionary();

    /// <summary>
    /// <para>Absolute zero is 0 degree Kelvin, or -273.15 degree Celsius.</para>
    /// </summary>
    public static Temperature AbsoluteZero { get; } = new(0);

    public static Temperature BoilingPointOfWater { get; } = new(373.15);
    public static Temperature FreezingPointOfWater { get; } = new(273.15);

    private readonly double m_kelvin;

    public Temperature(double value, TemperatureUnit unit = TemperatureUnit.Kelvin) => m_kelvin = ConvertUnit(value, unit, TemperatureUnit.Kelvin);

    public Temperature(MetricPrefix prefix, double kelvin) => m_kelvin = prefix.ConvertPrefix(kelvin, MetricPrefix.Unprefixed);

    #region Static methods

    #region Conversion methods

    /// <summary>Convert the temperature specified in Celsius to Fahrenheit.</summary>
    public static double CelsiusToFahrenheit(double celsius) => celsius * 1.8 + 32;
    /// <summary>Convert the temperature specified in Celsius to Kelvin.</summary>
    public static double CelsiusToKelvin(double celsius) => celsius + 273.15;
    /// <summary>Convert the temperature specified in Celsius to Rankine.</summary>
    public static double CelsiusToRankine(double celsius) => (celsius + 273.15) * 1.8;
    /// <summary>Convert the temperature specified in Fahrenheit to Celsius.</summary>
    public static double FahrenheitToCelsius(double fahrenheit) => (fahrenheit - 32) / 1.8;
    /// <summary>Convert the temperature specified in Fahrenheit to Kelvin.</summary>
    public static double FahrenheitToKelvin(double fahrenheit) => (fahrenheit + 459.67) / 1.8;
    /// <summary>Convert the temperature specified in Fahrenheit to Rankine.</summary>
    public static double FahrenheitToRankine(double fahrenheit) => fahrenheit + 459.67;
    /// <summary>Convert the temperature specified in Kelvin to Celsius.</summary>
    public static double KelvinToCelsius(double kelvin) => kelvin - 273.15;
    /// <summary>Convert the temperature specified in Kelvin to Fahrenheit.</summary>
    public static double KelvinToFahrenheit(double kelvin) => kelvin * 1.8 - 459.67;
    /// <summary>Convert the temperature specified in Kelvin to Rankine.</summary>
    public static double KelvinToRankine(double kelvin) => kelvin * 1.8;
    /// <summary>Convert the temperature specified in Rankine to Celsius.</summary>
    public static double RankineToCelsius(double rankine) => (rankine - 491.67) / 1.8;
    /// <summary>Convert the temperature specified in Rankine to Kelvin.</summary>
    public static double RankineToKelvin(double rankine) => rankine / 1.8;
    /// <summary>Convert the temperature specified in Rankine to Fahrenheit.</summary>
    public static double RankineToFahrenheit(double rankine) => rankine - 491.67;

    #endregion // Conversion methods

    #endregion Static methods

    #region Overloaded operators

    public static explicit operator Temperature(double value) => new(value);
    public static implicit operator double(Temperature value) => value.m_kelvin;

    public static bool operator <(Temperature a, Temperature b) => a.CompareTo(b) < 0;
    public static bool operator >(Temperature a, Temperature b) => a.CompareTo(b) > 0;
    public static bool operator <=(Temperature a, Temperature b) => a.CompareTo(b) <= 0;
    public static bool operator >=(Temperature a, Temperature b) => a.CompareTo(b) >= 0;

    public static Temperature operator -(Temperature v) => new(-v.m_kelvin);
    public static Temperature operator *(Temperature a, Temperature b) => new(a.m_kelvin * b.m_kelvin);
    public static Temperature operator /(Temperature a, Temperature b) => new(a.m_kelvin / b.m_kelvin);
    public static Temperature operator %(Temperature a, Temperature b) => new(a.m_kelvin % b.m_kelvin);
    public static Temperature operator +(Temperature a, Temperature b) => new(a.m_kelvin + b.m_kelvin);
    public static Temperature operator -(Temperature a, Temperature b) => new(a.m_kelvin - b.m_kelvin);
    public static Temperature operator *(Temperature a, double b) => new(a.m_kelvin * b);
    public static Temperature operator /(Temperature a, double b) => new(a.m_kelvin / b);
    public static Temperature operator %(Temperature a, double b) => new(a.m_kelvin % b);
    public static Temperature operator +(Temperature a, double b) => new(a.m_kelvin + b);
    public static Temperature operator -(Temperature a, double b) => new(a.m_kelvin - b);

    #endregion Overloaded operators

    #region Implemented interfaces

    // IComparable
    public int CompareTo(object? other) => other is not null && other is Temperature o ? CompareTo(o) : -1;

    // IComparable<>
    public int CompareTo(Temperature other) => m_kelvin.CompareTo(other.m_kelvin);

    // IFormattable
    public string ToString(string? format, System.IFormatProvider? formatProvider) => ToSiUnitString(MetricPrefix.Unprefixed);

    #region ISiUnitValueQuantifiable<>

    public double GetSiUnitValue(MetricPrefix prefix) => MetricPrefix.Unprefixed.ConvertPrefix(m_kelvin, prefix);

    public string ToSiUnitString(MetricPrefix prefix, string? format = null, System.IFormatProvider? formatProvider = null)
      => GetSiUnitValue(prefix).ToSiFormattedString(format, formatProvider) + UnicodeSpacing.ThinSpace.ToSpacingString() + prefix.GetMetricPrefixSymbol() + GetUnitSymbol(TemperatureUnit.Kelvin);

    #endregion // ISiUnitValueQuantifiable<>

    #region IUnitValueQuantifiable<>

    public static double ConvertUnit(double value, TemperatureUnit from, TemperatureUnit to) => from == to ? value : Converters[(from, to)](value);

    public static string GetUnitName(TemperatureUnit unit, bool preferPlural)
      => unit.ToString().ToPluralUnitName(preferPlural);

    public static string GetUnitSymbol(TemperatureUnit unit, bool preferUnicode = false)
      => Symbols.TryGetValue(unit, out var symbols) ? (preferUnicode ? symbols.Last() : symbols.First()) : string.Empty;

    public double GetUnitValue(TemperatureUnit unit)
      => ConvertUnit(m_kelvin, TemperatureUnit.Kelvin, unit);

    public string ToUnitString(TemperatureUnit unit = TemperatureUnit.Kelvin, string? format = null, System.IFormatProvider? formatProvider = null, UnicodeSpacing spacing = UnicodeSpacing.Space, bool fullName = false)
    {
      var value = GetUnitValue(unit);

      return value.ToString(format, formatProvider)
        + spacing.ToSpacingString()
        + (fullName ? GetUnitName(unit, Number.IsConsideredPlural(value)) : GetUnitSymbol(unit, false));
    }

    #endregion // IUnitValueQuantifiable<>

    #region IValueQuantifiable<>

    /// <summary>
    /// <para>The unit of the <see cref="Temperature.Value"/> property is in <see cref="TemperatureUnit.Kelvin"/>.</para>
    /// </summary>
    public double Value => m_kelvin;

    #endregion // IValueQuantifiable<>

    #endregion // Implemented interfaces

    public override string ToString() => ToString(null, null);
  }
}
