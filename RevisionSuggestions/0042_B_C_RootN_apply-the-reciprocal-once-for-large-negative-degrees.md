# Apply the reciprocal once for large negative degrees

## Issue details

`RootN(2^257, -257)` returns 2. The negative degree denotes the reciprocal root, which is 0.5. The large-degree branch forms a negative exponent and the common return path takes a second reciprocal. [Test at line 81](../DoubleDoubleTest/DDouble/RootFunctionTests.cs#L81) · [Implementation](../DoubleDouble/DDouble/DDouble_root.cs#L5)

## Issue level B

The error affects a full branch of supported negative degrees. The returned value can be the reciprocal of the requested result.

## Fix difficulty C

The branch already computes an absolute degree. The work is to use that degree consistently and cover odd negative bases, domain errors, and the minimum integer degree.

## Proposed fix

Compute every finite root using the nonnegative degree magnitude, then apply the reciprocal once for a negative degree. Pass the magnitude to the small-degree helpers where applicable. Test degrees on both sides of 256, negative odd bases, signed zero, and `int.MinValue`.

## Resolution status

Open. Implementation and regression verification are pending.
