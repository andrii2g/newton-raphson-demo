namespace NewtonRaphson.Core;

/// <summary>Records one attempted Newton-Raphson iteration.</summary>
/// <param name="Number">The zero-based iteration number.</param>
/// <param name="Estimate">The estimate evaluated by this iteration.</param>
/// <param name="FunctionValue">The function value at <paramref name="Estimate"/>.</param>
/// <param name="DerivativeValue">The derivative value, or <see langword="null"/> when it was not evaluated.</param>
/// <param name="Step">The signed change <c>NextEstimate - Estimate</c>, or <see langword="null"/> when no step was formed.</param>
/// <param name="NextEstimate">The next estimate, or <see langword="null"/> when none was formed.</param>
public sealed record NewtonRaphsonIteration(
    int Number,
    double Estimate,
    double FunctionValue,
    double? DerivativeValue,
    double? Step,
    double? NextEstimate);
