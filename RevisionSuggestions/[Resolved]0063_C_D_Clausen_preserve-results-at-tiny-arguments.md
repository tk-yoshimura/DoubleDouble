# Preserve Clausen results at tiny arguments

## Issue details

Let `e = double.Epsilon`, the smallest positive binary64 value. `Clausen(e)` returned zero after the argument was multiplied by `1/π` and rounded. `Clausen(e, normalized: true)` returned `2337e` because the logarithm input and subsequent products were rounded at subnormal scale. The near-zero expansion `Cl₂(θ) = θ(1 − log θ) + O(θ³)` gives `745e` and `2338e` on the binary64 subnormal grid, respectively. Both disagreements reproduced in Debug. [Regression test](../DoubleDoubleTest/DDouble/ClausenFunctionTests.cs#L47) · [Implementation](../DoubleDouble/DDouble/DDouble_clausen.cs#L65) · [NIST DLMF Clausen integral](https://dlmf.nist.gov/25.12.E9)

## Issue level C

The error affects Clausen evaluations near the bottom of the representable range, including a return of zero for a representable nonzero result.

## Fix difficulty D

The leading term is sufficient at tiny arguments. A targeted branch can compute it in units of `e` and round on that grid.

## Proposed fix

Evaluate the leading term before converting tiny radian arguments to normalized phase, and after phase folding for tiny normalized arguments. Compute the logarithm at the original scale, multiply in subnormal units, and round once before scaling back. Verify both input modes and signs, the branch cutoff, and results on either side of the subnormal output range.

## Resolution status

Resolved. Tiny radian inputs use the leading term before phase conversion, and tiny normalized phases use it after folding. The result is rounded in units of `double.Epsilon` before restoring the exponent. The 33 focused Debug tests and all 1,123 Debug tests across the two test projects passed. Coverlet measured 12/12 branches for `Clausen` and 4/4 for `ClausenUtil.LeadingTerm`. [Coverage report](./COVERAGE_REPORT.md)
