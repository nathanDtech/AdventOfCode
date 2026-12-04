namespace AdventOfCode.Day3;

internal class Day3 : IDay
{
    public int DayNumber => 3;

    private const char Tree = '#';
    private const char Ground = '.';

    public async Task<string> GetPartOneResult(StreamReader inputReader)
    {
        var treeMap = await GetTreeMap(inputReader);

        var xLimit = treeMap.GetUpperBound(0) + 1;
        var yLimit = treeMap.GetUpperBound(1) + 1;

        var treeSquares = 0;

        for (var y = treeMap.GetLowerBound(1); y < yLimit - 1; y++)
        {
            for (var x = treeMap.GetLowerBound(0); x < xLimit - 1; x++)
            {
                if (treeMap[x, y] != Tree)
                    continue;

                var elementsToRight = xLimit - x - 1;
                var elementsBelow = yLimit - y - 1;

                var shortestDimension = elementsToRight < elementsBelow
                    ? elementsToRight
                    : elementsBelow;

                for (var squareIndex = 1; squareIndex <= shortestDimension; squareIndex++)
                {
                    if (treeMap[x + squareIndex, y] != Tree)
                        continue;

                    if (treeMap[x, y + squareIndex] != Tree)
                        continue;

                    if (treeMap[x + squareIndex, y + squareIndex] != Tree)
                        continue;

                    treeSquares += 1;
                }
            }
        }

        return treeSquares.ToString();
    }

    public async Task<string> GetPartTwoResult(StreamReader inputReader)
    {
        var treeMap = await GetTreeMap(inputReader);

        var xLimit = treeMap.GetUpperBound(0) + 1;
        var yLimit = treeMap.GetUpperBound(1) + 1;

        var treeSquares = 0;

        for (var y = treeMap.GetLowerBound(1); y < yLimit - 1; y++)
        {
            for (var x = treeMap.GetLowerBound(0); x < xLimit - 1; x++)
            {
                if (treeMap[x, y] != Tree)
                    continue;

                for (var squareY = 0; squareY < yLimit - y; squareY++)
                {
                    for (var squareX = 1; squareX < xLimit - x; squareX++)
                    {
                        if (treeMap[x + squareX, y + squareY] != Tree)
                            continue;

                        if (x + squareX - squareY < 0 || y + squareY + squareX >= yLimit)
                            continue;

                        if (treeMap[x + squareX - squareY, y + squareY + squareX] != Tree)
                            continue;

                        if (x - squareY < 0 || y + squareX >= yLimit)
                            continue;

                        if (treeMap[x - squareY, y + squareX] != Tree)
                            continue;

                        treeSquares++;
                    }
                }
            }
        }

        return treeSquares.ToString();
    }

    private async Task<char[,]> GetTreeMap(StreamReader inputReader)
    {
        var treeMapString = await inputReader.ReadToEndAsync();
        var treeMapLines = treeMapString.Split("\r\n");

        var treeMap = new char[treeMapLines[0].Length, treeMapLines.Length];

        for (var i = 0; i < treeMapLines.Length; i++)
        {
            var treeMapLine = treeMapLines[i];

            for (var j = 0; j < treeMapLine.Length; j++)
            {
                var element = treeMapLine[j];
                treeMap[j, i] = element;
            }
        }

        return treeMap;
    }
}