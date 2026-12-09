using System.Drawing;

namespace AdventOfCode.Day7;

internal class Day7 : IDay
{
    public int DayNumber => 7;

    public async Task<string> GetPartOneResult(StreamReader inputReader)
    {
        var locations = await ParseLocations(inputReader);

        var shovelCoordinates = locations["SHOVEL"].Select(x => GetCoordinatesForLocation(x, locations, new LocationSearchState()))
                                                   .FirstOrDefault(x => x is not null);

        if (shovelCoordinates is null)
            return "null";

        return $"{shovelCoordinates.Value.X},{shovelCoordinates.Value.Y}";
    }

    public async Task<string> GetPartTwoResult(StreamReader inputReader)
    {
        var locations = await ParseLocations(inputReader);

        var xCoordinates = GetCoordinatesForPoint("X", locations, new LocationSearchState());

        if (xCoordinates is null)
            return "null";

        return $"{xCoordinates.Value.X},{xCoordinates.Value.Y}";
    }

    private async Task<Dictionary<string, List<Location>>> ParseLocations(StreamReader inputReader)
    {
        var locations = new Dictionary<string, List<Location>>();

        while (true)
        {
            var locationLine = await inputReader.ReadLineAsync();
            if (locationLine is null)
                break;

            var locationsFromLine = ParseLocationLine(locationLine.AsSpan());

            foreach (var location in locationsFromLine)
            {
                locations.TryAdd(location.Point, new List<Location>());
                locations[location.Point].Add(location);
            }
        }

        while (true)
        {
            var derivedLocationsAddedCount = AddDerivedRelativeLocations(locations);

            if (derivedLocationsAddedCount == 0)
                break;
        }

        foreach (var (point, groupOffset) in GetGroupOffsets(locations))
        {
            if (groupOffset.GroupId == null && !locations[point].Any(x => x is Location.AbsoluteLocation))
                locations[point].Insert(0, new Location.AbsoluteLocation(point, groupOffset.Offset.X, groupOffset.Offset.Y));
        }

        return locations;
    }

    private int AddDerivedRelativeLocations(Dictionary<string, List<Location>> locations)
    {
        var groupOffsets = GetGroupOffsets(locations);
        var inBetweenLocations = locations.Values.SelectMany(x => x)
                                                 .OfType<Location.InBetweenLocation>()
                                                 .ToList();
        var derivedLocations = new List<Location.RelativeLocation>();

        for (var firstIndex = 0; firstIndex < inBetweenLocations.Count; firstIndex++)
        {
            var first = inBetweenLocations[firstIndex];
            derivedLocations.AddRange(RelativeLocationsFromInBetweenLocation(first, groupOffsets));

            for (var secondIndex = firstIndex + 1; secondIndex < inBetweenLocations.Count; secondIndex++)
            {
                var second = inBetweenLocations[secondIndex];
                var swappedSecond = second with { Point1 = second.Point2, Point2 = second.Point1 };

                derivedLocations.AddRange(RelativeLocationsFromInBetweenLocations(first, second, groupOffsets));
                derivedLocations.AddRange(RelativeLocationsFromInBetweenLocations(first, swappedSecond, groupOffsets));
            }
        }

        foreach (var derivedLocation in derivedLocations)
            locations[derivedLocation.Point].Add(derivedLocation);

        return derivedLocations.Count;
    }

    private Dictionary<string, GroupOffset> GetGroupOffsets(Dictionary<string, List<Location>> locations)
    {
        var groupOffsets = new Dictionary<string, GroupOffset>();

        foreach (var absoluteLocation in locations.Values.SelectMany(x => x).OfType<Location.AbsoluteLocation>())
        {
            var anchorPoint = new GroupOffset(null, new Point(absoluteLocation.X, absoluteLocation.Y));
            AddToGroup(absoluteLocation.Point, anchorPoint, groupOffsets, locations);
        }

        foreach (var point in locations.Keys)
        {
            var groupOffset = new GroupOffset(point, Point.Empty);
            AddToGroup(point, groupOffset, groupOffsets, locations);
        }

        return groupOffsets;
    }

