using System.CommandLine;
using NewtonRaphson.Cli.Examples;
using NewtonRaphson.Cli.Output;
using NewtonRaphson.Core;

namespace NewtonRaphson.Cli.Commands;

internal static class SolveCommand
{
    internal static Command Create(TextWriter output, TextWriter error)
    {
        var exampleOption = new Option<string>("--example") { Description = "Name of a predefined example.", Required = true };
        var initialOption = new Option<double>("--initial") { Description = "Finite initial estimate.", Required = true, CustomParser = InvariantParsers.ParseDouble };
        var functionToleranceOption = new Option<double>("--function-tolerance")
        {
            Description = "Positive residual tolerance.",
            CustomParser = InvariantParsers.ParseDouble,
            DefaultValueFactory = _ => 1e-12
        };
        var stepToleranceOption = new Option<double>("--step-tolerance")
        {
            Description = "Positive scaled-step tolerance.",
            CustomParser = InvariantParsers.ParseDouble,
            DefaultValueFactory = _ => 1e-12
        };
        var derivativeToleranceOption = new Option<double>("--derivative-tolerance")
        {
            Description = "Non-negative derivative threshold.",
            CustomParser = InvariantParsers.ParseDouble,
            DefaultValueFactory = _ => 1e-14
        };
        var maximumIterationsOption = new Option<int>("--max-iterations")
        {
            Description = "Positive maximum number of Newton updates.",
            CustomParser = InvariantParsers.ParseInt32,
            DefaultValueFactory = _ => 100
        };
        var formatOption = new Option<string>("--format")
        {
            Description = "Output format: text, markdown, or json.",
            DefaultValueFactory = _ => "text"
        };
        var outputOption = new Option<string?>("--output", "-o") { Description = "Optional report file path." };

        var command = new Command("solve", "Solve one predefined example.");
        command.Options.Add(exampleOption);
        command.Options.Add(initialOption);
        command.Options.Add(functionToleranceOption);
        command.Options.Add(stepToleranceOption);
        command.Options.Add(derivativeToleranceOption);
        command.Options.Add(maximumIterationsOption);
        command.Options.Add(formatOption);
        command.Options.Add(outputOption);

        command.SetAction(parseResult => Execute(
            parseResult.GetRequiredValue(exampleOption),
            parseResult.GetRequiredValue(initialOption),
            parseResult.GetRequiredValue(functionToleranceOption),
            parseResult.GetRequiredValue(stepToleranceOption),
            parseResult.GetRequiredValue(derivativeToleranceOption),
            parseResult.GetRequiredValue(maximumIterationsOption),
            parseResult.GetRequiredValue(formatOption),
            parseResult.GetValue(outputOption),
            output,
            error));

        return command;
    }

    private static int Execute(
        string exampleName,
        double initialGuess,
        double functionTolerance,
        double stepTolerance,
        double derivativeTolerance,
        int maximumIterations,
        string formatName,
        string? outputPath,
        TextWriter output,
        TextWriter error)
    {
        if (!FunctionCatalog.TryGet(exampleName, out var definition))
        {
            error.WriteLine($"Unknown example '{exampleName}'. Run 'examples' to list available names.");
            return CliExitCodes.UsageError;
        }

        if (!double.IsFinite(initialGuess))
        {
            return ValidationError(error, "Initial estimate must be finite.");
        }

        if (!double.IsFinite(functionTolerance) || functionTolerance <= 0)
        {
            return ValidationError(error, "Function tolerance must be finite and greater than zero.");
        }

        if (!double.IsFinite(stepTolerance) || stepTolerance <= 0)
        {
            return ValidationError(error, "Step tolerance must be finite and greater than zero.");
        }

        if (!double.IsFinite(derivativeTolerance) || derivativeTolerance < 0)
        {
            return ValidationError(error, "Derivative tolerance must be finite and non-negative.");
        }

        if (maximumIterations <= 0)
        {
            return ValidationError(error, "Maximum iterations must be greater than zero.");
        }

        if (!Enum.TryParse<OutputFormat>(formatName, true, out var format))
        {
            return ValidationError(error, "Format must be text, markdown, or json.");
        }

        if (outputPath is not null && Directory.Exists(outputPath))
        {
            return ValidationError(error, "Output path must not identify an existing directory.");
        }

        var options = new NewtonRaphsonOptions
        {
            FunctionTolerance = functionTolerance,
            StepTolerance = stepTolerance,
            DerivativeTolerance = derivativeTolerance,
            MaximumIterations = maximumIterations
        };
        var result = NewtonRaphsonSolver.Solve(definition!.Function, definition.Derivative, initialGuess, options);
        var report = ResultWriterFactory.Create(format).Write(definition, initialGuess, options, result);

        try
        {
            if (outputPath is null)
            {
                output.Write(report);
            }
            else
            {
                ReportFile.Write(outputPath, report);
                output.WriteLine($"Wrote {formatName.ToLowerInvariant()} report to {outputPath}.");
            }
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
        {
            error.WriteLine($"Unable to write report: {exception.Message}");
            return CliExitCodes.UnexpectedError;
        }

        return CliExitCodes.FromStatus(result.Status);
    }

    private static int ValidationError(TextWriter error, string message)
    {
        error.WriteLine(message);
        return CliExitCodes.UsageError;
    }
}
