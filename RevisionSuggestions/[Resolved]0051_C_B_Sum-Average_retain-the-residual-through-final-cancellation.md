# Retain the residual through final cancellation

## Issue details

The three `ddouble` inputs `[1 + 2^-54, 1 + 2^-110, -2 - 2^-54]` are exactly representable. Their exact sum is `2^-110` and their exact mean is `2^-110 / 3`. The previous `Sum` and `Average` both returned zero. Splitting the last input into the separate terms `-2` and `-2^-54` gives the correct sum and a mean of `2^-112` for the four-term sequence. [Regression test](../DoubleDoubleTest/DDouble/EnumTests.cs#L94) · [Accumulation implementation](../DoubleDouble/DDouble/DDouble_enumexpand.cs#L26)

After the first two inputs, the previous implementation held the residual in the compensation. Applying it to the three-term sequence's final input rounded it away in the low component before the cancellation and lost the only nonzero part of the mathematical result.

## Issue level C

This cancellation pattern affects both aggregate functions on finite exact inputs. It requires small separated components and a later term that cancels the larger components.

## Fix difficulty B

The compensation update needs to preserve errors from applying the previous compensation as well as from adding the corrected input. A change requires checking summation accuracy, overflow, nonfinite inputs, and the single-pass behavior of both aggregates.

## Proposed fix

Use an error-free addition step for applying the compensation and carry its residual through the accumulation. Check the exact three-term and four-term sums and the rounded averages alongside the existing nonfinite cases. [Nonfinite aggregation regression](./%5BResolved%5D0017_B_C_Sum-Average_keep-infinity-through-compensated-aggregation.md)

## Resolution status

Resolved. `Sum` and `Average` retain the rounding residual from applying the carry and the residual from adding the corrected input. They include the final carry in the result. The regression covers both signs of the three-term and four-term sequences. All 172 focused tests and all 958 Debug solution tests passed.
