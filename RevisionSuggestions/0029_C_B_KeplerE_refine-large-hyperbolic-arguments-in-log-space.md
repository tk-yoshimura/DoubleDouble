# Refine large hyperbolic arguments in log space

## Issue details

With `m` near `double.MaxValue` and `e = 1.25`, the hyperbolic solver retains its binary64 seed. At the maximum finite binary64 input the relative error is about `9.3e-18`. The double-double refinement forms `Sinh(x)` and related products that can overflow while the root remains finite. [Test at line 96](../DoubleDoubleTest/DDouble/KeplerFunctionTests.cs#L96) · [Implementation](../DoubleDouble/DDouble/DDouble_kepler.cs#L230) · [Related implementation](../DoubleDouble/DDouble/DDouble_kepler.cs#L313)

## Issue level C

Only very large hyperbolic anomalies are affected. The result is finite and approximately correct, with considerably reduced precision.

## Fix difficulty B

A stable refinement changes the residual and derivative calculation for the large-argument branch. It needs overlap checks with the ordinary iterative solver.

## Proposed fix

Evaluate the residual through log magnitudes, comparing `log(e*sinh(x))` with `Log(m) + Log1p(x/m)`. Form the derivative from bounded ratios such as `coth(x)` or use a scaled Newton update. Test the maximum input at several eccentricities and verify the logarithmic asymptotic reference.

## Resolution status

Open. Implementation and regression verification are pending.
