# Saturate valid large positive effective exponents

## Issue details

`TryParse("10e2147483647", out _)` throws `OverflowException`. The exponent token fits `Int32`, but adding the mantissa position overflows. The numeric value is far beyond the finite range and the expected result is positive infinity. [Regression test](../DoubleDoubleTest/DDouble/StringTests.cs#L422) · [Implementation](../DoubleDouble/DDouble/DDouble_parse.cs#L116) · [Related implementation](../DoubleDouble/DDouble/DDouble_parse.cs#L132) · [.NET Double.TryParse overflow behavior](https://learn.microsoft.com/en-us/dotnet/api/system.double.tryparse?view=net-10.0)

## Issue level C

The input is synthetic and very large, but a valid exponent token triggers an exception through the nonthrowing parser.

## Fix difficulty C

The parser needs a wider effective exponent and a range check that also accounts for zero mantissas and the representation boundary.

## Proposed fix

Compose the effective exponent in `long` after parsing the token. Classify clearly out-of-range magnitudes before casting to `int` or entering the power table, returning signed infinity for nonzero values. Test both signs, zero mantissas, and adjacent accepted exponent tokens along with issue 0045.

## Resolution status

Resolved. The parser combines the exponent and the mantissa position in Int64, then returns signed infinity for out-of-range nonzero magnitudes. The string and span regressions cover both signs and zero mantissas.
