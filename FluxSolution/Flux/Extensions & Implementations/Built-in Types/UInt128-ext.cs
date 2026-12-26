namespace Flux
{
  [System.CLSCompliant(false)]
  public static partial class UInt128Extensions
  {
    /// <summary>
    /// <para>Table of Pow10 values up to 10^38.</para>
    /// </summary>
    internal static readonly System.UInt128[] Pow10Table = [.. Number.GeometricSequence(System.UInt128.One, NumberBaseConstants<System.UInt128>.Ten).TakeWhile(n => n <= System.UInt128.MaxValue)];

    extension(System.UInt128)
    {
      #region Try/FastPow10Magnitude

      /// <summary>
      /// <para>Fast-path power-of-10 from precomputed values. Supported exponents are in the range [-38, 38] where the magnitude correspond to powers from 0 through 10^38.</para>
      /// </summary>
      /// <param name="exponent"></param>
      /// <returns>10^<paramref name="exponent"/></returns>
      /// <exception cref="System.ArgumentOutOfRangeException"/>
      public static System.UInt128 FastPow10Magnitude<TInteger>(TInteger exponent)
        where TInteger : System.Numerics.IBinaryInteger<TInteger>
      {
        var abs = int.Abs(int.CreateChecked(exponent));

        if (abs >= Pow10Table.Length) throw new System.ArgumentOutOfRangeException(nameof(exponent));

        return Pow10Table[abs];
      }

      /// <summary>
      /// <para>Attempts fast-path power-of-10 from precomputed values. Supported exponents are in the range [-38, 38] where the magnitude correspond to powers from 0 through 10^38.</para>
      /// </summary>
      /// <param name="exponent"></param>
      /// <param name="pow10">10^<paramref name="exponent"/></param>
      /// <returns><see langword="true"/> if the value was computed successfully; otherwise, <see langword="false"/>.</returns>
      public static bool TryFastPow10Magnitude<TInteger>(TInteger exponent, out System.UInt128 pow10)
        where TInteger : System.Numerics.IBinaryInteger<TInteger>
      {
        var abs = int.Abs(int.CreateChecked(exponent));

        if (abs >= Pow10Table.Length)
        {
          pow10 = 0;
          return false;
        }

        pow10 = Pow10Table[abs];
        return true;
      }


      #endregion

      #region ReverseBits..

      /// <summary>
      /// <para>Bit-reversal of a System.UInt128, i.e. trade place of bit 127 with bit 0 and bit 126 with bit 1 and so on.</para>
      /// </summary>
      public static System.UInt128 ReverseBits(System.UInt128 value)
      {
        ReverseBitsInPlace(ref value);

        return value;
      }

      /// <summary>
      /// <para>In-place (by ref) mirror the bits (bit-reversal of a System.UInt128, i.e. trade place of bit 127 with bit 0 and bit 126 with bit 1 and so on.</para>
      /// </summary>
      public static void ReverseBitsInPlace(ref System.UInt128 value)
      {
        var upper = (ulong)(value >> 64);
        var lower = (ulong)value;

        ulong.ReverseBitsInPlace(ref upper);
        ulong.ReverseBitsInPlace(ref lower);

        value = new System.UInt128(lower, upper); // Reverse upper and lower, because lower bits are now upper and upper is lower.
      }

      #endregion
    }
  }
}
