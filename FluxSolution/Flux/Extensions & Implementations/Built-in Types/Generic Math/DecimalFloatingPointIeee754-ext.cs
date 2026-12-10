namespace Flux
{
  public static partial class DecimalFloatingPointIeee754
  {
    extension<TDecimalN>(TDecimalN)
      where TDecimalN : System.Numerics.IDecimalFloatingPointIeee754<TDecimalN>
    {
      [System.CLSCompliant(false)]
      public static TDecimalN ComposeDecimal(int sign, int exponent, System.UInt128 coefficient)
      {
        if (sign is not (-1 or 1)) throw new System.ArgumentOutOfRangeException(nameof(sign));

        var value = TDecimalN.ScaleB(TDecimalN.CreateChecked(coefficient), exponent);

        return sign < 0 ? -value : value;
      }

      [System.CLSCompliant(false)]
      public static (int Sign, int Exponent, System.UInt128 Coefficient) DecomposeDecimal(TDecimalN value)
      {
        if (TDecimalN.IsNaN(value)) throw new System.NotSupportedException();

        if (TDecimalN.IsInfinity(value)) throw new System.NotFiniteNumberException();

        var exponent = TDecimalN.ILogB(TDecimalN.GetQuantum(value));

        var scaled = TDecimalN.ScaleB(value, -exponent);

        var coefficient = System.UInt128.CreateChecked(TDecimalN.Abs(scaled));

        return (TDecimalN.IsNegative(value) ? -1 : 1, exponent, coefficient);
      }
    }
  }
}