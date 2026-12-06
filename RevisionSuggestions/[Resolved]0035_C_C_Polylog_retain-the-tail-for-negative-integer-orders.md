# Retain the tail for negative integer orders

## Issue details

For orders `-4` through `-1`, `Polylog(n, -2^512)` returns zero. The corresponding rational functions have nonzero leading terms of magnitude `2^-512`, with signs alternating by order. The direct evaluation can overflow in its polynomial numerator and denominator, after which a NaN fallback returns zero. [Regression test](../DoubleDoubleTest/DDouble/PolylogFunctionTests.cs#L731) · [Implementation](../DoubleDouble/DDouble/DDouble_polylog.cs#L313)

## Issue level C

Four supported orders are affected at large negative arguments. Their outputs are small but well above the subnormal range.

## Fix difficulty C

Each rational function can be rewritten algebraically. The branch switch and behavior near the existing roots need validation.

## Proposed fix

For large `abs(x)`, evaluate the rational functions in `t = 1/x` after dividing both polynomials by the dominant power of `x`. Use a factored or Horner form. Test each sign and magnitude at `-2^512`, ordinary inputs around the switch, and roots such as `x = -1` where applicable.

## Resolution status

Resolved. Orders -4 through -1 evaluate their rational functions in the reciprocal argument when the original argument is very large and negative. The regression checks the transition and the alternating tails.
