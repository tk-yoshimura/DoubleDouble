# Preserve Carlson roots across extreme exponent gaps

## Issue details

With `y = 2^-1074` and `z = 2^1023`, the scaled result `sqrt(z) * CarlsonRF(0, y, z)` differs from its logarithmic limit by about `1.7e-8`. Scaling the largest input to exponent zero puts the smallest square root in the subnormal range. The first duplication step uses this rounded root. The same precision loss affects `CarlsonRC(z, y)`, which also handles RF when two inputs are equal. [Regression test](../DoubleDoubleTest/DDouble/CarlsonIntegralTests.cs#L49) · [RC scaling](../DoubleDouble/DDouble/DDouble_carlsonintegral.cs#L17) · [RF scaling](../DoubleDouble/DDouble/DDouble_carlsonintegral.cs#L136)

## Issue level C

An extreme gap between valid finite inputs reduces the accuracy of finite results near the singularity.

## Fix difficulty C

The change is confined to scaling the two integrals. Verification covers the logarithmic limits, the repeated-argument path, and the full solution tests.

## Proposed fix

Use a larger common normalization exponent for RC and RF so both words of the first square roots retain precision. Keep the existing duplication formulas and rescale the result by homogeneity.

## Resolution status

Resolved. RC and RF now normalize to exponent 192, which retains both words of the smallest scaled root. RF routes two signed zeros through the existing RC equality case. The 14 focused cases passed, and all 1,047 Debug tests across both test projects passed.
