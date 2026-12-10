namespace Flux.Units
{
  /// <summary>
  /// <para>Current density, unit of ampere per square meter.</para>
  /// <para><see href="https://en.wikipedia.org/wiki/Current_density"/></para>
  /// </summary>
  public readonly record struct CurrentDensity
    : System.IComparable, System.IComparable<CurrentDensity>
    , System.IFormattable
    , ISiUnitValueQuantifiable<double, CurrentDensityUnit>
    , IValueQuantifiable<double>
  {
    private readonly double m_amperesPerMeterSquare;

    public CurrentDensity(double value, CurrentDensityUnit unit = CurrentDensityUnit.AmperePerSquareMeter) => m_amperesPerMeterSquare = ConvertFromUnit(unit, value);

    public CurrentDensity(MetricPrefix prefix, double amperePerSquareMeter) => m_amperesPerMeterSquare = prefix.ConvertPrefix(amperePerSquareMeter, MetricPrefix.Unprefixed);

    #region Overloaded operators

    public static bool operator <(CurrentDensity a, CurrentDensity b) => a.CompareTo(b) < 0;
    public static bool operator >(CurrentDensity a, CurrentDensity b) => a.CompareTo(b) > 0;
    public static bool operator <=(CurrentDensity a, CurrentDensity b) => a.CompareTo(b) <= 0;
    public static bool operator >=(CurrentDensity a, CurrentDensity b) => a.CompareTo(b) >= 0;

    public static CurrentDensity operator -(CurrentDensity v) => new(-v.m_amperesPerMeterSquare);
    public static CurrentDensity operator *(CurrentDensity a, CurrentDensity b) => new(a.m_amperesPerMeterSquare * b.m_amperesPerMeterSquare);
    public static CurrentDensity operator /(CurrentDensity a, CurrentDensity b) => new(a.m_amperesPerMeterSquare / b.m_amperesPerMeterSquare);
    public static CurrentDensity operator %(CurrentDensity a, CurrentDensity b) => new(a.m_amperesPerMeterSquare % b.m_amperesPerMeterSquare);
    public static CurrentDensity operator +(CurrentDensity a, CurrentDensity b) => new(a.m_amperesPerMeterSquare + b.m_amperesPerMeterSquare);
    public static CurrentDensity operator -(CurrentDensity a, CurrentDensity b) => new(a.m_amperesPerMeterSquare - b.m_amperesPerMeterSquare);
    public static CurrentDensity operator *(CurrentDensity a, double b) => new(a.m_amperesPerMeterSquare * b);
    public static CurrentDensity operator /(CurrentDensity a, double b) => new(a.m_amperesPerMeterSquare / b);
    public static CurrentDensity operator %(CurrentDensity a, double b) => new(a.m_amperesPerMeterSquare % b);
    public static CurrentDensity operator +(CurrentDensity a, double b) => new(a.m_amperesPerMeterSquare + b);
    public static CurrentDensity operator -(CurrentDensity a, double b) => new(a.m_amperesPerMeterSquare - b);

    #endregion Overloaded operators

    #region Implemented interfaces

    // IComparable
    public int CompareTo(object? other) => other is not null && other is CurrentDensity o ? CompareTo(o) : -1;

    // IComparable<>
    public int CompareTo(CurrentDensity other) => m_amperesPerMeterSquare.CompareTo(other.m_amperesPerMeterSquare);

    // IFormattable
    public string ToString(string? format, System.IFormatProvider? formatProvider) => ToUnitString(CurrentDensityUnit.AmperePerSquareMeter, format, formatProvider);

    #region ISiUnitValueQuantifiable<>

    public double GetSiUnitValue(MetricPrefix prefix) => MetricPrefix.Unprefixed.ConvertPrefix(m_amperesPerMeterSquare, prefix);

    public string ToSiUnitString(MetricPrefix prefix, string? format = null, System.IFormatProvider? formatProvider = null)
      => GetSiUnitValue(prefix).ToSiFormattedString(format, formatProvider) + UnicodeSpacing.Space.ToSpacingString() + prefix.GetMetricPrefixSymbol() + CurrentDensityUnit.AmperePerSquareMeter.GetUnitSymbol();

    #endregion // ISiUnitValueQuantifiable<>

    #region IUnitValueQuantifiable<>

    public static double ConvertFromUnit(CurrentDensityUnit unit, double value)
      => unit switch
      {
        CurrentDensityUnit.AmperePerSquareMeter => value,

        _ => unit.GetUnitFactor() * value,
      };

    public static double ConvertToUnit(CurrentDensityUnit unit, double value)
      => unit switch
      {
        CurrentDensityUnit.AmperePerSquareMeter => value,

        _ => value / unit.GetUnitFactor(),
      };

    public static double ConvertUnit(double value, CurrentDensityUnit from, CurrentDensityUnit to) => ConvertToUnit(to, ConvertFromUnit(from, value));

    //public static string GetUnitName(Units.CurrentDensityUnit unit, bool preferPlural)
    //  => unit.ToString().ToPluralUnitName(preferPlural);

    //public static string GetUnitSymbol(Units.CurrentDensityUnit unit, bool preferUnicode = false)
    //  => unit switch
    //  {
    //    Units.CurrentDensityUnit.AmperePerSquareMeter => "A/m²",

    //    _ => string.Empty,
    //  };

    public double GetUnitValue(CurrentDensityUnit unit) => ConvertToUnit(unit, m_amperesPerMeterSquare);

    public string ToUnitString(CurrentDensityUnit unit = CurrentDensityUnit.AmperePerSquareMeter, string? format = null, System.IFormatProvider? formatProvider = null, UnicodeSpacing spacing = UnicodeSpacing.Space, bool fullName = false)
    {
      var value = GetUnitValue(unit);

      return value.ToString(format, formatProvider) + spacing.ToSpacingString() + (fullName ? unit.GetUnitName(Number.IsConsideredPlural(value)) : unit.GetUnitSymbol(false));
    }

    #endregion // IUnitValueQuantifiable<>

    #region IValueQuantifiable<>

    /// <summary>
    /// <para>The unit of the <see cref="CurrentDensity.Value"/> property is in <see cref="CurrentDensityUnit.AmperePerSquareMeter"/>.</para>
    /// </summary>
    public double Value => m_amperesPerMeterSquare;

    #endregion // IValueQuantifiable<>

    #endregion // Implemented interfaces

    public override string ToString() => ToString(null, null);
  }
}
