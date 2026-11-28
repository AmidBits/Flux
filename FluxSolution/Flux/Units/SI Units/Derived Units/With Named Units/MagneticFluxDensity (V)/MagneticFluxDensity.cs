namespace Flux.Units
{
  /// <summary>
  /// <para>Magnetic flux density (B), unit of tesla.</para>
  /// <para><see href="https://en.wikipedia.org/wiki/Magnetic_flux_density"/></para>
  /// </summary>
  public readonly record struct MagneticFluxDensity
    : System.IComparable, System.IComparable<MagneticFluxDensity>, System.IFormattable
    , ISiUnitValueQuantifiable<double, MagneticFluxDensityUnit>, IUnitValueConvertible<double, MagneticFluxDensityUnit>
  {
    private readonly double m_tesla;

    public MagneticFluxDensity(double value, MagneticFluxDensityUnit unit = MagneticFluxDensityUnit.Tesla) => m_tesla = ConvertFromUnit(unit, value);

    public MagneticFluxDensity(MetricPrefix prefix, double tesla) => m_tesla = prefix.ConvertPrefix(tesla, MetricPrefix.Unprefixed);

    /// <summary>
    /// <para>Creates a new magnetic flux density from the length (magnitude) of <paramref name="vector"/> and <paramref name="unit"/>.</para>
    /// </summary>
    /// <param name="vector"></param>
    /// <param name="unit"></param>
    public MagneticFluxDensity(System.Numerics.Vector2 vector, MagneticFluxDensityUnit unit = MagneticFluxDensityUnit.Tesla) : this(vector.Length(), unit) { }

    /// <summary>
    /// <para>Creates a new magnetic flux density from the length (magnitude) of <paramref name="vector"/> and <paramref name="unit"/>.</para>
    /// </summary>
    /// <param name="vector"></param>
    /// <param name="unit"></param>
    public MagneticFluxDensity(System.Numerics.Vector3 vector, MagneticFluxDensityUnit unit = MagneticFluxDensityUnit.Tesla) : this(vector.Length(), unit) { }

    #region Overloaded operators

    public static explicit operator MagneticFluxDensity(double value) => new(value);
    public static implicit operator double(MagneticFluxDensity value) => value.m_tesla;

    public static bool operator <(MagneticFluxDensity a, MagneticFluxDensity b) => a.CompareTo(b) < 0;
    public static bool operator >(MagneticFluxDensity a, MagneticFluxDensity b) => a.CompareTo(b) > 0;
    public static bool operator <=(MagneticFluxDensity a, MagneticFluxDensity b) => a.CompareTo(b) <= 0;
    public static bool operator >=(MagneticFluxDensity a, MagneticFluxDensity b) => a.CompareTo(b) >= 0;

    public static MagneticFluxDensity operator -(MagneticFluxDensity v) => new(-v.m_tesla);
    public static MagneticFluxDensity operator *(MagneticFluxDensity a, MagneticFluxDensity b) => new(a.m_tesla * b.m_tesla);
    public static MagneticFluxDensity operator /(MagneticFluxDensity a, MagneticFluxDensity b) => new(a.m_tesla / b.m_tesla);
    public static MagneticFluxDensity operator %(MagneticFluxDensity a, MagneticFluxDensity b) => new(a.m_tesla % b.m_tesla);
    public static MagneticFluxDensity operator +(MagneticFluxDensity a, MagneticFluxDensity b) => new(a.m_tesla + b.m_tesla);
    public static MagneticFluxDensity operator -(MagneticFluxDensity a, MagneticFluxDensity b) => new(a.m_tesla - b.m_tesla);
    public static MagneticFluxDensity operator *(MagneticFluxDensity a, double b) => new(a.m_tesla * b);
    public static MagneticFluxDensity operator /(MagneticFluxDensity a, double b) => new(a.m_tesla / b);
    public static MagneticFluxDensity operator %(MagneticFluxDensity a, double b) => new(a.m_tesla % b);
    public static MagneticFluxDensity operator +(MagneticFluxDensity a, double b) => new(a.m_tesla + b);
    public static MagneticFluxDensity operator -(MagneticFluxDensity a, double b) => new(a.m_tesla - b);

    #endregion Overloaded operators

    #region Implemented interfaces

    // IComparable
    public int CompareTo(object? other) => other is not null && other is MagneticFluxDensity o ? CompareTo(o) : -1;

    // IComparable<>
    public int CompareTo(MagneticFluxDensity other) => m_tesla.CompareTo(other.m_tesla);

    // IFormattable
    public string ToString(string? format, System.IFormatProvider? formatProvider) => ToSiUnitString(MetricPrefix.Unprefixed);

    #region ISiPrefixValueQuantifiable<>

    public double GetSiUnitValue(MetricPrefix prefix) => MetricPrefix.Unprefixed.ConvertPrefix(m_tesla, prefix);

    public string ToSiUnitString(MetricPrefix prefix, string? format = null, System.IFormatProvider? formatProvider = null)
      => GetSiUnitValue(prefix).ToSiFormattedString(format, formatProvider) + UnicodeSpacing.ThinSpace.ToSpacingString() + prefix.GetMetricPrefixSymbol() + MagneticFluxDensityUnit.Tesla.GetUnitSymbol();

    #endregion // ISiPrefixValueQuantifiable<>

    #region IUnitValueQuantifiable<>

    public static double ConvertFromUnit(MagneticFluxDensityUnit unit, double value)
      => unit switch
      {
        MagneticFluxDensityUnit.Tesla => value,

        _ => unit.GetUnitFactor() * value,
      };

    public static double ConvertToUnit(MagneticFluxDensityUnit unit, double value)
      => unit switch
      {
        MagneticFluxDensityUnit.Tesla => value,

        _ => value / unit.GetUnitFactor(),
      };

    public static double ConvertUnit(double value, MagneticFluxDensityUnit from, MagneticFluxDensityUnit to) => ConvertToUnit(to, ConvertFromUnit(from, value));

    public static double GetUnitFactor(Units.MagneticFluxDensityUnit unit)
      => unit switch
      {
        Units.MagneticFluxDensityUnit.Tesla => 1,

        _ => double.NaN
      };

    public static string GetUnitName(Units.MagneticFluxDensityUnit unit, bool preferPlural)
      => unit.ToString().ToPluralUnitName(preferPlural);

    public static string GetUnitSymbol(Units.MagneticFluxDensityUnit unit, bool preferUnicode = false)
      => unit switch
      {
        Units.MagneticFluxDensityUnit.Tesla => "T",

        _ => string.Empty
      };

    public double GetUnitValue(MagneticFluxDensityUnit unit) => ConvertToUnit(unit, m_tesla);

    public string ToUnitString(MagneticFluxDensityUnit unit = MagneticFluxDensityUnit.Tesla, string? format = null, System.IFormatProvider? formatProvider = null, UnicodeSpacing spacing = UnicodeSpacing.Space, bool fullName = false)
    {
      var value = GetUnitValue(unit);

      return value.ToString(format, formatProvider)
        + spacing.ToSpacingString()
        + (fullName ? unit.GetUnitName(false) : unit.GetUnitSymbol(false));
    }

    #endregion // IUnitValueQuantifiable<>

    #region IValueQuantifiable<>

    /// <summary>
    /// <para>The unit of the <see cref="MagneticFluxDensity.Value"/> property is in <see cref="MagneticFluxDensityUnit.Tesla"/>.</para>
    /// </summary>
    public double Value => m_tesla;

    #endregion // IValueQuantifiable<>

    #endregion Implemented interfaces

    public override string ToString() => ToString(null, null);
  }
}
