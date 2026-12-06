# Prevent an infinite carry from finite terms

## Issue details

Let `P = 2^1023`, `H = 2^969`, and `M = double.MaxValue = 2P - 4H`. The `ddouble` inputs `-P + H` and `M + H` are finite and exactly representable. Their exact sum is `P - 2H`. Appending zero leaves that sum unchanged and gives the exact mean `(P - 2H) / 3`. The previous `Sum` and `Average` both returned negative infinity for the three-term sequence. Negating the inputs produced positive infinity. [Regression test](../DoubleDoubleTest/DDouble/EnumTests.cs#L142)

After adding the second term, the previous `Accumulate` subtracted the prior accumulator to calculate `delta`. The high components alone give `2P - 2H`, the binary64 overflow midpoint, so the subtraction returned infinity before applying the low components. The full mathematical difference is `M + H` and is finite. The resulting infinite carry contaminated the next iteration, including when the next term was zero. [Accumulator](../DoubleDouble/DDouble/DDouble_enumexpand.cs#L26) · [Subtraction](../DoubleDouble/DDouble/DDouble_arithmetic.cs#L139)

## Issue level C

Two public aggregation APIs produce an infinity of the wrong sign from finite inputs whose sum and mean are within range. The example requires opposing terms close to the exponent limit.

## Fix difficulty C

The compensation update needs a finite difference at the overflow boundary. The repair is localized to the accumulator but must preserve ordinary compensation, sign behavior, and handling of nonfinite input.

## Proposed fix

Calculate the correction through a scaled or equivalent error-free path when the high-component subtraction can overflow. Keep the correction finite when the full expansion difference is finite. Add the three-term case and its negation as regressions, alongside the verified pairs and the existing nonfinite-input cases. [Nonfinite-input handling](./%5BResolved%5D0017_B_C_Sum-Average_keep-infinity-through-compensated-aggregation.md)

## Resolution status

Resolved. The accumulator takes the carry directly from the rounding residuals. If applying the carry first overflows, it adds the input to the accumulator before applying the carry. The regressions verify the finite pair, the appended-zero case, and the case where the adjusted term alone would overflow, for both signs. All 172 focused tests and all 958 Debug solution tests passed. [Addition with residual](../DoubleDouble/DDouble/DDouble_arithmetic.cs#L493) · [Carry application regression](../DoubleDoubleTest/DDouble/EnumTests.cs#L170)
