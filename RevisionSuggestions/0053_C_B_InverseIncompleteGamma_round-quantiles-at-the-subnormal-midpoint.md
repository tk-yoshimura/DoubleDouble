# Round inverse incomplete gamma quantiles at the subnormal midpoint

## Issue details

Let `p = 3 * 2^-539`. Both `InverseLowerIncompleteGamma(0.5, p)` and `InverseUpperIncompleteGamma(0.5, 1 - p)` return `double.Epsilon`. The complementary probability is exact when `1 - p` is formed as a `ddouble`. The identity `P(1/2, x) = erf(sqrt(x))` gives the inverse expansion `x = pi * p^2 / 4 + O(p^4)`. The first term is `(9*pi/64) * double.Epsilon`, about `0.442 * double.Epsilon`. The correction is too small to affect rounding, so the expected result is positive zero. [Neighboring tests and reproduction note](../DoubleDoubleTest/DDouble/IncompGammaFunctionTests.cs#L53) · [NIST DLMF half-shape identity](https://dlmf.nist.gov/8.4.E1) · [NIST DLMF error function series](https://dlmf.nist.gov/7.6.E1)

The general inverse starts with `Pow(p, 1 / nu)`. At this input the initial approximation is `p^2 = (9/16) * double.Epsilon`, which rounds up to `double.Epsilon`. The solver multiplies the correction by the subnormal iterate before dividing by the continued-fraction factor. This product rounds to zero and the iteration stops at the initial approximation. [Initial approximation](../DoubleDouble/DDouble/DDouble_invincompgamma.cs#L116) · [Correction and stopping check](../DoubleDouble/DDouble/DDouble_invincompgamma.cs#L131)

## Issue level C

Both inverse entry points overestimate a finite positive quantile at the underflow boundary. The discrepancy affects inputs whose quantiles are smaller than the least positive representable value.

## Fix difficulty B

The general inverse needs to preserve the quantile and its correction through the subnormal rounding decision. The change must preserve convergence and the complementary-tail calculations for ordinary quantiles.

## Proposed fix

Keep the iterate in logarithmic or exponent-separated form near underflow. Round only after the shape-dependent correction and verify both inverse entry points with half-shape inputs bracketing the zero-to-subnormal midpoint.

## Resolution status

Open. Both results were reproduced in Debug. The test asserts the verified zero and nonzero neighbors of the reported input.
