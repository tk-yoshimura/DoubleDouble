# Preserve the reciprocal tail at large Erfcx arguments

## Issue details

`Erfcx(2^255)` previously returned zero because the continued fraction forms products on the order of the fourth power of the argument. The result should be approximately `1 / (sqrt(π) · 2^255)`, which falls well within the finite range. The same failure occurs at `double.MaxValue`, where the result rounds to `635220999557998` units of the smallest positive binary64 value. [Regression tests](../DoubleDoubleTest/DDouble/ErrorFunctionTests.cs#L40) · [Implementation](../DoubleDouble/DDouble/DDouble_erf.cs#L368) · [NIST DLMF asymptotic expansion](https://dlmf.nist.gov/7.12.E1)

## Issue level C

The error discards a positive representable result for very large finite arguments.

## Fix difficulty D

The leading reciprocal term is accurate at large arguments and can be evaluated with the existing binary scaling and rounding routines.

## Proposed fix

At arguments of at least `2^55`, evaluate the reciprocal from the mantissa and exponent. Round in binary64 subnormal units when scaling could underflow a component. Return positive zero for positive infinity.

## Resolution status

Resolved. Erfcx uses the scaled reciprocal for very large arguments and rounds on the binary64 subnormal grid when necessary. Tests cover both new cutoffs, the normal-to-subnormal transition, and `double.MaxValue`. All 100 focused Debug tests and all 1,171 Debug tests across both projects passed. Coverlet measured 8/8 branches for `ErfcxGt16`, up from 4/4 before the repair.
