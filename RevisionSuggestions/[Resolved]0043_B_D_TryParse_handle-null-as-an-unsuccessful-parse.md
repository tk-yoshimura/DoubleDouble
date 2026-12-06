# Handle null as an unsuccessful parse

## Issue details

`TryParse(null, out _)` throws `NullReferenceException` because the string overload reads `s.Length` before passing the text to the span parser. The expected result is `false` with an output value of zero. [Regression test](../DoubleDoubleTest/DDouble/StringTests.cs#L304) · [Implementation](../DoubleDouble/DDouble/DDouble_parse.cs#L18) · [Related implementation](../DoubleDouble/DDouble/DDouble_inumber.cs#L110) · [.NET Double.TryParse contract](https://learn.microsoft.com/en-us/dotnet/api/system.double.tryparse?view=net-10.0)

## Issue level B

Null is a common invalid input at application boundaries. The exception defeats a nonthrowing parse API and its generic forwarding overloads.

## Fix difficulty D

A null-safe span conversion or a direct guard is enough to reach the existing invalid-input path.

## Proposed fix

Send null to the empty-span path or return `false` and zero explicitly. Test the simple string overload, the provider overload, and a generic numeric caller. Keep the throwing `Parse` contract explicit.

## Resolution status

Resolved. The string overload forwards null as an empty span and returns false with positive zero. The regression checks direct calls, overloads with a provider or style, and generic numeric dispatch.
