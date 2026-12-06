# Round subnormal results from both components

## Issue details

`Ldexp(1 + 2^-54, -1075)` returns zero. The exact scaled value is above the midpoint between zero and `double.Epsilon`, so it rounds to `double.Epsilon`. Scaling the binary64 components independently loses the information that breaks the tie. [Regression test](../DoubleDoubleTest/DDouble/MiscFunctionTests.cs#L187) · [Implementation](../DoubleDouble/DDouble/DDouble_ldexp.cs#L8) · [Related implementation](../DoubleDouble/DDouble/DDouble.cs#L40)

## Issue level B

`Ldexp` and `ScaleB` are shared by many numerical kernels. Silent errors near the subnormal boundary can propagate into otherwise valid functions.

## Fix difficulty B

The slow path must account for both components and perform a single nearest-even rounding, while preserving the ordinary scaling path and its performance.

## Proposed fix

Detect potentially subnormal results and round the exact dyadic expansion on the final binary64 subnormal grid. Check exact ties and both neighbors at zero and nonzero subnormal midpoints, for both signs. Coordinate with issue 0048 for quad-double.

## Resolution status

Resolved. Scaling into the subnormal range rounds the exact binary expansion once. The regression checks both signs on either side of zero and nonzero midpoints.
