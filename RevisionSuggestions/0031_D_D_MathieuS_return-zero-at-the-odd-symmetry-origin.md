# Return zero at the odd-symmetry origin

## Issue details

`MathieuS(1, 2^128, 0)` throws `OverflowException` while selecting a Fourier coefficient count. Odd symmetry gives zero at the origin for finite `q`. [Test at line 13997](../DoubleDoubleTest/DDouble/MathieuFunctionTests.cs#L13997) · [Implementation](../DoubleDouble/DDouble/DDouble_mathieu.cs#L109) · [Related implementation](../DoubleDouble/DDouble/DDouble_mathieu.cs#L556) · [NIST DLMF Mathieu functions](https://dlmf.nist.gov/28.2)

## Issue level D

Both the parameter size and the exact zero argument are unusual. The symptom is an exception over a value with a simple analytic answer.

## Fix difficulty D

The reported case can be handled before coefficient allocation. Supporting generally large parameters at nonzero arguments is a separate numerical problem.

## Proposed fix

After validating the order and the finiteness of `q`, return zero immediately for `x == 0`. Specify the signed-zero policy and test both parameter signs, extreme finite `q`, and invalid orders.

## Resolution status

Open. Implementation and regression verification are pending.
