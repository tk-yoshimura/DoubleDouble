# Round the full expansion to binary32

## Issue details

Casting `1 + 2^-24 + 2^-80` to `float` returns `1f`. The complete expansion lies above the midpoint between `1f` and `float.BitIncrement(1f)`. The cast currently narrows only the high binary64 component. [Regression test](../DoubleDoubleTest/DDouble/CastTests.cs#L120) · [Implementation](../DoubleDouble/DDouble/DDouble_cast.cs#L13) · [Related implementation](../DoubleDouble/QDouble/QDouble_convert.cs#L127)

## Issue level B

A core interoperation conversion can silently choose the wrong adjacent value. The trigger is narrow, but it arises at many binary32 midpoints and can affect generic callers that route through the cast.

## Fix difficulty B

Correct rounding must inspect the exact residual through normal, subnormal, and overflow boundaries. The quad-double binary conversion offers a model.

## Proposed fix

Round the combined components directly onto the binary32 grid using nearest-even. Retain a fast path where the low component cannot change the result. Test exact ties, either side of each tie, both signs, and the subnormal and overflow boundaries.

## Resolution status

Resolved. The cast rounds both components directly to the binary32 grid with nearest-even ties. The regression checks both signs around normal, subnormal, and overflow midpoints.
