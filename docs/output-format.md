# Output Formats

The CLI supports `text`, `markdown`, and `json`. Without `--output`, it writes stdout. With `--output`, it creates missing parents and replaces the file as UTF-8 without BOM.

## Input fields

`example`, `function`, and `derivative` identify the catalog entry. `initialGuess` is the starting estimate. `functionTolerance`, `stepTolerance`, `derivativeTolerance`, and `maximumIterations` control the solve.

## Iteration fields

- `number`: zero-based attempted iteration.
- `estimate` and `functionValue`: evaluated estimate and residual.
- `derivativeValue`: derivative, or null/`—` when not evaluated.
- `step`: signed `nextEstimate - estimate`, or null/`—` when no finite update was produced.
- `nextEstimate`: produced estimate, or null/`—` when none was produced.

`Step` is not the correction `f/f'`; it has the opposite sign.

## Result fields

`status` identifies convergence or numerical failure. `convergenceReason` is a satisfied tolerance, no representable progress, or `None`. `hasConverged` is true only for `Converged`. `estimate` and `functionValue` are terminal values. `iterationCount` counts finite updates, while `iterations` contains full chronological history including terminal pre-update rows.

JSON uses camel-case properties, string enums, indented output, and named floating-point literals such as `"NaN"`. Every format ends with a newline.