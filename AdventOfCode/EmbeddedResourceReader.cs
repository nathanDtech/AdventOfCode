using System.Reflection;

namespace AdventOfCode;

public static class EmbeddedResourceReader
{
    public static string ReadEmbeddedResourceAsText(string resourceName)
    {
        using var resourceStream = ReadEmbeddedResourceStream(resourceName);
        using var resourceStreamReader = new StreamReader(resourceStream);
        return resourceStreamReader.ReadToEnd();
    }

    public static Stream ReadEmbeddedResourceStream(string resourceName)
    {
        var executingAssembly = Assembly.GetExecutingAssembly();
        var rootNamespace = executingAssembly.GetName().Name;

        var resourceFullName = $"{rootNamespace}.{resourceName}";

        return executingAssembly.GetManifestResourceStream(resourceFullName)
               ?? throw new InvalidOperationException($"Embedded resource '{resourceFullName}' not found.");
    }
}