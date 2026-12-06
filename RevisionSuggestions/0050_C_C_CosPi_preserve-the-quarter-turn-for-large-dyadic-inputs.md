# Preserve the cosine quarter-turn for large dyadic inputs

## Issue details

`CosPi` returns zero for `x = (ddouble)double.ScaleB(1d, 105) + double.ScaleB(1d, 52)`. The two terms form an exact even integer, so `cos(pi*x)` is exactly one. The current phase expression doubles `x` and adds one before reduction. Its low binary64 component is then `2^53`, so adding one rounds to `2^53` and the phase reaches the sine kernel without the quarter-turn. [Implementation](../DoubleDouble/DDouble/DDouble_sincos.cs#L20)

At `double.BitDecrement(double.ScaleB(1d, 128))` and `double.BitIncrement(double.ScaleB(1d, 128))`, the squared phase `x^2/2` is also an even integer. Both Fresnel integrals return exactly `0.5`. The identities give `0.5 - g(x)` for `FresnelC` and `0.5 - f(x)` for `FresnelS`. The tails are approximately `2.57e-117` and `9.35e-40` near these inputs and each fits in the low binary64 component. [Test and reproduction note](../DoubleDoubleTest/DDouble/FresnelFunctionTests.cs#L23) · [Fresnel implementation](../DoubleDouble/DDouble/DDouble_fresnel.cs#L9) · [NIST DLMF Fresnel identities](https://dlmf.nist.gov/7.5.E3) · [NIST DLMF asymptotic expansions](https://dlmf.nist.gov/7.12#ii)

## Issue level C

The direct cosine result changes from one to zero for valid finite inputs. The Fresnel integrals consequently lose their leading tails for some large arguments.

## Fix difficulty C

Phase reduction needs to retain the fractional contribution of both binary64 components. The repair is localized to phase reduction and requires checks of large even and odd integers, half-integers, and ordinary inputs.

## Proposed fix

Reduce the absolute argument modulo two in both components before applying the quarter-turn, then evaluate the reduced phase with the existing kernel. Check the exact even integer above, its adjacent odd integers, and both binary64 neighbors of `2^128` in the Fresnel integrals.

## Resolution status

Open. The direct and downstream cases were reproduced in Debug. The cutoff test covers both coefficient paths using small offsets in the low component and records the affected binary64 neighbors for regression assertions when the fix is made.
