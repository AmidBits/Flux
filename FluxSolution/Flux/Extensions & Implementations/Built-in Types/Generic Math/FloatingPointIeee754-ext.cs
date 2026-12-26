namespace Flux
{
  public static partial class FloatingPointIeee754
  {
    extension<TFloat>(TFloat)
      where TFloat : System.Numerics.IFloatingPointIeee754<TFloat>
    {
      /// <summary>
      /// <para></para>
      /// </summary>
      /// <remarks>
      /// <i>ULP is the spacing between adjacent representable values at the specified value:</i>
      /// <list type=">">
      /// <item>For integral types, the ULP is always 1.</item>
      /// <item>For <see cref="decimal"/>, the ULP depends on the value's scale.</item>
      /// <item>For IEEE 754 binary floating-point types (e.g. <see langword="double"/>) the ULP corresponds to the traditional "Unit in the Last Place" definition.</item>
      /// </list>
      /// </remarks>
      /// <param name="value"></param>
      /// <returns></returns>
      /// <exception cref="System.ArithmeticException"></exception>
      /// <exception cref="System.NotImplementedException"></exception>
      internal static TFloat Ulp(TFloat value)
      {
        if (TFloat.IsNaN(value))
          return TFloat.NaN;

        if (TFloat.IsInfinity(value))
          return TFloat.PositiveInfinity;

        return TFloat.BitIncrement(value) - value;
      }

      /// <summary>
      /// <para></para>
      /// </summary>
      /// <remarks>
      /// <i>ULP is the spacing between adjacent representable values at the specified value:</i>
      /// <list type=">">
      /// <item>For integral types, the ULP is always 1.</item>
      /// <item>For <see cref="decimal"/>, the ULP depends on the value's scale.</item>
      /// <item>For IEEE 754 binary floating-point types (e.g. <see langword="double"/>) the ULP corresponds to the traditional "Unit in the Last Place" definition.</item>
      /// </list>
      /// </remarks>
      /// <param name="value"></param>
      /// <param name="ulp"></param>
      /// <returns></returns>
      internal static bool TryGetUlp(TFloat value, out TFloat ulp)
      {
        ulp = Ulp(value);

        return TFloat.IsFinite(ulp);
      }
    }
  }
}