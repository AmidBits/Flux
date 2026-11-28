namespace Flux.Units
{
  /// <summary>
  /// <para>This is for quantities and units in general. This interface enables non-standardized or otherwise not covered units.</para>
  /// </summary>
  /// <typeparam name="TValue">The type of value.</typeparam>
  /// <typeparam name="TUnit">The type of unit enum.</typeparam>
  /// <remarks>
  /// <para>If use of <see cref="System.IConvertible"/> is desirable, use the return value from <see cref="GetUnitValue(TUnit)"/> for such functionality.</para>
  /// </remarks>
  public interface IUnitValueConvertible<TValue, TUnit>
    where TValue : System.IEquatable<TValue>
    where TUnit : System.Enum
  {
    //static abstract TValue ConvertFromUnit(TUnit unit, TValue value);

    //static abstract TValue ConvertToUnit(TUnit unit, TValue value);

    /// <summary>
    /// <para>Convert <paramref name="value"/> in unit <paramref name="from"/> to the unit <paramref name="to"/>.</para>
    /// </summary>
    /// <param name="value"></param>
    /// <param name="from"></param>
    /// <param name="to"></param>
    /// <returns></returns>
    static abstract TValue ConvertUnit(TValue value, TUnit from, TUnit to);
  }
}
