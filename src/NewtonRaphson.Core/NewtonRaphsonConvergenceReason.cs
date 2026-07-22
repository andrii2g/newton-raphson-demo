namespace NewtonRaphson.Core;

/// <summary>Identifies the criterion responsible for convergence.</summary>
public enum NewtonRaphsonConvergenceReason
{
    /// <summary>No convergence criterion was satisfied.</summary>
    None,

    /// <summary>The absolute function value met the configured tolerance.</summary>
    FunctionToleranceSatisfied,

    /// <summary>The scaled estimate step met the configured tolerance.</summary>
    StepToleranceSatisfied,

    /// <summary>Floating-point arithmetic could not represent further progress.</summary>
    NoRepresentableProgress
}
