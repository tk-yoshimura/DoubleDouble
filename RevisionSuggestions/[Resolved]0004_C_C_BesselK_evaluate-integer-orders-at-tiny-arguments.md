# Evaluate small integer orders at tiny arguments

## Issue details

`K(0, 2^-600)` and `K(1, 2^-600)` return positive infinity. The corresponding leading terms are `log(2/x) - EulerGamma`, about 416, and `1/x`, exactly `2^600` for this input. The kernels currently infer divergence from the underflowed square of a nonzero argument. [Regression test](../DoubleDoubleTest/DDouble/BesselFunctionTests.cs#L149) · [Implementation](../DoubleDouble/DDouble/DDouble_bessel.cs#L695) · [Related implementation](../DoubleDouble/DDouble/DDouble_bessel.cs#L719) · [NIST DLMF modified Bessel limiting forms](https://dlmf.nist.gov/10.30)

## Issue level C

The incorrect overflow affects the two base orders, which also seed higher-order recurrences. The reported input is very small.

## Fix difficulty C

Separate leading-term returns are feasible for orders zero and one. Regression testing must distinguish a vanishing correction from genuine overflow in the reciprocal and higher-order seeds.

## Proposed fix

Handle exact zero separately. When the square underflows, retain the leading term using `Ln2 - Log(x)` for order zero and a range-aware reciprocal for order one. Test tiny positive inputs, zero, and a case where `1/x` truly overflows.

## Resolution status

Resolved. The order-zero kernel uses the logarithmic leading term and the order-one kernel scales the reciprocal when the square underflows. The regression covers finite and overflowing results, both public overloads, and zero.
