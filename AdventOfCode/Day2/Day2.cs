using System.Text;

namespace AdventOfCode.Day2;

internal class Day2 : IDay
{
    public int DayNumber => 2;

    private const string Waypoints = "roygbv";

    public async Task<string> GetPartOneResult(StreamReader inputReader)
    {
        var program = await inputReader.ReadToEndAsync();
        var result = GetDistance(Waypoints[0], program);
        return result.ToString();
    }

    public async Task<string> GetPartTwoResult(StreamReader inputReader)
    {
        var program = await inputReader.ReadToEndAsync();
        var waypointCounts = Waypoints.ToDictionary(x => x, x => program.Count(y => y == x));
        var orderedWaypointCounts = waypointCounts.Take(1)
            .Concat(waypointCounts.Skip(1).Reverse());

        var orderedProgram = new StringBuilder(program.Length);

        foreach (var waypoint in orderedWaypointCounts)
        {
            orderedProgram.Append(waypoint.Key, waypoint.Value);
        }

        var result = GetDistance(Waypoints[0], orderedProgram.ToString());

        return result.ToString();
    }

    private int GetDistance(char start, string program)
    {
        var position = Waypoints.IndexOf(start);
        var distance = 0;

        foreach (var character in program)
        {
            var newPosition = Waypoints.IndexOf(character);

            distance += newPosition > position
                ? newPosition - position
                : Waypoints.Length - (position - newPosition);

            position = newPosition;
        }

        return distance;
    }
}
