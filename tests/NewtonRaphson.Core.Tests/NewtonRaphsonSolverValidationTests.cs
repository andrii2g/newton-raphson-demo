using NewtonRaphson.Core;

namespace NewtonRaphson.Core.Tests;

public sealed class NewtonRaphsonSolverValidationTests
{
    public static TheoryData<double> NonFiniteValues => new()
    {
        double.NaN,
        double.PositiveInfinity,
        double.NegativeInfinity
    };

    public static TheoryData<double> NonPositiveOrNonFiniteValues => new()
    {
        0,
        -1,
        double.NaN,
        double.PositiveInfinity,
        double.NegativeInfinity
    };

    public static TheoryData<double> NegativeOrNonFiniteValues => new()
    {
        -1,
        double.NaN,
        double.PositiveInfinity,
        double.NegativeInfinity
    };

    [Fact]
    public void DefaultOptionsMatchSpecification()
    {
        var options = new NewtonRaphsonOptions();

        Assert.Equal(1e-12, options.FunctionTolerance);
        Assert.Equal(1e-12, options.StepTolerance);
        Assert.Equal(1e-14, options.DerivativeTolerance);
        Assert.Equal(100, options.MaximumIterations);
    }

    [Fact]
    public void NullFunctionReportsParameterName()
    {
        var exception = Assert.Throws<ArgumentNullException>(
            () => NewtonRaphsonSolver.Solve(null!, _ => 1, 0));

        Assert.Equal("function", exception.ParamName);
    }

    [Fact]
    public void NullDerivativeReportsParameterName()
    {
        var exception = Assert.Throws<ArgumentNullException>(
            () => NewtonRaphsonSolver.Solve(_ => 1, null!, 0));

        Assert.Equal("derivative", exception.ParamName);
    }

    [Theory]
    [MemberData(nameof(NonFiniteValues))]
    public void NonFiniteInitialGuessIsRejected(double value)
    {
        var exception = Assert.Throws<ArgumentOutOfRangeException>(
            () => NewtonRaphsonSolver.Solve(_ => 1, _ => 1, value));

        Assert.Equal("initialGuess", exception.ParamName);
    }

    [Theory]
    [MemberData(nameof(NonPositiveOrNonFiniteValues))]
    public void InvalidFunctionToleranceIsRejected(double value)
    {
        var options = new NewtonRaphsonOptions { FunctionTolerance = value };
        var exception = Assert.Throws<ArgumentOutOfRangeException>(
            () => NewtonRaphsonSolver.Solve(_ => 1, _ => 1, 0, options));

        Assert.Equal("FunctionTolerance", exception.ParamName);
    }

    [Theory]
    [MemberData(nameof(NonPositiveOrNonFiniteValues))]
    public void InvalidStepToleranceIsRejected(double value)
    {
        var options = new NewtonRaphsonOptions { StepTolerance = value };
        var exception = Assert.Throws<ArgumentOutOfRangeException>(
            () => NewtonRaphsonSolver.Solve(_ => 1, _ => 1, 0, options));

        Assert.Equal("StepTolerance", exception.ParamName);
    }

    [Theory]
    [MemberData(nameof(NegativeOrNonFiniteValues))]
    public void InvalidDerivativeToleranceIsRejected(double value)
    {
        var options = new NewtonRaphsonOptions { DerivativeTolerance = value };
        var exception = Assert.Throws<ArgumentOutOfRangeException>(
            () => NewtonRaphsonSolver.Solve(_ => 1, _ => 1, 0, options));

        Assert.Equal("DerivativeTolerance", exception.ParamName);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void InvalidMaximumIterationsIsRejected(int value)
    {
        var options = new NewtonRaphsonOptions { MaximumIterations = value };
        var exception = Assert.Throws<ArgumentOutOfRangeException>(
            () => NewtonRaphsonSolver.Solve(_ => 1, _ => 1, 0, options));

        Assert.Equal("MaximumIterations", exception.ParamName);
    }

    [Fact]
    public void ZeroDerivativeToleranceIsAccepted()
    {
        var options = new NewtonRaphsonOptions { DerivativeTolerance = 0 };
        var result = NewtonRaphsonSolver.Solve(x => x - 1, _ => 1, 0, options);

        Assert.True(result.HasConverged);
    }
}
