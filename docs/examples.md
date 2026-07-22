# Examples

## Square root of 2

For (f(x)=x²-2), (f'(x)=2x), and (x_0=1):

| Update | Current | Next |
|---:|---:|---:|
| 0 | 1 | 1.5 |
| 1 | 1.5 | 1.4166666666666667 |
| 2 | 1.4166666666666667 | 1.4142156862745099 |

Further updates converge to approximately `1.4142135623730951`.

## Cosine fixed point

For (f(x)=cos(x)-x), (f'(x)=-sin(x)-1), and (x_0=1), the estimate converges to approximately `0.7390851332151607`, showing that the method is not limited to polynomials.

## Repeated root

For (f(x)=(x-1)²), (f'(x)=2(x-1)), and (x_0=2), each ordinary update halves the distance to the root. Convergence is linear rather than quadratic.

## Zero derivative

For (f(x)=x³+1), (f'(x)=3x²), and (x_0=0), the residual is `1` and derivative is `0`. The solver returns `DerivativeTooSmall` with zero updates and one terminal row.

~~~console
dotnet run --project src/NewtonRaphson.Cli -- examples
~~~