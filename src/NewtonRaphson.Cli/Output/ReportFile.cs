using System.Text;

namespace NewtonRaphson.Cli.Output;

internal static class ReportFile
{
    internal static void Write(string path, string content)
    {
        if (Directory.Exists(path))
        {
            throw new ArgumentException("The output path identifies an existing directory.", nameof(path));
        }

        var fullPath = Path.GetFullPath(path);
        var parent = Path.GetDirectoryName(fullPath);

        if (!string.IsNullOrEmpty(parent))
        {
            Directory.CreateDirectory(parent);
        }

        File.WriteAllText(fullPath, content, new UTF8Encoding(false));
    }
}
