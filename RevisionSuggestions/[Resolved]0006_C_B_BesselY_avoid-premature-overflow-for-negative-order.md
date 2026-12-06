# Avoid premature overflow for negative order

## Issue details

`BesselY(-18.25, 2^-50)` returns negative infinity, while the connection formula and the small-argument leading term give approximately `-2.504e294`. The negative-order recurrence obtains its starting values from direct series, where intermediate powers can exceed range even when their combination is finite. [Regression test](../DoubleDoubleTest/DDouble/BesselFunctionTests.cs#L255) · [Implementation](../DoubleDouble/DDouble/DDouble_bessel.cs#L2424) · [Related implementation](../DoubleDouble/DDouble/DDouble_bessel.cs#L2418) · [NIST DLMF connection formulas](https://dlmf.nist.gov/10.4) · [NIST DLMF limiting forms](https://dlmf.nist.gov/10.7)

## Issue level C

The error affects extreme small-argument evaluations for negative fractional orders. The resulting infinity can contaminate further computations that combine `J` and `Y`.

## Fix difficulty B

A reliable fix involves range control across the seed calculations and recurrence. It needs to preserve cancellation near orders whose reflection coefficients are small.

## Proposed fix

Compute scaled seeds and carry their exponents through the recurrence, or use a scaled positive-order connection formula when well conditioned. Verify the reported value, both signs of the reflection coefficient, near-half orders, and a true-overflow case.

## Resolution status

Resolved. The negative-order recurrence dispatches tiny arguments to an exponent-separated connection formula. Tests cover both signs of the reflection coefficient, orders close to a half-integer, and true overflow.
