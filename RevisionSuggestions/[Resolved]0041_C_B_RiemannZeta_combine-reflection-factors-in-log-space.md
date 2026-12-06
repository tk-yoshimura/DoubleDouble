# Combine reflection factors in log space

## Issue details

`RiemannZeta(-171)` returns positive infinity. The reflection formula yields approximately `1.282e172`, which is finite. The separate gamma factor overflows before it is combined with the power of `2*pi`. [Regression test](../DoubleDoubleTest/DDouble/RiemannZetaFunctionTests.cs#L41) · [Implementation](../DoubleDouble/DDouble/DDouble_riemannzeta.cs#L26) · [Related implementation](../DoubleDouble/DDouble/DDouble_riemannzeta.cs#L110) · [NIST DLMF zeta reflection formulas](https://dlmf.nist.gov/25.4)

## Issue level C

The problem starts in the far negative range and also affects eta, which evaluates zeta internally. It changes some finite reflected values into infinities.

## Fix difficulty B

The combined evaluation needs sign extraction, a stable sine magnitude near trivial zeros, and accurate transitions to the current direct formula.

## Proposed fix

Evaluate the reflected magnitude using `LogGamma(1-x)`, the logarithm of the sine magnitude, and the remaining factors in the same scale. Restore the sine sign after exponentiation and coordinate the exact-zero path with issue 0040. Test alternating negative odd integers and a nearby noninteger with independent references.

## Resolution status

Resolved. The reflection path combines the logarithms before exponentiating and restores the sine sign. The regressions cover alternating odd arguments and noninteger values next to a trivial zero.
