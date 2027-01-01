# Keep the half-unit correction in the positive inverse digamma tail

## Issue details

At `x = 64`, `InverseDigamma(x)` returned approximately `6.235149080811616882909238708928e27`. The inverse asymptotic series gives `6.235149080811616882909238709428e27`. Starting with `ψ(y) = log(y) − 1/(2y) − 1/(12y²) + …` gives `y = exp(x) + 1/2 − exp(−x)/24 + …`. The former positive tail kept only the first term and lost the representable half unit. [Regression test](../DoubleDoubleTest/DDouble/GammaFunctionTests.cs#L556) · [Implementation](../DoubleDouble/DDouble/DDouble_invdigamma.cs#L71) · [NIST DLMF digamma expansion](https://dlmf.nist.gov/5.11.E2)

## Issue level C

The positive tail loses double-double precision for results where the half unit is still significant.

## Fix difficulty D

The first correction is a constant. The existing exponential operation evaluates the leading term.

## Proposed fix

Use `exp(x) + 1/2` from `x = 40`. The next relative correction is below `1e-36` there. Verify the old and new dispatch boundaries and the independently evaluated inverse values.

## Resolution status

Resolved. The positive tail uses `exp(x) + 1/2` from `x = 40`. Independent reference values verify the old and new dispatch boundaries. All 76 focused Debug tests and all 1,226 Debug tests across both test projects passed. Coverlet measured 44/56 branches for `InverseDigamma`. [Coverage report](./COVERAGE_REPORT.md)
