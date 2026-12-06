# Round the subnormal reciprocal factorial correctly

## Issue details

`RcpGamma(178)` returns five units of `2^-1074`. The exact reciprocal of `177!` rounds to six units. The large-argument path combines an exponential scaling factor with a Stirling-based prefactor while operating close to the subnormal floor. [Test at line 74](../DoubleDoubleTest/DDouble/GammaFunctionTests.cs#L74) · [Implementation](../DoubleDouble/DDouble/DDouble_gamma.cs#L297) · [NIST DLMF gamma asymptotic expansions](https://dlmf.nist.gov/5.11)

## Issue level D

The observed discrepancy is one subnormal unit at an extreme positive argument. It is significant relative to this particular result, with limited scope.

## Fix difficulty B

Correct rounding requires sufficient approximation accuracy and delaying subnormal rounding until the combined magnitude is available.

## Proposed fix

Combine the logarithm and prefactor before converting to the final range, or keep a scaled significand until the last operation. Compare nearby integer arguments against exact `BigInteger` factorial reciprocals rounded to the subnormal grid.

## Resolution status

Open. Implementation and regression verification are pending.
