using System.Reflection;
using AdventOfCode;

var dayInstances = Assembly.GetExecutingAssembly().DefinedTypes
    .Where(x => !x.IsInterface && x.IsAssignableTo(typeof(IDay)))
    .Select(x => (IDay)Activator.CreateInstance(x)!)
    .OrderBy(x => x.DayNumber);

foreach (var day in dayInstances)
{
    string result;
    try
    {
        result = await day.GetPartOneResult();
    }
    catch (Exception e)
    {
        result = e.Message;
    }

    Console.WriteLine($"Day {day.DayNumber:D2} part 1: {result}");

    try
    {
        result = await day.GetPartTwoResult();
    }
    catch (Exception e)
    {
        result = e.Message;
    }

    Console.WriteLine($"Day {day.DayNumber:D2} part 2: {result}");

    Console.WriteLine();
}


Console.ReadLine();