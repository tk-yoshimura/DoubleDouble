# Prevent an infinite carry from finite terms

## Issue details

Let `P = 2^1023`, `H = 2^969`, and `M = double.MaxValue = 2P - 4H`. The `ddouble` inputs `-P + H` and `M + H` are finite and exactly representable. Their exact sum is `P - 2H`. Appending zero leaves that sum unchanged and gives the exact mean `(P - 2H) / 3`. The current `Sum` and `Average` both return negative infinity for the three-term sequence. Negating the inputs produces positive infinity. [Test and reproduction note](../DoubleDoubleTest/DDouble/EnumTests.cs#L137)

After adding the second term, `Accumulate` subtracts the previous accumulator to calculate `delta`. The high components alone give `2P - 2H`, the binary64 overflow midpoint, so the subtraction returns infinity before applying the low components. The full mathematical difference is `M + H` and is finite. The resulting infinite carry contaminates the next iteration, including when the next term is zero. [Accumulator](../DoubleDouble/DDouble/DDouble_enumexpand.cs#L28) · [Subtraction](../DoubleDouble/DDouble/DDouble_arithmetic.cs#L139)

## Issue level C

Two public aggregation APIs produce an infinity of the wrong sign from finite inputs whose sum and mean are within range. The example requires opposing terms close to the exponent limit.

## Fix difficulty C

The compensation update needs a finite difference at the overflow boundary. The repair is localized to the accumulator but must preserve ordinary compensation, sign behavior, and handling of nonfinite input.

## Proposed fix

Calculate the correction through a scaled or equivalent error-free path when the high-component subtraction can overflow. Keep the correction finite when the full expansion difference is finite. Add the three-term case and its negation as regressions, alongside the verified pairs and the existing nonfinite-input cases. [Nonfinite-input handling](./%5BResolved%5D0017_B_C_Sum-Average_keep-infinity-through-compensated-aggregation.md)

## Resolution status

Open. The finite pair and the infinity after appending zero have been reproduced in Debug. The tests assert the finite pair and the nearby sequences where the compensation difference stays finite.
