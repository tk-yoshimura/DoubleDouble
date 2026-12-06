# Preserve the cosine quarter-turn for large dyadic inputs

## Issue details

`CosPi` returned zero for `x = (ddouble)double.ScaleB(1d, 105) + double.ScaleB(1d, 52)`. The two terms form an exact even integer, so `cos(pi*x)` is exactly one. The previous phase expression doubled `x` and added one before reduction. Its low binary64 component was then `2^53`, so adding one rounded to `2^53` and discarded the quarter-turn. [CosPi regression](../DoubleDoubleTest/DDouble/TrigonFunctionTests.cs#L171) · [Implementation](../DoubleDouble/DDouble/DDouble_sincos.cs#L20)

At `double.BitDecrement(double.ScaleB(1d, 128))` and `double.BitIncrement(double.ScaleB(1d, 128))`, the squared phase `x^2/2` is also an even integer. Both Fresnel integrals previously returned exactly `0.5`. The identities give `0.5 - g(x)` for `FresnelC` and `0.5 - f(x)` for `FresnelS`. The tails are approximately `2.57e-117` and `9.35e-40` near these inputs and each fits in the low binary64 component. [Fresnel regression](../DoubleDoubleTest/DDouble/FresnelFunctionTests.cs#L23) · [Fresnel implementation](../DoubleDouble/DDouble/DDouble_fresnel.cs#L9) · [NIST DLMF Fresnel identities](https://dlmf.nist.gov/7.5.E3) · [NIST DLMF asymptotic expansions](https://dlmf.nist.gov/7.12#ii)

## Issue level C

The direct cosine result changes from one to zero for valid finite inputs. The Fresnel integrals consequently lose their leading tails for some large arguments.

## Fix difficulty C

Phase reduction needs to retain the fractional contribution of both binary64 components. The repair is localized to phase reduction and requires checks of large even and odd integers, half-integers, and ordinary inputs.

## Proposed fix

Reduce the absolute argument modulo two in both components before applying the quarter-turn, then evaluate the reduced phase with the existing kernel. Check the exact even integer above, its adjacent odd integers, and both binary64 neighbors of `2^128` in the Fresnel integrals.

## Resolution status

Resolved. `CosPiHalf` reduces the two components modulo four and folds the phase by cosine symmetry. It evaluates the Padé approximations from `SinPiHalf` directly in its own method and combines the corrections with the cosine addition formula. `CosPi` uses `Ldexp` to double its argument. Inputs whose doubled argument overflows yield `NaN`. The regressions cover large integers with finite doubled arguments, half-integer offsets, the interpolation midpoints, and the Fresnel tails on both sides of `2^128`. The Bessel Hankel expansion uses its zero approximation where the computed phase has lost all fractional precision, preserving the large-negative-argument behavior covered by `AiryAi`. All 44 focused Release tests and all 984 Debug solution tests passed. [CosPiHalf implementation](../DoubleDouble/DDouble/DDouble_sincos.cs#L111) · [Interpolation regression](../DoubleDoubleTest/DDouble/TrigonFunctionTests.cs#L98) · [Half-integer offset regression](../DoubleDoubleTest/DDouble/TrigonFunctionTests.cs#L191) · [Bessel phase calculation](../DoubleDouble/DDouble/DDouble_bessel.cs#L1386) · [Airy regression](../DoubleDoubleTest/DDouble/AiryFunctionTests.cs#L566)
