# Evaluate finite offsets near poles

## Issue details

At offset `2^-97` from zero or from the pole at `-2`, order 1 returns positive infinity and order 2 returns NaN. The leading terms of the form `(-1)^(n+1) n! / offset^(n+1)` are finite at these offsets. A fixed exponent cutoff classifies nonzero offsets as poles. [Regression test](../DoubleDoubleTest/DDouble/PolygammaFunctionTests.cs#L18) · [Implementation](../DoubleDouble/DDouble/DDouble_polygamma.cs#L25) · [Related implementation](../DoubleDouble/DDouble/DDouble_polygamma.cs#L24) · [NIST DLMF polygamma recurrences](https://dlmf.nist.gov/5.15)

## Issue level C

High derivatives near poles are specialized and the tested offsets are extreme. Incorrect pole classification can still erase valid results across several orders and both argument branches.

## Fix difficulty B

A safe replacement needs signed and scaled evaluation by order, plus balanced error and overflow checks when the pole term dominates.

## Proposed fix

Distinguish exact poles first. Evaluate the near-pole term from the signed offset and a scaled power, then add a bounded regular contribution when required for accuracy. Test both sides of a negative pole, the positive origin, and orders whose leading term truly overflows.

## Resolution status

Resolved. Near a pole the scaled leading term preserves both the sign of the offset and the available exponent range. The regressions distinguish finite offsets, exact poles, and true overflow.
