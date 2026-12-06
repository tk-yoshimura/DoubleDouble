# Resolve equal-magnitude ties by sign

## Issue details

`MaxMagnitude(1, -1)` returns `-1` and `MinMagnitude(-1, 1)` returns `1`. The equal-absolute-value case falls through to the second operand. The expected ordering selects `+1` for the maximum and `-1` for the minimum. [Regression test](../DoubleDoubleTest/DDouble/INumberTests.cs#L268) · [Implementation](../DoubleDouble/DDouble/DDouble_inumber.cs#L70) · [Related implementation](../DoubleDouble/DDouble/DDouble_frexp.cs#L40) · [.NET Double.MaxMagnitude](https://learn.microsoft.com/en-us/dotnet/api/system.double.maxmagnitude?view=net-10.0) · [.NET Double.MinMagnitude](https://learn.microsoft.com/en-us/dotnet/api/system.double.minmagnitude?view=net-10.0)

## Issue level B

Ties occur for ordinary opposite-sign inputs, as well as signed zeros and infinities. Magnitude selection also feeds the scaling helpers, even though the scale exponent is the same for most ties.

## Fix difficulty C

The tie rule is local, but all magnitude variants need consistent NaN and signed-zero behavior.

## Proposed fix

Keep absolute-value comparison as the primary key and break a tie using sign, preferring positive for the maximum and negative for the minimum. Check both operand orders, signed zero, opposing infinities, and each variant's NaN rules.

## Resolution status

Resolved. All four magnitude selectors break equal-magnitude ties by sign. The regression covers both argument orders with finite values, signed zeros, and infinities, and the existing tests check NaN handling.
