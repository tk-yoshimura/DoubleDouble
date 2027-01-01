# Round the tiny inverse error function term before scaling

## Issue details

Let `e = double.Epsilon` and `x = 4503599627370477e`. `InverseErf(x)` returned `3991211251234725e`. The leading term `sqrt(π) x / 2` rounds to `3991211251234724e`. The cubic term is far below a single subnormal unit at this scale. Evaluating the leading product and its correction at subnormal scale can round the words before they are combined. [Regression test](../DoubleDoubleTest/DDouble/ErrorFunctionTests.cs#L645) · [Implementation](../DoubleDouble/DDouble/DDouble_inverf.cs#L62) · [NIST DLMF inverse error function series](https://dlmf.nist.gov/7.17.E2)

## Issue level C

The error affects the last representable digit for tiny inputs to `InverseErf` and the corresponding offsets from one in `InverseErfc`.

## Fix difficulty D

The existing linear coefficient and binary scaling and rounding operations are sufficient in the tiny range.

## Proposed fix

Evaluate the linear term in binary64 subnormal units for tiny arguments. Round the product before restoring the original exponent. Verify both input signs and both public functions.

## Resolution status

Resolved. The shared near-zero evaluator computes the linear term in subnormal units and rounds before scaling back. Tests verify both signs and both public functions. The 88 focused Debug cases and all 1,201 Debug cases across the two test projects passed. Coverlet measured 4/4 branches for the shared evaluator, up from 2/2. [Coverage report](./COVERAGE_REPORT.md)
