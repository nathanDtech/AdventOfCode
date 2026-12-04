namespace AdventOfCode;

internal interface IDay
{
    int DayNumber { get; }

    Task<string> GetPartOneResult(StreamReader inputReader);
    Task<string> GetPartTwoResult(StreamReader inputReader);
}