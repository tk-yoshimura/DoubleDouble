# Return exact trivial zeros before reflection

## Issue details

`RiemannZeta(-172)` returns NaN. Negative even integers are exact zeros. The reflection formula reaches a zero sine factor and a gamma factor that overflows, producing an indeterminate product. [Regression test](../DoubleDoubleTest/DDouble/RiemannZetaFunctionTests.cs#L16) · [Implementation](../DoubleDouble/DDouble/DDouble_riemannzeta.cs#L9) · [NIST DLMF zeta special values](https://dlmf.nist.gov/25.6)

## Issue level C

The failure occurs at exact negative even inputs beyond the reflection cutoff. It also propagates through `DirichletEta` at these arguments.

## Fix difficulty D

A finite-integer parity check can bypass the problematic product. The main concern is preserving nearby noninteger behavior.

## Proposed fix

Recognize exact finite negative even integers using the full argument before evaluating the reflection formula. Return zero for those inputs and test `-170`, `-172`, larger negative even integers, adjacent nonintegers, and the corresponding eta calls.

## Resolution status

Resolved. Zeta and eta return exact zeros at negative even integers before reflection or scaling. The regressions cover large arguments and noninteger values on either side of a zero.
