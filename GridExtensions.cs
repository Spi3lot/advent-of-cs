using System.Text;

namespace AdventOfCode;

public static class GridExtensions
{
    extension<T>(T[,] grid)
    {
        public int Width => grid.GetLength(1);
        public int Height => grid.GetLength(0);

        public ref T At(Vector2I index) => ref grid[index.Y, index.X];

        public string ToString(
            Func<T, string> cellToStringFunc,
            string columnSeparator = "",
            string rowSeparator = "\n")
        {
            var stringBuilder = new StringBuilder(columnSeparator.Length * grid.Length
                                                  + rowSeparator.Length * grid.Height);

            grid.ForEachCell(
                cell => stringBuilder.Append(cellToStringFunc(cell)).Append(columnSeparator),
                () => stringBuilder.Append(rowSeparator));

            return stringBuilder.ToString();
        }

        public string ToString(
            Func<T, string> cellToStringFunc,
            Func<T, string> columnSeparatorFunc,
            string rowSeparator = "\n")
        {
            var stringBuilder = new StringBuilder();

            grid.ForEachCell(
                cell => stringBuilder.Append(cellToStringFunc(cell)).Append(columnSeparatorFunc(cell)),
                () => stringBuilder.Append(rowSeparator));

            return stringBuilder.ToString();
        }

        public void ForEachCell(Action<T, int, int> action)
        {
            for (int j = 0; j < grid.Height; ++j)
            {
                for (int i = 0; i < grid.Width; ++i)
                {
                    action(grid[j, i], i, j);
                }
            }
        }

        public void ForEachCell(Action<T> cellAction, Action rowAction)
        {
            for (int j = 0; j < grid.Height; j++)
            {
                for (int i = 0; i < grid.Width; i++)
                {
                    cellAction(grid[j, i]);
                }

                rowAction();
            }
        }
    }

    public static T[,] To2D<T>(this T[][] source)
    {
        if (source.Length == 0) return new T[0, 0];
        int dim0 = source.Length;
        int dim1 = source[0].Length;

        if (source.Any(row => row.Length != dim1))
        {
            throw new InvalidOperationException("The given jagged array is not rectangular.");
        }

        var result = new T[dim0, dim1];

        for (int j = 0; j < dim0; j++)
        {
            for (int i = 0; i < dim1; i++)
            {
                result[j, i] = source[j][i];
            }
        }

        return result;
    }
}
