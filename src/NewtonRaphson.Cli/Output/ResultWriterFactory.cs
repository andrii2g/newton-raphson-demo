namespace NewtonRaphson.Cli.Output;

internal static class ResultWriterFactory
{
    internal static IResultWriter Create(OutputFormat format) => format switch
    {
        OutputFormat.Text => new ConsoleResultWriter(),
        OutputFormat.Markdown => new MarkdownResultWriter(),
        OutputFormat.Json => new JsonResultWriter(),
        _ => throw new ArgumentOutOfRangeException(nameof(format))
    };
}
