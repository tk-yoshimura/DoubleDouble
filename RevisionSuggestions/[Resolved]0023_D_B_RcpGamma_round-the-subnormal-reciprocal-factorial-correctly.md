# Round the subnormal reciprocal factorial correctly

## Issue details

`RcpGamma(178)` returns five units of `2^-1074`. The exact reciprocal of `177!` rounds to six units. The large-argument path combines an exponential scaling factor with a Stirling-based prefactor while operating close to the subnormal floor. [Regression test](../DoubleDoubleTest/DDouble/GammaFunctionTests.cs#L86) · [Implementation](../DoubleDouble/DDouble/DDouble_gamma.cs#L328) · [NIST DLMF gamma asymptotic expansions](https://dlmf.nist.gov/5.11)

## Issue level D

The observed discrepancy is one subnormal unit at an extreme positive argument. It is significant relative to this particular result, with limited scope.

## Fix difficulty B

Correct rounding requires sufficient approximation accuracy and delaying subnormal rounding until the combined magnitude is available.

## Proposed fix

Combine the logarithm and prefactor before converting to the final range, or keep a scaled significand until the last operation. Compare nearby integer arguments against exact `BigInteger` factorial reciprocals rounded to the subnormal grid.

## Resolution status

Resolved. The reciprocal magnitude is formed before rounding to the subnormal grid. The regression computes exact factorial reciprocals with integer arithmetic, including the six-unit result at argument 178.
