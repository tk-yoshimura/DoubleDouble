# Retain low components when scaling to subnormal

## Issue details

`qdouble.ScaleB(1 + 2^-54 + 2^-110, -1075)` returns zero. The exact scaled expansion is just above the midpoint and rounds to `double.Epsilon`. The implementation scales each double-double component before recombining them, which can discard decisive low bits. [Regression test](../DoubleDoubleTest/QDouble/NumericTests.cs#L189) · [Implementation](../DoubleDouble/QDouble/QDouble_scaling.cs#L5) · [Related implementation](../DoubleDouble/DDouble/DDouble_ldexp.cs#L8)

## Issue level C

This affects a primitive used across quad-double code. The observed failure occurs at a subnormal rounding boundary.

## Fix difficulty B

The repair must round all four binary components jointly near underflow. Fixing the underlying double-double scaler alone leaves rounding between the two partial results.

## Proposed fix

Use an exact binary-unit or equivalent compensated path around subnormal boundaries and round the final expansion once. Reuse the boundary strategy from issue 0033 where practical. Test a midpoint moved only by each low component, both signs, and normal powers of two.

## Resolution status

Resolved. Quad-double scaling applies one nearest-even rounding to all four binary components. The regression checks midpoint perturbations in several components, including both signs.
