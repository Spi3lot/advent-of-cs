namespace AdventOfCode.Year2026;

public record Day2 : AdventDay<Day2>
{
    private readonly byte[] _waypoints;

    public Day2() : base(2026)
    {
        _waypoints = [.. Input.Select(ConvertWaypointCharToNumber)];
    }

    public override void SolvePart1()
    {
        Console.WriteLine(DetermineDistanceGoingToBeTraveled(_waypoints));
    }

    public override void SolvePart2()
    {
        _waypoints.Sort((x, y) => GetWaypointRank(x).CompareTo(GetWaypointRank(y)));
        Console.WriteLine(DetermineDistanceGoingToBeTraveled(_waypoints));
    }

    private static byte ConvertWaypointCharToNumber(char waypoint) => waypoint switch
    {
        'r' => 0,
        'o' => 1,
        'y' => 2,
        'g' => 3,
        'b' => 4,
        'v' => 5,
        _ => throw new ArgumentOutOfRangeException(nameof(waypoint), waypoint, "Invalid waypoint character")
    };

    private static byte GetWaypointRank(byte waypoint) => (byte) (-waypoint).FloorMod(6);

    private static int DetermineDistanceGoingToBeTraveled(byte[] program)
    {
        int position = 0;

        foreach (byte waypoint in program)
        {
            int distance = (waypoint - position).FloorMod(6);
            position += distance == 0 ? 6 : distance;
        }

        return position;
    }
}
