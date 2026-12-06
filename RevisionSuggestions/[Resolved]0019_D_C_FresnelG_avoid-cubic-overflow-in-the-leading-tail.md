# Avoid cubic overflow in the leading tail

## Issue details

`FresnelG(2^345)` returns zero, while `1/(pi^2*x^3)` is approximately `2.75e-313`. The product `x*x*x*pi*pi` overflows before the reciprocal is formed. [Regression test](../DoubleDoubleTest/DDouble/FresnelFunctionTests.cs#L40) · [Implementation](../DoubleDouble/DDouble/DDouble_fresnel.cs#L331) · [NIST DLMF Fresnel asymptotic expansions](https://dlmf.nist.gov/7.12#ii)

## Issue level D

The discrepancy concerns the subnormal tail of one specialized function at extreme magnitudes. The nonzero result remains representable.

## Fix difficulty C

Using reciprocal powers avoids denominator overflow. A robust implementation also needs to prevent premature underflow and rounding at intermediate multiplications.

## Proposed fix

Evaluate the reciprocal cubic term through a normalized mantissa and an accumulated binary exponent. Round on the last scaling operation. Test both sides of the current cubic overflow boundary and the point where the leading term truly rounds to zero.

## Resolution status

Resolved. The normalized cubic reciprocal uses a combined binary exponent. The regression checks both sides of cubic overflow, the last nonzero tested power of two, and rounding to zero.
