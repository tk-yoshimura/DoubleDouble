# Keep infinity through compensated aggregation

## Issue details

`Sum` and `Average` on `[+Infinity, 1]` return NaN. Reversing the inputs gives positive infinity. The compensation update can subtract infinite terms and feed NaN into the next iteration. [Regression test](../DoubleDoubleTest/DDouble/EnumTests.cs#L94) · [Implementation](../DoubleDouble/DDouble/DDouble_enumexpand.cs#L28) · [Related implementation](../DoubleDouble/DDouble/DDouble_enumexpand.cs#L15)

## Issue level B

The sequence is short and ordinary apart from one infinite input. Both aggregation APIs can produce order-dependent results, which affects callers that process the same values in different orders.

## Fix difficulty C

Both loops use the same compensation pattern, so they need a consistent nonfinite policy alongside checks for finite sums and empty inputs.

## Proposed fix

Apply compensation only while its operands and result are finite. On nonfinite input, follow ordinary addition rules so a single-sign infinity survives finite values and opposing infinities or NaN produce NaN. Preserve single-pass enumeration and the existing average count behavior.

## Resolution status

Resolved. The shared accumulation step uses ordinary addition for nonfinite values. The regression checks both orders of finite and infinite operands, repeated infinities, and opposing infinities.
