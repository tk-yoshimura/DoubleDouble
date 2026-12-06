# Exclude infinity from integer classification

## Issue details

`IsInteger` returns true for positive and negative infinity because truncation leaves infinity unchanged and equality then succeeds. Integer classification is defined for finite integers. [Regression test](../DoubleDoubleTest/DDouble/INumberTests.cs#L236) · [Implementation](../DoubleDouble/DDouble/DDouble_inumber.cs#L66) · [Related implementation](../DoubleDouble/DDouble/DDouble_pow.cs#L93) · [.NET Double.IsInteger contract](https://learn.microsoft.com/en-us/dotnet/api/system.double.isinteger?view=net-10.0)

## Issue level A

`IsInteger` is a foundational predicate used by parity checks and several numerical dispatch paths, including powers, gamma, and special-function degree handling. A false positive can select an integer-only branch.

## Fix difficulty D

The main change is a finite-value guard. Existing callers should be checked for any explicit reliance on the previous classification.

## Proposed fix

Require `IsFinite(value)` before comparing with `Truncate(value)`. Check both infinities, NaN, signed zeros, exact finite integers with low components, and finite nonintegers. Verify `IsEvenInteger` and `IsOddInteger` at the same boundaries.

## Resolution status

Resolved. The integer predicate first requires a finite value. The regressions cover infinities, NaN, signed zeros, and parity for finite values with a nonzero low component.
