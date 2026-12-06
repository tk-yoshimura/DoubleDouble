# Give centered hyperbolic infinity the limit sign

## Issue details

`KeplerE(+Infinity, e, centered: true)` with `e > 1` returns positive infinity. The centered quantity is `x - m`. Its limit is negative infinity because the hyperbolic root grows logarithmically as `m` grows. [Regression test](../DoubleDoubleTest/DDouble/KeplerFunctionTests.cs#L399) · [Implementation](../DoubleDouble/DDouble/DDouble_kepler.cs#L5)

## Issue level D

The discrepancy concerns an exact infinite input in one mode of a specialized API. Finite computations do not depend on the return at this endpoint.

## Fix difficulty D

The existing hyperbolic infinity guard can distinguish centered mode with a local branch. The negative cases follow from odd symmetry.

## Proposed fix

Return negative infinity from the positive-input hyperbolic infinity branch when centered mode is selected. Test all sign and mode combinations for both hyperbolic and elliptic inputs.

## Resolution status

Resolved. The centered hyperbolic branch returns the limit of the opposite sign from the infinite anomaly. The regression checks both signs and both modes for elliptic, unit-eccentricity, and hyperbolic cases.
