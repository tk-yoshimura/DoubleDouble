# Handle unrepresentable Mathieu coefficient counts

## Issue details

`MathieuC(1, 2^128, 0.375)` and `MathieuS(1, 2^128, 0.375)` throw `OverflowException` while converting their estimated Fourier coefficient counts to integers. The estimates exceed the runtime's maximum array length. The public functions already return `NaN` when the coefficient generator reports an empty result. [Regression test](../DoubleDoubleTest/DDouble/MathieuFunctionTests.cs#L14049) · [Count estimation](../DoubleDouble/DDouble/DDouble_mathieu.cs#L391)

## Issue level C

Very large finite parameters can raise an arithmetic exception before the function reaches its existing unavailable-result handling.

## Fix difficulty D

The default count can be checked against the array length limit before conversion and allocation.

## Proposed fix

Return an empty coefficient collection when the estimate cannot be represented as a valid array length. Verify both generator paths and both signs of the parameter, including the signed-zero sine result.

## Resolution status

Resolved. Both Fourier generators validate the default count before conversion and allocation. They return an empty result for an unrepresentable count, and the public functions return NaN. The regressions cover both parameter signs and the signed-zero origin. All 16 focused cases and all 1,033 Debug tests across both test projects passed.
