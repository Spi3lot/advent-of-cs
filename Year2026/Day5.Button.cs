namespace AdventOfCode.Year2026;

public partial record Day5
{
    public sealed class Button : IEquatable<Button>
    {
        public Button(string representation)
        {
            Representation = representation;

            Press = representation.Trim("[]").ToString() switch
            {
                "bksp" => screen => screen / 10,
                "oct" => screen => Convert.ToInt32(Convert.ToString(screen, 8)),
                ['/', .. var operand] => screen => screen / Convert.ToInt32(operand),
                ['*', .. var operand] => screen => screen * Convert.ToInt32(operand),
                { } replacer when replacer.Contains("->") => screen => ApplyReplacement(screen, replacer),
                { } appender => screen => Convert.ToInt32(screen * Math.Pow(10, appender.Length)) + Convert.ToInt32(appender),
            };
        }

        public string Representation { get; }
        public Func<int, int> Press { get; }

        public int PressCapped(int screen, int cap = 9999)
        {
            int nextScreen = Press(screen);
            return nextScreen > cap ? screen : nextScreen;
        }

        private static int ApplyReplacement(int screen, string replacer)
        {
            string[] operands = replacer.Split("->");
            return Convert.ToInt32(screen.ToString().Replace(operands[0], operands[1]));
        }

        public bool Equals(Button? other)
        {
            if (other is null) return false;
            if (ReferenceEquals(this, other)) return true;
            return Representation == other.Representation;
        }

        public override bool Equals(object? obj)
        {
            if (obj is null) return false;
            if (ReferenceEquals(this, obj)) return true;
            if (obj.GetType() != GetType()) return false;
            return Equals((Button) obj);
        }

        public override int GetHashCode()
        {
            return Representation.GetHashCode();
        }
    }
}
