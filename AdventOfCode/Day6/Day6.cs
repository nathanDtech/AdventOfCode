using System.Drawing;

namespace AdventOfCode.Day6;

internal class Day6 : IDay
{
    public int DayNumber => 6;

    public async Task<string> GetPartOneResult(StreamReader inputReader)
    {
        var lightConnections = await GetLightConnections(inputReader);
        var lightMap = BuildMapOfLights(lightConnections);

        var middleLine = lightMap[lightMap.Count / 2];
        var middleLightId = middleLine[middleLine.Length / 2];
        return middleLightId.ToString();
    }

    public async Task<string> GetPartTwoResult(StreamReader inputReader)
    {
        var lightConnections = await GetLightConnections(inputReader);
        var lightMap = BuildMapOfLights(lightConnections);

        var id1Point = Point.Empty;
        var id2Point = Point.Empty;
        var id3Point = Point.Empty;
        var id2026Point = Point.Empty;

        for (var y = 0; y < lightMap.Count; y++)
        {
            var lightMapLine = lightMap[y];

            for (var x = 0; x < lightMapLine.Length; x++)
            {
                var lightId = lightMapLine[x];

                switch (lightId)
                {
                    case 1:
                        id1Point = new Point(x, y);
                        break;
                    case 2:
                        id2Point = new Point(x, y);
                        break;
                    case 3:
                        id3Point = new Point(x, y);
                        break;
                    case 2026:
                        id2026Point = new Point(x, y);
                        break;
                }
            }
        }

        var flip = Flip.None;
        var rotation = 0;

        if (id1Point.IsRightOf(id2Point) && id1Point.IsBelow(id2Point) && id1Point.IsRightOf(id3Point) && id1Point.IsAbove(id3Point))
            rotation = 90;
        else if (id1Point.IsLeftOf(id2Point) && id1Point.IsBelow(id2Point) && id1Point.IsRightOf(id3Point) && id1Point.IsBelow(id3Point))
            rotation = 180;
        else if (id1Point.IsLeftOf(id2Point) && id1Point.IsAbove(id2Point) && id1Point.IsLeftOf(id3Point) && id1Point.IsBelow(id3Point))
            rotation = 270;
        else if (id1Point.IsLeftOf(id2Point) && id1Point.IsAbove(id2Point) && id1Point.IsRightOf(id3Point) && id1Point.IsAbove(id3Point))
            flip = Flip.Horizontal;
        else if (id1Point.IsRightOf(id2Point) && id1Point.IsAbove(id2Point) && id1Point.IsRightOf(id3Point) && id1Point.IsBelow(id3Point))
        {
            flip = Flip.Horizontal;
            rotation = 90;
        }
        else if (id1Point.IsRightOf(id2Point) && id1Point.IsBelow(id2Point) && id1Point.IsLeftOf(id3Point) && id1Point.IsBelow(id3Point))
        {
            flip = Flip.Horizontal;
            rotation = 180;
        }
        else if (id1Point.IsLeftOf(id2Point) && id1Point.IsBelow(id2Point) && id1Point.IsLeftOf(id3Point) && id1Point.IsAbove(id3Point))
        {
            flip = Flip.Horizontal;
            rotation = 270;
        }
        else if (id1Point.IsRightOf(id2Point) && id1Point.IsBelow(id2Point) && id1Point.IsLeftOf(id3Point) && id1Point.IsBelow(id3Point))
            flip = Flip.Vertical;

        var lightMapHeight = lightMap.Count;
        var centrePointY = lightMapHeight / 2;
        var lightMapWidth = lightMap[centrePointY].Length;
        var centrePointX =  lightMapWidth/ 2;
        var centrePoint = new Point(centrePointX, centrePointY);

        var transformedId1Point = TransformPoint(id1Point, centrePoint, rotation, flip, lightMapWidth);
        var transformedId2026Point = TransformPoint(id2026Point, centrePoint, rotation, flip, lightMapWidth);

        var xOffset = 47 - transformedId1Point.X;
        var yOffset = 30 - transformedId1Point.Y;

        return $"{transformedId2026Point.X + xOffset},{transformedId2026Point.Y + yOffset}";
    }

