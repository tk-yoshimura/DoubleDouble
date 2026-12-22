# Retain the logarithmic correction for small Carlson RG arguments

## Issue details

For `t = 2^-105`, `CarlsonRG(t, t, 1)` returns exactly `0.5`. The repeated-argument formula gives `(1 + t * RC(1, t)) / 2`. The previous cutoff discards the logarithmic term and produces about `9.1e-31` relative error. [Regression test](../DoubleDoubleTest/DDouble/CarlsonIntegralTests.cs#L537) · [Small-argument cutoff](../DoubleDouble/DDouble/DDouble_carlsonintegral.cs#L309) · [NIST DLMF 19.21.10](https://dlmf.nist.gov/19.21.E10)

## Issue level C

The two-small-argument shortcut loses precision near its upper cutoff for finite unequal scales.

## Fix difficulty D

A tighter normalized cutoff retains the correction in the existing finite evaluation around the former boundary.

## Proposed fix

Use a relative cutoff of `2^-112`, which places the repeated-argument logarithmic correction below the test tolerance at the new cutoff. Verify inputs immediately below, at, and above the cutoff, along with the former boundary.

## Resolution status

Resolved. The relative cutoff is now 2^-112, and inputs at the former threshold use the finite evaluation. The regression verifies the logarithmic correction at the former threshold and the cases around the new cutoff. All 19 focused cases and all 1,065 Debug tests across both projects passed.
