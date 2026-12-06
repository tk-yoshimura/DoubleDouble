# Balance linear and cubic terms near unit eccentricity

## Issue details

With `e = 1 +/- 2^-340` and `m = 2^-1000`, the solver returns values of order `1e-100`. The linear term gives `m/abs(e-1) = 2^-660` and the cubic correction is negligible. The near-one initializer uses a cubic seed without accounting for the eccentricity offset. The fixed derivative floor can also dominate at this scale. [Test at line 71](../DoubleDoubleTest/DDouble/KeplerFunctionTests.cs#L71) · [Implementation](../DoubleDouble/DDouble/DDouble_kepler.cs#L185) · [Related implementation](../DoubleDouble/DDouble/DDouble_kepler.cs#L337) · [Related implementation](../DoubleDouble/DDouble/DDouble_kepler.cs#L421)

## Issue level C

The trigger requires two extreme parameters and affects both elliptic and hyperbolic solves. The returned magnitude differs by many orders from the expected result.

## Fix difficulty A

A general fix must choose a stable scale for the linear and cubic terms, handle both branches, and retain accuracy in the transition where both terms matter.

## Proposed fix

Use exponent comparisons to detect the dominant term. Seed with the linear limit when it dominates and solve the scaled linear-plus-cubic approximation in the transition. Replace the absolute derivative floor with a scale-aware iteration safeguard. Test both signs of the eccentricity offset and the exact parabolic limit.

## Resolution status

Open. Implementation and regression verification are pending.