    private async Task<Dictionary<int, List<int>>> GetLightConnections(StreamReader inputReader)
    {
        var lightConnections = new Dictionary<int, List<int>>();

        while (true)
        {
            var lightConnection = await inputReader.ReadLineAsync();

            if (lightConnection is null)
                break;

            var connectionSplit = lightConnection.Split('-');
            var lightId = int.Parse(connectionSplit[0]);
            var connectedLightIdStrings = connectionSplit[1].Split(',');

            lightConnections.TryAdd(lightId, new List<int>());

            foreach (var connectedLightIdString in connectedLightIdStrings)
            {
                var connectedLightId = int.Parse(connectedLightIdString);
                lightConnections.TryAdd(connectedLightId, new List<int>());
                lightConnections[lightId].Add(connectedLightId);
                lightConnections[connectedLightId].Add(lightId);
            }
        }

        return lightConnections;
    }

    private List<int[]> BuildMapOfLights(Dictionary<int, List<int>> lightConnections)
    {
        var cornerLightIds = lightConnections.Where(x => x.Value.Count == 2)
                                             .Select(x => x.Key)
                                             .ToHashSet();
        var edgeLightIds = lightConnections.Where(x => x.Value.Count == 3)
                                           .Select(x => x.Key)
                                           .ToHashSet();

        var map = new List<int[]>();

        var firstLine = GetFirstLine(lightConnections, cornerLightIds, edgeLightIds);
        map.Add(firstLine);

        var lineIndex = 0;
        var nextLine = new int[firstLine.Length];

        while (lineIndex < 1 || !cornerLightIds.Contains(nextLine[^1]))
        {
            var previousLine = map[^1];

            if (lineIndex == 0)
            {
                var previousFirstEdgeId = previousLine[0];
                var previousEdgeLightConnections = lightConnections[previousFirstEdgeId];
                var nextEdgeId = map.Count == 1
                    ? previousEdgeLightConnections.First(x => !previousLine.Contains(x))
                    : previousEdgeLightConnections.First(x => x != map[^2][0] && (edgeLightIds.Contains(x) || cornerLightIds.Contains(x)));
                nextLine[0] = nextEdgeId;
                lineIndex++;
                continue;
            }

            var previousLightId = nextLine[lineIndex - 1];
            var previousLightConnections = lightConnections[previousLightId];
            var nextLightId = lineIndex == 1
                ? previousLightConnections.First(x => cornerLightIds.Contains(previousLightId)
                                                      ? previousLine[0] != x
                                                      : !edgeLightIds.Contains(x) && !cornerLightIds.Contains(x))
                : previousLightConnections.First(x => lightConnections[x].Contains(previousLine[lineIndex])
                                                      && !previousLine.Contains(x)
                                                      && !nextLine.Contains(x));
            nextLine[lineIndex] = nextLightId;

            if (!cornerLightIds.Contains(nextLine[0]) && edgeLightIds.Contains(nextLightId))
            {
                map.Add(nextLine);
                nextLine = new int[firstLine.Length];
                lineIndex = 0;
                continue;
            }

            if (cornerLightIds.Contains(nextLightId))
            {
                map.Add(nextLine);
                break;
            }

            lineIndex++;
        }

        return map;
    }

    private int[] GetFirstLine(Dictionary<int, List<int>> lightConnections, HashSet<int> cornerLightIds, HashSet<int> edgeLightIds)
    {
        var firstLine = new List<int>();
        firstLine.Add(cornerLightIds.First());

        while (firstLine.Count == 1 || !cornerLightIds.Contains(firstLine[^1]))
        {
            var previousLightId = firstLine[^1];
            var previousLightIdConnections = lightConnections[previousLightId];
            var nextLightId = previousLightIdConnections.First(x => x != previousLightId
                                                                    && !firstLine.Contains(x)
                                                                    && (edgeLightIds.Contains(x) || cornerLightIds.Contains(x)));
            firstLine.Add(nextLightId);
        }

        return firstLine.ToArray();
    }

    private Point TransformPoint(Point point, Point centrePoint, int rotationDegrees, Flip flip, int width)
    {
        while (rotationDegrees > 0)
        {
            var oldPoint = point;

            point.X = point.Y;
            point.Y = width - oldPoint.X - 1;
            rotationDegrees -= 90;
        }

        if (flip == Flip.Horizontal)
            point.X = width - point.X - 1;
        else if (flip == Flip.Vertical)
            point.Y = width - point.Y - 1;

        return point;
    }

    private enum Flip { None, Horizontal, Vertical }
}