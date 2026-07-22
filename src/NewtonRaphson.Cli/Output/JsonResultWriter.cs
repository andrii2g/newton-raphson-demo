using System.Text.Json;
using System.Text.Json.Serialization;
using NewtonRaphson.Cli.Examples;
using NewtonRaphson.Core;

namespace NewtonRaphson.Cli.Output;

internal sealed class JsonResultWriter : IResultWriter
{
    private static readonly JsonSerializerOptions SerializerOptions = CreateOptions();

    public string Write(FunctionDefinition definition, double initialGuess, NewtonRaphsonOptions options, NewtonRaphsonResult result)
    {
        var report = new
        {
            Example = new { definition.Name, Function = definition.FunctionDisplay, Derivative = definition.DerivativeDisplay },
            Input = new
            {
                InitialGuess = initialGuess,
                options.FunctionTolerance,
                options.StepTolerance,
                options.DerivativeTolerance,
                options.MaximumIterations
            },
            Result = result
        };

        return JsonSerializer.Serialize(report, SerializerOptions) + Environment.NewLine;
    }

    private static JsonSerializerOptions CreateOptions()
    {
        var options = new JsonSerializerOptions
        {
            WriteIndented = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            NumberHandling = JsonNumberHandling.AllowNamedFloatingPointLiterals
        };
        options.Converters.Add(new JsonStringEnumConverter());
        return options;
    }
}
