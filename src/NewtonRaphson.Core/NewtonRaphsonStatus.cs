namespace NewtonRaphson.Core;

/// <summary>Identifies the terminal state of a Newton-Raphson solve.</summary>
public enum NewtonRaphsonStatus
{
    /// <summary>A convergence criterion was satisfied.</summary>
    Converged,

    /// <summary>The configured update limit was exhausted.</summary>
    MaximumIterationsReached,

    /// <summary>The derivative was too small to form a permitted update.</summary>
    DerivativeTooSmall,

    /// <summary>A function evaluation was not finite.</summary>
    NonFiniteFunctionValue,

    /// <summary>A derivative evaluation was not finite.</summary>
    NonFiniteDerivative,

    /// <summary>A Newton correction or signed step was not finite.</summary>
    NonFiniteStep,

    /// <summary>The next estimate was not finite.</summary>
    NonFiniteEstimate
}
