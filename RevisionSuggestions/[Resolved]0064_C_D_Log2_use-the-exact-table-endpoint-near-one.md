# Use the exact table endpoint near one in Log2

## Issue details

For `x = double.BitDecrement(1d)`, `Log2(x)` returned about `-1.6017132519074589745e-16`. An independent logarithmic series gives about `-1.6017132519074589319e-16`, a relative discrepancy of `2.66e-17`. Truncating the lookup coordinate chooses the penultimate anchor. The small final result is then formed by adding a correction to a larger offset of opposite sign. [Regression test](../DoubleDoubleTest/DDouble/LogFunctionTests.cs#L27) · [Implementation](../DoubleDouble/DDouble/DDouble_log.cs#L21) · [NIST DLMF logarithmic series](https://dlmf.nist.gov/4.6)

## Issue level C

The cancellation reduces relative accuracy for arguments immediately below one.

## Fix difficulty D

The lookup already contains both endpoint values and its correction is centered on the selected anchor.

## Proposed fix

Use the exact endpoint in the upper half of the final lookup interval. For inputs just below one, the endpoint contributes one, which cancels the exponent of minus one exactly before adding the small correction. Verify both endpoint values, sparse offsets, and the table joins and midpoints.

## Resolution status

Resolved. Log2 uses the exact terminal entry in the upper half of the final lookup interval. Regression tests verify the result just below one against the logarithmic series with a relative tolerance of `4e-31`, and exercise both sides of the lookup midpoint. All 100 focused Debug tests and all 1,171 Debug tests across both projects passed. Coverlet measured 10/10 branches for Log2, up from 8/8 before the added condition.
