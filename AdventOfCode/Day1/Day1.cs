namespace AdventOfCode.Day1;

internal class Day1 : IDay
{
    public int DayNumber => 1;

    public async Task<string> GetPartOneResult(StreamReader inputReader)
    {
        var numberDic = await ReadNumberCounts(inputReader);

        var topThreeNumbers = numberDic.OrderByDescending(x => x.Value)
            .Take(3)
            .Select(x => x.Key);

        var result = Multiply(topThreeNumbers);
        return result.ToString();
    }

    public async Task<string> GetPartTwoResult(StreamReader inputReader)
    {
        var numberDic = await ReadNumberCounts(inputReader);

        var bottomThreeNumbers = numberDic.OrderBy(x => x.Value)
            .Take(3)
            .Select(x => x.Key);

        var result = Multiply(bottomThreeNumbers);
        return result.ToString();
    }

    private int Multiply(IEnumerable<int> numbers)
    {
        var result = 1;

        foreach (var number in numbers)
            result *= number;

        return result;
    }

    private async Task<Dictionary<int, int>> ReadNumberCounts(StreamReader inputReader)
    {
        var numberDic = new Dictionary<int, int>();

        while (true)
        {
            var line = await inputReader.ReadLineAsync();
            if (line is null)
                break;

            var number = int.Parse(line);

            numberDic.TryAdd(number, 0);
            numberDic[number] += 1;
        }

        return numberDic;
    }
}
