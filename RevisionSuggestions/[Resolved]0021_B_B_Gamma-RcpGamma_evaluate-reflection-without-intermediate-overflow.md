# Evaluate reflection without intermediate overflow

## Issue details

`Gamma(-171 + 2^-180)` and `RcpGamma` at the same input return zero. The gamma residue gives a finite value near `-1.235e-255`, so its reciprocal is also finite and nonzero. The reflected `Gamma(1-x)` overflows before multiplication by the tiny sine. [Regression test](../DoubleDoubleTest/DDouble/GammaFunctionTests.cs#L24) · [Implementation](../DoubleDouble/DDouble/DDouble_gamma.cs#L332) · [Related implementation](../DoubleDouble/DDouble/DDouble_gamma.cs#L305) · [NIST DLMF gamma poles and residues](https://dlmf.nist.gov/5.2) · [NIST DLMF gamma reflection](https://dlmf.nist.gov/5.5)

## Issue level B

The trigger is near a distant pole, but gamma and its reciprocal supply other special functions. The failure changes both finite outputs into zeros.

## Fix difficulty B

A repair needs sign handling, an accurate small sine or pole offset, and independent range checks for gamma and reciprocal gamma.

## Proposed fix

Evaluate the reflected magnitude from `Log(pi) - Log(abs(SinPi(x))) - LogGamma(1-x)` or from a scaled pole expansion. Reuse the signed log magnitude for the reciprocal. Test both sides of poles near the overflow crossover and exact pole behavior.

## Resolution status

Resolved. Gamma and its reciprocal share a signed log-magnitude reflection path where the reflected gamma would overflow. The regression covers both sides of poles across the crossover and exact pole behavior.
