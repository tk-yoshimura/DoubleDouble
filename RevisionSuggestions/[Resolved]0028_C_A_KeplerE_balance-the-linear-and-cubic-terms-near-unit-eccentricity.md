# Balance linear and cubic terms near unit eccentricity

## Issue details

With `e = 1 +/- 2^-340` and `m = 2^-1000`, the solver returns values of order `1e-100`. The linear term gives `m/abs(e-1) = 2^-660` and the cubic correction is negligible. The near-one initializer uses a cubic seed without accounting for the eccentricity offset. The fixed derivative floor can also dominate at this scale. [Reported regression](../DoubleDoubleTest/DDouble/KeplerFunctionTests.cs#L93) · [Scaled solver](../DoubleDouble/DDouble/DDouble_kepler.cs#L327) · [Public entry point](../DoubleDouble/DDouble/DDouble_kepler.cs#L21) · [Normalized residual](../DoubleDouble/DDouble/DDouble_kepler.cs#L359)

## Issue level C

The trigger requires two extreme parameters and affects both elliptic and hyperbolic solves. The returned magnitude differs by many orders from the expected result.

## Fix difficulty A

A general fix must choose a stable scale for the linear and cubic terms, handle both branches, and retain accuracy in the transition where both terms matter.

## Proposed fix

Use exponent comparisons to detect the dominant term. Seed with the linear limit when it dominates and solve the scaled linear-plus-cubic approximation in the transition. Replace the absolute derivative floor with a scale-aware iteration safeguard. Test both signs of the eccentricity offset and the exact parabolic limit.

## Resolution status

Resolved. The elliptic and hyperbolic small-mean paths use a common scale chosen from the linear and cubic terms. The linear estimate handles cases where the cubic term is below working precision. A bracketed Newton iteration refines the other cases using the scaled sine or sinh series and its derivative. Centered results are formed before the final scaling. Regressions exercise the reported inputs, the transition with normal and subnormal mean anomalies, odd symmetry, and the exact parabolic limit. All 35 focused tests and all 916 solution tests passed. [Transition tests](../DoubleDoubleTest/DDouble/KeplerFunctionTests.cs#L111) · [Parabolic tests](../DoubleDoubleTest/DDouble/KeplerFunctionTests.cs#L34) · [Near-parabolic Kepler equations](https://indico.esa.int/event/111/contributions/312/attachments/544/589/VRP_ICATT2016.pdf)
