# Classify overflow after applying the gamma factor

## Issue details

`BesselK(15.5, 2^-61)` returns positive infinity. Its leading term is approximately `3.263e300` and fits in the format. The direct noninteger series uses a cutoff on `(x/2)^nu` before combining its reciprocal with the gamma coefficient. [Test at line 229](../DoubleDoubleTest/DDouble/BesselFunctionTests.cs#L229) · [Implementation](../DoubleDouble/DDouble/DDouble_bessel.cs#L621) · [NIST DLMF modified Bessel limiting forms](https://dlmf.nist.gov/10.30)

## Issue level C

This is a false overflow within the supported order range. The cutoff can affect more than one order at very small arguments.

## Fix difficulty B

A stable replacement must track the combined exponent and preserve the approximation near the direct-series transition.

## Proposed fix

Use `LogGamma(nu) - Ln2 - nu*(Log(x) - Ln2)` or an equivalent exponent-separated representation for the dominant term. Confirm that omitted terms meet the error target before returning it. Test both sides of the old cutoff and the actual overflow boundary.

## Resolution status

Open. Implementation and regression verification are pending.
