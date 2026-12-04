namespace AdventOfCode.Year2026;

public partial record Day4
{
    public class Barcode
    {
        private readonly int[] _legibleIndices;

        public Barcode(string colors)
        {
            _legibleIndices =
            [
                .. colors.Index()
                    .Where(indexedItem => indexedItem.Item != '?')
                    .Select(indexedItem => indexedItem.Index)
            ];
        }
    }
}
