# Return signed zero for extreme negative exponents

## Issue details

`TryParse` throws `OverflowException` for `"1e-2147483648"` and `"1.2e-2147483647"`. Both magnitudes underflow to zero. The adjusted exponent can reach `Int32.MinValue`, which the reciprocal power path cannot negate safely. [Regression test](../DoubleDoubleTest/DDouble/StringTests.cs#L422) · [Implementation](../DoubleDouble/DDouble/DDouble_parse.cs#L116) · [Related implementation](../DoubleDouble/DDouble/DDouble_tostr.cs#L222)

## Issue level C

These exponent sizes are extreme, but both string and span consumers expect a stable result from the nonthrowing parser.

## Fix difficulty C

The parsing and scaling path must keep the adjusted exponent wide until it can classify underflow. Tests must distinguish zero, a nonzero subnormal, and invalid syntax.

## Proposed fix

Compute the effective exponent in `long` and return signed zero when the magnitude is safely below the rounding threshold. Convert to the table index only after the range check. Test both signs of the reported strings, malformed exponents, and nearby subnormal decimal values.

## Resolution status

Resolved. The parser returns signed zero before an out-of-range exponent reaches the power table. The string and span regressions cover both signs and nearby subnormal values.
