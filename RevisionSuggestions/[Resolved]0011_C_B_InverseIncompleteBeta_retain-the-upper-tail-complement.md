# Retain the upper-tail complement

## Issue details

For `p = 1 - 2^-300` with shapes `(1, 2)`, the returned complement `1 - x` is `2^-128`. The analytic complement is `sqrt(1-p) = 2^-150`. The current iteration works in `x` and can satisfy an error threshold proportional to `x` while the complement is still inaccurate. [Regression test](../DoubleDoubleTest/DDouble/BetaFunctionTests.cs#L216) · [Implementation](../DoubleDouble/DDouble/DDouble_invincompbeta.cs#L43) · [NIST DLMF incomplete beta functions](https://dlmf.nist.gov/8.17)

## Issue level C

The output looks in range even as the upper-tail distance is wrong by a large factor. The reported probability is unusually close to one.

## Fix difficulty B

An upper-tail coordinate affects initialization, stagnation checks, and reconstruction of the final double-double result.

## Proposed fix

Solve for the smaller tail with swapped shapes or iterate on `log(1-x)`. Stop on the tail residual and complement accuracy, then reconstruct `1 - complement` with its low component. Assert the complement directly at `2^-300` and use complementary test pairs.

## Resolution status

Resolved. The upper-tail path uses the smaller probability with swapped shapes and reconstructs the complement. The regressions check complements directly, including the analytic shape-one case.
