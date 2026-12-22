# Preserve subnormal tails when a quad-double remainder trial product overflows

## Issue details

Let `M = double.MaxValue`, `h = M / 3` rounded to binary64, and `e = double.Epsilon`. For `M % (h + e)`, the exact quotient is two. The remainder is `(M - 2h) - 2e`. The overflow retry halves both operands and rounds the divisor's low word to zero. The final correction then leaves `+e` in the result's low word. [Regression test](../DoubleDoubleTest/QDouble/ArithmeticTests.cs#L164) · [Trial product](../DoubleDouble/QDouble/QDouble_arithmetic.cs#L230)

## Issue level C

The error requires an overflowing trial product and a sparse subnormal word in a finite quad-double operand.

## Fix difficulty D

The overflow retry can lower the trial quotient by one and use the caller's existing correction.

## Proposed fix

Retry the subtraction with a trial quotient one smaller at the original scale. The quotient digit is bounded well below the binary64 integer precision limit. Reducing it by one makes the product finite, and the caller can still correct the remainder by one divisor. Verify the exact remainder for both dividend signs and exercise both directions of the existing quotient correction.

## Resolution status

Resolved. When the trial product overflows, the remainder solver retries with one less quotient unit at full scale. The existing correction returns the exact signed remainder, including its subnormal word. The 17 focused cases and all 1,017 Debug tests across the two test projects passed.
