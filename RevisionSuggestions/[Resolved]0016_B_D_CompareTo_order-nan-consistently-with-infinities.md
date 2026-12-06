# Order NaN consistently with infinities

## Issue details

`PositiveInfinity.CompareTo(NaN)` and `NaN.CompareTo(NegativeInfinity)` both return zero. The NaN branches only compare against finite operands, so comparisons with infinities fall through to equality. The .NET `Double.CompareTo` convention orders NaN below all numeric values. [Regression test](../DoubleDoubleTest/DDouble/CmpTests.cs#L472) · [Implementation](../DoubleDouble/DDouble/DDouble_cmp.cs#L419) · [.NET Double.CompareTo contract](https://learn.microsoft.com/en-us/dotnet/api/system.double.compareto?view=net-10.0)

## Issue level B

An inconsistent equality class can affect sorting, binary search, and ordered collections. The incorrect comparisons require special values.

## Fix difficulty D

The typed comparer can be fixed with explicit NaN handling and the object overload already delegates to it. The main work is testing ordering laws.

## Proposed fix

Compare NaN first, returning equality only for two NaNs. Then apply numeric ordering to all other values, including infinities. Test the sign in both operand orders, transitivity over NaN and both infinities, and consistency between typed and boxed calls.

## Resolution status

Resolved. The typed comparer orders NaN before every numeric value, including both infinities. The regression checks the complete pairwise ordering in typed and boxed calls.
