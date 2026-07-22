namespace NewtonRaphson.Cli.Examples;

internal sealed record FunctionDefinition(
    string Name,
    string FunctionDisplay,
    string DerivativeDisplay,
    double SuggestedInitialGuess,
    string Description,
    Func<double, double> Function,
    Func<double, double> Derivative);
