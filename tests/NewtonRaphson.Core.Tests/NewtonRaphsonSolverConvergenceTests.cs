using NewtonRaphson.Core;

namespace NewtonRaphson.Core.Tests;

public sealed class NewtonRaphsonSolverConvergenceTests
{
    [Fact]
    public void FindsSquareRootOfTwo()
    {
        var result = NewtonRaphsonSolver.Solve(x => (x * x) - 2, x => 2 * x, 1);

        Assert.Equal(NewtonRaphsonStatus.Converged, result.Status);
        TestMath.Equal(Math.Sqrt(2), result.Estimate, 1e-12);
        Assert.NotEmpty(result.Iterations);
        Assert.True(result.IterationCount > 0);
    }

    [Fact]
    public void FindsSquareRootOfTen()
    {
        var result = NewtonRaphsonSolver.Solve(x => (x * x) - 10, x => 2 * x, 3);

        TestMath.Equal(Math.Sqrt(10), result.Estimate, 1e-12);
    }

    [Fact]
    public void FindsCubicRoot()
    {
        var result = NewtonRaphsonSolver.Solve(
            x => (x * x * x) - x - 2,
            x => (3 * x * x) - 1,
            1.5);

        TestMath.Equal(1.5213797068045676, result.Estimate, 1e-12);
    }

    [Fact]
    public void FindsCosineFixedPoint()
    {
        var result = NewtonRaphsonSolver.Solve(
            x => Math.Cos(x) - x,
            x => -Math.Sin(x) - 1,
            1);

        TestMath.Equal(0.7390851332151607, result.Estimate, 1e-12);
    }

    [Fact]
    public void AlreadyConvergedGuessDoesNotEvaluateDerivative()
    {
        var result = NewtonRaphsonSolver.Solve(
            x => x - 3,
            _ => throw new InvalidOperationException("Derivative should not be evaluated."),
            3);

        Assert.Equal(NewtonRaphsonConvergenceReason.FunctionToleranceSatisfied, result.ConvergenceReason);
        Assert.Equal(0, result.IterationCount);
        var iteration = Assert.Single(result.Iterations);
        Assert.Null(iteration.DerivativeValue);
        Assert.Null(iteration.Step);
        Assert.Null(iteration.NextEstimate);
    }

    [Fact]
    public void RepeatedRootConvergesMoreSlowlyThanSimpleRoot()
    {
        var repeated = NewtonRaphsonSolver.Solve(
            x => (x - 1) * (x - 1),
            x => 2 * (x - 1),
            2);
        var simple = NewtonRaphsonSolver.Solve(x => x - 1, _ => 1, 2);

        TestMath.Equal(1, repeated.Estimate, 1e-6);
        Assert.True(repeated.IterationCount > simple.IterationCount);
    }

    [Fact]
    public void FindsNegativeRoot()
    {
        var result = NewtonRaphsonSolver.Solve(x => (x * x) - 9, x => 2 * x, -4);

        TestMath.Equal(-3, result.Estimate, 1e-12);
    }

    [Fact]
    public void NoRepresentableProgressConvergesWithoutReevaluatingFunction()
    {
        var evaluations = 0;
        var result = NewtonRaphsonSolver.Solve(
            _ =>
            {
                evaluations++;
                return 1;
            },
            _ => 1e20,
            1e20);

        Assert.Equal(NewtonRaphsonConvergenceReason.NoRepresentableProgress, result.ConvergenceReason);
        Assert.Equal(1, result.IterationCount);
        Assert.Equal(1, evaluations);
        Assert.Equal(1e20, result.Estimate);
    }
}
