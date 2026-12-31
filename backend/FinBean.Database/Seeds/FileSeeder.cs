using System.Reflection;

namespace FinBean.Database.Seeds;

public class FileSeeder
{
    private static readonly Assembly Assembly = typeof(FileSeeder).Assembly;

    public static string ReadSeed(string fileName)
    {
        // Embedded resource names are "<RootNamespace>.<folder>.<file>", e.g.
        // "FinBean.Database.Seeds.1_InitialAnxietySituations.sql".
        var resourceName = $"{typeof(FileSeeder).Namespace}.{fileName}";

        using var stream = Assembly.GetManifestResourceStream(resourceName);
        if (stream == null)
            throw new FileNotFoundException(
                $"Embedded seed '{fileName}' not found. Available: {string.Join(", ", Assembly.GetManifestResourceNames())}");

        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }
}