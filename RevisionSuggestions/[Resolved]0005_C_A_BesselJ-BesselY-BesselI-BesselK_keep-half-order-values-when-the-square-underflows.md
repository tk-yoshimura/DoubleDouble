# Keep half-order values when the argument square underflows

## Issue details

At `x = 2^-538`, the seven half-order calls in the test produce zero or infinity. The leading terms for `J` and `I` at orders `+1/2` and `-1/2`, `Y` at both orders, and `K` at `+1/2` are all finite and nonzero. Several direct kernels treat a rounded zero `x*x` as a zero argument. [Half-order regression](../DoubleDoubleTest/DDouble/BesselFunctionTests.cs#L202) · [Implementation](../DoubleDouble/DDouble/DDouble_bessel.cs#L295) · [Exponent scaling](../DoubleDouble/DDouble/DDouble_bessel.cs#L392) · [NIST DLMF ordinary Bessel half orders](https://dlmf.nist.gov/10.16) · [NIST DLMF modified Bessel half orders](https://dlmf.nist.gov/10.39)

## Issue level C

Four public functions can produce false zeros or infinities, although the trigger is far into the small-argument regime.

## Fix difficulty A

A general remedy spans direct series, order symmetry, and scaled variants. Each needs a representability check appropriate to its leading term.

## Proposed fix

Separate the exact endpoint from a zero correction. Evaluate the leading term with scaled powers or logarithms, then round the final magnitude once. Use half-order closed forms at `2^-537` and `2^-538`, followed by representative non-half orders and both scale modes.

## Resolution status

Resolved. For positive arguments at or below 2^-537, the Bessel functions evaluate the small-argument terms with the binary power and its coefficients separated until the final scaling. The negative-order formulas retain the regular term and factor out the distance to the relevant integer or half-integer. Scaled I and K include the exponential factor, and the order-one midpoint tests cover the distinct rounding of J, unscaled I, and scaled I. All 36 focused tests and all 893 solution tests passed. [Subnormal midpoint tests](../DoubleDoubleTest/DDouble/BesselFunctionTests.cs#L269) · [Reflected-order tests](../DoubleDoubleTest/DDouble/BesselFunctionTests.cs#L279)
