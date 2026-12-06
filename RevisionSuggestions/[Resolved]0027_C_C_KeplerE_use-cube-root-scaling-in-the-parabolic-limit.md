# Use cube-root scaling in the parabolic limit

## Issue details

`KeplerE(2^-1020, 1)` returns about `2.47e-106`. At unit eccentricity, `m = E - sin(E)` has a leading cubic term and gives `E` near `8.11e-103`. The tiny-anomaly shortcut scales the solution linearly from `2^-1000`. [Regression test](../DoubleDoubleTest/DDouble/KeplerFunctionTests.cs#L27) · [Implementation](../DoubleDouble/DDouble/DDouble_kepler.cs#L5) · [Related implementation](../DoubleDouble/DDouble/DDouble_kepler.cs#L428)

## Issue level C

Unit eccentricity is supported and identifies a distinct regime. The large relative error only appears for extraordinarily small mean anomalies.

## Fix difficulty C

The unit-eccentricity branch can use an explicit asymptotic evaluator. Verification is needed around the existing tiny-anomaly cutoff and through centered mode.

## Proposed fix

Handle `e == 1` using cube-root scaling for tiny nonzero `m`, such as `Cbrt(m)*Cbrt(6)`, with a series correction when it matters. Preserve sign through the existing odd symmetry. Test `2^-1020`, neighboring cutoff values, signed zero, and centered output.

## Resolution status

Resolved. The exact unit-eccentricity branch uses the cubic limit for tiny mean anomalies. The regression covers the cutoff, the least positive subnormal, odd symmetry, and centered output.
