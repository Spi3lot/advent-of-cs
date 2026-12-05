using System.Diagnostics.CodeAnalysis;

namespace AdventOfCode.Year2026;

public partial record Day4
{
    public class Barcode
    {
        private readonly string _colors;
        private readonly HashSet<char> _distinctColors;
        private readonly HashSet<int> _legibleIndices;

        public Barcode(string colors)
        {
            _legibleIndices =
            [
                .. colors.Index()
                    .Where(indexedItem => indexedItem.Item != '?')
                    .Select(indexedItem => indexedItem.Index)
            ];

            _colors = colors;
            _distinctColors = [.. _legibleIndices.Select(i => _colors[i])];
        }

        public string GetShortestProducingInstructions()
        {
            for (int length = _distinctColors.Count; length <= _colors.Length; length++)
            {
                if (TryGetProducingInstructions(length, out string? instructions))
                {
                    return instructions;
                }
            }

            throw new InvalidOperationException();
        }

        public bool TryGetProducingInstructions(int length, [NotNullWhen(true)] out string? instructions)
        {
            char[] instructionChars = new char[length];
            Array.Fill(instructionChars, '?');

            foreach (int legibleIndex in _legibleIndices)
            {
                int instructionIndex = legibleIndex % length;
                char instruction = instructionChars[instructionIndex];
                char neededColor = _colors[legibleIndex];

                if (instruction == '?')
                {
                    instructionChars[instructionIndex] = neededColor;
                }
                else if (instruction != neededColor)
                {
                    instructions = null;
                    return false;
                }
            }

            instructions = new string(instructionChars);
            return true;
        }

        #region Mere helpers for understanding

        public bool CanBeProducedBy(string instructions)
        {
            return _legibleIndices.All(i => _colors[i] == instructions[i % instructions.Length]);
        }

        public bool CouldBeProducedBy(string instructions)
        {
            return _distinctColors.SetEquals([.. instructions]);
        }

        #endregion
    }
}
