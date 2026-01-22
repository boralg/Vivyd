using System.Reflection;
using Serilog;

namespace Sandbox;

public static class ResourceLoadingTest
{
    public static void Run()
    {
        Log.Information("Loading resource names...");
        var x = Assembly.GetExecutingAssembly().GetManifestResourceNames();

        Log.Information("Loaded {length} resource names: {1}", x.Length, string.Join(", ", x));
    }


    static string ReadResource(string name)
    {
        // Determine path
        var assembly = Assembly.GetExecutingAssembly();
        string resourcePath = name;
        // Format: "{Namespace}.{Folder}.{filename}.{Extension}"
        /*if (!name.StartsWith(nameof(SignificantDrawerCompiler)))
        {
            resourcePath = assembly.GetManifestResourceNames()
                .Single(str => str.EndsWith(name));
        }

        using (Stream stream = assembly.GetManifestResourceStream(resourcePath))
        using (StreamReader reader = new StreamReader(stream))
        {
            return reader.ReadToEnd();
        }*/

        return "";
    }
}