    private void AddToGroup(string point, GroupOffset groupOffset, Dictionary<string, GroupOffset> groupOffsets, Dictionary<string, List<Location>> locations)
    {
        if (!groupOffsets.TryAdd(point, groupOffset))
            return;

        foreach (var relativeLocation in locations[point].OfType<Location.RelativeLocation>())
        {
            var relativePointOffset = new Point(groupOffset.Offset.X - relativeLocation.OffsetX,
                groupOffset.Offset.Y - relativeLocation.OffsetY);

            AddToGroup(relativeLocation.RelativePoint, groupOffset with { Offset = relativePointOffset }, groupOffsets, locations);
        }
    }

    private List<Location.RelativeLocation> RelativeLocationsFromInBetweenLocation(Location.InBetweenLocation location,
                                                                                   Dictionary<string, GroupOffset> groupOffsets)
    {
        var middleGroupOffset = groupOffsets[location.Point];
        var point1GroupOffset = groupOffsets[location.Point1];
        var point2GroupOffset = groupOffsets[location.Point2];

        if (point1GroupOffset.GroupId == point2GroupOffset.GroupId && middleGroupOffset.GroupId != point1GroupOffset.GroupId)
        {
            var offsetX = point2GroupOffset.Offset.X - point1GroupOffset.Offset.X;
            var offsetY = point2GroupOffset.Offset.Y - point1GroupOffset.Offset.Y;

            if (offsetX % 2 != 0 || offsetY % 2 != 0)
                return [];

            return CreateRelativeLocations(location.Point, location.Point1, offsetX / 2, offsetY / 2);
        }

        if (middleGroupOffset.GroupId == point1GroupOffset.GroupId
            && point2GroupOffset.GroupId != middleGroupOffset.GroupId)
        {
            return CreateRelativeLocations(location.Point2, location.Point1,
                                           (middleGroupOffset.Offset.X - point1GroupOffset.Offset.X) * 2,
                                           (middleGroupOffset.Offset.Y - point1GroupOffset.Offset.Y) * 2);
        }

        if (middleGroupOffset.GroupId == point2GroupOffset.GroupId && point1GroupOffset.GroupId != middleGroupOffset.GroupId)
        {
            return CreateRelativeLocations(location.Point1, location.Point2,
                                           (middleGroupOffset.Offset.X - point2GroupOffset.Offset.X) * 2,
                                           (middleGroupOffset.Offset.Y - point2GroupOffset.Offset.Y) * 2);
        }

        return [];
    }

    private List<Location.RelativeLocation> RelativeLocationsFromInBetweenLocations(Location.InBetweenLocation first,
                                                                                    Location.InBetweenLocation second,
                                                                                    Dictionary<string, GroupOffset> groupOffsets)
    {
        var isMiddleInSameGroup = groupOffsets[first.Point].GroupId == groupOffsets[second.Point].GroupId;
        var isPoint1InSameGroup = groupOffsets[first.Point1].GroupId == groupOffsets[second.Point1].GroupId;
        var isPoint2InSameGroup = groupOffsets[first.Point2].GroupId == groupOffsets[second.Point2].GroupId;

        if (new[] { isMiddleInSameGroup, isPoint1InSameGroup, isPoint2InSameGroup }.Count(x => x) != 2)
            return [];

        var middleDiff = GetOffsetDiff(first.Point, second.Point, groupOffsets);
        var point1Diff = GetOffsetDiff(first.Point1, second.Point1, groupOffsets);
        var point2Diff = GetOffsetDiff(first.Point2, second.Point2, groupOffsets);

        if (!isMiddleInSameGroup)
        {
            var offsetX = point1Diff.X + point2Diff.X;
            var offsetY = point1Diff.Y + point2Diff.Y;

            if (offsetX % 2 != 0 || offsetY % 2 != 0)
                return [];

            return CreateRelativeLocations(second.Point, first.Point, offsetX / 2, offsetY / 2);
        }

        if (!isPoint1InSameGroup)
            return CreateRelativeLocations(second.Point1,
                                           first.Point1,
                                           middleDiff.X * 2 - point2Diff.X,
                                           middleDiff.Y * 2 - point2Diff.Y);

        return CreateRelativeLocations(second.Point2,
                                       first.Point2,
                                       middleDiff.X * 2 - point1Diff.X,
                                       middleDiff.Y * 2 - point1Diff.Y);
    }

