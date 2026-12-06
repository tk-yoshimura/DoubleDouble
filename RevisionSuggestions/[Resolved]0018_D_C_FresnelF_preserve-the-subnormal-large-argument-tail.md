# Preserve the subnormal large-argument tail

## Issue details

`FresnelF(double.MaxValue)` returns zero. The leading term `1/(pi*x)` is still representable at about `1.77e-309`. The asymptotic path forms `pi*x` before taking its reciprocal, so the denominator overflows. [Regression test](../DoubleDoubleTest/DDouble/FresnelFunctionTests.cs#L24) · [Implementation](../DoubleDouble/DDouble/DDouble_fresnel.cs#L319) · [NIST DLMF Fresnel asymptotic expansions](https://dlmf.nist.gov/7.12#ii)

## Issue level D

The failure is confined to an extreme positive input and its immediate range. The lost value is subnormal but can still matter to callers requesting the auxiliary function directly.

## Fix difficulty C

The leading term is simple. Splitting the exponent and applying one final rounding requires care at the subnormal boundary.

## Proposed fix

Evaluate the prefactor as a mantissa and exponent, with the inverse-pi factor applied before final scaling. Form corrections from reciprocal powers. Test `double.MaxValue`, nearby inputs, and an input whose result stays normal.

## Resolution status

Resolved. The leading coefficient uses the normalized mantissa and rounds once at the subnormal scale. The regression covers the two largest binary64 arguments, ddouble.MaxValue, and a normal tail.
