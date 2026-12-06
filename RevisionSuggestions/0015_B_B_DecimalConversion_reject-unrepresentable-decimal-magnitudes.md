# Reject unrepresentable decimal magnitudes

## Issue details

Converting either sign of `2^96` to `decimal` returns zero. Both magnitudes exceed the decimal range. The conversion passes the low 96 bits of a `UInt128` significand to the decimal constructor, discarding the high word without checking representability. [Test at line 377](../DoubleDoubleTest/DDouble/CastTests.cs#L377) · [Implementation](../DoubleDouble/DDouble/DDouble_cast.cs#L168) · [Related implementation](../DoubleDouble/QDouble/QDouble_convert.cs) · [.NET Decimal range](https://learn.microsoft.com/en-us/dotnet/api/system.decimal.maxvalue?view=net-10.0)

## Issue level B

A public conversion silently maps large finite inputs to unrelated values. The decimal cast is also part of numeric interoperability.

## Fix difficulty B

The change must coordinate magnitude checks, allowable scale, and rounding near the 96-bit limit. A high-word guard alone would leave other range cases unaddressed.

## Proposed fix

Round to a decimal significand and scale in the allowed range, then validate magnitude before narrowing. Report `OverflowException` for unrepresentable finite values. Test `decimal.MinValue`, `decimal.MaxValue`, their adjacent representable double-double values, and both signs of `2^96`.

## Resolution status

Open. Implementation and regression verification are pending.
