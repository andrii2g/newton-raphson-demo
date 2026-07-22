using System.Globalization;
using System.Text.Json;
using NewtonRaphson.Cli.Examples;
using NewtonRaphson.Cli.Output;
using NewtonRaphson.Core;

namespace NewtonRaphson.Cli.Tests;

public sealed class OutputWriterTests
{
    [Fact]
    public void TextContainsInputIterationsAndResult()
    {
        var fixture = CreateFixture();
        var text = new ConsoleResultWriter().Write(
            fixture.Definition, 1, fixture.Options, fixture.Result);

        Assert.Contains("square-root-2", text);
        Assert.Contains("ITERATION", text);
        Assert.Contains("ESTIMATE", text);
        Assert.Contains("Status:", text);
        Assert.Contains("Convergence reason:", text);
    }

    [Fact]
    public void MarkdownContainsRequiredSectionsAndInvariantNumbers()
    {
        var originalCulture = CultureInfo.CurrentCulture;

        try
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("de-DE");
            var fixture = CreateFixture();
            var markdown = new MarkdownResultWriter().Write(
                fixture.Definition, 1.5, fixture.Options, fixture.Result);

            Assert.Contains("# Newton–Raphson Result", markdown);
            Assert.Contains("## Input", markdown);
            Assert.Contains("## Iterations", markdown);
            Assert.Contains("|---:|---:|---:|---:|---:|---:|", markdown);
            Assert.Contains("## Result", markdown);
            Assert.Contains("## Note", markdown);
            Assert.Contains("Convergence depends", markdown);
            Assert.Contains("1.5", markdown);
            Assert.DoesNotContain("1,5", markdown);
        }
        finally
        {
            CultureInfo.CurrentCulture = originalCulture;
        }
    }

    [Fact]
    public void JsonUsesCamelCaseStringEnumsAndMatchingIterationCount()
    {
        var fixture = CreateFixture();
        var json = new JsonResultWriter().Write(
            fixture.Definition, 1, fixture.Options, fixture.Result);

        using var document = JsonDocument.Parse(json);
        var result = document.RootElement.GetProperty("result");

        Assert.Equal("Converged", result.GetProperty("status").GetString());
        Assert.True(result.GetProperty("hasConverged").GetBoolean());
        Assert.Equal(
            result.GetProperty("iterationCount").GetInt32(),
            result.GetProperty("iterations").EnumerateArray().Count(item => item.GetProperty("step").ValueKind == JsonValueKind.Number && item.GetProperty("nextEstimate").ValueKind == JsonValueKind.Number));
        Assert.EndsWith(Environment.NewLine, json);
    }

    [Fact]
    public void JsonRepresentsNamedFloatingPointValues()
    {
        Assert.True(FunctionCatalog.TryGet("square-root-2", out var definition));
        var result = new NewtonRaphsonResult(
            NewtonRaphsonStatus.NonFiniteFunctionValue,
            NewtonRaphsonConvergenceReason.None,
            0,
            double.NaN,
            0,
            [new NewtonRaphsonIteration(0, 0, double.NaN, null, null, null)]);
        var json = new JsonResultWriter().Write(
            definition!, 0, new NewtonRaphsonOptions(), result);

        using var document = JsonDocument.Parse(json);
        Assert.Equal("NaN", document.RootElement.GetProperty("result").GetProperty("functionValue").GetString());
    }

    [Fact]
    public void ReportFileCreatesParentReplacesFileAndOmitsBom()
    {
        var directory = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
        var path = Path.Combine(directory, "nested", "report.md");

        try
        {
            ReportFile.Write(path, "old");
            ReportFile.Write(path, "new");

            Assert.Equal("new", File.ReadAllText(path));
            var bytes = File.ReadAllBytes(path);
            Assert.False(bytes.Length >= 3 && bytes[0] == 0xEF && bytes[1] == 0xBB && bytes[2] == 0xBF);
        }
        finally
        {
            if (Directory.Exists(directory))
            {
                Directory.Delete(directory, recursive: true);
            }
        }
    }

    [Fact]
    public void CliCreatesOutputParentAndConfirmsPath()
    {
        var directory = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
        var path = Path.Combine(directory, "nested", "report.json");

        try
        {
            using var output = new StringWriter(CultureInfo.InvariantCulture);
            using var error = new StringWriter(CultureInfo.InvariantCulture);
            var exitCode = CliApplication.Run(
                ["solve", "--example", "square-root-2", "--initial", "1", "--format", "json", "--output", path],
                output,
                error);

            Assert.Equal(0, exitCode);
            Assert.True(File.Exists(path));
            Assert.Contains("Wrote json report", output.ToString());
            Assert.Equal(string.Empty, error.ToString());
        }
        finally
        {
            if (Directory.Exists(directory))
            {
                Directory.Delete(directory, recursive: true);
            }
        }
    }

    [Fact]
    public void ExistingDirectoryOutputPathIsValidationError()
    {
        var directory = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(directory);

        try
        {
            using var output = new StringWriter(CultureInfo.InvariantCulture);
            using var error = new StringWriter(CultureInfo.InvariantCulture);
            var exitCode = CliApplication.Run(
                ["solve", "--example", "square-root-2", "--initial", "1", "--output", directory],
                output,
                error);

            Assert.Equal(1, exitCode);
            Assert.Contains("existing directory", error.ToString());
        }
        finally
        {
            Directory.Delete(directory);
        }
    }

    private static Fixture CreateFixture()
    {
        Assert.True(FunctionCatalog.TryGet("square-root-2", out var definition));
        var options = new NewtonRaphsonOptions();
        var result = NewtonRaphsonSolver.Solve(
            definition!.Function, definition.Derivative, 1, options);
        return new(definition, options, result);
    }

    private sealed record Fixture(
        FunctionDefinition Definition,
        NewtonRaphsonOptions Options,
        NewtonRaphsonResult Result);
}
