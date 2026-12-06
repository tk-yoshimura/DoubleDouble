# Keep the decimal point with an accepted final newline

## Issue details

Parsing `"0.125\n"` returns `0.0125`. The legacy grammar accepts a final LF. Here the decimal integer helper consumes that LF, but the floating parser counted it as a fractional digit while computing the scale. [Regression test](../DoubleDoubleTest/DDouble/StringTests.cs#L451) · [Implementation](../DoubleDouble/DDouble/DDouble_parse.cs#L39) · [Related implementation](../DoubleDouble/UInt128/UInt128_parse.cs#L48)

## Issue level C

A common trailing delimiter silently changes the numeric value. The mismatch matters to string and span callers that pass lines directly.

## Fix difficulty C

Removing one accepted LF before digit counting is simple. Existing tests capture legacy final-LF behavior for longer mantissas, so the externally visible change needs a compatibility decision.

## Proposed fix

Normalize the accepted final LF at the floating-point grammar boundary before computing digit positions. Verify that the accepted forms agree with their LF-free equivalents, including fraction-only magnitudes, exponents, long mantissas, and signed zero. Review the existing legacy integer-chunk behavior explicitly.

## Resolution status

Resolved. The floating parser removes one grammar-accepted final LF before counting digits. The string and span regressions cover fractional and long mantissas, exponent notation, signed zero, and rejected suffixes.
