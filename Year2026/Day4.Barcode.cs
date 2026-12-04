using System.Diagnostics.CodeAnalysis;

namespace AdventOfCode.Year2026;

public partial record Day4
{
    public class Barcode : IParsable<Barcode>
    {
        private readonly int[] _legibleIndices;

        public Barcode(char?[] colors)
        {
            _legibleIndices =
            [
                .. colors.Index()
                    .Where(indexedItem => indexedItem.Item is not (null or '?'))
                    .Select(indexedItem => indexedItem.Index)
            ];
        }


        public static Barcode Parse(string s, IFormatProvider? provider)
        {
            return TryParse(s, provider, out var result)
                ? result
                : throw new FormatException($"Could not parse barcode: {s}");
        }

        public static bool TryParse(
            [NotNullWhen(true)] string? s,
            IFormatProvider? provider,
            [MaybeNullWhen(false)] out Barcode result)
        {
            if (s is null)
            {
                result = null;
                return false;
            }

            result = new Barcode([.. s.Select(c => c == '?' ? (char?) null : c)]);
            return true;
        }
    }
}
