using System.Text;
using NewtonRaphson.Cli.Examples;
using NewtonRaphson.Core;

namespace NewtonRaphson.Cli.Output;

internal sealed class ConsoleResultWriter : IResultWriter
{
    public string Write(FunctionDefinition definition, double initialGuess, NewtonRaphsonOptions options, NewtonRaphsonResult result)
    {
        var output = new StringBuilder();
        output.AppendLine("Newton–Raphson Method");
        output.AppendLine($"Example:        {definition.Name}");
        output.AppendLine($"Function:       {definition.FunctionDisplay}");
        output.AppendLine($"Derivative:     {definition.DerivativeDisplay}");
        output.AppendLine($"Initial guess:  {NumberFormatting.Format(initialGuess)}");
        output.AppendLine();
        output.AppendLine($"{"ITERATION",-10} {"ESTIMATE",-22} {"F(X)",-22} {"F'(X)",-22} {"STEP",-22} {"NEXT",-22}");

        foreach (var iteration in result.Iterations)
        {
            output.AppendLine(
                $"{iteration.Number,-10} " +
                $"{NumberFormatting.Format(iteration.Estimate),-22} " +
                $"{NumberFormatting.Format(iteration.FunctionValue),-22} " +
                $"{NumberFormatting.Format(iteration.DerivativeValue),-22} " +
                $"{NumberFormatting.Format(iteration.Step),-22} " +
                $"{NumberFormatting.Format(iteration.NextEstimate),-22}");
        }

        output.AppendLine();
        output.AppendLine($"Status:              {result.Status}");
        output.AppendLine($"Convergence reason:  {result.ConvergenceReason}");
        output.AppendLine($"Estimate:            {NumberFormatting.Format(result.Estimate)}");
        output.AppendLine($"Residual:            {NumberFormatting.Format(result.FunctionValue)}");
        output.AppendLine($"Updates:             {result.IterationCount}");
        return output.ToString();
    }
}
