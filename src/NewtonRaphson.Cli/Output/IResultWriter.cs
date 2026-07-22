using NewtonRaphson.Cli.Examples;
using NewtonRaphson.Core;

namespace NewtonRaphson.Cli.Output;

internal interface IResultWriter
{
    string Write(FunctionDefinition definition, double initialGuess, NewtonRaphsonOptions options, NewtonRaphsonResult result);
}