    private Point GetOffsetDiff(string fromPoint, string toPoint, Dictionary<string, GroupOffset> groupOffsets)
    {
        var fromOffset = groupOffsets[fromPoint].Offset;
        var toOffset = groupOffsets[toPoint].Offset;
        return new Point(toOffset.X - fromOffset.X, toOffset.Y - fromOffset.Y);
    }

    private List<Location.RelativeLocation> CreateRelativeLocations(string point, string relativePoint, int offsetX, int offsetY)
    {
        return [new Location.RelativeLocation(point, relativePoint, offsetX, offsetY),
                new Location.RelativeLocation(relativePoint, point, -offsetX, -offsetY)];
    }

    private List<Location> ParseLocationLine(ReadOnlySpan<char> locationSpan)
    {
        var indexOfWhitespace = locationSpan.IndexOf(' ');
        var point = locationSpan[..indexOfWhitespace].ToString();

        locationSpan = locationSpan[indexOfWhitespace..];

        if (locationSpan.StartsWith(" is at"))
        {
            var coordinates = locationSpan[" is at ".Length..].ToString().Split(',');
            var x = int.Parse(coordinates[0]);
            var y = int.Parse(coordinates[1]);
            return [new Location.AbsoluteLocation(point, x, y)];
        }

        if (locationSpan.StartsWith(" is between"))
        {
            var points = locationSpan[" is between ".Length..].ToString().Split(" and ");
            return [new Location.InBetweenLocation(point, points[0], points[1]),
                    new Location.ExtensionLocation(points[0], points[1], point),
                    new Location.ExtensionLocation(points[1], points[0], point)];
        }

        locationSpan = locationSpan[" is ".Length..];
        indexOfWhitespace = locationSpan.IndexOf(" ");
        var offsets = locationSpan[..indexOfWhitespace].ToString().Split(',');
        var offsetXString = offsets[0];
        var offsetYString = offsets[1];
        var offsetX = int.Parse(offsetXString.Substring(1));
        if (offsetXString[0] == '-')
            offsetX = -offsetX;
        var offsetY = int.Parse(offsetYString.Substring(1));
        if (offsetYString[0] == '-')
            offsetY = -offsetY;

        var relativePoint = locationSpan[(indexOfWhitespace + " from ".Length)..].ToString();

        return [new Location.RelativeLocation(point, relativePoint, offsetX, offsetY),
                new Location.RelativeLocation(relativePoint, point, -offsetX, -offsetY)];
    }

