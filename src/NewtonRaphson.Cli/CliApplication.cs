using System.CommandLine;
using NewtonRaphson.Cli.Commands;

namespace NewtonRaphson.Cli;

internal static class CliApplication
{
    internal static RootCommand Create(TextWriter output, TextWriter error)
    {
        var root = new RootCommand("Educational Newton–Raphson root-finding demonstration.");
        root.Subcommands.Add(ExamplesCommand.Create(output));
        root.Subcommands.Add(SolveCommand.Create(output, error));
        root.SetAction(_ =>
        {
            error.WriteLine("A command is required.");
            error.WriteLine("Usage: newton-raphson <examples|solve> [options]");
            error.WriteLine("Run with --help for complete command help.");
            return CliExitCodes.UsageError;
        });
        return root;
    }

    internal static int Run(string[] args, TextWriter output, TextWriter error) =>
        Create(output, error).Parse(args).Invoke();
}
