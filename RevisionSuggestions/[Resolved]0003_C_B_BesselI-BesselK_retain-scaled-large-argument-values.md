# Retain scaled values at very large arguments

## Issue details

At `double.MaxValue`, scaled `I(1/2, x)` and `K(1/2, x)` return zero. Their closed forms approach `1/sqrt(2*pi*x)` and `sqrt(pi/(2*x))`, respectively, giving approximately `2.98e-155` and `9.35e-155`. The large-argument kernels form intermediate products involving `x` that can overflow before the inverse-square-root prefactors are obtained. [Regression test](../DoubleDoubleTest/DDouble/BesselFunctionTests.cs#L121) · [Implementation](../DoubleDouble/DDouble/DDouble_bessel.cs#L1175) · [Related implementation](../DoubleDouble/DDouble/DDouble_bessel.cs#L1201) · [NIST DLMF half-order closed forms](https://dlmf.nist.gov/10.39)

## Issue level C

The defect defeats the scaled APIs at an extreme finite argument. The two functions share the affected asymptotic regime.

## Fix difficulty B

The correction affects normalization and asymptotic terms in two kernels. It must retain the scaled result while allowing true overflow or underflow in unscaled calls.

## Proposed fix

Factor out `sqrt(x)` and apply constants separately. Form correction terms from `1/x`. Compare both scaled half-order results against the closed forms at `double.MaxValue` and nearby powers of two, alongside unscaled limits.

## Resolution status

Resolved. The large-argument kernels factor the square root of x out of the scaled prefactors. The regression checks both half-order closed forms and the unscaled limits.
