# Retain the exponent residual at the underflow midpoint

## Issue details

`Pow2(-1075 + 2^-60)` returns zero. The exact value is above the midpoint between zero and `double.Epsilon`. The subnormal fallback invokes binary64 `Exp2` with the high component, whose value is exactly `-1075`. [Regression test](../DoubleDoubleTest/DDouble/PowFunctionTests.cs#L346) · [Implementation](../DoubleDouble/DDouble/DDouble_pow.cs#L35) · [Related implementation](../DoubleDouble/DDouble/DDouble_inumber.cs#L95)

## Issue level C

The reported rounding error is one subnormal unit. `Pow2` also serves `Exp2` and is used for scaling small values in other functions.

## Fix difficulty C

The zero boundary admits a narrow exact comparison. Extending correct rounding through the other subnormal bins requires retaining the low exponent while evaluating the exponential.

## Proposed fix

Compare the full exponent with `-1075` at the zero boundary, then use a scaled exponential and one final rounding for the remaining subnormal range. Test the exact midpoint and its neighbors represented by low components, plus the transition to normal results.

## Resolution status

Resolved. The full exponent controls the zero boundary, and the other subnormal results round after scaling. The regression checks low-component perturbations around two midpoints and the transition to the normal range.
