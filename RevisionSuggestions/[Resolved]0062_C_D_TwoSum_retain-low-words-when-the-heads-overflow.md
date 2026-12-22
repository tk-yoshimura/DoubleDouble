# Retain low words when the heads overflow in compensated addition

## Issue details

Let `M = double.MaxValue` and `h = 2^969`. In `TwoSum(M - h, 2h)`, the leading binary64 words sum to `M + 2h`, the overflow midpoint. The baseline returns infinity before adding the low word `-h`. The exact sum `M + h` is representable as a double-double. A second reproduction uses `3h - 2^900` as the other operand, which leaves the full sum just below the overflow midpoint. Both reproductions fail for either sign. [Regression tests](../DoubleDoubleTest/DDouble/ArithmeticTests.cs#L586) · [Compensated addition](../DoubleDouble/DDouble/DDouble_arithmetic.cs#L532)

## Issue level C

The error affects compensated arithmetic and quad-double addition when the binary64 heads overflow and the low words pull their sum back into range.

## Fix difficulty D

Both compensated-addition overloads can pass the original words to the existing overflow renormalization helper.

## Proposed fix

On intermediate overflow, order the original finite heads by magnitude and evaluate the full expansion against the overflow midpoint. Choose the low word from the compensated excess. Preserve the classification for nonfinite operands. Use the same compensated addition to normalize the quad-double constructor inputs. Verify cases below, at, and above the midpoint for both signs.

## Resolution status

Resolved. `TwoSum` sends overflowing heads and both low words to the shared overflow helper. The quad-double constructor uses that result directly. Regression cases cover both compensated overloads, the public constructor and addition, both signs, and nonfinite operands. All 120 focused Debug tests and all 1,097 Debug tests across the two test projects passed. Branch coverage of `RenormalizeOverflow` rose from 4/6 to 8/8. [Overflow renormalization](../DoubleDouble/DDouble/DDouble_arithmetic.cs#L585) · [Quad-double constructor](../DoubleDouble/QDouble/QDouble.cs#L15)
