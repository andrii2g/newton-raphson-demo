# Newton–Raphson Demo

A compact implementation of Newton's method for finding a real root of a differentiable, single-variable function:

[
x_{n+1} = x_n - rac{f(x_n)}{f'(x_n)}
]

Geometrically, each update follows the tangent line at the current estimate to its x-axis intersection. Near a simple root and from a sufficiently good starting estimate, convergence is often quadratic. A poor estimate, zero derivative, repeated root, or function without a real root can instead cause slow convergence or failure.

## Build and test

~~~console
dotnet restore
dotnet format --verify-no-changes
dotnet build -c Release --no-restore
dotnet test -c Release --no-build
~~~

Tests use xUnit.net v3.2.2 with Microsoft Testing Platform and executable test projects.

## CLI

~~~console
dotnet run --project src/NewtonRaphson.Cli -- examples
dotnet run --project src/NewtonRaphson.Cli -- solve --example square-root-2 --initial 1
dotnet run --project src/NewtonRaphson.Cli -- solve --example cubic --initial 1.5 --format markdown --output artifacts/cubic.md
dotnet run --project src/NewtonRaphson.Cli -- solve --example cos-minus-x --initial 1 --format json
~~~

A successful result ends with:

~~~text
Status:              Converged
Convergence reason:  FunctionToleranceSatisfied
Estimate:            1.4142135623730951
Residual:            4.440892098500626E-16
Updates:             5
~~~

A numerical failure is still rendered before its status-specific exit code:

~~~text
Status:              DerivativeTooSmall
Convergence reason:  None
Estimate:            0
Residual:            1
Updates:             0
~~~

The `solve` command requires `--example` and `--initial`. Optional controls are `--function-tolerance`, `--step-tolerance`, `--derivative-tolerance`, `--max-iterations`, `--format`, and `--output`. Numeric parsing and rendering are invariant-culture; format names are case-insensitive.

### Built-in examples

| Name | Function | Derivative | Suggested initial | Lesson |
|---|---|---|---:|---|
| `square-root-2` | `x² - 2` | `2x` | 1 | Fast convergence to √2. |
| `square-root-10` | `x² - 10` | `2x` | 3 | Same formulation for another radical. |
| `cubic` | `x³ - x - 2` | `3x² - 1` | 1.5 | Typical nonlinear polynomial root. |
| `cos-minus-x` | `cos(x) - x` | `-sin(x) - 1` | 1 | Transcendental fixed-point root. |
| `multiple-root` | `(x - 1)²` | `2(x - 1)` | 2 | Linear rather than quadratic convergence. |
| `derivative-zero` | `x³ + 1` | `3x²` | 0 | Immediate derivative-too-small failure. |
| `no-real-root` | `x² + 1` | `2x` | 1 | Demonstrates lack of guaranteed real convergence. |

## Core API

~~~csharp
using NewtonRaphson.Core;

var result = NewtonRaphsonSolver.Solve(
    x => (x * x) - 2,
    x => 2 * x,
    initialGuess: 1,
    new NewtonRaphsonOptions
    {
        FunctionTolerance = 1e-12,
        StepTolerance = 1e-12,
        DerivativeTolerance = 1e-14,
        MaximumIterations = 100
    });

Console.WriteLine(result.Estimate);
~~~

The result contains a typed status, convergence reason, terminal estimate and residual, update count, and immutable history. Invalid inputs and delegate exceptions remain exceptions.

## Convergence and architecture

Newton's method is local, not globally convergent. This implementation stops on a small residual, scale-aware small step, no representable progress, or the iteration limit, and explicitly reports small derivatives and non-finite states.

`NewtonRaphson.Core` is dependency-free and owns validation and iteration. `NewtonRaphson.Cli` owns the fixed catalog, parsing, reports, file output, and exit codes. See [algorithm details](docs/algorithm.md), [worked examples](docs/examples.md), and [output fields](docs/output-format.md).
