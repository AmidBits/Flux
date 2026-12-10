namespace Flux.Units
{
  /// <summary>
  /// <para>Luminous intensity. SI unit of candela. This is a base quantity.</para>
  /// <para><see href="https://en.wikipedia.org/wiki/Luminous_intensity"/></para>
  /// </summary>
  public readonly record struct LuminousIntensity
    : System.IComparable, System.IComparable<LuminousIntensity>
    , System.IFormattable
    , ISiUnitValueQuantifiable<double, LuminousIntensityUnit>
  {
    private static readonly System.Collections.Frozen.FrozenDictionary<LuminousIntensityUnit, double> Factors
      = new Dictionary<LuminousIntensityUnit, double>
      {
        [LuminousIntensityUnit.Candela] = 1,
      }
      .ToFrozenDictionary();

    public static readonly System.Collections.Frozen.FrozenDictionary<LuminousIntensityUnit, string[]> Symbols
      = new Dictionary<LuminousIntensityUnit, string[]>
      {
        [LuminousIntensityUnit.Candela] = ["cd", "\u33C5"],
      }
      .ToFrozenDictionary();

    private readonly double m_candela;

    public LuminousIntensity(double value, LuminousIntensityUnit unit = LuminousIntensityUnit.Candela) => m_candela = value;

    /// <summary>
    /// <para>Creates a new instance from the specified <see cref="MetricPrefix"/> (metric multiple) of <see cref="AmountOfSubstanceUnit.Mole"/>, e.g. <see cref="MetricPrefix.Mega"/> for megacandelas.</para>
    /// </summary>
    /// <param name="candela"></param>
    /// <param name="prefix"></param>
    public LuminousIntensity(MetricPrefix prefix, double candela) => m_candela = prefix.ConvertPrefix(candela, MetricPrefix.Unprefixed);

    #region Static methods
    #endregion // Static methods

    #region Overloaded operators

    public static explicit operator LuminousIntensity(double value) => new(value);
    public static implicit operator double(LuminousIntensity value) => value.m_candela;

    public static bool operator <(LuminousIntensity a, LuminousIntensity b) => a.CompareTo(b) < 0;
    public static bool operator >(LuminousIntensity a, LuminousIntensity b) => a.CompareTo(b) > 0;
    public static bool operator <=(LuminousIntensity a, LuminousIntensity b) => a.CompareTo(b) <= 0;
    public static bool operator >=(LuminousIntensity a, LuminousIntensity b) => a.CompareTo(b) >= 0;

    public static LuminousIntensity operator -(LuminousIntensity v) => new(-v.m_candela);
    public static LuminousIntensity operator *(LuminousIntensity a, LuminousIntensity b) => new(a.m_candela * b.m_candela);
    public static LuminousIntensity operator /(LuminousIntensity a, LuminousIntensity b) => new(a.m_candela / b.m_candela);
    public static LuminousIntensity operator %(LuminousIntensity a, LuminousIntensity b) => new(a.m_candela % b.m_candela);
    public static LuminousIntensity operator +(LuminousIntensity a, LuminousIntensity b) => new(a.m_candela + b.m_candela);
    public static LuminousIntensity operator -(LuminousIntensity a, LuminousIntensity b) => new(a.m_candela - b.m_candela);
    public static LuminousIntensity operator *(LuminousIntensity a, double b) => new(a.m_candela * b);
    public static LuminousIntensity operator /(LuminousIntensity a, double b) => new(a.m_candela / b);
    public static LuminousIntensity operator %(LuminousIntensity a, double b) => new(a.m_candela % b);
    public static LuminousIntensity operator +(LuminousIntensity a, double b) => new(a.m_candela + b);
    public static LuminousIntensity operator -(LuminousIntensity a, double b) => new(a.m_candela - b);

    #endregion Overloaded operators

    #region Implemented interfaces

    // IComparable
    public int CompareTo(object? other) => other is not null && other is LuminousIntensity o ? CompareTo(o) : -1;

    // IComparable<>
    public int CompareTo(LuminousIntensity other) => m_candela.CompareTo(other.m_candela);

    // IFormattable
    public string ToString(string? format, System.IFormatProvider? formatProvider)
    {
      var symbol = Symbols.FindAnyInSymbols(format);

      var unit = symbol.Index >= 0 ? Symbols.Keys[symbol.Index] : LuminousIntensityUnit.Candela;

      var preferUnicode = format?.Contains("U+", StringComparison.InvariantCultureIgnoreCase) ?? false;

      return $"{m_candela} {GetUnitSymbol(unit, preferUnicode)}";
    }

    #region ISiUnitValueQuantifiable<>

    public double GetSiUnitValue(MetricPrefix prefix) => MetricPrefix.Unprefixed.ConvertPrefix(m_candela, prefix);

    public string ToSiUnitString(MetricPrefix prefix, string? format = null, System.IFormatProvider? formatProvider = null)
      => GetSiUnitValue(prefix).ToSiFormattedString(format, formatProvider) + UnicodeSpacing.ThinSpace.ToSpacingString() + prefix.GetMetricPrefixSymbol() + GetUnitSymbol(LuminousIntensityUnit.Candela);

    #endregion // ISiUnitValueQuantifiable<>

    #region IUnitValueQuantifiable<>

    public static string GetUnitName(LuminousIntensityUnit unit, bool preferPlural)
    {
      var sb = new System.Text.StringBuilder(unit.ToString());
      if (preferPlural)
        sb.Append('s');
      return sb.ToString();
    }

    public static string GetUnitSymbol(LuminousIntensityUnit unit, bool preferUnicode = false)
      => Symbols.TryGetValue(unit, out var symbols) ? (preferUnicode ? symbols.Last() : symbols.First()) : string.Empty;

    public double GetUnitValue(LuminousIntensityUnit unit) => m_candela * Factors[unit];

    public string ToUnitString(LuminousIntensityUnit unit = LuminousIntensityUnit.Candela, string? format = null, System.IFormatProvider? formatProvider = null, UnicodeSpacing spacing = UnicodeSpacing.Space, bool fullName = false)
      => $"{m_candela} {GetUnitSymbol(unit, false)}";

    #endregion // IUnitValueQuantifiable<>

    #region IValueQuantifiable<>

    /// <summary>
    /// <para>The unit of the <see cref="LuminousIntensity.Value"/> property is in <see cref="LuminousIntensityUnit.Candela"/>.</para>
    /// </summary>
    public double Value => m_candela;

    #endregion // IValueQuantifiable<>

    #endregion // Implemented interfaces

    public override string ToString() => ToString(null, null);
  }
}
