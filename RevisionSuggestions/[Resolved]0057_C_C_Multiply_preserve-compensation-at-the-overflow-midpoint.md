# Preserve multiplication compensation at the overflow midpoint

## Issue details

Let `M = double.MaxValue`. The product of `2^1023 + 2^968 + 2^916` and `2 - 2^-52 + 2^-54 - 2^-106` is exactly `M + 2^970 - 2^916 + 2^914 - 2^864 - 2^810`. This lies below the overflow midpoint `M + 2^970`. The compensated multiplication and quad-double multiplication can return infinity because the intermediate sum reaches the midpoint before its residual is applied. [Regression test](../DoubleDoubleTest/DDouble/ArithmeticTests.cs#L565) · [Sum renormalization](../DoubleDouble/DDouble/DDouble_arithmetic.cs#L568)

## Issue level C

The discrepancy affects products within a fraction of one binary64 spacing of the overflow midpoint.

## Fix difficulty C

The renormalizer must preserve the residual through the overflow decision and retain a finite high component for compensated callers.

## Proposed fix

On an overflowing addition, measure the compensated excess over the largest finite binary64 value. Use the overflow midpoint to choose a finite expansion or signed infinity. Verify both product signs and the neighboring true-overflow case.

## Resolution status

Resolved. The sum renormalizer recomputes the excess over the largest finite binary64 value when an intermediate addition overflows. It preserves the residual in the midpoint comparison. The regressions verify both signs of the finite compensated and quad-double products and the adjacent true-overflow case. All 16 focused cases and all 1,033 Debug tests across both test projects passed.
