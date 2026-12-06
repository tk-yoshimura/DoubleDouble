# Keep half-order values when the argument square underflows

## Issue details

At `x = 2^-538`, the seven half-order calls in the test produce zero or infinity. The leading terms for `J` and `I` at orders `+1/2` and `-1/2`, `Y` at both orders, and `K` at `+1/2` are all finite and nonzero. Several direct kernels treat a rounded zero `x*x` as a zero argument. [Test at line 165](../DoubleDoubleTest/DDouble/BesselFunctionTests.cs#L165) · [Implementation](../DoubleDouble/DDouble/DDouble_bessel.cs#L338) · [Related implementation](../DoubleDouble/DDouble/DDouble_bessel.cs#L580) · [NIST DLMF ordinary Bessel half orders](https://dlmf.nist.gov/10.16) · [NIST DLMF modified Bessel half orders](https://dlmf.nist.gov/10.39)

## Issue level C

Four public functions can produce false zeros or infinities, although the trigger is far into the small-argument regime.

## Fix difficulty A

A general remedy spans direct series, order symmetry, and scaled variants. Each needs a representability check appropriate to its leading term.

## Proposed fix

Separate the exact endpoint from a zero correction. Evaluate the leading term with scaled powers or logarithms, then round the final magnitude once. Use half-order closed forms at `2^-537` and `2^-538`, followed by representative non-half orders and both scale modes.

## Resolution status

Open. Implementation and regression verification are pending.
