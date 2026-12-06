# Preserve parity of large integer exponents

## Issue details

`Pow(-2, 2^63 + 1)` returns positive infinity. The exact exponent is odd, so the overflow must be negative. The negative-base path forwards large exponents to binary64 `Pow`, where the high component drops the unit that determines parity. [Test at line 420](../DoubleDoubleTest/DDouble/PowFunctionTests.cs#L420) · [Implementation](../DoubleDouble/DDouble/DDouble_pow.cs#L88) · [Related implementation](../DoubleDouble/DDouble/DDouble_inumber.cs#L66)

## Issue level C

This requires a large integer exponent stored across the double-double components. It can give the wrong sign for overflow or underflow, including signed zero.

## Fix difficulty B

Parity must be determined from the complete exponent and retained through magnitude evaluation. The boundary around the signed 64-bit range needs careful coverage.

## Proposed fix

Classify integer and parity using the full exponent before any narrowing. For integers outside the `long` path, evaluate the magnitude on the absolute base and restore the sign from parity. Test neighboring even and odd values on both sides of the range, reciprocal exponents, and a base of negative one.

## Resolution status

Open. Implementation and regression verification are pending.
