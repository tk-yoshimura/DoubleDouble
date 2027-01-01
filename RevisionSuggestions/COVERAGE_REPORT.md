# Branch coverage report

The table covers functions investigated in the May and December 2026 coverage changes (`12570c7`, `d4e5126`, `c7c4ffb`, `c9c45a0`, `1629416`) and in the issue records in this directory. This follow-up examines inverse gamma and digamma at their dispatch boundaries and the backward recurrence for integer-order Bessel Y.

The baseline Debug run passed 1,203 `DoubleDoubleTest` cases, and the follow-up passed 1,221. Both used Coverlet 6.0.4 in single-hit mode. Percentages use covered branch outcomes divided by instrumented branch outcomes. Rows with multiple overloads sum their branch counts. `N/A` denotes zero instrumented branch outcomes in the follow-up, including routines that were removed.

| Function | Coverage | Note | Date |
| --- | ---: | --- | --- |
| `BinaryRounding.ScaleToSubnormal` | N/A | Previously 0/2. Removed the internal helper after confirming it had no callers. | 2026-12-22 |
| `ddouble from binary tuple` | 100% | 10/10 branches covered. Binary tuple validation. | 2026-12-22 |
| `ddouble to decimal` | 100% | 20/20 branches covered. Decimal range and rounding checks. | 2026-12-22 |
| `ddouble to float` | N/A | 0/0 instrumented branches. Binary32 conversion. | 2026-12-22 |
| `ddouble to long` | 100% | 20/20 branches covered. Signed 64-bit integer conversion. | 2026-12-22 |
| `ddouble.AdjustScale` | 100% | 36/36 branches covered. | 2026-12-22 |
| `ddouble.Agm` | 100% | 24/24 branches covered. Previously 26/28. Removed a zero check after scaling, which keeps both operands positive because their exponent gap is below 60. Tests cover positive subnormals and both sides of the approximation cutoff. | 2026-12-22 |
| `ddouble.Atan2` | 100% | 22/22 branches covered. | 2026-12-22 |
| `ddouble.Atan2Pi` | 100% | 22/22 branches covered. | 2026-12-22 |
| `ddouble.BarnesG` | 100% | 22/22 branches covered. | 2026-12-22 |
| `ddouble.Bernoulli` | 100% | 44/44 branches covered. | 2026-12-22 |
| `ddouble.BesselI` | 100% | 32/32 branches covered. | 2026-12-22 |
| `ddouble.BesselJ` | 100% | 24/24 branches covered. | 2026-12-22 |
| `ddouble.BesselK` | 100% | 32/32 branches covered. | 2026-12-22 |
| `ddouble.BesselY` | 100% | 28/28 branches covered. | 2026-12-22 |
| `ddouble.Beta` | 100% | 18/18 branches covered. | 2026-12-22 |
| `ddouble.Binomial` | 100% | 20/20 branches covered. | 2026-12-22 |
| `ddouble.BitDecrement` | N/A | 0/0 instrumented branches. | 2026-12-22 |
| `ddouble.BitIncrement` | N/A | 0/0 instrumented branches. | 2026-12-22 |
| `ddouble.CarlsonRC` | 100% | 24/24 branches covered. Scaling retains the precision of both words of the smallest square root. Tests verify the logarithmic limit across extreme exponent gaps. | 2026-12-22 |
| `ddouble.CarlsonRD` | 100% | 28/28 branches covered. | 2026-12-22 |
| `ddouble.CarlsonRF` | 100% | 32/32 branches covered. Previously 41/44. Tests verify extreme exponent gaps and all positions of two signed zeros. Equal arguments route to RC, so the later two-zero check was unreachable. | 2026-12-22 |
| `ddouble.CarlsonRG` | 100% | 24/24 branches covered. Previously 33/34. Using the middle argument in the RF/RD identity avoids cancellation. The smaller cutoff retains the logarithmic correction. Tests verify permutations, power-of-two scaling, and both sides of the cutoff. | 2026-12-22 |
| `ddouble.CarlsonRJ` | 100% | 50/50 branches covered. | 2026-12-22 |
| `ddouble.ChebyshevT` | 100% | 10/10 branches covered. | 2026-12-22 |
| `ddouble.ChebyshevU` | 100% | 10/10 branches covered. | 2026-12-22 |
| `ddouble.Ci` | 100% | 10/10 branches covered. Tests verify the Padé cutoffs and the first table join against high-precision series values. | 2026-12-22 |
| `ddouble.CiSiPade.Coef` | 62.5% | 5/8 branches covered. Tests use each cutoff and the first table join, with their binary64 neighbors. The three uncovered outcomes are the Debug input-range assertion and both denominator assertions. [DLMF series](https://dlmf.nist.gov/6.6) | 2026-12-22 |
| `ddouble.Clamp` | 100% | 2/2 branches covered. | 2026-12-22 |
| `ddouble.Clausen` | 100% | 12/12 branches covered. Previously 10/10. The small-radian branch keeps the input at its original scale until the leading term is evaluated. Tests cover the cutoff and results for both signs in both input modes. | 2026-12-22 |
| `ddouble.ClausenUtil.Kernel` | 75% | 3/4 branches covered. Tests verify the switch at one quarter and both sides of the boundary. The uncovered outcome is the Debug input-range assertion. [L34](../DoubleDouble/DDouble/DDouble_clausen.cs#L34) | 2026-12-22 |
| `ddouble.ClausenUtil.LeadingTerm` | 100% | 4/4 branches covered. Evaluates tiny arguments in units of the smallest binary64 subnormal and rounds before scaling back. Tests cover zero, both input modes, and normal and subnormal results. | 2026-12-22 |
| `ddouble.ClausenUtil.NearZero` | 83.33% | 5/6 branches covered. Tests cover the small-argument cutoff and the switch to the Padé approximation. The uncovered outcome is the Debug input-range assertion. [L45](../DoubleDouble/DDouble/DDouble_clausen.cs#L45) | 2026-12-22 |
| `ddouble.ClausenUtil.PadeApprox` | 75% | 6/8 branches covered. Binary64 neighbors exercise the table joins and the zero at one. The uncovered outcomes are the Debug input-range and denominator assertions. [Integral reference](https://dlmf.nist.gov/25.12.E9) | 2026-12-22 |
| `ddouble.CompareTo` | 100% | 14/14 branches covered. | 2026-12-22 |
| `ddouble.Consts.Bessel.AmosPowerSeries.BesselK` | 66.67% | 4/6 branches covered. Tests verify finite results and true overflow at order 33/16 for both scale modes. Both uncovered outcomes belong to the NaN recovery condition at [L2218](../DoubleDouble/DDouble/DDouble_bessel.cs#L2218). Public dispatch filters NaN inputs. | 2026-12-22 |
| `ddouble.Consts.Bessel.MillerBackward.BesselIPsiTable` constructor | N/A | Previously 0/2. Removed the private table after confirming it was never instantiated. | 2026-12-22 |
| `ddouble.Consts.Bessel.MillerBackward.BesselIPsiTable.Value` | N/A | Previously 0/4. Removed with the unused table. | 2026-12-22 |
| `ddouble.Consts.Bessel.MillerBackward.BesselY0Kernel` | 75% | 6/8 branches covered in the full run. Previously 7/8. The higher-order kernel initialized the shared eta table first. An isolated order-zero run measured 7/8, with the Debug iteration-count assertion as the remaining outcome. [Series reference](https://dlmf.nist.gov/10.8.E2) | 2026-12-30 |
| `ddouble.Consts.Bessel.MillerBackward.BesselY1Kernel` | 66.67% | 8/12 branches covered in the full run. Previously 10/12. The higher-order kernel initialized the shared eta and xi tables first. An isolated order-one-first run measured 11/12, with the Debug iteration-count assertion as the remaining outcome. | 2026-12-30 |
| `ddouble.Consts.Bessel.MillerBackward.BesselYNKernel` | 92.86% | 13/14 branches covered in both the full and isolated runs. Previously 11/14 in the full run. Tests bracket the series and Hankel cutoffs at orders two and three and cover cache initialization, reuse, and negative-order reflection. The uncovered outcome is the Debug iteration-count assertion. [Series reference](https://dlmf.nist.gov/10.8.E1) | 2026-12-30 |
| `ddouble.Consts.Bessel.PowerSeries.BesselY0Kernel` | 100% | 14/14 branches covered. The existing series-cutoff tests cover integer and real order-zero calls below and at the lower boundary of the backward recurrence. | 2026-12-22 |
| `ddouble.Consts.Log.GenerateLog2Table` | 100% | 2/2 branches covered. The table tests verify exact values at both endpoints and public Log2 evaluations at lookup boundaries. | 2026-12-22 |
| `ddouble.Consts.Log.Log2Prime` | 75% | 3/4 branches covered. Verified the exact endpoint and interior approximation through table generation and Log2. The uncovered outcome is the Debug range assertion. [L112](../DoubleDouble/DDouble/DDouble_log.cs#L112) | 2026-12-22 |
| `ddouble.CosPi` | N/A | 0/0 instrumented branches. Forwards to CosPiHalf, which is measured separately. The public cosine and sine functions return NaN when doubling the argument overflows. Tests exercise the boundary and both signs. | 2026-12-22 |
| `ddouble.CosPiHalf` | 93.75% | 15/16 branches covered. Uncovered outcomes at [L133](../DoubleDouble/DDouble/DDouble_sincos.cs#L133). Sparse phase offsets remain visible for huge finite arguments passed directly to this half-angle evaluator. The sole uncovered outcome is the Debug range assertion. | 2026-12-22 |
| `ddouble.Cyclotomic` | 100% | 4/4 branches covered. | 2026-12-22 |
| `ddouble.DirichletEta` | 100% | 6/6 branches covered. | 2026-12-22 |
| `ddouble.EllipticE` | 100% | 12/12 branches covered. | 2026-12-22 |
| `ddouble.EllipticK` | 100% | 12/12 branches covered. | 2026-12-22 |
| `ddouble.EllipticPi` | 100% | 18/18 branches covered. | 2026-12-22 |
| `ddouble.EllipticTheta` | 100% | 5/5 branches covered. | 2026-12-22 |
| `ddouble.EllipticThetaUtil.Q0` | 75% | 3/4 branches covered. Tests cover the zero nome, a new sparse nome, and a repeated lookup against independent product and Fourier-series values. The uncovered outcome is the Debug nome assertion. [Product reference](https://dlmf.nist.gov/20.5.E3) | 2026-12-22 |
| `ddouble.En` | 100% | 40/40 branches covered. | 2026-12-22 |
| `ddouble.Equals` | 100% | 10/10 branches covered. | 2026-12-22 |
| `ddouble.Erfc` | 100% | 16/16 branches covered. Tests use independent series values at each Padé cutoff from 0.5 to 16 and their binary64 neighbors. [Series reference](https://dlmf.nist.gov/7.6.E1) | 2026-12-22 |
| `ddouble.Erfcx` | 100% | 14/14 branches covered. Tests verify the Padé cutoffs, the large-argument switches, and rounding near binary64 underflow. | 2026-12-22 |
| `ddouble.ErfUtil.ErfcGtP5` | 75% | 3/4 branches covered. Tested both interval boundaries through Erfc. The uncovered outcome is the Debug denominator assertion. | 2026-12-22 |
| `ddouble.ErfUtil.ErfcGt1` | 75% | 3/4 branches covered. Verified Erfc at one and two and at their binary64 neighbors. The uncovered outcome is the Debug denominator assertion. | 2026-12-22 |
| `ddouble.ErfUtil.ErfcGt2` | 75% | 3/4 branches covered. Tested the transitions at two and four. The uncovered outcome is the Debug denominator assertion. | 2026-12-22 |
| `ddouble.ErfUtil.ErfcGt4` | 75% | 3/4 branches covered. Tested the transitions at four and eight. The uncovered outcome is the Debug denominator assertion. | 2026-12-22 |
| `ddouble.ErfUtil.ErfcGt8` | 75% | 3/4 branches covered. Tested the transitions at eight and sixteen. The uncovered outcome is the Debug denominator assertion. | 2026-12-22 |
| `ddouble.ErfUtil.ErfcGt16` | 83.33% | 5/6 branches covered. Verified the transition into this evaluator at sixteen. The uncovered outcome is the Debug denominator assertion. | 2026-12-22 |
| `ddouble.ErfUtil.ErfcxGtP5` | 75% | 3/4 branches covered. Scaled reference values bracket both interval boundaries. The uncovered outcome is the Debug denominator assertion. | 2026-12-22 |
| `ddouble.ErfUtil.ErfcxGt1` | 75% | 3/4 branches covered. Tested the scaled function at one and two and their binary64 neighbors. The uncovered outcome is the Debug denominator assertion. | 2026-12-22 |
| `ddouble.ErfUtil.ErfcxGt2` | 75% | 3/4 branches covered. Tested the scaled function across the transitions at two and four. The uncovered outcome is the Debug denominator assertion. | 2026-12-22 |
| `ddouble.ErfUtil.ErfcxGt4` | 75% | 3/4 branches covered. Tested the scaled function across the transitions at four and eight. The uncovered outcome is the Debug denominator assertion. | 2026-12-22 |
| `ddouble.ErfUtil.ErfcxGt8` | 75% | 3/4 branches covered. Tested the scaled function across the transitions at eight and sixteen. The uncovered outcome is the Debug denominator assertion. | 2026-12-22 |
| `ddouble.ErfUtil.ErfcxGt16` | 100% | 8/8 branches covered. Previously 4/4. The leading reciprocal term avoids overflow in the continued fraction. Tests cover both new cutoffs and rounded results through the largest finite argument. [Asymptotic reference](https://dlmf.nist.gov/7.12.E1) | 2026-12-22 |
| `ddouble.ErfUtil.ErfNearZero` | 75% | 3/4 branches covered. Binary64 neighbors of 0.5 exercise the transition out of the near-zero approximation through Erfc and Erfcx. The uncovered outcome is the Debug denominator assertion. | 2026-12-22 |
| `ddouble.Exp` | 100% | 8/8 branches covered. | 2026-12-22 |
| `ddouble.FresnelC` | 100% | 10/10 branches covered. | 2026-12-22 |
| `ddouble.FresnelF` | 100% | 10/10 branches covered. | 2026-12-22 |
| `ddouble.FresnelG` | 100% | 10/10 branches covered. | 2026-12-22 |
| `ddouble.FresnelPade.Coef` | 66.67% | 4/6 branches covered. Tests check C and S at both Padé cutoffs, the first table join, and their binary64 neighbors. Both uncovered outcomes are Debug denominator assertions. [DLMF interrelations](https://dlmf.nist.gov/7.5) | 2026-12-22 |
| `ddouble.FresnelPade.FCoef` | 75% | 3/4 branches covered. Tests check F against independent values at the same boundaries. The uncovered outcome is the Debug denominator assertion. | 2026-12-22 |
| `ddouble.FresnelPade.GCoef` | 75% | 3/4 branches covered. Tests check G against independent values at the same boundaries. The uncovered outcome is the Debug denominator assertion. | 2026-12-22 |
| `ddouble.FresnelS` | 100% | 10/10 branches covered. | 2026-12-22 |
| `ddouble.Frexp` | 100% | 14/14 branches covered. | 2026-12-22 |
| `ddouble.Gamma` | 78.26% | 36/46 branches covered. Examples of uncovered outcomes at [L38](../DoubleDouble/DDouble/DDouble_gamma.cs#L38), [L50](../DoubleDouble/DDouble/DDouble_gamma.cs#L50). Negative half-integer regressions verify both reflection paths and signed underflow. All ten uncovered outcomes belong to Debug assertions. | 2026-12-22 |
| `ddouble.GegenbauerC` | 100% | 12/12 branches covered. | 2026-12-22 |
| `ddouble.GeometricMean` | 100% | 20/20 branches covered. | 2026-12-22 |
| `ddouble.GetHashCode` | N/A | 0/0 instrumented branches. | 2026-12-22 |
| `ddouble.HermiteH` | 100% | 12/12 branches covered. | 2026-12-22 |
| `ddouble.HurwitzZeta` | 100% | 28/28 branches covered. | 2026-12-22 |
| `ddouble.Hypot` | 100% | 10/10 branches covered. | 2026-12-22 |
| `ddouble.IncompleteBeta` | 100% | 16/16 branches covered. | 2026-12-22 |
| `ddouble.IncompleteBetaRegularized` | 100% | 30/30 branches covered. | 2026-12-22 |
| `ddouble.InverseDigamma` | 78.57% | 44/56 branches covered. The positive tail keeps the half-unit correction from 40. Reference values bracket the old and new positive cutoffs and the negative reciprocal cutoff. The uncovered outcomes are table exhaustion and Debug assertions. [Digamma expansion](https://dlmf.nist.gov/5.11.E2) | 2026-12-30 |
| `ddouble.InverseErf` | 100% | 8/8 branches covered. Tests verify both signs of the rounded linear term and preserve signed zero. | 2026-12-30 |
| `ddouble.InverseErfc` | 100% | 18/18 branches covered. Independent reference values bracket the five Padé cutoffs and cover subnormal probabilities and reflection about one. [Series reference](https://dlmf.nist.gov/7.6.E1) | 2026-12-30 |
| `ddouble.InverseErfUtil.InverseErfcLtRcpBinpow1` | 75% | 3/4 branches covered. Tests bracket the probability cutoffs at 2^-1 and 2^-4. The uncovered outcome is the Debug denominator assertion. | 2026-12-30 |
| `ddouble.InverseErfUtil.InverseErfcLtRcpBinpow4` | 75% | 3/4 branches covered. Tests bracket the probability cutoffs at 2^-4 and 2^-16. The uncovered outcome is the Debug denominator assertion. | 2026-12-30 |
| `ddouble.InverseErfUtil.InverseErfcLtRcpBinpow16` | 75% | 3/4 branches covered. Tests bracket the probability cutoffs at 2^-16 and 2^-64. The uncovered outcome is the Debug denominator assertion. | 2026-12-30 |
| `ddouble.InverseErfUtil.InverseErfcLtRcpBinpow64` | 75% | 3/4 branches covered. Tests bracket the probability cutoffs at 2^-64 and 2^-256. The uncovered outcome is the Debug denominator assertion. | 2026-12-30 |
| `ddouble.InverseErfUtil.InverseErfcLtRcpBinpow256` | 75% | 3/4 branches covered. Tests bracket 2^-256 and include the three smallest positive binary64 probabilities. The uncovered outcome is the Debug denominator assertion. | 2026-12-30 |
| `ddouble.InverseErfUtil.InverseErfNearZero` | 100% | 4/4 branches covered. Previously 2/2. The tiny-input branch rounds the scaled linear term before restoring the exponent. Tests check both signs, the cutoff, and the corresponding offsets from one for InverseErfc. | 2026-12-30 |
| `ddouble.InverseGamma` | 80% | 24/30 branches covered. Previously 25/32. Removed a repeated lower-bound check after domain validation. Tests bracket the lower domain limit and one and verify the largest finite arguments. The uncovered outcomes are table exhaustion and Debug assertions. | 2026-12-30 |
| `ddouble.InverseIncompleteBeta` | 100% | 38/38 branches covered. | 2026-12-22 |
| `ddouble.InverseIncompleteGammaUtil.Kernel` | 91.67% | 22/24 branches covered. Uncovered outcomes in the [iteration bound](../DoubleDouble/DDouble/DDouble_invincompgamma.cs#L130) and the [NaN correction guard](../DoubleDouble/DDouble/DDouble_invincompgamma.cs#L147). Shape-one cases exercise the continued-fraction switch, and shape-two cases verify the upper tail down to the least positive subnormal. Neither iteration-limit exhaustion nor a NaN correction was observed on these valid inputs. | 2026-12-22 |
| `ddouble.InverseIncompleteGammaUtil.SmallShapeUpper` | 100% | 16/16 branches covered. | 2026-12-22 |
| `ddouble.InverseLowerIncompleteGamma` | 100% | 16/16 branches covered. The shared inverse solver is listed under InverseIncompleteGammaUtil. | 2026-12-22 |
| `ddouble.InverseUpperIncompleteGamma` | 100% | 16/16 branches covered. The shared inverse solver is listed under InverseIncompleteGammaUtil. | 2026-12-22 |
| `ddouble.IsEvenInteger` | 100% | 2/2 branches covered. | 2026-12-22 |
| `ddouble.IsInteger` | 100% | 2/2 branches covered. | 2026-12-22 |
| `ddouble.IsOddInteger` | 100% | 2/2 branches covered. | 2026-12-22 |
| `ddouble.JacobiCn` | 100% | 20/20 branches covered. | 2026-12-22 |
| `ddouble.JacobiDn` | 100% | 16/16 branches covered. | 2026-12-22 |
| `ddouble.JacobiP` | 100% | 8/8 branches covered. | 2026-12-22 |
| `ddouble.JacobiSn` | 100% | 18/18 branches covered. | 2026-12-22 |
| `ddouble.KeplerE` | 100% | 32/32 branches covered. | 2026-12-22 |
| `ddouble.KeplerEUtil.Elliptic.InitValue` | 100% | 6/6 branches covered. | 2026-12-22 |
| `ddouble.KeplerEUtil.Elliptic.TrigonIter` | 100% | 8/8 branches covered. | 2026-12-22 |
| `ddouble.KeplerEUtil.Hyperbolic.HyperbolicIter` | 100% | 8/8 branches covered. | 2026-12-22 |
| `ddouble.KeplerEUtil.Hyperbolic.Value` | 100% | 12/12 branches covered. | 2026-12-22 |
| `ddouble.KeplerEUtil.RootFind.Iter` | 100% | 8/8 branches covered. | 2026-12-22 |
| `ddouble.LaguerreL` | 100% | 18/18 branches covered. | 2026-12-22 |
| `ddouble.Ldexp` | 100% | 2/2 branches covered. Measured in the scaling constructor called by Ldexp and ScaleB. | 2026-12-22 |
| `ddouble.LegendreP` | 100% | 28/28 branches covered. | 2026-12-22 |
| `ddouble.Log` | 100% | 6/6 branches covered. | 2026-12-22 |
| `ddouble.Log2` | 100% | 10/10 branches covered. Previously 8/8. The exact terminal anchor avoids cancellation just below one. Tests cover binary64 neighbors, sparse offsets, and both sides of the terminal lookup midpoint. | 2026-12-22 |
| `ddouble.LogBarnesG` | 100% | 18/18 branches covered. | 2026-12-22 |
| `ddouble.LogBeta` | 100% | 18/18 branches covered. | 2026-12-22 |
| `ddouble.LogGamma` | 97.5% | 39/40 branches covered. Previously 31/32. Tests verify subnormal rounding on both sides of the zeros at one and two, the tiny-offset cutoff, and factorial and slope references across the Padé and Stirling boundaries. The sole uncovered outcome is the Debug Padé denominator assertion. [L187](../DoubleDouble/DDouble/DDouble_gamma.cs#L187) | 2026-12-30 |
| `ddouble.LogGammaNearOnePade` | 75% | 3/4 branches covered. Tests bracket 1.5 with binary64 neighbors and check the result against the half-integer value and its local expansion. The uncovered outcome is the Debug denominator assertion. [L217](../DoubleDouble/DDouble/DDouble_gamma.cs#L217) | 2026-12-30 |
| `ddouble.LowerIncompleteGamma` | 100% | 10/10 branches covered. | 2026-12-22 |
| `ddouble.LowerIncompleteGammaRegularized` | 100% | 16/16 branches covered. | 2026-12-22 |
| `ddouble.MathieuA` | 100% | 12/12 branches covered. | 2026-12-22 |
| `ddouble.MathieuB` | 100% | 14/14 branches covered. | 2026-12-22 |
| `ddouble.MathieuC` | 100% | 12/12 branches covered. Previously 11/12. The empty-coefficient path returns NaN when the default count exceeds the array limit. | 2026-12-22 |
| `ddouble.MathieuS` | 100% | 14/14 branches covered. Previously 13/14. The empty-coefficient path returns NaN when the default count exceeds the array limit. The origin retains its signed zero. | 2026-12-22 |
| `ddouble.MathieuUtil.GenerateCCoef` | 93.33% | 28/30 branches covered. Uncovered outcomes at [L447](../DoubleDouble/DDouble/DDouble_mathieu.cs#L447), [L456](../DoubleDouble/DDouble/DDouble_mathieu.cs#L456). Previously 26/28. Added the oversized-count path before allocating the coefficient array. | 2026-12-22 |
| `ddouble.MathieuUtil.GenerateCCoefZeroShifted` | 89.29% | 25/28 branches covered. Uncovered outcomes at [L559](../DoubleDouble/DDouble/DDouble_mathieu.cs#L559), [L568](../DoubleDouble/DDouble/DDouble_mathieu.cs#L568). Previously 23/26. The first-order series uses an ILogB cutoff. | 2026-12-22 |
| `ddouble.MathieuUtil.GenerateSCoef` | 92.86% | 26/28 branches covered. Uncovered outcomes at [L621](../DoubleDouble/DDouble/DDouble_mathieu.cs#L621), [L630](../DoubleDouble/DDouble/DDouble_mathieu.cs#L630). Previously 24/26. Added the oversized-count path before allocating the coefficient array. | 2026-12-22 |
| `ddouble.MathieuUtil.GenerateSCoefZeroShifted` | 87.5% | 21/24 branches covered. Uncovered outcomes at [L723](../DoubleDouble/DDouble/DDouble_mathieu.cs#L723), [L732](../DoubleDouble/DDouble/DDouble_mathieu.cs#L732). Previously 19/22. The first-order series uses an ILogB cutoff. | 2026-12-22 |
| `ddouble.MaxMagnitude` | 100% | 8/8 branches covered. | 2026-12-22 |
| `ddouble.MaxMagnitudeNumber` | 100% | 4/4 branches covered. | 2026-12-22 |
| `ddouble.MinMagnitude` | 100% | 8/8 branches covered. | 2026-12-22 |
| `ddouble.MinMagnitudeNumber` | 100% | 4/4 branches covered. | 2026-12-22 |
| `ddouble.Multiply` | 100% | 14/14 branches covered. Previously 13/14. The overflow midpoint regression checks both the compensated product and quad-double multiplication for both signs, including the neighboring true-overflow case. | 2026-12-22 |
| `ddouble.operator /` | 100% | 30/30 branches covered. Includes the double/ddouble, ddouble/double, and ddouble/ddouble overloads. | 2026-12-22 |
| `ddouble.operator + (unary)` | N/A | 0/0 instrumented branches. | 2026-12-22 |
| `ddouble.OwenT` | 100% | 18/18 branches covered. | 2026-12-22 |
| `ddouble.Parse` | N/A | 0/0 instrumented branches. ParseText and TryParseText are measured separately. | 2026-12-22 |
| `ddouble.ParseText` | 100% | 4/4 branches covered. | 2026-12-22 |
| `ddouble.Polygamma` | 100% | 24/24 branches covered. | 2026-12-22 |
| `ddouble.Polylog` | 100% | 16/16 branches covered. | 2026-12-22 |
| `ddouble.Pow` | 100% | 56/56 branches covered. | 2026-12-22 |
| `ddouble.Pow2` | 100% | 16/16 branches covered. | 2026-12-22 |
| `ddouble.RcpGamma` | 100% | 16/16 branches covered. Previously 17/18. The earlier domain checks guarantee a finite input at the tiny-argument cutoff. Tests cover the cutoff and large negative reflection within the finite phase range. | 2026-12-22 |
| `ddouble.RenormalizeOverflow` | 100% | 8/8 branches covered. Previously 4/6. The helper compares the full expansion with the overflow midpoint and normalizes the compensated excess. Tests cover both signs, the operand order, nonfinite operands, and the midpoint and its neighbors. | 2026-12-22 |
| `ddouble.RenormalizeSum` | 75% | 3/4 branches covered. The uncovered outcome is overflow on the final carry after a finite subtotal. [L579](../DoubleDouble/DDouble/DDouble_arithmetic.cs#L579) | 2026-12-22 |
| `ddouble.RiemannZeta` | 100% | 32/32 branches covered. | 2026-12-22 |
| `ddouble.RootN` | 100% | 20/20 branches covered. | 2026-12-22 |
| `ddouble.Si` | 100% | 16/16 branches covered. Tests verify the Padé cutoffs and the first table join against high-precision series values. | 2026-12-22 |
| `ddouble.StruveH` | 100% | 20/20 branches covered. | 2026-12-22 |
| `ddouble.StruveK` | 100% | 16/16 branches covered. | 2026-12-22 |
| `ddouble.StruveL` | 100% | 16/16 branches covered. | 2026-12-22 |
| `ddouble.StruveM` | 100% | 20/20 branches covered. | 2026-12-22 |
| `ddouble.Ti` | 100% | 8/8 branches covered. Tests use Catalan's constant and the local derivative at one, as well as the smallest subnormal and signed zero. | 2026-12-22 |
| `ddouble.TiUtil.Kernel` | 66.67% | 4/6 branches covered. Tests verify both endpoints through Ti. The two uncovered outcomes are the Debug input-range and denominator assertions. | 2026-12-22 |
| `ddouble.ToString` | 100% | 10/10 branches covered. ToStringCore is measured separately. | 2026-12-22 |
| `ddouble.ToStringCore` | 95% | 19/20 branches covered. Uncovered outcomes at [L175](../DoubleDouble/DDouble/DDouble_tostr.cs#L175). Exact rational references verify rounding at the binary exponent extremes through ToString and TryFormat. The sole uncovered outcome is the Debug mantissa-range assertion. | 2026-12-22 |
| `ddouble.TruncateMantissa` | 100% | 4/4 branches covered. | 2026-12-22 |
| `ddouble.TryConvertFromChecked` | 100% | 24/24 branches covered. | 2026-12-22 |
| `ddouble.TryConvertFromSaturating` | N/A | 0/0 instrumented branches. | 2026-12-22 |
| `ddouble.TryConvertFromTruncating` | N/A | 0/0 instrumented branches. | 2026-12-22 |
| `ddouble.TryConvertToChecked` | 100% | 10/10 branches covered. | 2026-12-22 |
| `ddouble.TryConvertToSaturating` | 100% | 10/10 branches covered. | 2026-12-22 |
| `ddouble.TryConvertToTruncating` | N/A | 0/0 instrumented branches. | 2026-12-22 |
| `ddouble.TryFormat` | 100% | 2/2 branches covered. ToStringCore is measured separately. | 2026-12-22 |
| `ddouble.TryParse` | N/A | 0/0 instrumented branches. TryParseText is measured separately. | 2026-12-22 |
| `ddouble.TryParseText` | 100% | 76/76 branches covered. | 2026-12-22 |
| `ddouble.TwoSum` | 100% | 20/20 branches covered. Includes both compensated overloads. Tests verify finite sums with overflowing leading words and classification at the exact midpoint. | 2026-12-22 |
| `ddouble.UpperIncompleteGamma` | 100% | 12/12 branches covered. | 2026-12-22 |
| `ddouble.UpperIncompleteGammaRegularized` | 100% | 16/16 branches covered. | 2026-12-22 |
| `ddouble.WeberE` | 100% | 16/16 branches covered. | 2026-12-22 |
| `ddouble.ZernikeR` | 100% | 18/18 branches covered. | 2026-12-22 |
| `DoubleDoubleEnumerableExpand.Accumulate` | 100% | 8/8 branches covered. Shared compensated accumulation for Sum and Average. | 2026-12-22 |
| `DoubleDoubleEnumerableExpand.Average` | 100% | 2/2 branches covered. | 2026-12-22 |
| `DoubleDoubleEnumerableExpand.Sum` | 100% | 2/2 branches covered. | 2026-12-22 |
| `qdouble from binary tuple` | 100% | 16/16 branches covered. Binary tuple validation. | 2026-12-22 |
| `qdouble to ddouble` | 100% | 2/2 branches covered. Double-double conversion. | 2026-12-22 |
| `qdouble to double` | 93.75% | 15/16 branches covered. Uncovered outcomes at [L55](../DoubleDouble/QDouble/QDouble.cs#L55). Binary64 conversion. Tests cover even and odd binary64 midpoints and sparse residuals on either side. The late tie check remains uncovered because the exact midpoint cases tested take the zero-residual path. | 2026-12-22 |
| `qdouble.AddUnitChecked` | 100% | 4/4 branches covered. Shared implementation for checked increment and decrement. | 2026-12-22 |
| `qdouble.AdjustScale` | N/A | 0/0 instrumented branches. | 2026-12-22 |
| `qdouble.AdjustScaleValue` | 100% | 4/4 branches covered. | 2026-12-22 |
| `qdouble.CompareTo` | 100% | 8/8 branches covered. | 2026-12-22 |
| `qdouble` constructor from two `ddouble` values | 100% | 4/4 branches covered. Previously 16/16. The shared compensated addition now handles the overflow midpoint, so the constructor's duplicate recovery was removed. Tests verify finite and overflowing constructions for both signs. | 2026-12-22 |
| `qdouble.CosPi` | N/A | 0/0 instrumented branches. | 2026-12-22 |
| `qdouble.Equals` | 100% | 12/12 branches covered. | 2026-12-22 |
| `qdouble.Exp10M1` | 100% | 2/2 branches covered. | 2026-12-22 |
| `qdouble.FromInteger` | 100% | 8/8 branches covered. | 2026-12-22 |
| `qdouble.GetScaleShift` | 100% | 4/4 branches covered. | 2026-12-22 |
| `qdouble.Hypot` | 100% | 14/14 branches covered. | 2026-12-22 |
| `qdouble.IsEvenInteger` | 100% | 2/2 branches covered. | 2026-12-22 |
| `qdouble.IsNormal` | 100% | 2/2 branches covered. | 2026-12-22 |
| `qdouble.IsOddInteger` | 100% | 2/2 branches covered. | 2026-12-22 |
| `qdouble.IsSubnormal` | 100% | 4/4 branches covered. | 2026-12-22 |
| `qdouble.Log10P1` | 100% | 2/2 branches covered. | 2026-12-22 |
| `qdouble.Log2P1` | 100% | 2/2 branches covered. | 2026-12-22 |
| `qdouble.MaxMagnitude` | 100% | 4/4 branches covered. | 2026-12-22 |
| `qdouble.MaxMagnitudeNumber` | 100% | 4/4 branches covered. | 2026-12-22 |
| `qdouble.MaxNumber` | 100% | 4/4 branches covered. | 2026-12-22 |
| `qdouble.MinMagnitude` | 100% | 4/4 branches covered. | 2026-12-22 |
| `qdouble.MinMagnitudeNumber` | 100% | 4/4 branches covered. | 2026-12-22 |
| `qdouble.MinNumber` | 100% | 4/4 branches covered. | 2026-12-22 |
| `qdouble.NormalizeScalarRemainder` | 100% | 16/16 branches covered. Previously 11/16. Tests exercise normalization across both divisor bounds, signed zero, and reduced sums with the opposite sign from the dividend. | 2026-12-22 |
| `qdouble.operator *` | 100% | 4/4 branches covered. Includes the double and ddouble scalar overloads. | 2026-12-22 |
| `qdouble.operator %` | 100% | 40/40 branches covered. Previously 33/40. Tests exercise both quotient corrections, signed exact multiples, and the full-scale overflow retry. | 2026-12-22 |
| `qdouble.operator checked --` | N/A | 0/0 instrumented branches. | 2026-12-22 |
| `qdouble.operator checked ++` | N/A | 0/0 instrumented branches. | 2026-12-22 |
| `qdouble.Parse` | 100% | 22/22 branches covered. | 2026-12-22 |
| `qdouble.Pow` | 100% | 38/38 branches covered. | 2026-12-22 |
| `qdouble.RadianReduction.AddProduct` | 100% | 14/14 branches covered. Tests exercise fixed-point products at moderate and large arguments and verify both input signs. | 2026-12-30 |
| `qdouble.RadianReduction.MulWord` | 100% | 4/4 branches covered. Previously 3/4. The selected significand exercises a carry into the next word at binary exponents 0 and 512. Tests compare the radian sine, cosine, and tangent with independent high-precision values. | 2026-12-30 |
| `qdouble.RadianReduction.ReadComponent` | 75% | 3/4 branches covered. Tests exercise extraction across word boundaries. The uncovered outcome is the zero return when the requested component has no bits left. [L283](../DoubleDouble/QDouble/QDouble_sincos.cs#L283) | 2026-12-30 |
| `qdouble.RadianReduction.Reduce` | 78.57% | 11/14 branches covered. The remaining outcomes concern carry propagation during negation and detection of an empty fractional remainder. [L224](../DoubleDouble/QDouble/QDouble_sincos.cs#L224), [L230](../DoubleDouble/QDouble/QDouble_sincos.cs#L230), [L233](../DoubleDouble/QDouble/QDouble_sincos.cs#L233) | 2026-12-30 |
| `qdouble.ReduceComponent` | 100% | 2/2 branches covered. Previously 1/2. Tests exercise low components immediately below, equal to, and immediately above the scalar divisor in magnitude, for both dividend signs. | 2026-12-22 |
| `qdouble.RoundBinary` | 100% | 6/6 branches covered. | 2026-12-22 |
| `qdouble.ScaleB` | 100% | 2/2 branches covered. Measured in the Ldexp overload that handles scaling. | 2026-12-22 |
| `qdouble.SinCosCorrection` | N/A | Previously 1/2. Removed the zero check because the caller handles exact table points and the angle factor exceeds one. | 2026-12-22 |
| `qdouble.SinPiHalf` | 100% | 20/20 branches covered. Tests verify the smallest subnormal offsets on either side of the zero table point. | 2026-12-22 |
| `qdouble.SubtractRemainderProduct` | 100% | 8/8 branches covered. Previously 6/8. Tests exercise the third word of the divisor and trial quotients of zero and one in the extended remainder path. | 2026-12-30 |
| `qdouble.ToDecimal` | 100% | 18/18 branches covered. | 2026-12-22 |
| `qdouble.TruncateMantissa` | 100% | 8/8 branches covered. Previously 2/4. Exact rounding for large bit counts avoids intermediate overflow. Tests cover ties, subnormal tails, signed zeros, and nonfinite inputs. | 2026-12-22 |
| `qdouble.TryConvertFrom` | 100% | 40/40 branches covered. Shared implementation for checked, saturating, and truncating conversions. | 2026-12-22 |
| `qdouble.TryConvertTo` | 100% | 14/14 branches covered. Shared implementation for checked, saturating, and truncating conversions. | 2026-12-22 |
| `qdouble.TryFormat` | 100% | 4/4 branches covered. | 2026-12-22 |
| `qdouble.TryParse` | N/A | 0/0 instrumented branches. | 2026-12-22 |
| `QuadDoubleEnumerableExpand.Average` | 100% | 4/4 branches covered. | 2026-12-22 |
| `QuadDoubleEnumerableExpand.Max` | N/A | 0/0 instrumented branches. | 2026-12-22 |
| `QuadDoubleEnumerableExpand.MaxIndex` | N/A | 0/0 instrumented branches. | 2026-12-22 |
| `QuadDoubleEnumerableExpand.Min` | N/A | 0/0 instrumented branches. | 2026-12-22 |
| `QuadDoubleEnumerableExpand.MinIndex` | N/A | 0/0 instrumented branches. | 2026-12-22 |
| `QuadDoubleEnumerableExpand.Sum` | 100% | 2/2 branches covered. | 2026-12-22 |
| `ResourceUnpack.NumTable` | 100% | 8/8 branches covered. | 2026-12-22 |
| `ResourceUnpack.NumTableX2` | 100% | 8/8 branches covered. | 2026-12-22 |
| `ResourceUnpack.NumTableX4` | 100% | 8/8 branches covered. | 2026-12-22 |
| `UInt128.DivRem` | 91.94% | 57/62 branches covered. Examples of uncovered outcomes at [L230](../DoubleDouble/UInt128/UInt128_arithmetics.cs#L230), [L306](../DoubleDouble/UInt128/UInt128_arithmetics.cs#L306). Includes the scalar divisor checks used by the division and remainder operators. Previously 58/64. Removed a duplicate comparison after the smaller-dividend guard. The five remaining uncovered outcomes belong to Debug assertions. | 2026-12-22 |
| `UInt128.Equals` | 100% | 4/4 branches covered. | 2026-12-22 |
| `UInt128.LeftShift` | 100% | 4/4 branches covered. | 2026-12-22 |
| `UInt128.operator /` | 100% | 10/10 branches covered. Includes the uint/UInt128 and ulong/UInt128 overloads. | 2026-12-22 |
| `UInt128.operator %` | 100% | 10/10 branches covered. Includes the uint/UInt128 and ulong/UInt128 overloads. | 2026-12-22 |
| `UInt128.Parse` | 100% | 8/8 branches covered. | 2026-12-22 |
| `UInt128.RightShift` | 100% | 4/4 branches covered. | 2026-12-22 |
| `UInt128.RoundDiv` | 100% | 2/2 branches covered. | 2026-12-22 |
| `UInt128.TryParse` | 100% | 12/12 branches covered. | 2026-12-22 |
| `UInt128.TryParseDecimal` | 100% | 16/16 branches covered. Previously 15/16. Tests reject empty spans and lone line feeds, including the empty digit group reached after stripping the line feed. | 2026-12-22 |
