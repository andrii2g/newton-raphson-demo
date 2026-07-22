using System.Text;
using NewtonRaphson.Cli.Examples;
using NewtonRaphson.Core;

namespace NewtonRaphson.Cli.Output;

internal sealed class MarkdownResultWriter : IResultWriter
{
    public string Write(FunctionDefinition definition, double initialGuess, NewtonRaphsonOptions options, NewtonRaphsonResult result)
    {
        var output = new StringBuilder();
        output.AppendLine("# Newton–Raphson Result");
        output.AppendLine();
        output.AppendLine("## Input");
        output.AppendLine();
        output.AppendLine("| Field | Value |");
        output.AppendLine("|---|---|");
        output.AppendLine($"| Example | {definition.Name} |");
        output.AppendLine($"| Function | {definition.FunctionDisplay} |");
        output.AppendLine($"| Derivative | {definition.DerivativeDisplay} |");
        output.AppendLine($"| Initial guess | {NumberFormatting.Format(initialGuess)} |");
        output.AppendLine($"| Function tolerance | {NumberFormatting.Format(options.FunctionTolerance)} |");
        output.AppendLine($"| Step tolerance | {NumberFormatting.Format(options.StepTolerance)} |");
        output.AppendLine($"| Derivative tolerance | {NumberFormatting.Format(options.DerivativeTolerance)} |");
        output.AppendLine($"| Maximum iterations | {options.MaximumIterations} |");
        output.AppendLine();
        output.AppendLine("## Iterations");
        output.AppendLine();
        output.AppendLine("| Iteration | Estimate | f(x) | f'(x) | Step | Next estimate |");
        output.AppendLine("|---:|---:|---:|---:|---:|---:|");

        foreach (var iteration in result.Iterations)
        {
            output.AppendLine(
                $"| {iteration.Number} | {NumberFormatting.Format(iteration.Estimate)} | " +
                $"{NumberFormatting.Format(iteration.FunctionValue)} | " +
                $"{NumberFormatting.Format(iteration.DerivativeValue)} | " +
                $"{NumberFormatting.Format(iteration.Step)} | " +
                $"{NumberFormatting.Format(iteration.NextEstimate)} |");
        }

        output.AppendLine();
        output.AppendLine("## Result");
        output.AppendLine();
        output.AppendLine("| Field | Value |");
        output.AppendLine("|---|---|");
        output.AppendLine($"| Status | {result.Status} |");
        output.AppendLine($"| Convergence reason | {result.ConvergenceReason} |");
        output.AppendLine($"| Estimate | {NumberFormatting.Format(result.Estimate)} |");
        output.AppendLine($"| Residual | {NumberFormatting.Format(result.FunctionValue)} |");
        output.AppendLine($"| Updates | {result.IterationCount} |");
        output.AppendLine();
        output.AppendLine("## Note");
        output.AppendLine();
        output.AppendLine("Convergence depends on the function and initial estimate; Newton–Raphson can converge slowly, diverge, or fail near a zero derivative.");
        return output.ToString();
    }
}
