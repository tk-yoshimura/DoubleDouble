# Support positive shapes below the cutoff

## Issue details

For shape `nu = 2^-11`, regularized `Q(nu, 1)` returns zero. The unregularized upper integral divided by `Gamma(nu)` gives about `1.0717457470309427e-4`. The upper inverse at that probability also returns zero, where the expected quantile is near 1. Both paths apply the `MinNu = 2^-10` cutoff. [Test at line 3354](../DoubleDoubleTest/DDouble/IncompGammaFunctionTests.cs#L3354) · [Implementation](../DoubleDouble/DDouble/DDouble_incompgamma.cs#L107) · [Related implementation](../DoubleDouble/DDouble/DDouble_invincompgamma.cs#L28) · [NIST DLMF incomplete gamma definitions](https://dlmf.nist.gov/8.2)

## Issue level B

A finite shape interval is affected in both directions. The forward and inverse operations are used to evaluate probability tails and quantiles, so they can appear mutually consistent while losing the distribution.

## Fix difficulty A

Removing the cutoff safely requires a small-shape evaluation, an inverse initializer or bracket, and a separate definition for the exact zero-shape limit.

## Proposed fix

Evaluate the upper tail for positive shapes with a small-shape expansion or a scaled upper integral, then invert against the appropriate tail on a bracketed coordinate. Test near the cutoff, including the reported forward and inverse pair, and handle exact zero shape explicitly.

## Resolution status

Open. A small-shape algorithm and compatibility review of the current cutoff are pending.
