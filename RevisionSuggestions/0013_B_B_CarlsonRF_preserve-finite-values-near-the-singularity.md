# Preserve finite values near the singularity

## Issue details

`CarlsonRF(0, 2^-1020, 1)` returns positive infinity. Only one argument is exactly zero, so the integral is finite, with a leading value of `log(4/sqrt(2^-1020))`. The implementation's normalized cutoff treats the second coordinate as zero. [Test at line 372](../DoubleDoubleTest/DDouble/CarlsonIntegralTests.cs#L372) · [Implementation](../DoubleDouble/DDouble/DDouble_carlsonintegral.cs#L116) · [Related implementation](../DoubleDouble/DDouble/DDouble_elliptic.cs#L90) · [NIST DLMF near-singular elliptic expansions](https://dlmf.nist.gov/19.12)

## Issue level B

The input is extreme, but `CarlsonRF` is used by several incomplete elliptic integrals and by `CarlsonRG`. A false singularity propagates into those evaluations.

## Fix difficulty B

A correct fix must preserve a tiny nonzero coordinate even when normalization would erase it and retain the true two-zero singularity.

## Proposed fix

Separate exact-zero classification from scaling. Use a stable small-coordinate expansion or carry independent exponents in duplication. Test the reported value, its permutations, nearby positive ratios, and true divergence when two coordinates are zero.

## Resolution status

Open. Implementation and regression verification are pending.
