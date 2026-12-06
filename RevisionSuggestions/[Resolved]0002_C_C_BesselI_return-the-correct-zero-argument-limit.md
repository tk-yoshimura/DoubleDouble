# Return the correct zero-argument limit

## Issue details

`BesselI(-16.25, 0)` returns zero. The connection formula for negative order involves a singular `K` term with positive coefficient at this order, so the right-hand limit is positive infinity. The recurrence can return zero before reaching the negative-order correction. [Regression test](../DoubleDoubleTest/DDouble/BesselFunctionTests.cs#L82) · [Implementation](../DoubleDouble/DDouble/DDouble_bessel.cs#L124) · [Related implementation](../DoubleDouble/DDouble/DDouble_bessel.cs#L101) · [NIST DLMF connection formulas](https://dlmf.nist.gov/10.27) · [NIST DLMF limiting forms](https://dlmf.nist.gov/10.30)

## Issue level C

The case affects an exact endpoint for supported negative noninteger orders. Integer orders and ordinary positive arguments use separate behavior.

## Fix difficulty C

An explicit endpoint dispatch is local, but it needs a reliable sign rule and consistent treatment across the scaled and unscaled entry points.

## Proposed fix

Handle zero before the recurrence. Apply integer-order symmetry for negative integers and use the sign of `SinPi(-nu)` for the divergent negative noninteger limit. Test both signs of divergence, positive orders, order zero, and scaled mode.

## Resolution status

Resolved. Both public overloads handle zero before order dispatch. The regression checks integer orders, fractional orders with both signs of divergence, and scaled mode.
