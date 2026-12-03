namespace AdventOfCode;

internal interface IDay
{
    int DayNumber { get; }

    ValueTask<string> GetPartOneResult();
    ValueTask<string> GetPartTwoResult();
}