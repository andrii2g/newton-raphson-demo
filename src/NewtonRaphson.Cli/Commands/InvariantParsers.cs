using System.CommandLine.Parsing;
using System.Globalization;

namespace NewtonRaphson.Cli.Commands;

internal static class InvariantParsers
{
    internal static double ParseDouble(ArgumentResult result)
    {
        var token = result.Tokens.Single().Value;

        if (double.TryParse(token, NumberStyles.Float, CultureInfo.InvariantCulture, out var value))
        {
            return value;
        }

        result.AddError($"'{token}' is not a valid invariant-culture number.");
        return default;
    }

    internal static int ParseInt32(ArgumentResult result)
    {
        var token = result.Tokens.Single().Value;

        if (int.TryParse(token, NumberStyles.Integer, CultureInfo.InvariantCulture, out var value))
        {
            return value;
        }

        result.AddError($"'{token}' is not a valid integer.");
        return default;
    }
}
