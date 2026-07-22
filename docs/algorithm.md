# Newton–Raphson Algorithm

Newton's method replaces a differentiable function near the current estimate with its tangent line:

[
x_{n+1} = x_n - rac{f(x_n)}{f'(x_n)}
]

The public `Step` is `next - current`, the negative of the correction `f/f'`.

## Convergence

Near a simple root and with a sufficiently accurate starting estimate, convergence is usually quadratic. At a repeated root, the unmodified method generally converges only linearly.

The solver checks both `abs(f(x)) <= FunctionTolerance` and `abs(step) <= StepTolerance * max(1, abs(next))`. Exact equality between estimates is separately reported as no representable floating-point progress.

## Failure controls

A zero or small derivative makes an update unreliable, so the derivative threshold is checked before division. Function values, derivatives, corrections, next estimates, and steps are checked for finiteness in their normative order.

The method can cycle or diverge, so an iteration limit is mandatory. Numerical failures are typed results; invalid inputs and delegate exceptions remain exceptions. See [ALGORITHM_SPEC.md](ALGORITHM_SPEC.md) for the exact state machine.