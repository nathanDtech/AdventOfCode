using System.Reflection;

namespace AdventOfCode;

public static class EmbeddedResourceReader
{
    public static Stream GetDayPuzzleInputStream(string dayNamespace)
    {
        var executingAssembly = Assembly.GetExecutingAssembly();
        var resourceNames = executingAssembly.GetManifestResourceNames();

        var resourceNameForDay = resourceNames.FirstOrDefault(x => x.StartsWith(dayNamespace) && x.EndsWith(".txt"))
            ?? throw new InvalidOperationException($"Embedded resource not found in '{dayNamespace}'.");

        return executingAssembly.GetManifestResourceStream(resourceNameForDay)!;
    }
}