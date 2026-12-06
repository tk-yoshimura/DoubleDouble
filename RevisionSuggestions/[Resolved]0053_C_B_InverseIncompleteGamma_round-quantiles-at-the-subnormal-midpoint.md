# Round inverse incomplete gamma quantiles at the subnormal midpoint

## Issue details

Let `p = 3 * 2^-539`. Both `InverseLowerIncompleteGamma(0.5, p)` and `InverseUpperIncompleteGamma(0.5, 1 - p)` returned `double.Epsilon`. The complementary probability is exact when `1 - p` is formed as a `ddouble`. The identity `P(1/2, x) = erf(sqrt(x))` gives the inverse expansion `x = pi * p^2 / 4 + O(p^4)`. The first term is `(9*pi/64) * double.Epsilon`, about `0.442 * double.Epsilon`. The correction is too small to affect rounding, so the expected result is positive zero. [Half-shape regression](../DoubleDoubleTest/DDouble/IncompGammaFunctionTests.cs#L63) · [NIST DLMF half-shape identity](https://dlmf.nist.gov/8.4.E1) · [NIST DLMF error function series](https://dlmf.nist.gov/7.6.E1)

The previous inverse started with `Pow(p, 1 / nu)` for this shape. At the reported input the initial approximation was `p^2 = (9/16) * double.Epsilon`, which rounded up to `double.Epsilon`. Multiplying the correction by the subnormal iterate rounded the product to zero, and the solver stopped at the initial approximation. [Iterative initial approximation](../DoubleDouble/DDouble/DDouble_invincompgamma.cs#L128) · [Iterative correction](../DoubleDouble/DDouble/DDouble_invincompgamma.cs#L143)

## Issue level C

Both inverse entry points overestimate a finite positive quantile at the underflow boundary. The discrepancy affects inputs whose quantiles are smaller than the least positive representable value.

## Fix difficulty B

The general inverse needs to preserve the quantile and its correction through the subnormal rounding decision. The change must preserve convergence and the complementary-tail calculations for ordinary quantiles.

## Proposed fix

Keep the iterate in logarithmic or exponent-separated form near underflow. Round only after the shape-dependent correction and verify both inverse entry points with half-shape inputs bracketing the zero-to-subnormal midpoint.

## Resolution status

Resolved. The general inverse evaluates the leading lower-tail expression at tiny quantiles. It separates the binary exponent from the significand and applies the final scale after the shape-dependent correction. The regressions cover both inverse entry points, both sides of the zero-to-subnormal midpoint, and neighboring subnormal quantiles at shapes `1/2` and `1/4`. The shape-one cases cover the transition to the iterative solver. All 35 focused tests and all 998 Debug solution tests passed. [Scaled quantile calculation](../DoubleDouble/DDouble/DDouble_invincompgamma.cs#L110) · [Quarter-shape regression](../DoubleDoubleTest/DDouble/IncompGammaFunctionTests.cs#L83) · [Shape-one regression](../DoubleDoubleTest/DDouble/IncompGammaFunctionTests.cs#L19)
