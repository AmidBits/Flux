namespace Flux.Units
{
  /// <summary>Action. Unit of Joule second.</summary>
  /// <see href="https://en.wikipedia.org/wiki/Action_(physics)"/>
  public readonly record struct Action
    : System.IComparable, System.IComparable<Action>, System.IFormattable
    , ISiUnitValueQuantifiable<double, ActionUnit>, IValueQuantifiable<double>
  {
    /// <summary>
    /// <para>The Planck constant, or Planck's constant, denoted by <c>h</c>, is a fundamental physical constant representing the quantum of action. A photon's energy equals its frequency multiplied by the Planck constant, and the wavelength of a matter wave equals the Planck constant divided by the associated particle's momentum.</para>
    /// <para>This is one of the fundamental physical constants of physics.</para>
    /// <para><see href="https://en.wikipedia.org/wiki/Planck_constant"/></para>
    /// </summary>
    public const double PlanckConstant = 6.62607015e-34; // HBar * double.Tau

    /// <summary>
    /// <para>The reduced Planck constant, denoted by <c>ℏ</c>, is equal to the <see cref="PlanckConstant"/> divided by <see cref="double.Tau"/>. It is the form of the constant most commonly encountered in quantum mechanics, particularly in equations involving angular frequency, angular momentum, and phase.</para>
    /// </summary>
    public const double ReducedPlanckConstant = 1.054571817e-34; // PlanckConstant / double.Tau

    private readonly double m_jouleSecond;

    public Action(double value) => m_jouleSecond = value;

    public Action(MetricPrefix prefix, double jouleSecond) => m_jouleSecond = prefix.ConvertPrefix(jouleSecond, MetricPrefix.Unprefixed);

    #region Overloaded operators

    public static bool operator <(Action a, Action b) => a.CompareTo(b) < 0;
    public static bool operator >(Action a, Action b) => a.CompareTo(b) > 0;
    public static bool operator <=(Action a, Action b) => a.CompareTo(b) <= 0;
    public static bool operator >=(Action a, Action b) => a.CompareTo(b) >= 0;

    public static Action operator -(Action v) => new(-v.m_jouleSecond);
    public static Action operator *(Action a, Action b) => new(a.m_jouleSecond * b.m_jouleSecond);
    public static Action operator /(Action a, Action b) => new(a.m_jouleSecond / b.m_jouleSecond);
    public static Action operator %(Action a, Action b) => new(a.m_jouleSecond % b.m_jouleSecond);
    public static Action operator +(Action a, Action b) => new(a.m_jouleSecond + b.m_jouleSecond);
    public static Action operator -(Action a, Action b) => new(a.m_jouleSecond - b.m_jouleSecond);
    public static Action operator *(Action a, double b) => new(a.m_jouleSecond * b);
    public static Action operator /(Action a, double b) => new(a.m_jouleSecond / b);
    public static Action operator %(Action a, double b) => new(a.m_jouleSecond % b);
    public static Action operator +(Action a, double b) => new(a.m_jouleSecond + b);
    public static Action operator -(Action a, double b) => new(a.m_jouleSecond - b);

    #endregion Overloaded operators

    #region Implemented interfaces

    // IComparable
    public int CompareTo(object? other) => other is not null && other is Action o ? CompareTo(o) : -1;

    // IComparable<>
    public int CompareTo(Action other) => m_jouleSecond.CompareTo(other.m_jouleSecond);

    // IFormattable
    public string ToString(string? format, System.IFormatProvider? formatProvider) => ToUnitString(ActionUnit.JouleSecond, format, formatProvider);

    #region ISiUnitValueQuantifiable<>

    public double GetSiUnitValue(MetricPrefix prefix) => MetricPrefix.Unprefixed.ConvertPrefix(m_jouleSecond, prefix);

    public string ToSiUnitString(MetricPrefix prefix, string? format = null, System.IFormatProvider? formatProvider = null)
      => GetSiUnitValue(prefix).ToSiFormattedString(format, formatProvider) + UnicodeSpacing.Space.ToSpacingString() + prefix.GetMetricPrefixSymbol() + "J s";

    #endregion // ISiUnitValueQuantifiable<>

    #region IUnitValueQuantifiable<>

    public string ToUnitString(ActionUnit unit = ActionUnit.JouleSecond, string? format = null, System.IFormatProvider? formatProvider = null, UnicodeSpacing spacing = UnicodeSpacing.Space, bool fullName = false)
    {
      var value = m_jouleSecond;

      return value.ToString(format, formatProvider) + spacing.ToSpacingString() + (fullName ? unit.ToString().ToPluralUnitName(Number.IsConsideredPlural(value)) : "J s");
    }

    #endregion // IUnitValueQuantifiable<>

    #region IValueQuantifiable<>

    /// <summary>
    /// <para>The unit of the <see cref="Action.Value"/> property is in <see cref="ActionUnit.JouleSecond"/>.</para>
    /// </summary>
    public double Value => m_jouleSecond;

    #endregion // IValueQuantifiable<>

    #endregion // Implemented interfaces

    public override string ToString() => ToString(null, null);
  }
}