    private Point? GetCoordinatesForLocation(Location location, Dictionary<string, List<Location>> locations, LocationSearchState state)
    {
        if (state.VisitedPoints.Contains(location))
            return null;

        state.VisitedPoints.Push(location);

        try
        {
            if (location is Location.AbsoluteLocation absoluteLocation)
                return new Point(absoluteLocation.X, absoluteLocation.Y);

            if (location is Location.IdenticalLocation identicalLocation)
                return GetCoordinatesForPoint(identicalLocation.OtherPoint, locations, state);

            if (location is Location.RelativeLocation relativeLocation)
            {
                var relativeCoordinates = GetCoordinatesForPoint(relativeLocation.RelativePoint, locations, state);

                if (relativeCoordinates is null)
                    return null;

                return new Point(relativeCoordinates.Value.X + relativeLocation.OffsetX,
                                 relativeCoordinates.Value.Y + relativeLocation.OffsetY);
            }

            if (location is Location.InBetweenLocation inBetweenLocation)
            {
                var point1Coordinates = GetCoordinatesForPoint(inBetweenLocation.Point1, locations, state);

                if (point1Coordinates is null)
                    return null;


                var point2Coordinates = GetCoordinatesForPoint(inBetweenLocation.Point2, locations, state);

                if (point2Coordinates is null)
                    return null;

                var xDiff = Math.Abs(point1Coordinates.Value.X - point2Coordinates.Value.X) / 2;
                var yDiff = Math.Abs(point1Coordinates.Value.Y - point2Coordinates.Value.Y) / 2;

                var x = point1Coordinates.Value.X < point2Coordinates.Value.X
                    ? point1Coordinates.Value.X + xDiff
                    : point2Coordinates.Value.X + xDiff;

                var y = point1Coordinates.Value.Y < point2Coordinates.Value.Y
                    ? point1Coordinates.Value.Y + yDiff
                    : point2Coordinates.Value.Y + yDiff;

                return new Point(x, y);
            }

            var extensionLocation = (Location.ExtensionLocation)location;

            var endPointCoordinates = GetCoordinatesForPoint(extensionLocation.EndPoint, locations, state);

            if (endPointCoordinates is null)
                return null;

            var midPointCoordinates = GetCoordinatesForPoint(extensionLocation.MidPoint, locations, state);

            if (midPointCoordinates is null)
                return null;

            var midDiffX = endPointCoordinates.Value.X - midPointCoordinates.Value.X;
            var midDiffY = endPointCoordinates.Value.Y - midPointCoordinates.Value.Y;

            return new Point(midPointCoordinates.Value.X - midDiffX,
                             midPointCoordinates.Value.Y - midDiffY);
        }
        finally
        {
            state.VisitedPoints.Pop();
        }
    }

    private Point? GetCoordinatesForPoint(string point, Dictionary<string, List<Location>> locations, LocationSearchState state)
    {
        var locationsForPoint = locations[point];

        for (var i = 0; i < locationsForPoint.Count; i++)
        {
            var location = locationsForPoint[i];
            var coordinates = GetCoordinatesForLocation(location, locations, state);

            if (coordinates is not null)
                return coordinates;
        }

        return null;
    }

    private List<Location.InBetweenLocation> ExpandInBetweenLocations(Location.InBetweenLocation location, List<Location.IdenticalLocation> identicalLocations)
    {
        var expandedLocations = new List<Location.InBetweenLocation>();

        var point1Locations = identicalLocations.Where(x => x.Point == location.Point1);

        foreach (var identicalLocation in point1Locations)
        {
            var expandedLocation = new Location.InBetweenLocation(location.Point, identicalLocation.OtherPoint, location.Point2);
            expandedLocations.Add(expandedLocation);
        }

        var point2Locations = identicalLocations.Where(x => x.Point == location.Point2);

        foreach (var identicalLocation in point2Locations)
        {
            var expandedLocation = new Location.InBetweenLocation(location.Point, location.Point1, identicalLocation.OtherPoint);
            expandedLocations.Add(expandedLocation);
        }

        return expandedLocations;
    }

    private abstract record Location(string Point)
    {
        public record AbsoluteLocation(string Point, int X, int Y) : Location(Point);

        public record RelativeLocation(string Point, string RelativePoint, int OffsetX, int OffsetY) : Location(Point);

        public record InBetweenLocation(string Point, string Point1, string Point2) : Location(Point);

        public record ExtensionLocation(string Point, string EndPoint, string MidPoint) : Location(Point);

        public record IdenticalLocation(string Point, string OtherPoint) : Location(Point);
    }

    private record LocationSearchState
    {
        public Stack<Location> VisitedPoints { get; } = new();
    }

    private record GroupOffset(string? GroupId, Point Offset);
}