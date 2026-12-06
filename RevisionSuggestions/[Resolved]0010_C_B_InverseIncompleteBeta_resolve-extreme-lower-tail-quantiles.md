# Resolve extreme lower-tail quantiles

## Issue details

`InverseIncompleteBeta(2^-1000, 1, 2)` returns about 0.187 times the expected quantile. The exact inverse is `p/(1 + sqrt(1-p))`, approximately `2^-1001` and still representable. The fixed initial clamp and raw-coordinate Newton updates provide weak control over relative error in a quantile this small. [Regression test](../DoubleDoubleTest/DDouble/BetaFunctionTests.cs#L156) · [Implementation](../DoubleDouble/DDouble/DDouble_invincompbeta.cs#L54) · [NIST DLMF incomplete beta functions](https://dlmf.nist.gov/8.17)

## Issue level C

This changes lower-tail results by a large factor, but the failing probability is extreme and the effect is localized to the inverse API.

## Fix difficulty B

A lower-tail seed and convergence rule need validation across shapes, especially where the continued fraction or derivative approaches the limits of the format.

## Proposed fix

Initialize from the log-domain lower-tail expansion and solve in `log(x)` with safeguarded updates and a log-probability residual. Use the shape-one closed form as an independent oracle at `2^-1000` and test nearby probabilities plus general-shape round trips.

## Resolution status

Resolved. Shape-one cases use closed forms and the general lower-tail solver starts from the asymptotic log quantile. The regressions check the reported probability and general-shape round trips.
