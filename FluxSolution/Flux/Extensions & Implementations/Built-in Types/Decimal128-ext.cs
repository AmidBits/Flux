namespace Flux
{
  public static partial class Decimal128Extensions
  {
    #region Pow10Reciprocal table

    /// <summary>
    /// <para>Table of Pow10 reciprocals up to 10^33.</para>
    /// </summary>
    internal static readonly System.Numerics.Decimal128[] Pow10Reciprocal =
    [
      1m,
      0.1m,
      0.01m,
      0.001m,
      0.0001m,
      0.00001m,
      0.000001m,
      0.0000001m,
      0.00000001m,
      0.000000001m,
      0.0000000001m,
      0.00000000001m,
      0.000000000001m,
      0.0000000000001m,
      0.00000000000001m,
      0.000000000000001m,
      0.0000000000000001m,
      0.00000000000000001m,
      0.000000000000000001m,
      0.0000000000000000001m,
      0.00000000000000000001m,
      0.000000000000000000001m,
      0.0000000000000000000001m,
      0.00000000000000000000001m,
      0.000000000000000000000001m,
      0.0000000000000000000000001m,
      0.00000000000000000000000001m,
      0.000000000000000000000000001m,
      0.0000000000000000000000000001m,
      0.00000000000000000000000000001m,
      0.000000000000000000000000000001m,
      0.0000000000000000000000000000001m,
      0.00000000000000000000000000000001m,
      0.000000000000000000000000000000001m,
    ];

    #endregion

    extension(System.Numerics.Decimal128)
    {
      #region Try/FastPow10ReciprocalMagnitude

      /// <summary>
      /// <para>Fast-path power-of-10 reciprocals from precomputed values. Supported exponents are in the range [-28, 28] where the magnitude correspond to powers from 0 through 10^-28.</para>
      /// </summary>
      /// <param name="exponent">The exponent magnitude in the range [-28, 28].</param>
      /// <returns>10^-<paramref name="exponent"/></returns>
      /// <exception cref="System.ArgumentOutOfRangeException"/>
      public static System.Numerics.Decimal128 FastPow10ReciprocalMagnitude<TInteger>(TInteger exponent)
        where TInteger : System.Numerics.IBinaryInteger<TInteger>
      {
        var abs = int.Abs(int.CreateChecked(exponent));

        if (abs >= Pow10Reciprocal.Length) throw new System.ArgumentOutOfRangeException(nameof(exponent));

        return Pow10Reciprocal[abs];
      }

      /// <summary>
      /// <para>Attempts fast-path power-of-10 reciprocals from precomputed values. Supported exponents are in the range [-28, 28] where the magnitude correspond to powers from 0 through 10^-28.</para>
      /// </summary>
      /// <param name="exponent">The exponent magnitude in the range [0, 28].</param>
      /// <param name="reciprocal">10^-<paramref name="exponent"/></param>
      /// <returns><see langword="true"/> if the value was computed successfully; otherwise, <see langword="false"/>.</returns>
      public static bool TryFastPow10ReciprocalMagnitude<TInteger>(TInteger exponent, out System.Numerics.Decimal128 reciprocal)
        where TInteger : System.Numerics.IBinaryInteger<TInteger>
      {
        var abs = int.Abs(int.CreateChecked(exponent));

        if (abs >= Pow10Reciprocal.Length)
        {
          reciprocal = System.Numerics.Decimal128.Zero;
          return false;
        }

        reciprocal = Pow10Reciprocal[abs];
        return true;
      }

      #endregion
    }
  }
}
