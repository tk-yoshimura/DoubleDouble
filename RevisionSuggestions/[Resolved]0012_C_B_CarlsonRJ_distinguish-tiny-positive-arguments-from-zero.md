# Distinguish a tiny positive argument from zero

## Issue details

`CarlsonRJ(0, 2^-1020, 1, 2)` returns positive infinity. The integral is finite with one zero coordinate and a strictly positive fourth argument. The early singularity check treats two normalized coordinates below a fixed threshold as zeros. [Regression test](../DoubleDoubleTest/DDouble/CarlsonIntegralTests.cs#L49) · [Implementation](../DoubleDouble/DDouble/DDouble_carlsonintegral.cs#L184) · [Related implementation](../DoubleDouble/DDouble/DDouble_elliptic.cs#L104) · [NIST DLMF symmetric integral definitions](https://dlmf.nist.gov/19.16)

## Issue level C

The report requires highly unequal coordinates, but `CarlsonRJ` also supplies the elliptic integral of the third kind. A false singularity can therefore affect that API.

## Fix difficulty B

Changing the threshold alone would leave the duplication path exposed to loss of exponent range in the squared terms and `CarlsonRC` inputs.

## Proposed fix

Detect genuine singularities from exact zeros, then use an exponent-aware duplication or small-coordinate asymptotic path for the remaining cases. Verify the reported input using high-precision quadrature and test all permutations of the first three coordinates, as well as two exact zeros.

## Resolution status

Resolved. The duplication procedure distinguishes exact zeros from strictly positive coordinates and preserves the scale of the smallest initial roots. The regression uses the integral asymptotic at all six coordinate permutations.
