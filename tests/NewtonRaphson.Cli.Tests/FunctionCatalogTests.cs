using NewtonRaphson.Cli.Examples;

namespace NewtonRaphson.Cli.Tests;

public sealed class FunctionCatalogTests
{
    private static readonly string[] ExpectedNames =
    [
        "square-root-2",
        "square-root-10",
        "cubic",
        "cos-minus-x",
        "multiple-root",
        "derivative-zero",
        "no-real-root"
    ];

    [Fact]
    public void CatalogContainsExactlyTheRequiredOrderedNames()
    {
        Assert.Equal(ExpectedNames, FunctionCatalog.All.Select(item => item.Name));
        Assert.Equal(7, FunctionCatalog.All.Count);
    }

    [Fact]
    public void NamesAreUniqueIgnoringCase()
    {
        Assert.Equal(
            FunctionCatalog.All.Count,
            FunctionCatalog.All.Select(item => item.Name).Distinct(StringComparer.OrdinalIgnoreCase).Count());
    }

    [Fact]
    public void LookupIsCaseInsensitive()
    {
        Assert.True(FunctionCatalog.TryGet("SQUARE-ROOT-2", out var definition));
        Assert.Equal("square-root-2", definition!.Name);
    }

    [Fact]
    public void UnknownLookupFailsCleanly()
    {
        Assert.False(FunctionCatalog.TryGet("unknown", out var definition));
        Assert.Null(definition);
    }

    [Fact]
    public void SuggestedInitialGuessesAreFinite()
    {
        Assert.All(FunctionCatalog.All, item => Assert.True(double.IsFinite(item.SuggestedInitialGuess)));
    }

    [Theory]
    [InlineData("square-root-2", 2, 2)]
    [InlineData("square-root-10", 3, -1)]
    [InlineData("cubic", 2, 4)]
    [InlineData("cos-minus-x", 0, 1)]
    [InlineData("multiple-root", 2, 1)]
    [InlineData("derivative-zero", 0, 1)]
    [InlineData("no-real-root", 0, 1)]
    public void FunctionDelegatesProduceExpectedValues(string name, double input, double expected)
    {
        Assert.True(FunctionCatalog.TryGet(name, out var definition));
        Assert.Equal(expected, definition!.Function(input), 12);
        Assert.True(double.IsFinite(definition.Derivative(input)));
    }
}
