# Reduce the phase before squaring

## Issue details

`FresnelF(-2^600)` and `FresnelG(-2^600)` return NaN. The mathematical phase in units of pi is the even integer `x^2/2`, so cosine is one and sine is zero. The negative-argument identities therefore give values near one. Forming `x*x` first overflows and loses that phase. [Regression test](../DoubleDoubleTest/DDouble/FresnelFunctionTests.cs#L26) · [Implementation](../DoubleDouble/DDouble/DDouble_fresnel.cs#L227) · [Related implementation](../DoubleDouble/DDouble/DDouble_fresnel.cs#L102) · [NIST DLMF Fresnel definitions](https://dlmf.nist.gov/7.2#iii)

## Issue level C

Two public functions return NaN for a valid finite input. The reported argument is extreme, and a related issue can arise for large values with fractional low components.

## Fix difficulty B

Exact reduction of the squared double-double expansion needs to preserve the fractional part. Handling only single binary64 powers of two would cover a narrow subset.

## Proposed fix

Reduce `x^2/2` modulo two using the binary components before computing sine and cosine. Apply the negative-argument identities using the positive-argument auxiliaries. Test the reported power of two and nearby exact dyadic expansions with known phases.

## Resolution status

Resolved. The negative-argument identities reduce the squared dyadic phase in integer arithmetic before applying trigonometric functions. The regression checks known phases on both sides of a large power of two.
