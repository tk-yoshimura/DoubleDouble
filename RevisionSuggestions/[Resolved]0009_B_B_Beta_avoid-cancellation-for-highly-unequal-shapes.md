# Avoid cancellation for highly unequal shapes

## Issue details

`Beta(2^180, 1)` returns 1. The defining integral gives `2^-180` by `B(a, 1) = 1/a`. The large-shape path subtracts separately evaluated log-gamma terms and loses the comparatively small log-ratio. [Regression test](../DoubleDoubleTest/DDouble/BetaFunctionTests.cs#L168) · [Implementation](../DoubleDouble/DDouble/DDouble_beta.cs#L29) · [Related implementation](../DoubleDouble/DDouble/DDouble_incompbeta.cs#L46) · [NIST DLMF beta function](https://dlmf.nist.gov/5.12)

## Issue level B

The example is extreme, but `LogBeta` shares the same arithmetic and normalizes both the forward and inverse incomplete beta functions. An inaccurate normalization can propagate through several APIs.

## Fix difficulty B

The exact shape-one identity is a small change. A general fix requires a stable log-gamma ratio over asymmetric shapes and careful transitions between the algorithms.

## Proposed fix

Add symmetric shape-one cases to `Beta` and `LogBeta`, then use a cancellation-resistant log-gamma difference for large unequal shapes. Test shape swaps, moderate overlaps, and forward and inverse regularized values using the same normalization.

## Resolution status

Resolved. Shape-one cases use their closed forms, and the large-shape logarithm subtracts Stirling terms symbolically. The regression checks both shape orders and regularized forward and inverse values.
