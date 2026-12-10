namespace Flux
{
  public static class FrozenDictionaryExtensions
  {
    extension<TEnum>(System.Collections.Frozen.FrozenDictionary<TEnum, string[]> frozen)
      where TEnum : System.Enum
    {
      internal (int Index, int FoundIndex, int FoundLength) FindAnyInSymbols(System.ReadOnlySpan<char> format)
      {
        for (var i = 0; i < frozen.Count; i++)
        {
          if (frozen.Keys[i].ToString() is var key && format.IndexOf(key, System.StringComparison.InvariantCultureIgnoreCase) is var keyIndex && keyIndex >= 0)
            return (i, keyIndex, key.Length);

          if (format.TryFindAny(frozen.Values[i], out var valueIndex, out var valueLength, out var _, System.StringComparison.InvariantCultureIgnoreCase))
            return (i, valueIndex, valueLength);
        }

        return (-1, -1, -1);
      }
    }
  }

  namespace Units
  {
    /// <summary>
    /// <para>This is for general quantities (where the concept of units are not needed).</para>
    /// </summary>
    /// <typeparam name="TValue">The value type.</typeparam>
    /// <remarks>
    /// <para>If use of <see cref="System.IConvertible"/> is desirable, use <see cref="Value"/> for such functionality.</para>
    /// </remarks>
    public interface IValueQuantifiable<TValue>
      : System.IFormattable
    where TValue : System.IEquatable<TValue>
    {
      /// <summary>
      /// <para>The value of the quantity.</para>
      /// </summary>
      TValue Value { get; }
    }
  }
}

