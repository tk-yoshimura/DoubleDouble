# Normalize magnitudes below negative powers of two

## Issue details

`Frexp(-8 + 2^-72)` returns exponent 3 and a fraction of magnitude less than one. The normalized decomposition uses exponent 2 and a negative fraction of magnitude in `[1, 2)`. The boundary adjustment currently checks only a positive high component. [Regression test](../DoubleDoubleTest/DDouble/MiscFunctionTests.cs#L159) · [Implementation](../DoubleDouble/DDouble/DDouble_frexp.cs#L7) · [Related implementation](../DoubleDouble/QDouble/QDouble_scaling.cs#L19)

## Issue level C

`Frexp` is a shared decomposition primitive. The negative-boundary case mainly affects direct or sign-preserving callers because several core consumers decompose positive magnitudes.

## Fix difficulty D

The implementation already covers the positive counterpart. A symmetric condition and sign-preserving rescale are sufficient.

## Proposed fix

Detect when the low part decreases the magnitude of a high part equal to either `+1` or `-1`. Reduce the exponent and double the fraction in that case. Test both signs just below, at, and above binary powers, checking normalized magnitude and exact reconstruction.

## Resolution status

Resolved. The normalization adjusts inward residuals at either sign of a binary power. The regression checks the exponent, the magnitude of the fraction, and exact reconstruction across both boundaries.
