# Avoid overflow before taking the logarithm

## Issue details

`LogGamma(2^-1024)` returns positive infinity. The expected value is finite at about `709.78`. The small-argument branch computes `Log(Gamma(x))`, and `Gamma(x)` overflows first. [Regression test](../DoubleDoubleTest/DDouble/GammaFunctionTests.cs#L55) · [Implementation](../DoubleDouble/DDouble/DDouble_gamma.cs#L108) · [Related implementation](../DoubleDouble/DDouble/DDouble_barnes_g.cs#L63) · [NIST DLMF gamma recurrence](https://dlmf.nist.gov/5.5)

## Issue level B

`LogGamma` normalizes beta and incomplete gamma functions and is used by `LogBarnesG`. A finite value in log space is especially important when the underlying gamma value exceeds range.

## Fix difficulty C

The recurrence provides a local reformulation. The change needs boundary tests and a check of callers that use log-gamma for normalization.

## Proposed fix

Compute the small-positive branch as `LogGamma(1 + x) - Log(x)`, using a stable `LogGamma(1+x)` expansion if needed. Verify `2^-1024`, the smallest subnormal, ordinary values near the branch boundary, and the zero limit. Also rerun the `LogBarnesG` regression from issue 0001.

## Resolution status

Resolved. The tiny-positive branch evaluates the logarithm of the gamma recurrence directly. The gamma and Barnes G regressions check subnormal arguments and their limits at zero.
