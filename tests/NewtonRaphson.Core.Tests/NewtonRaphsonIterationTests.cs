using NewtonRaphson.Core;

namespace NewtonRaphson.Core.Tests;

public sealed class NewtonRaphsonIterationTests
{
    [Fact]
    public void HistoryFollowsIterationInvariants()
    {
        const double initial = 1;
        var result = NewtonRaphsonSolver.Solve(x => (x * x) - 2, x => 2 * x, initial);

        Assert.Equal(initial, result.Iterations[0].Estimate);

        for (var index = 0; index < result.Iterations.Count; index++)
        {
            var iteration = result.Iterations[index];
            Assert.Equal(index, iteration.Number);

            if (iteration.Step is not null)
            {
                Assert.NotNull(iteration.NextEstimate);
                Assert.Equal(iteration.NextEstimate.Value - iteration.Estimate, iteration.Step.Value);

                if (index + 1 < result.Iterations.Count)
                {
                    Assert.Equal(iteration.NextEstimate, result.Iterations[index + 1].Estimate);
                }
            }
        }

        Assert.Equal(
            result.Iterations.Count(item =>
                item.Step is not null &&
                double.IsFinite(item.Step.Value) &&
                item.NextEstimate is not null &&
                double.IsFinite(item.NextEstimate.Value)),
            result.IterationCount);
    }

    [Fact]
    public void SolverHistoryCannotBeMutated()
    {
        var result = NewtonRaphsonSolver.Solve(x => x - 1, _ => 1, 0);
        var list = Assert.IsAssignableFrom<IList<NewtonRaphsonIteration>>(result.Iterations);

        Assert.Throws<NotSupportedException>(
            () => list.Add(new NewtonRaphsonIteration(99, 0, 0, null, null, null)));
    }

    [Theory]
    [InlineData(NewtonRaphsonStatus.MaximumIterationsReached)]
    [InlineData(NewtonRaphsonStatus.DerivativeTooSmall)]
    [InlineData(NewtonRaphsonStatus.NonFiniteFunctionValue)]
    [InlineData(NewtonRaphsonStatus.NonFiniteDerivative)]
    [InlineData(NewtonRaphsonStatus.NonFiniteStep)]
    [InlineData(NewtonRaphsonStatus.NonFiniteEstimate)]
    public void FailureResultReasonIsNone(NewtonRaphsonStatus status)
    {
        var result = new NewtonRaphsonResult(
            status,
            NewtonRaphsonConvergenceReason.None,
            0,
            1,
            0,
            Array.Empty<NewtonRaphsonIteration>());

        Assert.False(result.HasConverged);
        Assert.Equal(NewtonRaphsonConvergenceReason.None, result.ConvergenceReason);
    }
}
