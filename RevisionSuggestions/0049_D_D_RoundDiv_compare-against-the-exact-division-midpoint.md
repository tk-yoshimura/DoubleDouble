# Compare against the exact division midpoint

## Issue details

`UInt128.RoundDiv(10, 3)` returns 4 and `RoundDiv(2, 1)` returns 3. Nearest rounding gives 3 and 2. Comparing the remainder with `y >> 1` floors the midpoint for odd divisors, so some sub-midpoint remainders and even exact quotients are rounded upward. [Test at line 631](../DoubleDoubleTest/Utils/UInt128Test.cs#L631) · [Implementation](../DoubleDouble/UInt128/UInt128_arithmetics.cs#L357) · [Related implementation](../DoubleDouble/DDouble/DDouble_tostr.cs#L157)

## Issue level D

The faulty helper is internal. Its current decimal-formatting caller uses even powers of ten as divisors, which do not trigger the odd-divisor error.

## Fix difficulty D

The midpoint comparison can be corrected locally without increasing the range of intermediate integers.

## Proposed fix

Compare `remainder` with `divisor - remainder`, incrementing only when the remainder is at or above the exact midpoint. This retains upward ties for even divisors. Test divisor one, odd divisors on both sides of the midpoint, even ties, and divisors near `UInt128.MaxValue`.

## Resolution status

Open. Implementation and regression verification are pending.
