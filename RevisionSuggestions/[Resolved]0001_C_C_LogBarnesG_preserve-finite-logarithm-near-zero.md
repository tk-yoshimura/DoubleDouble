# Preserve the finite logarithm near zero

## Issue details

`LogBarnesG(2^-1074)` returns negative infinity even though `BarnesG(2^-1074)` is nonzero and its logarithm is approximately `-744.44`. The backward recurrence subtracts `LogGamma(x)`, which overflows for this positive subnormal argument. [Regression test](../DoubleDoubleTest/DDouble/BarnesGFunctionTests.cs#L13) · [Implementation](../DoubleDouble/DDouble/DDouble_barnes_g.cs#L63) · [Related implementation](../DoubleDouble/DDouble/DDouble_gamma.cs#L108) · [NIST DLMF Barnes G-function](https://dlmf.nist.gov/5.17)

## Issue level C

The failure corrupts a supported positive input to the logarithmic API. It is confined to extreme arguments and shares a cause with issue 0022.

## Fix difficulty C

The recurrence is already implemented. The work is to stabilize its last term and verify continuity where the existing small-argument branch takes over.

## Proposed fix

Use a finite small-argument log-gamma evaluation from issue 0022, or rewrite the last term locally as `Log(x) - LogGamma(1 + x)`. Test the least positive subnormal, another subnormal across the reciprocal-overflow boundary, and the zero limit.

## Resolution status

Resolved. The finite small-argument log-gamma evaluation keeps the Barnes G logarithm finite down to the least positive subnormal. The regression also checks the limit at zero.
