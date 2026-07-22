namespace NewtonRaphson.Core;

/// <summary>Contains the terminal state and complete history of a solve.</summary>
/// <param name="Status">The terminal solver status.</param>
/// <param name="ConvergenceReason">The convergence criterion, or <see cref="NewtonRaphsonConvergenceReason.None"/> for failure.</param>
/// <param name="Estimate">The terminal estimate.</param>
/// <param name="FunctionValue">The function value associated with the terminal estimate.</param>
/// <param name="IterationCount">The number of finite Newton updates produced.</param>
/// <param name="Iterations">The chronological iteration history.</param>
public sealed record NewtonRaphsonResult(
    NewtonRaphsonStatus Status,
    NewtonRaphsonConvergenceReason ConvergenceReason,
    double Estimate,
    double FunctionValue,
    int IterationCount,
    IReadOnlyList<NewtonRaphsonIteration> Iterations)
{
    /// <summary>Gets a value indicating whether the solver converged.</summary>
    public bool HasConverged => Status == NewtonRaphsonStatus.Converged;
}
