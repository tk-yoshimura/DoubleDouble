# Avoid overflow when keeping sparse quad-double mantissa bits

## Issue details

For `x = 1 + 3 × 2^-1074`, `qdouble.TruncateMantissa(x, 1073)` previously returned positive infinity because it first scaled `x` by `2^1073`. Rounding directly on the `2^-1073` grid gives `1 + 4 × 2^-1074` by ties-to-even. The baseline Debug run also reproduced the intermediate overflow at `keep_bits = 1024` on a value just below a rounding midpoint. [Regression tests](../DoubleDoubleTest/QDouble/TruncateFunctionTests.cs#L58) · [Implementation](../DoubleDouble/QDouble/QDouble_truncate.cs#L29)

## Issue level C

The overflow affects unusually large retained bit counts on finite quad-double values, including expansions with sparse subnormal words.

## Fix difficulty D

A guard can direct large bit counts to the existing exact binary conversion and ties-to-even rounding routines.

## Proposed fix

For large bit counts, round the expansion in binary64 subnormal units and reconstruct it at the target exponent. Return the original value when the requested grid includes every representable subnormal unit.

## Resolution status

Resolved. Requests for at least 1,023 retained bits take the exact path. Tests cover both sides of a rounding midpoint, an exact tie, negative values, and grids at or finer than the smallest subnormal. The 165 focused Debug tests and all 1,072 Debug tests across the two test projects passed. Coverlet measured 8/8 branches covered after the fix, up from 2/4.
