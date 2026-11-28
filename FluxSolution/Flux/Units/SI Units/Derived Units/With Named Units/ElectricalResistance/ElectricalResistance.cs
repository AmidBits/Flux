namespace Flux.Units
{
  /// <summary>
  /// <para>Electric resistance, unit of Ohm.</para>
  /// <para><see href="https://en.wikipedia.org/wiki/Electrical_resistance_and_conductance"/></para>
  /// </summary>
  public readonly record struct ElectricalResistance
    : System.IComparable, System.IComparable<ElectricalResistance>, System.IFormattable
    , ISiUnitValueQuantifiable<double, ElectricalResistanceUnit>, IUnitValueConvertible<double, ElectricalResistanceUnit>
  {
    /// <summary>
    /// <para>The Von Klitzing constant, in (base) unit of ohm.</para>
    /// <para><see href="https://en.wikipedia.org/wiki/Quantum_Hall_effect"/></para>
    /// </summary>
    public const double VonKlitzingConstant = 25812.80745;

    private readonly double m_ohm;

    public ElectricalResistance(double value, ElectricalResistanceUnit unit = ElectricalResistanceUnit.Ohm) => m_ohm = ConvertFromUnit(unit, value);

    public ElectricalResistance(MetricPrefix prefix, double ohm) => m_ohm = prefix.ConvertPrefix(ohm, MetricPrefix.Unprefixed);

    public ElectricalConductance ToElectricalConductance() => new(1 / m_ohm);

    #region Static methods
    /// <summary>Creates a new ElectricResistance instance from the specified voltage and current.</summary>
    /// <param name="voltage"></param>
    /// <param name="current"></param>
    public static ElectricalResistance From(ElectricPotential voltage, ElectricCurrent current) => new(voltage.Value / current.Value);

    /// <summary>Converts resistor values as if in parallel configuration.</summary>
    public static ElectricalResistance FromParallelResistors(params double[] resistors)
    {
      var sum = 0.0;
      foreach (var resistor in resistors)
        sum += 1 / resistor;
      return new(1 / sum);
    }

    /// <summary>Converts resistor values as if in serial configuration.</summary>
    public static ElectricalResistance FromSerialResistors(params double[] resistors)
    {
      var sum = 0.0;
      foreach (var resistor in resistors)
        sum += resistor;
      return new(sum);
    }
    #endregion Static methods

    #region Overloaded operators

    public static explicit operator ElectricalResistance(double value) => new(value);
    public static implicit operator double(ElectricalResistance value) => value.m_ohm;

    public static bool operator <(ElectricalResistance a, ElectricalResistance b) => a.CompareTo(b) < 0;
    public static bool operator >(ElectricalResistance a, ElectricalResistance b) => a.CompareTo(b) > 0;
    public static bool operator <=(ElectricalResistance a, ElectricalResistance b) => a.CompareTo(b) <= 0;
    public static bool operator >=(ElectricalResistance a, ElectricalResistance b) => a.CompareTo(b) >= 0;

    public static ElectricalResistance operator -(ElectricalResistance v) => new(-v.m_ohm);
    public static ElectricalResistance operator *(ElectricalResistance a, ElectricalResistance b) => new(a.m_ohm * b.m_ohm);
    public static ElectricalResistance operator /(ElectricalResistance a, ElectricalResistance b) => new(a.m_ohm / b.m_ohm);
    public static ElectricalResistance operator %(ElectricalResistance a, ElectricalResistance b) => new(a.m_ohm % b.m_ohm);
    public static ElectricalResistance operator +(ElectricalResistance a, ElectricalResistance b) => new(a.m_ohm + b.m_ohm);
    public static ElectricalResistance operator -(ElectricalResistance a, ElectricalResistance b) => new(a.m_ohm - b.m_ohm);
    public static ElectricalResistance operator *(ElectricalResistance a, double b) => new(a.m_ohm * b);
    public static ElectricalResistance operator /(ElectricalResistance a, double b) => new(a.m_ohm / b);
    public static ElectricalResistance operator %(ElectricalResistance a, double b) => new(a.m_ohm % b);
    public static ElectricalResistance operator +(ElectricalResistance a, double b) => new(a.m_ohm + b);
    public static ElectricalResistance operator -(ElectricalResistance a, double b) => new(a.m_ohm - b);

    #endregion Overloaded operators

    #region Implemented interfaces

    // IComparable
    public int CompareTo(object? other) => other is not null && other is ElectricalResistance o ? CompareTo(o) : -1;

    // IComparable<>
    public int CompareTo(ElectricalResistance other) => m_ohm.CompareTo(other.m_ohm);

    // IFormattable
    public string ToString(string? format, System.IFormatProvider? formatProvider) => ToSiUnitString(MetricPrefix.Unprefixed);

    #region ISiUnitValueQuantifiable<>

    public static string GetSiUnitName(MetricPrefix prefix, bool preferPlural) => prefix.GetMetricPrefixName() + ElectricalResistanceUnit.Ohm.GetUnitName(preferPlural);

    public static string GetSiUnitSymbol(MetricPrefix prefix, bool preferUnicode) => prefix.GetMetricPrefixSymbol(preferUnicode) + ElectricalResistanceUnit.Ohm.GetUnitSymbol(preferUnicode);

    public double GetSiUnitValue(MetricPrefix prefix) => MetricPrefix.Unprefixed.ConvertPrefix(m_ohm, prefix);

    public string ToSiUnitString(MetricPrefix prefix, string? format = null, System.IFormatProvider? formatProvider = null)
      => GetSiUnitValue(prefix).ToSiFormattedString(format, formatProvider) + UnicodeSpacing.ThinSpace.ToSpacingString() + prefix.GetMetricPrefixSymbol() + ElectricalResistanceUnit.Ohm.GetUnitSymbol();

    #endregion // ISiUnitValueQuantifiable<>

    #region IUnitValueQuantifiable<>

    public static double ConvertFromUnit(ElectricalResistanceUnit unit, double value)
      => unit switch
      {
        ElectricalResistanceUnit.Ohm => value,

        _ => unit.GetUnitFactor() * value,
      };

    public static double ConvertToUnit(ElectricalResistanceUnit unit, double value)
      => unit switch
      {
        ElectricalResistanceUnit.Ohm => value,

        _ => value / unit.GetUnitFactor(),
      };

    public static double ConvertUnit(double value, ElectricalResistanceUnit from, ElectricalResistanceUnit to) => ConvertToUnit(to, ConvertFromUnit(from, value));

    public static double GetUnitFactor(Units.ElectricalResistanceUnit unit)
      => unit switch
      {
        Units.ElectricalResistanceUnit.Ohm => 1,

        _ => double.NaN
      };

    public static string GetUnitName(Units.ElectricalResistanceUnit unit, bool preferPlural)
      => unit.ToString().ToPluralUnitName(preferPlural);

    public static string GetUnitSymbol(Units.ElectricalResistanceUnit unit, bool preferUnicode = false)
      => unit switch
      {
        Units.ElectricalResistanceUnit.Ohm => preferUnicode ? "\u2126" : "ohm",

        _ => string.Empty
      };

    public double GetUnitValue(ElectricalResistanceUnit unit) => ConvertToUnit(unit, m_ohm);

    public string ToUnitString(ElectricalResistanceUnit unit = ElectricalResistanceUnit.Ohm, string? format = null, System.IFormatProvider? formatProvider = null, UnicodeSpacing spacing = UnicodeSpacing.Space, bool fullName = false)
    {
      var value = GetUnitValue(unit);

      return value.ToString(format, formatProvider)
        + spacing.ToSpacingString()
        + (fullName ? unit.GetUnitName(Number.IsConsideredPlural(value)) : unit.GetUnitSymbol(false));
    }

    #endregion // IUnitValueQuantifiable<>

    #region IValueQuantifiable<>

    /// <summary>
    /// <para>The unit of the <see cref="ElectricalResistance.Value"/> property is in <see cref="ElectricalResistanceUnit.Ohm"/>.</para>
    /// </summary>
    public double Value => m_ohm;

    #endregion // IValueQuantifiable<>

    #endregion // Implemented interfaces

    public override string ToString() => ToString(null, null);
  }
}
