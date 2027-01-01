# Round tiny LogGamma offsets at its zeros

## Issue details

Let `e = double.Epsilon` and `t = 4503599627370399e`. For `LogGamma(1 + t)`, the baseline returned `-2599548253362901e`. The linear term `-γt` rounds to `-2599548253362900e`. For `LogGamma(2 + t)`, the baseline returned `1904051374007498e`. The linear term `(1 − γ)t` rounds to `1904051374007499e`. The quadratic contribution is far below a single subnormal unit. The signs reverse at `1 − t` and `2 − t`. [Regression test](../DoubleDoubleTest/DDouble/GammaFunctionTests.cs#L112) · [Implementation](../DoubleDouble/DDouble/DDouble_gamma.cs#L128) · [Logarithmic gamma series](https://dlmf.nist.gov/5.7.E3) · [Gamma recurrence](https://dlmf.nist.gov/5.5.E1)

## Issue level C

The error affects the last representable digit for sparse inputs immediately around the zeros at one and two.

## Fix difficulty D

The local slopes are known, and the existing binary scaling and rounding operations can evaluate the linear term on the output grid.

## Proposed fix

Use the linear term when the offset from one or two is tiny, evaluating it in units of the smallest binary64 subnormal. Round before restoring the exponent. Verify both sides of both zeros and the cutoff.

## Resolution status

Resolved. LogGamma uses the scaled linear term for tiny offsets from one and two and rounds in units of `double.Epsilon`. Tests verify both sides of each zero and both sides of the cutoff. All 74 focused Debug cases and all 1,208 Debug cases across both test projects passed. Coverlet measured 39/40 branches for LogGamma, up from 31/32. [Coverage report](./COVERAGE_REPORT.md)
