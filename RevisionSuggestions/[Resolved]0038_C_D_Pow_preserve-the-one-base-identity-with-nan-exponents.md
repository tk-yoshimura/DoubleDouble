# Preserve the one-base identity with NaN exponents

## Issue details

`Pow(1, NaN)` returns NaN in the double-double exponent overload. The existing special-value check propagates NaN immediately, while `.NET Math.Pow(1, NaN)` returns one. [Regression test](../DoubleDoubleTest/DDouble/PowFunctionTests.cs#L443) · [Implementation](../DoubleDouble/DDouble/DDouble_pow.cs#L93) · [.NET Math.Pow special values](https://learn.microsoft.com/en-us/dotnet/api/system.math.pow?view=net-10.0)

## Issue level C

The discrepancy concerns one special argument pair in a widely used function. Base one is common in generic numerical expressions.

## Fix difficulty D

The base-one identity needs one localized check before general NaN handling, with explicit regression coverage.

## Proposed fix

Return one for an exact base of one before applying the NaN rules for the exponent. Test a base immediately adjacent to one with a NaN exponent, along with one, negative one, and ordinary NaN inputs.

## Resolution status

Resolved. An exact base of one returns one with a NaN exponent. The regression covers one, negative one, and the neighboring values represented by low components.
