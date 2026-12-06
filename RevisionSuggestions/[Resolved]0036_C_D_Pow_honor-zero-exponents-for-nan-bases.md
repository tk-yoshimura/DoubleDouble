# Honor zero exponents for NaN bases

## Issue details

`Pow(NaN, 0L)` returns NaN from the integer-exponent overload. The .NET reference returns one for this combination. The method tests the base for NaN before it handles exponent zero. [Regression test](../DoubleDoubleTest/DDouble/PowFunctionTests.cs#L344) · [Implementation](../DoubleDouble/DDouble/DDouble_pow.cs#L11) · [.NET Math.Pow special values](https://learn.microsoft.com/en-us/dotnet/api/system.math.pow?view=net-10.0)

## Issue level C

The trigger is a special-value pair. The integer exponent overload is widely used, so its identity behavior should be predictable for generic callers.

## Fix difficulty D

The order of two local guards determines the result. A focused test can verify neighboring nonzero exponent behavior.

## Proposed fix

Return one for exponent zero before checking whether the base is NaN. Test the integer overload explicitly with NaN, signed zero, and infinity at exponent zero, plus NaN with positive and negative nonzero exponents.

## Resolution status

Resolved. The integer-exponent overload evaluates the zero-exponent identity first. The regressions cover NaN, signed zeros, and infinities at exponent zero and NaN with nonzero exponents.
