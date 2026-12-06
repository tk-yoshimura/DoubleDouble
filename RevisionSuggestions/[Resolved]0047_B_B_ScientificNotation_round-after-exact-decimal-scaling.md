# Round after exact decimal scaling

## Issue details

`ToString("E2")` emits `1.37E12` for `1_375_000_000_000` and for that value plus `2^-40`. Under the formatter's midpoint convention, both should produce `1.38E12`. The two scaled integer products truncate before the final decimal rounding step. [Regression test](../DoubleDoubleTest/DDouble/StringTests.cs#L489) · [Implementation](../DoubleDouble/DDouble/DDouble_tostr.cs#L127) · [Related implementation](../DoubleDouble/DDouble/DDouble_cast.cs#L176)

## Issue level B

The error can appear at ordinary formatting precisions and exactly representable values. Text output may then communicate an incorrect rounded value to other systems.

## Fix difficulty B

Correcting the midpoint requires carrying the product remainder or using exact arithmetic near ambiguous cases. The formatting core also feeds decimal conversion.

## Proposed fix

Preserve discarded scaling information through the decimal rounding step, or use exact dyadic-to-decimal rounding near a midpoint. Test both signs below, at, and above ties over multiple decimal exponents, along with carry into a new exponent and `TryFormat`.

## Resolution status

Resolved. Formatting rounds from the complete binary expansion after exact decimal scaling. The regression checks both signs and multiple exponents, including carry into a new exponent and span formatting.
