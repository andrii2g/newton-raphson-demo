using System.Globalization;

namespace NewtonRaphson.Cli.Tests;

public sealed class SolveCommandTests
{
    [Fact]
    public void RootWithoutCommandReturnsUsageError()
    {
        var invocation = Invoke();

        Assert.Equal(1, invocation.ExitCode);
        Assert.Contains("A command is required", invocation.Error);
        Assert.Contains("Usage:", invocation.Error);
    }

    [Fact]
    public void ExamplesListsAllNames()
    {
        var invocation = Invoke("examples");

        Assert.Equal(0, invocation.ExitCode);
        Assert.Contains("square-root-2", invocation.Output);
        Assert.Contains("no-real-root", invocation.Output);
    }

    [Fact]
    public void MissingExampleFails()
    {
        Assert.Equal(1, Invoke("solve", "--initial", "1").ExitCode);
    }

    [Fact]
    public void MissingInitialEstimateFails()
    {
        Assert.Equal(1, Invoke("solve", "--example", "square-root-2").ExitCode);
    }

    [Fact]
    public void UnknownExampleSuggestsCatalog()
    {
        var invocation = Invoke("solve", "--example", "unknown", "--initial", "1");

        Assert.Equal(1, invocation.ExitCode);
        Assert.Contains("Run 'examples'", invocation.Error);
    }

    [Theory]
    [InlineData("--function-tolerance", "0")]
    [InlineData("--step-tolerance", "-1")]
    [InlineData("--derivative-tolerance", "-1")]
    [InlineData("--max-iterations", "0")]
    public void InvalidSolverOptionsFail(string option, string value)
    {
        var invocation = Invoke(
            "solve", "--example", "square-root-2", "--initial", "1", option, value);

        Assert.Equal(1, invocation.ExitCode);
    }

    [Theory]
    [InlineData("NaN")]
    [InlineData("Infinity")]
    [InlineData("-Infinity")]
    public void NonFiniteInitialEstimateFails(string value)
    {
        Assert.Equal(
            1,
            Invoke("solve", "--example", "square-root-2", "--initial", value).ExitCode);
    }

    [Fact]
    public void SuccessfulSolveReturnsZero()
    {
        var invocation = Invoke("solve", "--example", "square-root-2", "--initial", "1");

        Assert.Equal(0, invocation.ExitCode);
        Assert.Contains("Converged", invocation.Output);
    }

    [Fact]
    public void DerivativeFailureReturnsThreeAfterRendering()
    {
        var invocation = Invoke("solve", "--example", "derivative-zero", "--initial", "0");

        Assert.Equal(3, invocation.ExitCode);
        Assert.Contains("DerivativeTooSmall", invocation.Output);
    }

    [Fact]
    public void MaximumIterationsReturnsTwo()
    {
        var invocation = Invoke(
            "solve",
            "--example", "square-root-2",
            "--initial", "1",
            "--function-tolerance", "1e-300",
            "--step-tolerance", "1e-300",
            "--max-iterations", "1");

        Assert.Equal(2, invocation.ExitCode);
        Assert.Contains("MaximumIterationsReached", invocation.Output);
    }

    [Fact]
    public void FormatNamesAreCaseInsensitive()
    {
        var invocation = Invoke(
            "solve", "--example", "square-root-2", "--initial", "1", "--format", "JSON");

        Assert.Equal(0, invocation.ExitCode);
        Assert.Contains("Converged", invocation.Output);
    }

    [Fact]
    public void InvalidFormatFails()
    {
        Assert.Equal(
            1,
            Invoke("solve", "--example", "square-root-2", "--initial", "1", "--format", "xml").ExitCode);
    }

    [Fact]
    public void DecimalPointParsingIsInvariantUnderFrenchCulture()
    {
        var originalCulture = CultureInfo.CurrentCulture;

        try
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("fr-FR");
            var invocation = Invoke("solve", "--example", "cubic", "--initial", "1.5");
            Assert.Equal(0, invocation.ExitCode);
        }
        finally
        {
            CultureInfo.CurrentCulture = originalCulture;
        }
    }

    private static InvocationResult Invoke(params string[] args)
    {
        using var output = new StringWriter(CultureInfo.InvariantCulture);
        using var error = new StringWriter(CultureInfo.InvariantCulture);
        var exitCode = CliApplication.Run(args, output, error);
        return new(exitCode, output.ToString(), error.ToString());
    }

    private sealed record InvocationResult(int ExitCode, string Output, string Error);
}
