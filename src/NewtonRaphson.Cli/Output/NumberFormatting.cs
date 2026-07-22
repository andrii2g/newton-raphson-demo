using System.Globalization;

namespace NewtonRaphson.Cli.Output;

internal static class NumberFormatting
{
    internal const string Missing = "—";

    internal static string Format(double value) => value.ToString("R", CultureInfo.InvariantCulture);

    internal static string Format(double? value) => value.HasValue ? Format(value.Value) : Missing;
}
