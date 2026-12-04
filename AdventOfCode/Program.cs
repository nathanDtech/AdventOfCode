using System.Reflection;
using AdventOfCode;

var dayInstances = Assembly.GetExecutingAssembly().DefinedTypes
    .Where(x => !x.IsInterface && x.IsAssignableTo(typeof(IDay)))
    .Select(x => (IDay)Activator.CreateInstance(x)!)
    .OrderBy(x => x.DayNumber);

foreach (var day in dayInstances)
{
    var dayNamespace = day.GetType().Namespace!;
    await using var dayResourceStream = EmbeddedResourceReader.GetDayPuzzleInputStream(dayNamespace);
    var streamReader = new StreamReader(dayResourceStream, leaveOpen: true);

    string result;
    try
    {
        result = await day.GetPartOneResult(streamReader);
    }
    catch (Exception e)
    {
        result = e.Message;
    }

    Console.WriteLine($"Day {day.DayNumber:D2} part 1: {result}");

    dayResourceStream.Position = 0;
    streamReader.DiscardBufferedData();

    try
    {
        result = await day.GetPartTwoResult(streamReader);
    }
    catch (Exception e)
    {
        result = e.Message;
    }

    Console.WriteLine($"Day {day.DayNumber:D2} part 2: {result}");

    Console.WriteLine();
}


Console.ReadLine();