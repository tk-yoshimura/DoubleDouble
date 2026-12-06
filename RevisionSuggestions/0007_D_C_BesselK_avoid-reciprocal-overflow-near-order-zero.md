# Avoid reciprocal overflow near order zero

## Issue details

`BesselK(1/16, 2^-1023)` returns positive infinity. The first two small-argument terms give about `1.428e20`. The near-integer series computes `log(2/x)` by forming the reciprocal and doubling it, which overflows before the logarithm. [Test at line 219](../DoubleDoubleTest/DDouble/BesselFunctionTests.cs#L219) · [Implementation](../DoubleDouble/DDouble/DDouble_bessel.cs#L2127) · [NIST DLMF modified Bessel limiting forms](https://dlmf.nist.gov/10.30)

## Issue level D

The affected path requires both a small order offset and an extreme positive argument. Adjacent calls remain finite until the intermediate reaches its limit.

## Fix difficulty C

The offending logarithm can be rewritten locally. The rest of the near-integer family shares related expressions and needs a focused range audit.

## Proposed fix

Evaluate `log(2/x)` as `Ln2 - Log(x)`. Audit fractional powers and the near-zero, near-one, and near-integer seeds for further intermediate overflow. Test both order signs at `2^-1022` and `2^-1023` and verify scaled mode.

## Resolution status

Open. Implementation and regression verification are pending.
