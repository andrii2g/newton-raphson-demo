using NewtonRaphson.Core;

namespace NewtonRaphson.Cli;

internal static class CliExitCodes
{
    internal const int Success = 0;
    internal const int UsageError = 1;
    internal const int MaximumIterations = 2;
    internal const int DerivativeTooSmall = 3;
    internal const int NonFiniteValue = 4;
    internal const int UnexpectedError = 10;

    internal static int FromStatus(NewtonRaphsonStatus status) => status switch
    {
        NewtonRaphsonStatus.Converged => Success,
        NewtonRaphsonStatus.MaximumIterationsReached => MaximumIterations,
        NewtonRaphsonStatus.DerivativeTooSmall => DerivativeTooSmall,
        NewtonRaphsonStatus.NonFiniteFunctionValue or
        NewtonRaphsonStatus.NonFiniteDerivative or
        NewtonRaphsonStatus.NonFiniteStep or
        NewtonRaphsonStatus.NonFiniteEstimate => NonFiniteValue,
        _ => UnexpectedError
    };
}
