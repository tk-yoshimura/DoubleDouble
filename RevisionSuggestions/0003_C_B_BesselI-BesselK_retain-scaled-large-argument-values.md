# Retain scaled values at very large arguments

## Issue details

At `double.MaxValue`, scaled `I(1/2, x)` and `K(1/2, x)` return zero. Their closed forms approach `1/sqrt(2*pi*x)` and `sqrt(pi/(2*x))`, respectively, giving approximately `2.98e-155` and `9.35e-155`. The large-argument kernels form intermediate products involving `x` that can overflow before the inverse-square-root prefactors are obtained. [Test at line 112](../DoubleDoubleTest/DDouble/BesselFunctionTests.cs#L112) · [Implementation](../DoubleDouble/DDouble/DDouble_bessel.cs#L1148) · [Related implementation](../DoubleDouble/DDouble/DDouble_bessel.cs#L1171) · [NIST DLMF half-order closed forms](https://dlmf.nist.gov/10.39)

## Issue level C

The defect defeats the scaled APIs at an extreme finite argument. The two functions share the affected asymptotic regime.

## Fix difficulty B

The correction affects normalization and asymptotic terms in two kernels. It must retain the scaled result while allowing true overflow or underflow in unscaled calls.

## Proposed fix

Factor out `sqrt(x)` and apply constants separately. Form correction terms from `1/x`. Compare both scaled half-order results against the closed forms at `double.MaxValue` and nearby powers of two, alongside unscaled limits.

## Resolution status

Open. Implementation and regression verification are pending.
