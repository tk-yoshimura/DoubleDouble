# Support positive shapes below the cutoff

## Issue details

For shape `nu = 2^-11`, regularized `Q(nu, 1)` returns zero. The unregularized upper integral divided by `Gamma(nu)` gives about `1.0717457470309427e-4`. The upper inverse at that probability also returns zero, where the expected quantile is near 1. Both paths apply the `MinNu = 2^-10` cutoff. [Regression test](../DoubleDoubleTest/DDouble/IncompGammaFunctionTests.cs#L3360) · [Forward implementation](../DoubleDouble/DDouble/DDouble_incompgamma.cs#L165) · [Inverse implementation](../DoubleDouble/DDouble/DDouble_invincompgamma.cs#L63) · [NIST DLMF incomplete gamma definitions](https://dlmf.nist.gov/8.2)

## Issue level B

A finite shape interval is affected in both directions. The forward and inverse operations are used to evaluate probability tails and quantiles, so they can appear mutually consistent while losing the distribution.

## Fix difficulty A

Removing the cutoff safely requires a small-shape evaluation, an inverse initializer or bracket, and a separate definition for the exact zero-shape limit.

## Proposed fix

Evaluate the upper tail for positive shapes with a small-shape expansion or a scaled upper integral, then invert against the appropriate tail on a bracketed coordinate. Test near the cutoff, including the reported forward and inverse pair, and handle exact zero shape explicitly.

## Resolution status

Resolved. Positive shapes through 2^-10 now use the lower-gamma series or the scaled upper continued fraction to evaluate the upper tail. The series factors the shape out of the subtraction, and the continued-fraction path applies the final binary scale after combining the factors. Both inverses solve against the matching upper tail with a bracketed Newton iteration in log x. The tests cover the reported value, the least positive shape and probability, rounding at the smallest positive quantile, and the exact zero-shape endpoints. All 14 focused tests and all 906 solution tests passed. [Minimum-shape regression](../DoubleDoubleTest/DDouble/IncompGammaFunctionTests.cs#L3385) · [Inverse rounding boundaries](../DoubleDoubleTest/DDouble/IncompGammaFunctionTests.cs#L3397) · [DLMF series](https://dlmf.nist.gov/8.7) · [DLMF continued fractions](https://dlmf.nist.gov/8.9)
