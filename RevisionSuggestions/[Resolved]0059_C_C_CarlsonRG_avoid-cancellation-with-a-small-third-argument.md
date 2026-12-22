# Avoid cancellation in Carlson RG

## Issue details

`CarlsonRG(1, 1, 2^-104)` has about `4.1e-17` relative error, while the permutation with the small argument first agrees with the repeated-argument formula at double-double precision. When the smallest input occupies the distinguished position in the `R_D` identity, the `R_D` term and square-root term are individually large and nearly cancel. The symmetry of `R_G` allows the middle input to occupy that position. [Regression test](../DoubleDoubleTest/DDouble/CarlsonIntegralTests.cs#L519) · [Implementation](../DoubleDouble/DDouble/DDouble_carlsonintegral.cs#L266) · [NIST DLMF 19.21.10](https://dlmf.nist.gov/19.21.E10)

## Issue level C

Uneven positive arguments can lose significant digits, and the accuracy depends on the argument order.

## Fix difficulty C

The general evaluation and its small-argument shortcuts must use the same ordering while preserving the homogeneity scaling.

## Proposed fix

Order the arguments once. Normalize by the largest argument and use the middle argument as the distinguished argument of `R_D`, so every term in the identity is nonnegative. Verify permutations and exact power-of-two rescaling across the small-input boundary.

## Resolution status

Resolved. The sorted middle argument is now the distinguished input to RD. The formula adds nonnegative terms at every tested permutation. The regression checks the repeated-argument reference after power-of-two rescaling. All 19 focused cases and all 1,065 Debug tests across both projects passed.
