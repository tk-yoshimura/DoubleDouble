# Use the first-order Mathieu series near zero

## Issue details

For `n = 1` and `q = double.BitIncrement(2^-50)`, the cosine coefficient recurrence can produce nonfinite coefficients. Normalization then throws `ArithmeticException`. The first-order perturbation at fixed `x` is `cos(x) - q cos(3x) / 8`, with a finite remainder of order `q^2`. The sine solution has the corresponding `sin(x) - q sin(3x) / 8` expansion. For odd order, a negative parameter also sends the sine solution through the cosine coefficient generator. [Cutoff test](../DoubleDoubleTest/DDouble/MathieuFunctionTests.cs#L40) · [Public regression](../DoubleDoubleTest/DDouble/MathieuFunctionTests.cs#L62) · [Coefficient selection](../DoubleDouble/DDouble/DDouble_mathieu.cs#L503)

## Issue level C

The exception affects a narrow parameter range in the first-order solutions.

## Fix difficulty D

The existing near-zero series can handle first-order inputs in this range through the coefficient generators' cutoff check.

## Proposed fix

Use `ILogB(q)` to select the first-order series below exponent `-28` in both zero-shifted generators. At this cutoff the first omitted power, `q^4`, is bounded by `2^-112`. Verify the normalized Fourier solutions around the cutoffs and the public functions for both parameter signs.

## Resolution status

Resolved. Both zero-shifted coefficient generators now compare ILogB(q) with the cutoff exponent and select the first-order series for sufficiently small parameters. The tests cover the neighboring binary64 values, nonzero low words at the cutoffs, and both signs of the public parameter. The 17 focused cases and all 1,017 Debug tests across the two test projects passed.
