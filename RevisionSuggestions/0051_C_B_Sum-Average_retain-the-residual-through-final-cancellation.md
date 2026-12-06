# Retain the residual through final cancellation

## Issue details

The three `ddouble` inputs `[1 + 2^-54, 1 + 2^-110, -2 - 2^-54]` are exactly representable. Their exact sum is `2^-110` and their exact mean is `2^-110 / 3`. The current `Sum` and `Average` both return zero. Splitting the last input into the separate terms `-2` and `-2^-54` gives the correct sum and a mean of `2^-112` for the four-term sequence. [Test and reproduction note](../DoubleDoubleTest/DDouble/EnumTests.cs#L92) · [Accumulation implementation](../DoubleDouble/DDouble/DDouble_enumexpand.cs#L28)

After the first two inputs, the residual is held in the compensation. Applying it to the three-term sequence's final input rounds it away in the low component before the cancellation. The aggregate therefore loses the only nonzero part of the mathematical result.

## Issue level C

This cancellation pattern affects both aggregate functions on finite exact inputs. It requires small separated components and a later term that cancels the larger components.

## Fix difficulty B

The compensation update needs to preserve errors from applying the previous compensation as well as from adding the corrected input. A change requires checking summation accuracy, overflow, nonfinite inputs, and the single-pass behavior of both aggregates.

## Proposed fix

Use an error-free addition step for applying the compensation and carry its residual through the accumulation. Add the three-term sum and average as regressions alongside the four-term case and the existing nonfinite cases. Confirm the intended accuracy guarantee for highly cancelling inputs, which the aggregate entries in the README currently leave unspecified. [Function list](../README.md#functions) · [Nonfinite aggregation regression](./%5BResolved%5D0017_B_C_Sum-Average_keep-infinity-through-compensated-aggregation.md)

## Resolution status

Open. Both zero results were reproduced in Debug. The test asserts the exact four-term results and records the three-term input for a future regression.
