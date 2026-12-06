# Avoid reciprocal overflow near order zero

## Issue details

`BesselK(1/16, 2^-1023)` returns positive infinity. The first two small-argument terms give about `1.428e20`. The near-integer series computes `log(2/x)` by forming the reciprocal and doubling it, which overflows before the logarithm. [Regression test](../DoubleDoubleTest/DDouble/BesselFunctionTests.cs#L252) · [Implementation](../DoubleDouble/DDouble/DDouble_bessel.cs#L2141) · [NIST DLMF modified Bessel limiting forms](https://dlmf.nist.gov/10.30)

## Issue level D

The affected path requires both a small order offset and an extreme positive argument. Adjacent calls remain finite until the intermediate reaches its limit.

## Fix difficulty C

The offending logarithm can be rewritten locally. The rest of the near-integer family shares related expressions and needs a focused range audit.

## Proposed fix

Evaluate `log(2/x)` as `Ln2 - Log(x)`. Audit fractional powers and the near-zero, near-one, and near-integer seeds for further intermediate overflow. Test both order signs at `2^-1022` and `2^-1023` and verify scaled mode.

## Resolution status

Resolved. The near-zero-order kernel computes the logarithm without forming a reciprocal. The near-one kernel scales its leading term when the argument is tiny. The regressions cover both order signs and scaled mode.
