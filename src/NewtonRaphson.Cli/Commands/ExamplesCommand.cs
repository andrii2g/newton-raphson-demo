using System.CommandLine;
using System.Globalization;
using NewtonRaphson.Cli.Examples;

namespace NewtonRaphson.Cli.Commands;

internal static class ExamplesCommand
{
    internal static Command Create(TextWriter output)
    {
        var command = new Command("examples", "List the predefined differentiable functions.");
        command.SetAction(_ =>
        {
            output.WriteLine($"{"NAME",-18} {"FUNCTION",-18} {"DERIVATIVE",-16} {"SUGGESTED INITIAL",-18} DESCRIPTION");

            foreach (var definition in FunctionCatalog.All)
            {
                output.WriteLine(
                    $"{definition.Name,-18} " +
                    $"{definition.FunctionDisplay,-18} " +
                    $"{definition.DerivativeDisplay,-16} " +
                    $"{definition.SuggestedInitialGuess.ToString("R", CultureInfo.InvariantCulture),-18} " +
                    definition.Description);
            }

            return CliExitCodes.Success;
        });
        return command;
    }
}
