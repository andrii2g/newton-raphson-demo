using NewtonRaphson.Core;

namespace NewtonRaphson.Core.Tests;

public sealed class NewtonRaphsonSolverFailureTests
{
    [Fact]
    public void ReportsImmediateDerivativeFailure()
    {
        var result = NewtonRaphsonSolver.Solve(
            x => (x * x * x) + 1,
            x => 3 * x * x,
            0);

        Assert.Equal(NewtonRaphsonStatus.DerivativeTooSmall, result.Status);
        Assert.Equal(NewtonRaphsonConvergenceReason.None, result.ConvergenceReason);
        Assert.Equal(0, result.IterationCount);
        var iteration = Assert.Single(result.Iterations);
        Assert.Equal(0, iteration.DerivativeValue);
        Assert.Null(iteration.Step);
    }

    [Fact]
    public void ExactZeroDerivativeFailsWhenToleranceIsZero()
    {
        var options = new NewtonRaphsonOptions { DerivativeTolerance = 0 };
        var result = NewtonRaphsonSolver.Solve(_ => 1, _ => 0, 0, options);

        Assert.Equal(NewtonRaphsonStatus.DerivativeTooSmall, result.Status);
    }

    [Fact]
    public void TinyNonzeroDerivativeCanProduceAnUpdateWhenToleranceIsZero()
    {
        var options = new NewtonRaphsonOptions
        {
            DerivativeTolerance = 0,
            FunctionTolerance = 1e-300,
            MaximumIterations = 1
        };
        var result = NewtonRaphsonSolver.Solve(_ => 1e-200, _ => 1e-200, 0, options);

        Assert.Equal(1, result.IterationCount);
    }

    [Fact]
    public void MaximumIterationsReturnsLatestEstimate()
    {
        var options = new NewtonRaphsonOptions
        {
            FunctionTolerance = 1e-300,
            StepTolerance = 1e-300,
            MaximumIterations = 1
        };
        var result = NewtonRaphsonSolver.Solve(x => (x * x) - 2, x => 2 * x, 1, options);

        Assert.Equal(NewtonRaphsonStatus.MaximumIterationsReached, result.Status);
        Assert.Equal(1, result.IterationCount);
        var iteration = Assert.Single(result.Iterations);
        Assert.Equal(iteration.NextEstimate, result.Estimate);
    }

    [Theory]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    public void ReportsNonFiniteInitialFunctionValue(double value)
    {
        var result = NewtonRaphsonSolver.Solve(_ => value, _ => 1, 0);

        Assert.Equal(NewtonRaphsonStatus.NonFiniteFunctionValue, result.Status);
        Assert.Equal(0, result.IterationCount);
        var iteration = Assert.Single(result.Iterations);
        Assert.Null(iteration.DerivativeValue);
    }

    [Theory]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    public void ReportsNonFiniteDerivative(double value)
    {
        var result = NewtonRaphsonSolver.Solve(_ => 1, _ => value, 0);

        Assert.Equal(NewtonRaphsonStatus.NonFiniteDerivative, result.Status);
        Assert.Equal(value, Assert.Single(result.Iterations).DerivativeValue);
    }

    [Fact]
    public void ReportsOverflowingCorrectionAsNonFiniteStep()
    {
        var options = new NewtonRaphsonOptions { DerivativeTolerance = 0 };
        var result = NewtonRaphsonSolver.Solve(_ => double.MaxValue, _ => double.Epsilon, 0, options);

        Assert.Equal(NewtonRaphsonStatus.NonFiniteStep, result.Status);
        var iteration = Assert.Single(result.Iterations);
        Assert.Null(iteration.Step);
        Assert.Null(iteration.NextEstimate);
    }

    [Fact]
    public void ReportsOverflowingNextEstimate()
    {
        var result = NewtonRaphsonSolver.Solve(
            _ => double.MaxValue,
            _ => -1,
            double.MaxValue);

        Assert.Equal(NewtonRaphsonStatus.NonFiniteEstimate, result.Status);
        var iteration = Assert.Single(result.Iterations);
        Assert.Null(iteration.Step);
        Assert.NotNull(iteration.NextEstimate);
        Assert.True(double.IsPositiveInfinity(iteration.NextEstimate.GetValueOrDefault()));
    }

    [Fact]
    public void NonFiniteFunctionAfterStepConvergenceIsReported()
    {
        var calls = 0;
        var result = NewtonRaphsonSolver.Solve(
            _ => calls++ == 0 ? 1e-13 : double.NaN,
            _ => 1,
            0,
            new NewtonRaphsonOptions { FunctionTolerance = 1e-14, StepTolerance = 1 });

        Assert.Equal(NewtonRaphsonStatus.NonFiniteFunctionValue, result.Status);
        Assert.Equal(1, result.IterationCount);
        Assert.True(double.IsNaN(result.FunctionValue));
    }

    [Fact]
    public void FunctionExceptionPropagates()
    {
        var sentinel = new SentinelException();

        var actual = Assert.Throws<SentinelException>(
            () => NewtonRaphsonSolver.Solve(_ => throw sentinel, _ => 1, 0));

        Assert.Same(sentinel, actual);
    }

    [Fact]
    public void DerivativeExceptionPropagates()
    {
        var sentinel = new SentinelException();

        var actual = Assert.Throws<SentinelException>(
            () => NewtonRaphsonSolver.Solve(_ => 1, _ => throw sentinel, 0));

        Assert.Same(sentinel, actual);
    }

    private sealed class SentinelException : Exception;
}
