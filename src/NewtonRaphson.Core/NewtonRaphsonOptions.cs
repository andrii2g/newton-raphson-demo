namespace NewtonRaphson.Core;

/// <summary>Configures convergence thresholds and the iteration limit.</summary>
public sealed record NewtonRaphsonOptions
{
    /// <summary>Gets the maximum absolute residual considered converged.</summary>
    public double FunctionTolerance { get; init; } = 1e-12;

    /// <summary>Gets the scale-aware tolerance applied to an estimate step.</summary>
    public double StepTolerance { get; init; } = 1e-12;

    /// <summary>Gets the derivative magnitude at or below which an update is rejected.</summary>
    public double DerivativeTolerance { get; init; } = 1e-14;

    /// <summary>Gets the maximum number of Newton updates.</summary>
    public int MaximumIterations { get; init; } = 100;
}
