namespace Flux.Units
{
  /// <summary>
  /// <para>Equivalent dose, unit of sievert.</para>
  /// <para><see href="https://en.wikipedia.org/wiki/Equivalent_dose"/></para>
  /// </summary>
  public readonly record struct EquivalentDose
    : System.IComparable, System.IComparable<EquivalentDose>, System.IFormattable
    , ISiUnitValueQuantifiable<double, EquivalentDoseUnit>, IUnitValueConvertible<double, EquivalentDoseUnit>
  {
    private readonly double m_sievert;

    public EquivalentDose(double value, EquivalentDoseUnit unit = EquivalentDoseUnit.Sievert) => m_sievert = ConvertFromUnit(unit, value);

    public EquivalentDose(MetricPrefix prefix, double sievert) => m_sievert = prefix.ConvertPrefix(sievert, MetricPrefix.Unprefixed);

    #region Overloaded operators

    public static explicit operator EquivalentDose(double value) => new(value);
    public static implicit operator double(EquivalentDose value) => value.m_sievert;

    public static bool operator <(EquivalentDose a, EquivalentDose b) => a.CompareTo(b) < 0;
    public static bool operator >(EquivalentDose a, EquivalentDose b) => a.CompareTo(b) > 0;
    public static bool operator <=(EquivalentDose a, EquivalentDose b) => a.CompareTo(b) <= 0;
    public static bool operator >=(EquivalentDose a, EquivalentDose b) => a.CompareTo(b) >= 0;

    public static EquivalentDose operator -(EquivalentDose v) => new(-v.m_sievert);
    public static EquivalentDose operator *(EquivalentDose a, EquivalentDose b) => new(a.m_sievert * b.m_sievert);
    public static EquivalentDose operator /(EquivalentDose a, EquivalentDose b) => new(a.m_sievert / b.m_sievert);
    public static EquivalentDose operator %(EquivalentDose a, EquivalentDose b) => new(a.m_sievert % b.m_sievert);
    public static EquivalentDose operator +(EquivalentDose a, EquivalentDose b) => new(a.m_sievert + b.m_sievert);
    public static EquivalentDose operator -(EquivalentDose a, EquivalentDose b) => new(a.m_sievert - b.m_sievert);
    public static EquivalentDose operator *(EquivalentDose a, double b) => new(a.m_sievert * b);
    public static EquivalentDose operator /(EquivalentDose a, double b) => new(a.m_sievert / b);
    public static EquivalentDose operator %(EquivalentDose a, double b) => new(a.m_sievert % b);
    public static EquivalentDose operator +(EquivalentDose a, double b) => new(a.m_sievert + b);
    public static EquivalentDose operator -(EquivalentDose a, double b) => new(a.m_sievert - b);

    #endregion Overloaded operators

    #region Implemented interfaces

    // IComparable
    public int CompareTo(object? other) => other is not null && other is EquivalentDose o ? CompareTo(o) : -1;

    // IComparable<>
    public int CompareTo(EquivalentDose other) => m_sievert.CompareTo(other.m_sievert);

    // IFormattable
    public string ToString(string? format, System.IFormatProvider? formatProvider) => ToSiUnitString(MetricPrefix.Unprefixed);

    #region ISiPrefixValueQuantifiable<>

    public double GetSiUnitValue(MetricPrefix prefix) => MetricPrefix.Unprefixed.ConvertPrefix(m_sievert, prefix);

    public string ToSiUnitString(MetricPrefix prefix, string? format = null, System.IFormatProvider? formatProvider = null)
      => GetSiUnitValue(prefix).ToSiFormattedString(format, formatProvider) + UnicodeSpacing.ThinSpace.ToSpacingString() + prefix.GetMetricPrefixSymbol() + EquivalentDoseUnit.Sievert.GetUnitSymbol();

    #endregion // ISiPrefixValueQuantifiable<>

    #region IUnitValueQuantifiable<>

    public static double ConvertFromUnit(EquivalentDoseUnit unit, double value)
      => unit switch
      {
        EquivalentDoseUnit.Sievert => value,

        _ => unit.GetUnitFactor() * value,
      };

    public static double ConvertToUnit(EquivalentDoseUnit unit, double value)
      => unit switch
      {
        EquivalentDoseUnit.Sievert => value,

        _ => value / unit.GetUnitFactor(),
      };

    public static double ConvertUnit(double value, EquivalentDoseUnit from, EquivalentDoseUnit to) => ConvertToUnit(to, ConvertFromUnit(from, value));

    public static double GetUnitFactor(Units.EquivalentDoseUnit unit)
      => unit switch
      {
        Units.EquivalentDoseUnit.Sievert => 1,

        _ => double.NaN
      };

    public static string GetUnitName(Units.EquivalentDoseUnit unit, bool preferPlural)
      => unit.ToString().ToPluralUnitName(preferPlural);

    public static string GetUnitSymbol(Units.EquivalentDoseUnit unit, bool preferUnicode = false)
      => unit switch
      {
        Units.EquivalentDoseUnit.Sievert => preferUnicode ? "\u33DC" : "Sv",

        _ => string.Empty
      };

    public double GetUnitValue(EquivalentDoseUnit unit) => ConvertToUnit(unit, m_sievert);

    public string ToUnitString(EquivalentDoseUnit unit = EquivalentDoseUnit.Sievert, string? format = null, System.IFormatProvider? formatProvider = null, UnicodeSpacing spacing = UnicodeSpacing.Space, bool fullName = false)
    {
      var value = GetUnitValue(unit);

      return value.ToString(format, formatProvider)
        + spacing.ToSpacingString()
        + (fullName ? unit.GetUnitName(Number.IsConsideredPlural(value)) : unit.GetUnitSymbol(false));
    }

    #endregion // IUnitValueQuantifiable<>

    #region IValueQuantifiable<>

    /// <summary>
    /// <para>The unit of the <see cref="EquivalentDose.Value"/> property is in <see cref="EquivalentDoseUnit.Sievert"/>.</para>
    /// </summary>
    public double Value => m_sievert;

    #endregion // IValueQuantifiable<>

    #endregion // Implemented interfaces

    public override string ToString() => ToString(null, null);
  }
}
