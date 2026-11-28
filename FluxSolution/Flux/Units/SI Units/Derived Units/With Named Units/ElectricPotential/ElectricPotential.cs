namespace Flux.Units
{
  /// <summary>
  /// <para>Voltage, unit of volt.</para>
  /// <para><see href="https://en.wikipedia.org/wiki/Electric_potential"/></para>
  /// </summary>
  public readonly record struct ElectricPotential
    : System.IComparable, System.IComparable<ElectricPotential>, System.IFormattable
    , ISiUnitValueQuantifiable<double, ElectricPotentialUnit>, IUnitValueConvertible<double, ElectricPotentialUnit>
  {
    private readonly double m_volt;

    public ElectricPotential(double value, ElectricPotentialUnit unit = ElectricPotentialUnit.Volt) => m_volt = ConvertFromUnit(unit, value);

    public ElectricPotential(MetricPrefix prefix, double volt) => m_volt = prefix.ConvertPrefix(volt, MetricPrefix.Unprefixed);


    #region Static methods

    /// <summary>Creates a new Voltage instance from the specified current and resistance.</summary>
    /// <param name="current"></param>
    /// <param name="resistance"></param>
    public static ElectricPotential From(ElectricCurrent current, ElectricalResistance resistance) => new(current.Value * resistance.Value);

    /// <summary>Creates a new Voltage instance from the specified power and current.</summary>
    /// <param name="power"></param>
    /// <param name="current"></param>
    public static ElectricPotential From(Power power, ElectricCurrent current) => new(power.Value / current.Value);

    #endregion Static methods

    #region Overloaded operators

    public static explicit operator ElectricPotential(double value) => new(value);
    public static implicit operator double(ElectricPotential value) => value.m_volt;

    public static bool operator <(ElectricPotential a, ElectricPotential b) => a.CompareTo(b) < 0;
    public static bool operator >(ElectricPotential a, ElectricPotential b) => a.CompareTo(b) > 0;
    public static bool operator <=(ElectricPotential a, ElectricPotential b) => a.CompareTo(b) <= 0;
    public static bool operator >=(ElectricPotential a, ElectricPotential b) => a.CompareTo(b) >= 0;

    public static ElectricPotential operator -(ElectricPotential v) => new(-v.m_volt);
    public static ElectricPotential operator *(ElectricPotential a, ElectricPotential b) => new(a.m_volt * b.m_volt);
    public static ElectricPotential operator /(ElectricPotential a, ElectricPotential b) => new(a.m_volt / b.m_volt);
    public static ElectricPotential operator %(ElectricPotential a, ElectricPotential b) => new(a.m_volt % b.m_volt);
    public static ElectricPotential operator +(ElectricPotential a, ElectricPotential b) => new(a.m_volt + b.m_volt);
    public static ElectricPotential operator -(ElectricPotential a, ElectricPotential b) => new(a.m_volt - b.m_volt);
    public static ElectricPotential operator *(ElectricPotential a, double b) => new(a.m_volt * b);
    public static ElectricPotential operator /(ElectricPotential a, double b) => new(a.m_volt / b);
    public static ElectricPotential operator %(ElectricPotential a, double b) => new(a.m_volt % b);
    public static ElectricPotential operator +(ElectricPotential a, double b) => new(a.m_volt + b);
    public static ElectricPotential operator -(ElectricPotential a, double b) => new(a.m_volt - b);

    #endregion Overloaded operators

    #region Implemented interfaces

    // IComparable
    public int CompareTo(object? other) => other is not null && other is ElectricPotential o ? CompareTo(o) : -1;

    // IComparable<>
    public int CompareTo(ElectricPotential other) => m_volt.CompareTo(other.m_volt);

    // IFormattable
    public string ToString(string? format, System.IFormatProvider? formatProvider) => ToSiUnitString(MetricPrefix.Unprefixed);

    #region ISiUnitValueQuantifiable<>

    public static string GetSiUnitSymbol(MetricPrefix prefix, bool preferUnicode)
      => prefix switch
      {
        MetricPrefix.Kilo => preferUnicode ? "\u33B8" : "k" + ElectricPotentialUnit.Volt.GetUnitSymbol(preferUnicode),

        _ => prefix.GetMetricPrefixSymbol(preferUnicode) + ElectricPotentialUnit.Volt.GetUnitSymbol(preferUnicode),
      };

    public double GetSiUnitValue(MetricPrefix prefix) => MetricPrefix.Unprefixed.ConvertPrefix(m_volt, prefix);

    public string ToSiUnitString(MetricPrefix prefix, string? format = null, System.IFormatProvider? formatProvider = null)
      => GetSiUnitValue(prefix).ToSiFormattedString(format, formatProvider) + UnicodeSpacing.ThinSpace.ToSpacingString() + GetSiUnitSymbol(prefix, false);

    #endregion // ISiUnitValueQuantifiable<>

    #region IUnitValueQuantifiable<>

    public static double ConvertFromUnit(ElectricPotentialUnit unit, double value)
      => unit switch
      {
        ElectricPotentialUnit.Volt => value,

        _ => unit.GetUnitFactor() * value,
      };

    public static double ConvertToUnit(ElectricPotentialUnit unit, double value)
      => unit switch
      {
        ElectricPotentialUnit.Volt => value,

        _ => value / unit.GetUnitFactor(),
      };

    public static double ConvertUnit(double value, ElectricPotentialUnit from, ElectricPotentialUnit to) => ConvertToUnit(to, ConvertFromUnit(from, value));

    public static double GetUnitFactor(Units.ElectricPotentialUnit unit)
      => unit switch
      {
        Units.ElectricPotentialUnit.Volt => 1,

        _ => double.NaN
      };

    public static string GetUnitName(Units.ElectricPotentialUnit unit, bool preferPlural)
      => unit.ToString().ToPluralUnitName(preferPlural);

    public static string GetUnitSymbol(Units.ElectricPotentialUnit unit, bool preferUnicode = false)
      => unit switch
      {
        Units.ElectricPotentialUnit.Volt => "V",

        _ => string.Empty
      };

    public double GetUnitValue(ElectricPotentialUnit unit) => ConvertToUnit(unit, m_volt);

    public string ToUnitString(ElectricPotentialUnit unit = ElectricPotentialUnit.Volt, string? format = null, System.IFormatProvider? formatProvider = null, UnicodeSpacing spacing = UnicodeSpacing.Space, bool fullName = false)
    {
      var value = GetUnitValue(unit);

      return value.ToString(format, formatProvider)
        + spacing.ToSpacingString()
        + (fullName ? unit.GetUnitName(Number.IsConsideredPlural(value)) : unit.GetUnitSymbol(false));
    }

    #endregion // IUnitValueQuantifiable<>

    #region IValueQuantifiable<>

    /// <summary>
    ///  <para>The unit of the <see cref="ElectricPotential.Value"/> property is in <see cref="ElectricPotentialUnit.Volt"/>.</para>
    /// </summary>
    public double Value => m_volt;

    #endregion // IValueQuantifiable<>

    #endregion // Implemented interfaces

    public override string ToString() => ToString(null, null);
  }
}
