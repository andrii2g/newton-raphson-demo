namespace NewtonRaphson.Core;

/// <summary>Finds roots of single-variable functions using the Newton-Raphson method.</summary>
public static class NewtonRaphsonSolver
{
    /// <summary>Runs the Newton-Raphson iteration from an initial estimate.</summary>
    /// <param name="function">The function whose root is sought.</param>
    /// <param name="derivative">The analytical derivative of <paramref name="function"/>.</param>
    /// <param name="initialGuess">The finite initial estimate.</param>
    /// <param name="options">Optional convergence thresholds and iteration limit.</param>
    /// <returns>A terminal result containing the full attempted-iteration history.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="function"/> or <paramref name="derivative"/> is null.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The initial estimate or an option is outside its permitted range.</exception>
    public static NewtonRaphsonResult Solve(
        Func<double, double> function,
        Func<double, double> derivative,
        double initialGuess,
        NewtonRaphsonOptions? options = null)
    {
        ArgumentNullException.ThrowIfNull(function);
        ArgumentNullException.ThrowIfNull(derivative);

        options ??= new NewtonRaphsonOptions();
        Validate(initialGuess, options);

        var iterations = new List<NewtonRaphsonIteration>(options.MaximumIterations);
        var current = initialGuess;
        var updatesProduced = 0;

        for (var number = 0; number < options.MaximumIterations; number++)
        {
            var functionValue = function(current);

            if (!double.IsFinite(functionValue))
            {
                iterations.Add(new(number, current, functionValue, null, null, null));
                return CreateResult(NewtonRaphsonStatus.NonFiniteFunctionValue, current, functionValue, updatesProduced, iterations);
            }

            if (Math.Abs(functionValue) <= options.FunctionTolerance)
            {
                iterations.Add(new(number, current, functionValue, null, null, null));
                return CreateResult(
                    NewtonRaphsonStatus.Converged,
                    current,
                    functionValue,
                    updatesProduced,
                    iterations,
                    NewtonRaphsonConvergenceReason.FunctionToleranceSatisfied);
            }

            var derivativeValue = derivative(current);

            if (!double.IsFinite(derivativeValue))
            {
                iterations.Add(new(number, current, functionValue, derivativeValue, null, null));
                return CreateResult(NewtonRaphsonStatus.NonFiniteDerivative, current, functionValue, updatesProduced, iterations);
            }

            if (Math.Abs(derivativeValue) <= options.DerivativeTolerance)
            {
                iterations.Add(new(number, current, functionValue, derivativeValue, null, null));
                return CreateResult(NewtonRaphsonStatus.DerivativeTooSmall, current, functionValue, updatesProduced, iterations);
            }

            var correction = functionValue / derivativeValue;

            if (!double.IsFinite(correction))
            {
                iterations.Add(new(number, current, functionValue, derivativeValue, null, null));
                return CreateResult(NewtonRaphsonStatus.NonFiniteStep, current, functionValue, updatesProduced, iterations);
            }

            var next = current - correction;

            if (!double.IsFinite(next))
            {
                iterations.Add(new(number, current, functionValue, derivativeValue, null, next));
                return CreateResult(NewtonRaphsonStatus.NonFiniteEstimate, current, functionValue, updatesProduced, iterations);
            }

            var step = next - current;

            if (!double.IsFinite(step))
            {
                iterations.Add(new(number, current, functionValue, derivativeValue, step, next));
                return CreateResult(NewtonRaphsonStatus.NonFiniteStep, current, functionValue, updatesProduced, iterations);
            }

            iterations.Add(new(number, current, functionValue, derivativeValue, step, next));
            updatesProduced++;

            if (next == current)
            {
                return CreateResult(
                    NewtonRaphsonStatus.Converged,
                    next,
                    functionValue,
                    updatesProduced,
                    iterations,
                    NewtonRaphsonConvergenceReason.NoRepresentableProgress);
            }

            if (Math.Abs(step) <= options.StepTolerance * Math.Max(1d, Math.Abs(next)))
            {
                var nextFunctionValue = function(next);

                if (!double.IsFinite(nextFunctionValue))
                {
                    return CreateResult(
                        NewtonRaphsonStatus.NonFiniteFunctionValue,
                        next,
                        nextFunctionValue,
                        updatesProduced,
                        iterations);
                }

                return CreateResult(
                    NewtonRaphsonStatus.Converged,
                    next,
                    nextFunctionValue,
                    updatesProduced,
                    iterations,
                    NewtonRaphsonConvergenceReason.StepToleranceSatisfied);
            }

            current = next;
        }

        var finalFunctionValue = function(current);
        var finalStatus = double.IsFinite(finalFunctionValue)
            ? NewtonRaphsonStatus.MaximumIterationsReached
            : NewtonRaphsonStatus.NonFiniteFunctionValue;

        return CreateResult(finalStatus, current, finalFunctionValue, updatesProduced, iterations);
    }

    private static void Validate(double initialGuess, NewtonRaphsonOptions options)
    {
        if (!double.IsFinite(initialGuess))
        {
            throw new ArgumentOutOfRangeException(nameof(initialGuess), "The initial guess must be finite.");
        }

        if (!double.IsFinite(options.FunctionTolerance) || options.FunctionTolerance <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(options.FunctionTolerance), "Function tolerance must be finite and greater than zero.");
        }

        if (!double.IsFinite(options.StepTolerance) || options.StepTolerance <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(options.StepTolerance), "Step tolerance must be finite and greater than zero.");
        }

        if (!double.IsFinite(options.DerivativeTolerance) || options.DerivativeTolerance < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(options.DerivativeTolerance), "Derivative tolerance must be finite and non-negative.");
        }

        if (options.MaximumIterations <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(options.MaximumIterations), "Maximum iterations must be greater than zero.");
        }
    }

    private static NewtonRaphsonResult CreateResult(
        NewtonRaphsonStatus status,
        double estimate,
        double functionValue,
        int iterationCount,
        List<NewtonRaphsonIteration> iterations,
        NewtonRaphsonConvergenceReason reason = NewtonRaphsonConvergenceReason.None)
    {
        return new(
            status,
            reason,
            estimate,
            functionValue,
            iterationCount,
            Array.AsReadOnly(iterations.ToArray()));
    }
}
