namespace Flux.Units
{
  /// <summary>
  /// <para>Time. SI unit of second. This is a base quantity.</para>
  /// <para><see href="https://en.wikipedia.org/wiki/Time"/></para>
  /// </summary>
  public readonly record struct Time
    : System.IComparable, System.IComparable<Time>, System.IEquatable<Time>, System.IFormattable, ISiUnitValueQuantifiable<double, TimeUnit>, IUnitValueConvertible<double, TimeUnit>
  {
    ///// <summary>Amount of time in one picosecond.</summary>
    //public static readonly Time Picosecond = new(MetricPrefix.Pico, 1);
    ///// <summary>Amount of time in one nanosecond.</summary>
    //public static readonly Time Nanosecond = new(MetricPrefix.Nano, 1);
    ///// <summary>Amount of time in one microsecond.</summary>
    //public static readonly Time Microsecond = new(MetricPrefix.Micro, 1);
    ///// <summary>Amount of time in one millisecond.</summary>
    //public static readonly Time Millisecond = new(MetricPrefix.Milli, 1);
    /// <summary>Amount of time in one second.</summary>
    public static readonly Time Second = new(1);
    /// <summary>Amount of time in one minute.</summary>
    public static readonly Time Minute = new(1, TimeUnit.Minute);
    /// <summary>Amount of time in one hour.</summary>
    public static readonly Time Hour = new(1, TimeUnit.Hour);
    /// <summary>Amount of time in one day.</summary>
    public static readonly Time Day = new(1, TimeUnit.Day);

    private readonly double m_second;

    /// <summary>
    /// <para>Creates a new instance from the specified <paramref name="value"/> of <paramref name="unit"/>. The default <paramref name="unit"/> is <see cref="TimeUnit.Second"/></para>
    /// </summary>
    /// <param name="value"></param>
    /// <param name="unit"></param>
    /// <exception cref="System.ArgumentOutOfRangeException"></exception>
    public Time(double value, TimeUnit unit = TimeUnit.Second) => m_second = ConvertFromUnit(unit, value);

    /// <summary>
    /// <para>Creates a new instance from the specified <see cref="MetricPrefix"/> (metric multiple) of <see cref="TimeUnit.Second"/>, e.g. <see cref="MetricPrefix.Milli"/> for milliseconds.</para>
    /// </summary>
    /// <param name="seconds"></param>
    /// <param name="prefix"></param>
    public Time(MetricPrefix prefix, double seconds) => m_second = prefix.ConvertPrefix(seconds, MetricPrefix.Unprefixed);

    /// <summary>Creates a new instance from the specified <paramref name="timeSpan"/>.</summary>
    public Time(System.TimeSpan timeSpan) : this(timeSpan.TotalSeconds, TimeUnit.Second) { }

    public System.TimeSpan ToTimeSpan() => System.TimeSpan.FromSeconds(m_second);

    #region Static methods

    #region Conversion methods

    /// <summary>
    /// <para>Converts a second value to sub-second parts, plus early terminations (using double) for milli-seconds and micro-seconds for functionality with less resolution.</para>
    /// </summary>
    /// <param name="seconds"></param>
    /// <returns></returns>
    public static (long second, double seconds, int milliSecond, double milliSeconds, int microSecond, double microSeconds, int nanoSecond) ConvertSecondsToSubSecondParts(double seconds)
    {
      var ts = System.TimeSpan.FromSeconds(seconds);

      return (
        long.CreateChecked(double.Truncate(seconds)),
        seconds,
        ts.Milliseconds,
        ts.Milliseconds + (ts.Microseconds * 1000L + ts.Nanoseconds) / 1000000.0,
        ts.Microseconds,
        ts.Microseconds + ts.Nanoseconds / 1000.0,
        ts.Nanoseconds
      );
    }

    /// <summary>
    /// <para>Converts a sub-second value into sub-second integer components, plus early terminations (using double) for milli-seconds, micro-seconds and nano-seconds for functionality with less resolution.</para>
    /// </summary>
    /// <param name="subSecondTotalValue"></param>
    /// <returns></returns>
    /// <remarks>
    /// <para>Only handles sub-second parts and only down to <see cref="MetricPrefix.Nano"/>.</para>
    /// <para>Second is the implied base here, so it would be pointless to allow anything greater-or-equal-to <see cref="MetricPrefix.Unprefixed"/>.</para>
    /// </remarks>
    public static (long second, double seconds, int milliSecond, double milliSeconds, int microSecond, double microSeconds, int nanoSecond, double nanoSeconds) ConvertTotalSubSecondUnitToSubSecondParts(MetricPrefix subSecondUnit, long subSecondTotalValue)
    {
      if ((int)subSecondUnit >= (int)MetricPrefix.Unprefixed || (int)subSecondUnit < (int)MetricPrefix.Nano) throw new System.ArgumentOutOfRangeException(nameof(subSecondUnit)); // Only allow sub-second prefixes.

      checked
      {
        var value = (double)subSecondTotalValue;
        var unitValue = (long)System.Numerics.BigInteger.Pow(10, int.Abs((int)subSecondUnit));

        var pvs = new double[4];
        var svs = new long[4];

        for (var i = 0; i < 4; i++)
        {
          if (unitValue == 0) break;

          var pv = value / unitValue;
          var sv = (long)double.Truncate(pv);

          value -= (sv * unitValue);
          unitValue /= 1000;

          pvs[i] = pv;
          svs[i] = sv;
        }

        return (svs[0], pvs[0], (int)svs[1], pvs[1], (int)svs[2], pvs[2], (int)svs[3], pvs[3]);
      }
    }

    //public static (long second, double seconds, int milliSecond, double milliSeconds, int microSecond, double microSeconds, int nanoSecond, double nanoSeconds) ConvertSecondsToSubSecondParts(double seconds)
    //{
    //  checked
    //  {
    //    var second = (long)double.Truncate(seconds);

    //    var milliSeconds = (seconds - second) * 1000L;

    //    var milliSecond = (int)double.Truncate(milliSeconds);

    //    var microSeconds = seconds * 1000000L - (milliSecond * 1000L + second * 1000000L);

    //    var microSecond = (int)double.Truncate(microSeconds);

    //    var nanoSeconds = seconds * 1000000000L - (microSecond * 1000L + milliSecond * 1000000L + second * 1000000000L);

    //    var nanoSecond = (int)double.Truncate(nanoSeconds);

    //    return (second, seconds, milliSecond, milliSeconds, microSecond, microSeconds, nanoSecond, nanoSeconds);
    //  }
    //}

    #endregion // Conversion methods

    #endregion // Static methods

    #region Overloaded operators

    public static explicit operator Time(double value) => new(value);
    public static implicit operator double(Time value) => value.m_second;

    public static bool operator <(Time a, Time b) => a.CompareTo(b) < 0;
    public static bool operator >(Time a, Time b) => a.CompareTo(b) > 0;
    public static bool operator <=(Time a, Time b) => a.CompareTo(b) <= 0;
    public static bool operator >=(Time a, Time b) => a.CompareTo(b) >= 0;

    public static Time operator -(Time v) => new(-v.m_second);
    public static Time operator *(Time a, Time b) => new(a.m_second * b.m_second);
    public static Time operator /(Time a, Time b) => new(a.m_second / b.m_second);
    public static Time operator %(Time a, Time b) => new(a.m_second % b.m_second);
    public static Time operator +(Time a, Time b) => new(a.m_second + b.m_second);
    public static Time operator -(Time a, Time b) => new(a.m_second - b.m_second);
    public static Time operator *(Time a, double b) => new(a.m_second * b);
    public static Time operator /(Time a, double b) => new(a.m_second / b);
    public static Time operator %(Time a, double b) => new(a.m_second % b);
    public static Time operator +(Time a, double b) => new(a.m_second + b);
    public static Time operator -(Time a, double b) => new(a.m_second - b);

    #endregion Overloaded operators

    #region Implemented interfaces

    // IComparable
    public int CompareTo(object? other) => other is not null && other is Time o ? CompareTo(o) : -1;

    // IComparable<T>
    public int CompareTo(Time other) => m_second.CompareTo(other.m_second);

    // IFormattable
    public string ToString(string? format, System.IFormatProvider? formatProvider) => ToSiUnitString(MetricPrefix.Unprefixed);

    #region ISiUnitValueQuantifiable<>

    public double GetSiUnitValue(MetricPrefix prefix) => MetricPrefix.Unprefixed.ConvertPrefix(m_second, prefix);

    public string ToSiUnitString(MetricPrefix prefix, string? format = null, System.IFormatProvider? formatProvider = null)
      => GetSiUnitValue(prefix).ToSiFormattedString(format, formatProvider) + UnicodeSpacing.ThinSpace.ToSpacingString() + prefix.GetMetricPrefixSymbol() + TimeUnit.Second.GetUnitSymbol();

    #endregion // ISiUnitValueQuantifiable<>

    #region IUnitValueQuantifiable<>

    public static double ConvertFromUnit(TimeUnit unit, double value)
      => unit switch
      {
        TimeUnit.Second => value,
        TimeUnit.BeatPerMinute => 60 / value,

        _ => unit.GetUnitFactor() * value,
      };

    public static double ConvertToUnit(TimeUnit unit, double value)
      => unit switch
      {
        TimeUnit.Second => value,
        TimeUnit.BeatPerMinute => 60 / value,

        _ => value / unit.GetUnitFactor(),
      };

    public static double ConvertUnit(double value, TimeUnit from, TimeUnit to) => ConvertToUnit(to, ConvertFromUnit(from, value));

    public static double GetUnitFactor(Units.TimeUnit unit)
      => unit switch
      {
        Units.TimeUnit.Second => 1,

        Units.TimeUnit.Tick => 0.0000001,
        Units.TimeUnit.Minute => 60,
        Units.TimeUnit.Hour => 3600,
        Units.TimeUnit.Day => 86400,
        Units.TimeUnit.Week => 604800,

        _ => double.NaN
      };

    public static string GetUnitName(Units.TimeUnit unit, bool preferPlural)
      => unit.ToString().ToPluralUnitName(preferPlural);

    public static string GetUnitSymbol(Units.TimeUnit unit, bool preferUnicode = false)
      => unit switch
      {
        Units.TimeUnit.Second => "s",

        Units.TimeUnit.Tick => "ticks",
        Units.TimeUnit.Minute => "min",
        Units.TimeUnit.Hour => "h",
        Units.TimeUnit.Day => "d",
        Units.TimeUnit.Week => "wk",
        Units.TimeUnit.BeatPerMinute => "bpm",

        _ => string.Empty
      };

    public double GetUnitValue(TimeUnit unit) => ConvertToUnit(unit, m_second);

    public string ToUnitString(TimeUnit unit = TimeUnit.Second, string? format = null, System.IFormatProvider? formatProvider = null, UnicodeSpacing spacing = UnicodeSpacing.Space, bool fullName = false)
    {
      var value = GetUnitValue(unit);

      return value.ToString(format, formatProvider)
        + spacing.ToSpacingString()
        + (fullName ? unit.GetUnitName(Number.IsConsideredPlural(value)) : unit.GetUnitSymbol(false));
    }

    #endregion // IUnitValueQuantifiable<>

    #region IValueQuantifiable<>

    /// <summary>
    /// <para>The unit of the <see cref="Time.Value"/> property is in <see cref="TimeUnit.Second"/>.</para>
    /// </summary>
    public double Value => m_second;

    #endregion // IValueQuantifiable<>

    #endregion // Implemented interfaces

    public override string ToString() => ToString(null, null);
  }
}
